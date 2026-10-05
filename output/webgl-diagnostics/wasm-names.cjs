const fs = require('node:fs');
const b = fs.readFileSync(process.argv[2] || 'Library/Bee/artifacts/WebGL/build/debug_WebGL_wasm/build.wasm');
let p = 8;
function uleb() { let v=0,s=0,c; do {c=b[p++];v+=(c&127)*2**s;s+=7;} while(c&128);return v; }
function str() { const n=uleb();const v=b.subarray(p,p+n).toString();p+=n;return v; }
const wanted = new Set([561,564,567,1907,1772,1841,1473,1474,1506,1504,1509,1507,1539,1538,1548,1501,1788,1733,1734,119503,113998,112754,94900,94899,119702,119710,96279,111945,111947,119829,119545]);
while(p<b.length){const id=b[p++],n=uleb(),end=p+n;if(id===0){const name=str();console.log('custom',name,n);if(name==='name'){while(p<end){const sub=b[p++],len=uleb(),stop=p+len;if(sub===1){const count=uleb();for(let i=0;i<count;i++){const idx=uleb(),name=str();if(wanted.has(idx))console.log(idx,name);}}p=stop;}}}p=end;}

