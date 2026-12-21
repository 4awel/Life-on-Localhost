const fs = require('node:fs')
const path = require('node:path')
const {spawnSync} = require('node:child_process')
const {pipeline} = require('node:stream/promises')
const {createHash} = require('node:crypto')
const {createRequire} = require('node:module')
const model = path.join(__dirname,'Mentor','chat.gguf')
const sha = '3605803b982cb64aead44f6c1b2ae36e3acdb41d8e46c8a94c6533bc4c67e597'
const url = 'https://huggingface.co/unsloth/Qwen3-4B-Instruct-2507-GGUF/resolve/main/Qwen3-4B-Instruct-2507-Q4_K_M.gguf'
function install(folder){
 const result=spawnSync(process.execPath,[process.env.npm_execpath,'ci','--no-fund','--no-audit'],{
  cwd:path.join(__dirname,folder),stdio:'inherit'
 })
 if(result.status!==0)throw new Error('npm ci failed in '+folder)
}
async function verify(file){
 const hash=createHash('sha256')
 for await(const data of fs.createReadStream(file))hash.update(data)
 if(hash.digest('hex')!==sha)throw new Error('Wrong model checksum: '+file)
}
async function main(){
 if(!process.env.npm_execpath)throw Error('Use npm run setup or npm run setup:ai')
 if(process.argv.includes('--ai')){
  install('Mentor')
  if(fs.existsSync(model))return verify(model)
  console.log('Downloading Qwen3 4B, 2.5 GB')
  const response=await fetch(url)
  if(!response.ok)throw Error('Model download failed: '+response.status)
  const tmp=model+'.part'
  await pipeline(response.body,fs.createWriteStream(tmp))
  await verify(tmp)
  fs.renameSync(tmp,model)
  console.log('Local AI ready')
 }else{
  install('DesktopApp')
  const load=createRequire(path.join(__dirname,'DesktopApp','package.json'))
  const electron=load('electron')
  if(!fs.existsSync(electron))throw Error('Missing Electron binary')
  console.log('Ready. Open Assets/Studio.unity and press Play.')
 }
}
main().catch(e=>{console.error(e.message);process.exitCode=1})
