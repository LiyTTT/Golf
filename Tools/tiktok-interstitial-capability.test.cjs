'use strict';
const {test}=require('node:test'),assert=require('node:assert/strict');
const fs=require('node:fs'),vm=require('node:vm'),path=require('node:path');
const root=path.resolve(__dirname,'..');
const bridge=fs.readFileSync(path.join(root,'Assets/LBT-AdFrameWork/Plugins/WebGL/WebGLChecker.jslib'),'utf8');
function probe(host,provided=true){
 const c={LibraryManager:{library:{}},mergeInto:(a,b)=>Object.assign(a,b)};
 if(provided)c.tt=host;
 vm.runInNewContext(bridge,c);
 return c.LibraryManager.library.LBT_CanCreateTikTokInterstitial();
}
test('bundled SDK advertises no interstitial capability despite providing an implementation',()=>{
 const plugin=fs.readFileSync(path.join(root,'tt-minigame/tt-minigame/plugin.js'),'utf8');
 // Inspect the actual exported plugin, rather than a hand-written capability map.
 const registrations=Array.from(plugin.matchAll(/_r\("([^"\n]+)"/g),m=>m[1]);
 assert.ok(registrations.length>100,'recognize this SDK capability registry');
 assert.ok(registrations.includes('showToast'));
 assert.equal(registrations.includes('createInterstitialAd'),false);
 assert.ok(plugin.includes('tt.createInterstitialAd({adUnitId:'));
});
test('real host interstitial API passes without creating or displaying an ad',()=>{
 let calls=0;assert.equal(probe({createInterstitialAd(){calls++;throw Error('must not be called by probe');}}),1);
 assert.equal(calls,0);
});
for(const [name,host,provided] of [['no global host',null,false],['null host',null,true],['unsupported host',{},true],['invalid API',{createInterstitialAd:true},true]]){
 test(name+' safely rejects interstitial',()=>assert.equal(probe(host,provided),0));
}
