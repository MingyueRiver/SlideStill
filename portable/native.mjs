import fs from 'node:fs'
import {build} from 'esbuild'
const read=p=>fs.readFileSync(p,'utf8')
const inline=read('app.js').replace('a.hidden=false','a.hidden=false;attachSave(a,blob)')+'\n'+read('bridge.js')
if(!inline.includes('attachSave(a,blob)'))throw Error('Save handler missing')
const js=(await build({stdin:{contents:inline,resolveDir:process.cwd()},bundle:true,write:false,minify:true,platform:'browser',target:'es2020'})).outputFiles[0].text
const img=p=>'data:image/png;base64,'+fs.readFileSync(p).toString('base64')
const notices=read('../LICENSE')+['fflate','pptx-browser'].map(n=>'\n\n'+n+'\n'+read('node_modules/'+n+'/LICENSE')).join('')
let page=read('template.html').replaceAll('ICONDATA',img('../docs/icon.png')).replace('WALLDATA',img('../Wave.png')).replace('NOTICES',()=>notices.replaceAll('&','&amp;').replaceAll('<','&lt;')).replace('CODEHERE',()=>js.replace(/<\/script/gi,'<\\/script')).replace('在这台设备上转换，文件无需上传。','文件在本机转换，无需安装 Office。').replace('以本机浏览器下载记录为准。','')
fs.mkdirSync('assets',{recursive:true})
fs.writeFileSync('assets/index.html',page)
fs.writeFileSync('assets/NOTICE.txt',notices)
