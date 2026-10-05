const http = require('node:http');
const fs = require('node:fs');
const path = require('node:path');
const zlib = require('node:zlib');
const root = 'D:/TowerFoundryResources/Builds/WebGL2';
http.createServer((req, res) => {
  const url = new URL(req.url, 'http://127.0.0.1');
  if (url.pathname === '/diagnostic-framework.js') {
    let js = zlib.brotliDecompressSync(fs.readFileSync(path.join(root, 'Build/WebGL2.framework.js.br'))).toString();
    js = js.replace('abortOnCannotGrowMemory=requestedSize=>{', 'abortOnCannotGrowMemory=requestedSize=>{console.error("MEMORY_FAILURE",JSON.stringify({requestedBytes:requestedSize,currentBytes:HEAPU8.length,maxBytes:getHeapMax()}));');
    js = js.replace('catch(e){}};var _emscripten_resize_heap', 'catch(e){console.error("MEMORY_GROW_FAILED",String(e))}};var _emscripten_resize_heap');
    res.writeHead(200, {'Content-Type':'application/javascript','Cache-Control':'no-store'}).end(js);
    return;
  }
  if (url.pathname === '/diagnostic.html') {
    const html = fs.readFileSync(path.join(root, 'index.html'), 'utf8').replace('frameworkUrl: buildUrl + "/WebGL2.framework.js.br"', 'frameworkUrl: "/diagnostic-framework.js"');
    res.writeHead(200, {'Content-Type':'text/html','Cache-Control':'no-store'}).end(html);
    return;
  }
  const file = path.resolve(root, '.' + decodeURIComponent(url.pathname === '/' ? '/index.html' : url.pathname));
  if (!file.startsWith(path.resolve(root) + path.sep)) { res.writeHead(403).end(); return; }
  const ext = path.extname(file.replace(/\.br$/, ''));
  const types = { '.js':'application/javascript', '.wasm':'application/wasm', '.html':'text/html', '.css':'text/css', '.png':'image/png' };
  if (!fs.existsSync(file)) { res.writeHead(404).end(); return; }
  res.setHeader('Content-Type', types[ext] || 'application/octet-stream');
  res.setHeader('Cache-Control', 'no-store');
  if (file.endsWith('.br')) res.setHeader('Content-Encoding', 'br');
  fs.createReadStream(file).pipe(res);
}).listen(8765, '127.0.0.1', () => console.log('WebGL diagnostics: http://127.0.0.1:8765'));
