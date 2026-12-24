// Transfer compressed files over ordinary static HTTPS, then hand Unity typed blob URLs.
export async function loadPlayer(canvas,config,progress){
 const urls=[]
 let transferred=0
 const load=async(path,type)=>{
  const res=await fetch(path+'.bin')
  if(!res.ok||!res.body)throw Error('Missing Unity resource '+path)
  const count=new TransformStream({transform(chunk,controller){
   transferred+=chunk.byteLength;progress(.72*Math.min(1,transferred/14975621))
   controller.enqueue(chunk)
  }})
  const stream=res.body.pipeThrough(count).pipeThrough(new DecompressionStream('gzip'))
  const blob=await new Response(stream,{headers:{'Content-Type':type}}).blob()
  const url=URL.createObjectURL(blob)
  urls.push(url)
  return url
 }
 try{
  const [dataUrl,codeUrl]=await Promise.all([load(config.dataUrl,'application/octet-stream'),load(config.codeUrl,'application/wasm')])
  return await createUnityInstance(canvas,{...config,dataUrl,codeUrl,cacheControl:()=> 'no-store'},p=>progress(.72+.28*p))
 }finally{urls.forEach(url=>URL.revokeObjectURL(url))}
}
