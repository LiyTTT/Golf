'use strict';
// SQLite fixtures execute the generated SQL; this is not TD server validation.
const {test}=require('node:test'),assert=require('node:assert/strict');
const {DatabaseSync}=require('node:sqlite');
const {buildPlan}=require('./golf-td-dashboards.cjs');
const plan=buildPlan();
function fixture(){
 const db=new DatabaseSync(':memory:');
 db.aggregate('count_if',{start:0,step:(sum,value)=>sum+(value?1:0)});
 db.function('date_format',(value,format)=>value?value.slice(0,10):null);
 db.exec('CREATE TABLE events ("$part_event" TEXT,"$part_date" TEXT,"#distinct_id" TEXT,"#event_time" TEXT,game TEXT,channel INTEGER,is_new_user BOOLEAN,identity_status TEXT,source TEXT,game_version TEXT)');
 const insert=db.prepare('INSERT INTO events VALUES (?,?,?,?,?,?,?,?,?,?)');
 const add=(game,user,day,event,isNew=null,channel=19)=>insert.run(event,day,user,day+' 12:00:00',game,channel,isNew===null?null:+isNew,isNew===null?'pending':'identified','coin','1.0.0');
 add('Golf King','A','2026-12-01','load_start');
 add('Golf King','A','2026-12-01','login_diagnostic',true);add('Golf King','A','2026-12-01','login_diagnostic',true);
 add('Golf King','A','2026-12-01','shot_end',false);add('Golf King','A','2026-12-02','shot_end',false);
 add('Golf King','B','2026-12-01','load_start');add('Golf King','C','2026-12-01','load_start',false);
 add('Golf Master','A','2026-12-01','load_start');add('Golf Master','D','2026-12-01','load_start');
 add('Golf Master','D','2026-12-01','login_diagnostic',true);add('Golf King','E','2026-12-01','login_diagnostic',true,5);
 return db;
}
function query(db,sql){return db.prepare(sql.replaceAll('"hive"."ta"."v_event_2109"','events')
 .replaceAll('${PartDate:ds}',`"$part_date" BETWEEN '2026-12-01' AND '2026-12-02'`)).all();}
function cte(game,audience){const report=plan.boards.find(b=>b.game===game).sections.find(s=>s.audience===audience).reports[0];return report.definition.sql.split('\nSELECT count(')[0];}
function check(name,fn){test(name,()=>{const db=fixture();try{fn(db);}finally{db.close();}});}
for(const b of plan.boards)for(const section of b.sections)for(const report of section.reports)
 check('generated report executes on fixtures: '+report.name,db=>query(db,report.definition.sql));
check('new cohort includes anonymous startup and same-day false events without multiplying true rows',db=>{
 assert.deepEqual(query(db,cte('Golf King','new')+' SELECT "$part_event" AS event FROM cohort_events').map(r=>r.event).sort(),['load_start','login_diagnostic','login_diagnostic','shot_end']);
});
check('new cohort excludes next day, unknown visitors, old visitors and other channels',db=>{
 assert.deepEqual(query(db,cte('Golf King','new')+' SELECT DISTINCT "#distinct_id" AS visitor,"$part_date" AS day,channel FROM cohort_events').map(r=>({...r})),[{visitor:'A',day:'2026-12-01',channel:19}]);
});
check('same distinct ID cannot bring King new-user identity into Master',db=>{
 assert.deepEqual(query(db,cte('Golf Master','new')+' SELECT DISTINCT "#distinct_id" AS visitor FROM cohort_events').map(r=>r.visitor),['D']);
});
check('active includes anonymous visitors and new is a subset for each game',db=>{
 for(const game of ['Golf King','Golf Master']){
  const all=new Set(query(db,cte(game,'active')+' SELECT * FROM cohort_events').map(r=>JSON.stringify(r)));
  for(const r of query(db,cte(game,'new')+' SELECT * FROM cohort_events'))assert.ok(all.has(JSON.stringify(r)));
 }
 assert.equal(query(db,cte('Golf King','active')+' SELECT count(*) AS n FROM cohort_events')[0].n,7);
});
test('plan preserves King board and source IDs with independent reports for both audiences',()=>{
 assert.equal(plan.boards.length,2);assert.equal(plan.boards[0].existing_dashboard_id,517895);
 const reports=plan.boards.flatMap(b=>b.sections.flatMap(s=>s.reports));assert.equal(reports.length,36);
 assert.equal(new Set(reports.map(r=>r.key)).size,36);
 assert.deepEqual(reports.filter(r=>r.existing_report_id).map(r=>r.existing_report_id),Array.from({length:9},(_,i)=>2140375+i));
});
