// Deliver the generated Blob to the host without navigating to a blob URL.
function attachSave(link,blob){
 link.onclick=async e=>{
  e.preventDefault()
  const phone=window.SlideStillNative,host=window.webkit?.messageHandlers?.output
  let started=false
  try{
   if(phone){
    if(!phone.request(link.download))throw Error('无法创建临时文件或仍有文件正在保存。')
   }else host.postMessage('name:'+link.download)
   started=true
   for(let i=0;i<blob.size;i+=262144){
    const chunk=await new Promise((ok,no)=>{
      const r=new FileReader()
      r.onload=()=>ok(r.result.split(',')[1])
      r.onerror=no
      r.readAsDataURL(blob.slice(i,i+262144))
    })
    if(phone){if(!phone.write(chunk))throw Error('请检查剩余空间。')}
    else host.postMessage('data:'+chunk)
   }
   if(phone)phone.finish()
   else host.postMessage('done')
  }catch(err){
   if(started){if(phone)phone.abort();else host.postMessage('abort')}
   document.getElementById('status').textContent='保存失败：'+err.message
  }
 }
}
