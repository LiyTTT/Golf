const unityNamespace = {
      unityVersion: '2021.3.11f1c2', 
      assetBundleFSEnabled: true,
      assetBundleBufferCapacity: 128,
      assetBundleBufferTTL: 5,
      optimizeWebGLMemoryInBackground: true,
      bootConfig: 'player-connection-ip=172.19.0.1',
	  UnityModule: null,
}
GameGlobal.unityNamespace = GameGlobal.unityNamespace || unityNamespace;
module.exports = unityNamespace;