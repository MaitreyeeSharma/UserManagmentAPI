const assert=require('node:assert/strict')
const analyze=require('./analysis.js')
const sample=[
  {
    "name": "Sam Lee",
    "email": "sam@example.org"
  },
  {
    "name": "Ava Roy",
    "email": "ava@example.org"
  },
  {
    "name": "Sam L",
    "email": "SAM@example.org"
  }
]
assert.ok(analyze(sample).flat().includes('Duplicate'))
assert.throws(()=>analyze([]))
assert.throws(()=>analyze([{}]))
assert.throws(()=>analyze(Array(501).fill(sample[0])))
assert.equal(analyze(sample)[0][2],'Duplicate')
