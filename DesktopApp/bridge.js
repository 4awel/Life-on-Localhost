const {contextBridge,ipcRenderer}=require('electron')
contextBridge.exposeInMainWorld('desk',(...args)=>ipcRenderer.invoke('desk',...args))
contextBridge.exposeInMainWorld('terminalOutput',fn=>ipcRenderer.on('out',(_,id,text)=>fn(id,text)))
