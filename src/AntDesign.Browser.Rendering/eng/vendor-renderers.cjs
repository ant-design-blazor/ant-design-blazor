// Regenerate from an installed, locked node_modules directory. No runtime npm dependency.
const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(process.argv[2]||'node_modules'),out=path.resolve(__dirname,'../wwwroot/renderers');
fs.mkdirSync(out,{recursive:true});
for(const [pkg,version] of [['mermaid','11.17.2'],['prismjs','1.30.0']]){
 const src=path.join(root,pkg);
 if(require(path.join(src,'package.json')).version!==version)throw Error(pkg+' version mismatch');
 fs.copyFileSync(path.join(src,'LICENSE'),path.join(out,pkg+'.LICENSE.txt'));
}
fs.copyFileSync(path.join(root,'mermaid/dist/mermaid.min.js'),path.join(out,'mermaid.min.js'));
const prism=path.join(root,'prismjs');
const config=require(path.join(prism,'components.json')),getLoader=require(path.join(prism,'dependencies.js'));
const read=id=>fs.readFileSync(path.join(prism,'components/prism-'+id+'.min.js'),'utf8');
const langs=Object.keys(config.languages).filter(id=>id!=='meta');
const aliases={};
for(const id of langs)for(const alias of [id].concat(config.languages[id].alias||[]))aliases[alias]=id;
const list=Object.fromEntries(langs.map(id=>[id,getLoader(config,[id]).getIds()]));
const order=getLoader(config,langs).getIds();
fs.writeFileSync(path.join(out,'prism.min.js'),read('core')+';\nself.known='+JSON.stringify({aliases,list})+';\n');
fs.writeFileSync(path.join(out,'prism-full.min.js'),order.map(read).join(';\n')+';\n');
for(const id of ['markup','css','clike','javascript','typescript','csharp','python','bash','json','sql','java','markdown','yaml','diff','go','rust','cpp','c']){
 fs.writeFileSync(path.join(out,'prism-'+id+'.min.js'),read(id)+'\n');
}
