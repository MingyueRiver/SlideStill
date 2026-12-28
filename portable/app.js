import {PptxRenderer} from 'pptx-browser'
import {unzipSync,zipSync,strFromU8,strToU8} from 'fflate'
const $=id=>document.getElementById(id), msg=s=>$('status').textContent=s
const nodes=(d,n)=>Array.from(d.getElementsByTagNameNS('*',n))
const enc=d=>strToU8(new XMLSerializer().serializeToString(d))
const dir=p=>p.slice(0,p.lastIndexOf('/')+1)
const rel=p=>dir(p)+'_rels/'+p.slice(dir(p).length)+'.rels'
const resolve=(p,t)=>decodeURI(new URL(t,'https://local.invalid/'+p).pathname.slice(1))
function xml(z,p){
 if(!z[p])throw Error('缺少文件 '+p)
 let d=new DOMParser().parseFromString(strFromU8(z[p]),'application/xml')
 if(nodes(d,'parsererror').length)throw Error('无法读取 '+p)
 return d
}
function links(z,p){
 return z[rel(p)]?nodes(xml(z,rel(p)),'Relationship').map(n=>({id:n.getAttribute('Id'),type:n.getAttribute('Type').split('/').pop(),to:n.getAttribute('TargetMode')==='External'?null:resolve(p,n.getAttribute('Target'))})):[]
}
function animated(b){
 if(!b||b.length<13)return true
 let i=13+(b[10]&128?6<<(b[10]&7):0),frames=0
 while(i<b.length){
  const tag=b[i++]
  if(tag===59)break
  if(tag===44){if(++frames>1)return true;i+=9;if(b[i-1]&128)i+=6<<(b[i-1]&7);i++}
  else if(tag===33)i++
  else return true
  while(b[i])i+=1+b[i]
  i++
 }
 return false
}
function scan(z){
 const p='ppt/presentation.xml',d=xml(z,p),size=nodes(d,'sldSz')[0]
 const w=+size.getAttribute('cx'),h=+size.getAttribute('cy')
 if(!(w>0&&h>0))throw Error('幻灯片尺寸无效')
 const ids=links(z,p),cache=new Map()
 function media(path){
  if(cache.has(path))return cache.get(path)
  const doc=xml(z,path),m={video:!!(nodes(doc,'videoFile').length||nodes(doc,'webVideoPr').length),gif:false}
  cache.set(path,m)
  for(const {type,to} of links(z,path)){
   if(type==='video')m.video=true
   if(type==='image'&&/\.gif$/i.test(to)&&animated(z[to]))m.gif=true
   if(to&&(type==='slideMaster'||type==='slideLayout')&&!path.startsWith('ppt/slideMasters/')){
    let parent=media(to);m.video||=parent.video;m.gif||=parent.gif
   }
  }
  return m
 }
 const slides=Array.from(nodes(d,'sldIdLst')[0].children).map(n=>{
  const path=ids.find(a=>a.id===n.getAttributeNS('http://schemas.openxmlformats.org/officeDocument/2006/relationships','id'))?.to
  if(!path)throw Error('不支持此 PPTX 结构，请用演示软件另存为标准 PPTX。')
  return {path,...media(path)}
 })
 return {w,h,slides}
}
const ns='http://schemas.openxmlformats.org/officeDocument/2006/relationships'
function flatten(z,s,w,h,bytes,ext,types){
 const p=s.path,old=xml(z,p),layout=links(z,p).find(r=>r.type==='slideLayout')
 const hidden=['0','false','off'].includes(old.documentElement.getAttribute('show'))
 const file='still-'+cryptoName()+'.'+ext
 z['ppt/media/'+file]=bytes
 const r=xml(z,rel(p))
 for(const n of nodes(r,'Relationship'))if(!layout||n.getAttribute('Id')!==layout.id)n.remove()
 const img=r.createElementNS(r.documentElement.namespaceURI,'Relationship')
 img.setAttribute('Id','rStill');img.setAttribute('Type',ns+'/image');img.setAttribute('Target','../media/'+file)
 r.documentElement.appendChild(img);z[rel(p)]=enc(r)
 z[p]=strToU8(`<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sld xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main" xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" xmlns:r="${ns}" showMasterSp="0" show="${hidden?0:1}"><p:cSld><p:spTree><p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr/><p:pic><p:nvPicPr><p:cNvPr id="2" name="SlideStill"/><p:cNvPicPr/><p:nvPr/></p:nvPicPr><p:blipFill><a:blip r:embed="rStill"/><a:stretch><a:fillRect/></a:stretch></p:blipFill><p:spPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="${w}" cy="${h}"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom></p:spPr></p:pic></p:spTree></p:cSld></p:sld>`)
 if(!nodes(types,'Default').some(n=>n.getAttribute('Extension')===ext)){
 const item=types.createElementNS(types.documentElement.namespaceURI,'Default')
 item.setAttribute('Extension',ext);item.setAttribute('ContentType','image/'+ext)
 types.documentElement.prepend(item)}
}
const cryptoName=()=>Array.from(crypto.getRandomValues(new Uint32Array(3))).join('-')
function pack(z,types){
 const keep=new Set(['[Content_Types].xml']),q=['']
 while(q.length){
  const p=q.pop()
  if(keep.has(p))continue
  keep.add(p);keep.add(rel(p))
  for(const l of links(z,p))if(l.to&&z[l.to])q.push(l.to)
 }
 for(const k in z)if(!keep.has(k))delete z[k]
 for(const n of nodes(types,'Override'))if(!z[decodeURI(n.getAttribute('PartName').slice(1))])n.remove()
 z['[Content_Types].xml']=enc(types)
 return new Blob([zipSync(z,{level:1})],{type:'application/vnd.openxmlformats-officedocument.presentationml.presentation'})
}
let deck,pos=0,busy=false,stop=false,downloadUrl,rendering=false
const preserve=s=>s.video?!$('video').checked:s.gif
const tick=()=>new Promise(r=>setTimeout(r,20))
function clearResult(){
 if(downloadUrl)URL.revokeObjectURL(downloadUrl)
 downloadUrl=null;$('download').hidden=true
}
function state(){
 for(const id of ['swap','drop','prev','next','fmt','res','video'])$(id).disabled=busy||rendering
 $('go').disabled=rendering
 $('go').textContent=busy?'取消转换':deck?'生成图片版 PPTX':'选择演示文稿'
 $('drop').hidden=!!deck;$('stage').hidden=!deck
 if(!deck)return
 const s=deck.slides[pos]
 $('counter').textContent=(pos+1)+' / '+deck.slides.length+' · '+(preserve(s)?'保留原页':'转图片')
 $('prev').disabled||=pos===0;$('next').disabled||=pos===deck.slides.length-1
}
function summary(){
 clearResult()
 $('hint').textContent=$('video').checked?'视频页整页定格。只有 GIF 动图的页面仍保留。':'默认保留视频和 GIF 动图所在的整页，保留页可能包含备注。'
 if(deck){const k=deck.slides.filter(preserve).length;msg('共 '+deck.slides.length+' 页 · 转图片 '+(deck.slides.length-k)+' 页 · 保留 '+k+' 页')}
 state()
}
async function draw(i,long){
 const c=document.createElement('canvas'),{w,h,renderer}=deck
 let width=Math.max(1,Math.round(long*w/Math.max(w,h))),height=Math.max(1,Math.round(long*h/Math.max(w,h)))
 await renderer.renderSlide(i,c,width)
 if(!c.width||!c.height)throw Error('无法绘制第 '+(i+1)+' 页')
 const dest=document.createElement('canvas');dest.width=width;dest.height=height
 let g=dest.getContext('2d');g.fillStyle='white';g.fillRect(0,0,width,height);g.drawImage(c,0,0,width,height);c.width=0
 return dest
}
async function preview(i){
 pos=i;rendering=true;state();$('preview').removeAttribute('src')
 try{const c=await draw(i,920);$('preview').src=c.toDataURL();c.width=0}
 catch(e){msg('此页预览失败：'+e.message)}
 finally{rendering=false;state()}
}
async function openFile(file){
 if(!file||busy||rendering)return
 if(!/\.pptx$/i.test(file.name))return msg('请先另存为 .pptx 格式。')
 clearResult();deck?.renderer.destroy();deck=null;rendering=true;state();msg('正在读取演示文稿…')
 try{
 let total=0
 const data=await file.arrayBuffer(),z=unzipSync(new Uint8Array(data),{filter:e=>{
  total+=e.originalSize;if(total>600*1024**2)throw Error('文稿解压后超过 600 MB，请拆分后转换。');return true}})
 if(Object.keys(z).some(k=>/vbaProject\.bin$/i.test(k)))throw Error('请先移除宏。')
 const meta=scan(z),renderer=new PptxRenderer()
 await renderer.load(file)
 if(!meta.slides.length||meta.slides.length!==renderer.slideCount)throw Error('页数不一致，已停止以避免错页。')
 deck={...meta,renderer,z,name:file.name};pos=0
 $('fileName').textContent=file.name;summary();await preview(0)
 }catch(e){msg('无法打开，请检查文件是否为未加密的 PPTX。'+e.message)}
 finally{rendering=false;state()}
}
async function convert(){
 if(busy){stop=true;msg('正在取消…');return}
 if(!deck)return $('file').click()
 clearResult();busy=true;stop=false;state()
 const {slides,w,h}=deck, z={...deck.z},fmt=$('fmt').value,ext=fmt==='png'?'png':'jpeg'
 const progress=$('progress');progress.hidden=false;progress.max=slides.length;progress.value=0
 try{
 const types=xml(z,'[Content_Types].xml')
 for(const [i,s] of slides.entries()){
 if(stop)break
 msg('正在处理第 '+(i+1)+' / '+slides.length+' 页…');await tick()
 if(!preserve(s)){
 const c=await draw(i,+$('res').value)
 const b=await new Promise(r=>c.toBlob(r,'image/'+ext,+fmt/100));c.width=0
 if(!b)throw Error('图片生成失败，请降低分辨率。')
 flatten(z,s,w,h,new Uint8Array(await b.arrayBuffer()),ext,types)
 }
 progress.value=i+1
 }
 if(stop)return msg('转换已取消。')
 msg('正在打包…');await tick()
 if(stop)return msg('转换已取消。')
 const blob=pack(z,types),a=$('download')
 a.href=downloadUrl=URL.createObjectURL(blob);a.download=deck.name.replace(/\.pptx$/i,'_图片版.pptx');a.hidden=false
 msg('已生成 '+slides.length+' 页 · '+(blob.size/1048576).toFixed(2)+' MB，请点击保存。')
 }catch(e){msg('转换失败：'+e.message)}
 finally{busy=false;progress.hidden=true;state()}
}
$('go').onclick=convert
$('swap').onclick=$('drop').onclick=()=>$('file').click()
$('file').onchange=e=>{openFile(e.target.files[0]);e.target.value=''}
$('next').onclick=()=>preview(pos+1);$('prev').onclick=()=>preview(pos-1)
for(const id of ['res','fmt','video'])$(id).onchange=summary
document.ondragover=e=>{e.preventDefault();$('drop').classList.add('over')}
document.ondragleave=()=>$('drop').classList.remove('over')
document.ondrop=e=>{e.preventDefault();$('drop').classList.remove('over');openFile(e.dataTransfer.files[0])}
if(innerWidth<600)$('res').value='1920'
if(document.querySelector('link[rel=manifest]') && 'serviceWorker' in navigator){
 navigator.serviceWorker.register('./sw.js').catch(()=>{})
}
