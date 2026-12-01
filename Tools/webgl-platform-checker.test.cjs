'use strict';
const {test}=require('node:test'),assert=require('node:assert/strict');
const fs=require('node:fs'),vm=require('node:vm'),path=require('node:path');
const root=path.resolve(__dirname,'..');
function context(ua){
 const heap=Buffer.alloc(4096);let allocation;
 const c={navigator:{userAgent:ua},console:{log(){}},LibraryManager:{library:{}},mergeInto:(a,b)=>Object.assign(a,b),
  _malloc:size=>{allocation=size;return 32;},_free(){},lengthBytesUTF8:s=>Buffer.byteLength(s,'utf8'),
  stringToUTF8:(s,ptr,size)=>{assert.equal(size,allocation);const b=Buffer.from(s,'utf8');assert.ok(b.length+1<=size);b.copy(heap,ptr);heap[ptr+b.length]=0;},
  writeStringToMemory:()=>{throw Error('Deprecated API called');}};
 return {c,heap,get allocation(){return allocation;}};
}
for(const [ua,expected] of [['MiniGame MicroMessenger','wechat'],['toutiaomicrogame','douyin'],['quickgame','kuaishou'],['vivo','vivo'],['MiniGame','minigame'],['Mozilla TikTok 中文 🎄','Mozilla TikTok 中文 🎄']])test('platform string UTF8 '+expected,()=>{
 const r=context(ua);vm.runInNewContext(fs.readFileSync(path.join(root,'Assets/LBT-AdFrameWork/Plugins/WebGL/WebGLChecker.jslib'),'utf8'),r.c);
 const ptr=r.c.LibraryManager.library.GetPlatformString();assert.equal(ptr,32);
 const end=r.heap.indexOf(0,ptr);assert.equal(r.heap.toString('utf8',ptr,end),expected);assert.equal(r.allocation,Buffer.byteLength(expected)+1);
});
for(const file of ['tt-minigame/tt-minigame/webgl.framework.js','tt-minigame/webgl/Build/webgl.framework.js'])test('current exported platform bridge '+file,()=>{
 const text=fs.readFileSync(path.join(root,file),'utf8'),match=text.match(/function _GetPlatformString\(\)\{[\s\S]*?return buffer\}/);
 assert.ok(match,'expected generated bridge');const r=context('TikTok 中文 🎄');vm.runInNewContext('globalThis.runBridge=('+match[0]+');',r.c);
 const ptr=r.c.runBridge(),end=r.heap.indexOf(0,ptr);assert.equal(r.heap.toString('utf8',ptr,end),'TikTok 中文 🎄');
});
