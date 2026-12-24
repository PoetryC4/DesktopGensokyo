'use strict';
// Keep the generated preview usable from a local file without fetch or a local server.
const fs = require('node:fs');
const path = require('node:path');

function splitPreview(text) {
  const scripts = {};
  let html = text;
  for (const [name,next,key] of [['clips','roster','key'],['library','counts','Key']]) {
    const match = new RegExp('const '+name+'\\s*=\\s*').exec(html);
    if (!match) throw Error(name+' definition missing');
    const start = match.index + match[0].length;
    const sep = new RegExp('\\]\\s*,\\s*'+next+'\\s*=', 'g');
    sep.lastIndex = start;
    const end = sep.exec(html).index + 1;
    const source = html.slice(start,end);
    const data = JSON.parse(source);
    const labels = data.map(x=>x[key]);
    if(!labels[0] || new Set(labels).size!==labels.length) throw Error('invalid '+name);
    const at = Math.ceil(labels.length/2);
    const boundary = source.indexOf(',{"'+key+'":'+JSON.stringify(labels[at])+',');
    if(boundary<1)throw Error('No boundary for '+name);
    const left=source.slice(0,boundary)+']',right='['+source.slice(boundary+1);
    if(JSON.parse(left).length!==at || JSON.parse(right).length!==data.length-at ||
       left.slice(0,-1)+','+right.slice(1)!==source) throw Error('Split changed data');
    const vars=[];
    for (const [n,part] of [[1,left],[2,right]]) {
      const variable='gensokyo_'+name+'_'+n;
      const file=name+'-'+n+'.js';
      scripts[file]='const '+variable+' = '+part+';\n';
      vars.push(variable);
    }
    html = html.slice(0,start)+vars[0]+'.concat('+vars[1]+')'+html.slice(end);
  }
  const insert=html.lastIndexOf('<script>',html.indexOf('const clips'));
  if(insert<0)throw Error('No entry script');
  const tags=Object.keys(scripts).map(f=>'<script src="preview-data/'+f+'"></script>\n').join('');
  html=html.slice(0,insert)+tags+html.slice(insert);
  if(Math.max(...[html,...Object.values(scripts)].map(s=>Buffer.byteLength(s)))>=50*1024*1024) throw Error('data chunk too big');
  return {html,scripts};
}
module.exports=splitPreview;
if(require.main===module){
  const p=path.resolve('Preview.html');
  const source=fs.readFileSync(p,'utf8');
  if(source.includes('<script src="preview-data/clips-1.js">')) { console.log('Preview already split');process.exit(0); }
  const {html,scripts}=splitPreview(source);
  fs.mkdirSync('preview-data',{recursive:true});
  for(const [name,body] of Object.entries(scripts))fs.writeFileSync(path.join('preview-data',name),body);
  fs.writeFileSync(p,html);
  console.log('Preview.html + preview-data/');
}
