const fs=require('node:fs'),path=require('node:path'),os=require('node:os'),{spawn}=require('node:child_process')
const folder=path.resolve(__dirname,'../Mentor')
let busy=false
module.exports=async question=>{
 if(typeof question!=='string'||!question.trim())throw Error('Empty prompt')
 if(busy)throw Error('Модель уже отвечает / Model busy')
 const nvm=path.join(os.homedir(),'.nvm/versions/node')
 const bins=fs.existsSync(nvm)?fs.readdirSync(nvm).filter(n=>/^v[0-9]/.test(n)).sort((a,b)=>b.localeCompare(a,undefined,{numeric:true})).map(n=>path.join(nvm,n,'bin/node')):[]
 const node=[...bins,'/opt/homebrew/bin/node','/usr/local/bin/node'].find(p=>fs.existsSync(p))||'node'
 busy=true
 try{return await new Promise((resolve,reject)=>{
 const p=spawn(node,['ask.mjs'],{cwd:folder,timeout:95000,windowsHide:true})
 let output=''
 p.stdin.on('error',()=>{});p.stdin.end(question.length>5200?question.slice(0,1250)+'\n'+question.slice(-3900):question,'utf8')
 p.stdout.setEncoding('utf8');p.stdout.on('data',d=>output+=d)
 p.stderr.resume()
 p.on('error',reject);p.on('close',()=>{
 try{resolve(JSON.parse(output.trim().split('\n').at(-1)).text)}
 catch{reject(Error('Не удалось запустить локальную модель. Проверь Node.js и папку Mentor.'))}
 })
 })}finally{busy=false}
}
