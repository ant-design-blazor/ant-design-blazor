window.addEventListener('message',async event=>{
  if(event.source!==parent||event.ports.length!==1)return;
  const port=event.ports[0];
  const {source,theme}=event.data;
  try {
    mermaid.initialize({startOnLoad:false,securityLevel:'strict',suppressErrorRendering:true,
      maxTextSize:32768,maxEdges:300,htmlLabels:false,flowchart:{htmlLabels:false},
      theme:['default','dark','neutral','forest'].includes(theme)?theme:'default'});
    if (!await mermaid.parse(source,{suppressErrors:true}))return port.postMessage(null);
    const {svg}=await mermaid.render('xmd',source);
    port.postMessage(svg.length<=4000000?svg:null);
  } catch { port.postMessage(null); }
},{once:true});
