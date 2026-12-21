const server=require('http').createServer((req,res)=>res.end('<title>Vista OK</title>Live from DevLife'))
server.listen(0,'127.0.0.1',()=>console.log('http://127.0.0.1:'+server.address().port))
