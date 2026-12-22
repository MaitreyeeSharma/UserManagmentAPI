function check(ok,message='Check the field names, types and values against the example.'){
 if(!ok)throw new Error(message)
}
const valid=(...values)=>values.every(v=>typeof v==='string'&&v.trim())
const num=Number.isFinite
const key=s=>s.trim().toLowerCase()
const pct=(a,b)=>b?(100*a/b).toFixed(1)+'%':'—'

function analyze(rows){
 check(Array.isArray(rows)&&rows.length>0&&rows.length<=500&&rows.every(r=>r&&typeof r==='object'&&!Array.isArray(r)),'Supply 1–500 JSON records.')
 const counts=new Map()
for(const r of rows){
 check(typeof r.name==='string'&&typeof r.email==='string')
 const email=key(r.email)
 counts.set(email,(counts.get(email)||0)+1)
}
return rows.map(r=>{
 const email=key(r.email)
 return [r.name.trim(),email,!valid(r.name)?'Missing name':!/^\S+@[^@\s]+\.[^@\s]+$/.test(email)||email.split('@').length!==2?'Invalid email':counts.get(email)>1?'Duplicate':'Ready']
})
}
if(typeof module!=='undefined')module.exports=analyze
