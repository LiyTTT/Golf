Golf TikTok TD runtime

tdanalytics.mg.tt.min.js is copied unchanged from Sand's TikTok integration.
It is the official ThinkingData mp-sdk v3.7.8 source compiled for TOUTIAO_MG.
Upstream: https://github.com/ThinkingDataAnalytics/mp-sdk/tree/v3.7.8
Apache-2.0 license: LICENSE.txt. No client secret is included.

golf-td.js owns early loading, identity supplementation and native ad observation.
SDK autoTrack is disabled. MiniGameTrackMgr remains the only platform/backend login owner.
The SDK owns persistent event storage and batch/network retries.
No custom upload protocol, login, remote config request or Banner is added here.

Install via Golf/TikTok TD/Build TikTok with TD in Unity (TikTok SDK export plus TD).
For another exporter, run Install TD into selected export after each conversion.
The Editor also observes the configured TikTok SDK export directory and installs
TD after game.js/game.json/framework have been stable for 3 seconds while idle.
It refuses packages missing the rebuilt GolfTD native bridge. Gameplay continues
with a one-time warning if an exported package has no early TD bootstrap.
An old compiled package must be rebuilt to include new C# events and WebGL bridge.
Skin identification: the export reads Unity Player Settings > Product Name into
the TD game property (Golf King or Golf Master); it is no longer hardcoded.
platform_app_id is the TikTok export App ID, included in events before login.
Use the matching Product Name and TikTok App ID for each skin when exporting.
Node checks: node --test Tools/tiktok-td.test.cjs
