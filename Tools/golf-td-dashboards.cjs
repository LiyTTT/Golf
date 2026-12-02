'use strict';
const fs=require('node:fs'),path=require('node:path');
const templates=require('./golf-td-dashboard-templates.json');
const games=['Golf King','Golf Master'];
const table='"hive"."ta"."v_event_2109"';
const oldScope='FROM '+table+'\nWHERE ${PartDate:ds} AND "game" = \'Golf King\' AND "channel" = 19';
function cohortCTE(game,audience){
 if(!games.includes(game)||!['active','new'].includes(audience))throw Error('Unknown game/audience');
 const scoped=`scoped_events AS (SELECT * FROM ${table} WHERE \${PartDate:ds} AND "game"='${game}' AND "channel"=19)`;
 if(audience==='active')return scoped+', cohort_events AS (SELECT * FROM scoped_events)';
 return scoped+`, new_user_days AS (
 SELECT DISTINCT date("#event_time") AS cohort_day, "#distinct_id" AS visitor
 FROM scoped_events WHERE "is_new_user"=true AND nullif("#distinct_id",'') IS NOT NULL
), cohort_events AS (
 SELECT e.* FROM scoped_events e JOIN new_user_days n
 ON e."#distinct_id"=n.visitor AND date(e."#event_time")=n.cohort_day
)`;
}
function makeReport(game,audience,index){
 const t=templates.reports[index],label=audience==='active'?'活跃用户（全部）':'新增用户';
 if(t.definition.sql.split(oldScope).length!==2)throw Error('Unrecognized source SQL scope: '+t.name);
 let sql=t.definition.sql.replace(oldScope,'FROM cohort_events\nWHERE true');
 const cte=cohortCTE(game,audience);
 sql=sql.startsWith('WITH ')?'WITH '+cte+', '+sql.slice(5):'WITH '+cte+'\n'+sql;
 return {key:game+'|'+audience+'|'+index,game,audience,index,
  existing_report_id:game==='Golf King'&&audience==='active'?2140375+index:null,
  name:game+' · '+label+' · '+t.name.replace(/^Golf · /,''),
  description:`仅 ${game} / TikTok 渠道19；${label}。`+
   (audience==='new'?'按同游戏、同访客、同事件日期存在 is_new_user=true 纳入全天事件，包含登录前事件；未知身份不推定为新增。':'包含新增、老用户及匿名用户，不要求已取得 OpenID。')+
   t.desc.replaceAll('Golf King',game),
  definition:{sql,params:structuredClone(t.definition.params)}};
}
function buildPlan(){return {project_id:2109,status:'prepared_not_published',
 period:'近7天含今天，沿用当前 TD 时间设置和事件日期口径',
 active:'全部事件，含新增与匿名用户',
 new:'同游戏、同渠道、同访客、同事件日期存在 is_new_user=true，纳入其当天全部事件',
 boards:games.map(game=>({game,name:game+'｜TikTok 运营与埋点验收',
  existing_dashboard_id:game==='Golf King'?517895:null,
  sections:['active','new'].map(audience=>({audience,title:audience==='active'?'活跃用户（全部）':'新增用户',
   reports:templates.reports.map((_,i)=>makeReport(game,audience,i))})),
  notes:[`仅 ${game} / TikTok channel=19；活跃区包含全部用户，新增区属于活跃区的子集。`,
   '新增按用户日回连登录前事件；未确认新增身份的访客仅进入活跃区。分群按原事件日期，不跨日、不跨游戏补归属。',
   '访客指标按 distinct_id 去重，标注设备数；广告阶段按事件次数统计，不能当作按 request_id 关联的严格漏斗。不推算广告收入。',
   '仅 SQL 自身参数控制查询时间与范围，看板全局过滤器不作用于这些 SQL 报表。历史游戏名按原上报值保留。']}))};}
module.exports={buildPlan,cohortCTE,makeReport};
if(require.main===module){
 const plan=buildPlan();
 if(process.argv.includes('--write-plan')){
  const dir=path.resolve(__dirname,'../Temp/TDCli/golf-skins');fs.mkdirSync(dir,{recursive:true});
  const file=path.join(dir,'plan.json');fs.writeFileSync(file,JSON.stringify(plan,null,2)+'\n');
  console.log(JSON.stringify({status:plan.status,boards:2,reports:36,file}));
 }else process.stdout.write(JSON.stringify(plan,null,2)+'\n');
}
