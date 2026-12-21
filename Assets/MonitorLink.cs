using UnityEngine;
using System;
using System.IO;
using System.Threading;
using Process=System.Diagnostics.Process;
using StartInfo=System.Diagnostics.ProcessStartInfo;

// Raw BGRA frames on stdout, input as JSON lines on stdin. No network input endpoint.
public sealed class MonitorLink : IDisposable {
 const int W=1280,H=720;
 readonly Texture2D[] textures=new Texture2D[4];
 readonly byte[][] frames=new byte[4][];
 readonly bool[] dirty=new bool[4];
 readonly Material[] displays;
 Process child;
 public volatile bool Requested,Paid;
 public volatile string Message;
 volatile bool tools,closed;
 volatile string error;
 int selected=-1,previous=-3;
 public string Error=>error;
 public Texture2D Television=>textures[3];
 public int Active=>selected==0&&tools?2:selected;
 [Serializable] class Msg { public int id,x,y,count,dy; public string type,key,mods,button; }
 public MonitorLink(Material[] screens,int mode=2,bool english=false){
 displays=screens;
 for(int i=0;i<4;i++){
 frames[i]=new byte[W*H*4];
 textures[i]=new Texture2D(W,H,TextureFormat.BGRA32,false);
 }
 try{
 var root=Path.GetFullPath(Path.Combine(Application.dataPath,Application.platform==RuntimePlatform.OSXPlayer?"../../DesktopApp":"../DesktopApp"));
 var exe=Application.platform==RuntimePlatform.WindowsEditor||Application.platform==RuntimePlatform.WindowsPlayer?"electron.exe":"Electron.app/Contents/MacOS/Electron";
 child=Process.Start(new StartInfo(Path.Combine(root,"node_modules/electron/dist/"+exe),". --studio --mode="+mode+(english?" --english":"")){
 WorkingDirectory=root,UseShellExecute=false,RedirectStandardInput=true,RedirectStandardOutput=true,CreateNoWindow=true});
 new Thread(Read){IsBackground=true}.Start();
 }catch(Exception e){error=e.Message;}
 }
 void Read(){
 try{
 var pipe=child.StandardOutput.BaseStream;
 byte[] scratch=new byte[W*H*4];
 while(!closed){
 int a=pipe.ReadByte();if(a<0)throw new EndOfStreamException();
 if(a!='L'||pipe.ReadByte()!='L'||pipe.ReadByte()!='H')continue;
 int id=pipe.ReadByte();if(id=='M'){
 int n=pipe.ReadByte(),hi=pipe.ReadByte();if(n<0||hi<0)throw new EndOfStreamException();
 n+=hi*256;var data=new byte[n];
 for(int k=0;k<n;){int got=pipe.Read(data,k,n-k);if(got==0)throw new EndOfStreamException();k+=got;}
 Message=System.Text.Encoding.UTF8.GetString(data);continue;
 }
 if(id=='P'){Paid=true;continue;}
 if(id=='B'||id=='D'||id=='W'){tools=id=='D';Requested=true;continue;}
 id-='0';if(id<0||id>3)continue;
 for(int n=0;n<scratch.Length;){int got=pipe.Read(scratch,n,scratch.Length-n);if(got==0)throw new EndOfStreamException();n+=got;}
 lock(frames){var old=frames[id];frames[id]=scratch;scratch=old;dirty[id]=true;}
 }
 }catch(Exception e){if(!closed)error=e.Message;}
 }
 public void Tick(int focus){
 selected=focus;
 if(previous!=Active){previous=Active;Send("focus");}
 for(int i=0;i<4;i++){
 lock(frames){
 if(!dirty[i])continue;
 textures[i].LoadRawTextureData(frames[i]);dirty[i]=false;
 }
 textures[i].Apply(false);
 }
 displays[0].mainTexture=textures[tools?2:0];
 displays[1].mainTexture=textures[1];
 }
 public void Send(string type,string key="",int x=0,int y=0,int count=1,string button="left",string mods="",int dy=0){
 if(closed||error!=null)return;
 if(type=="text"){type="utf8";key=Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(key));}
 try{child.StandardInput.WriteLine(JsonUtility.ToJson(new Msg{id=Active,type=type,key=key,x=x,y=y,count=count,button=button,mods=mods,dy=dy}));child.StandardInput.Flush();}
 catch(Exception e){error=e.Message;}
 }
 public void Keyboard(Event e){
 if(e.type!=EventType.KeyDown)return;
 var k=e.keyCode;
 if(Active==1&&e.control&&e.keyCode==KeyCode.C){Send("interrupt");e.Use();return;}
 if(e.command||e.control){
 var op=k switch{KeyCode.S=>"save",KeyCode.A=>"selectAll",KeyCode.C=>"copy",KeyCode.V=>"paste",KeyCode.X=>"cut",KeyCode.Z=>e.shift?"redo":"undo",_=>null};
 if(op!=null)Send(op);
 }else{
 var key=k switch{KeyCode.Return or KeyCode.KeypadEnter=>"Enter",KeyCode.Backspace=>"Backspace",KeyCode.Delete=>"Delete",KeyCode.Tab=>"Tab",KeyCode.LeftArrow=>"Left",KeyCode.RightArrow=>"Right",KeyCode.UpArrow=>"Up",KeyCode.DownArrow=>"Down",KeyCode.Home=>"Home",KeyCode.End=>"End",_=>null};
 if(key!=null)Send("key",key,mods:e.shift?"shift":"");
 else if(e.character>=32&&e.character!=127&&e.character<0xf700)Send("text",e.character.ToString());
 }
 e.Use();
 }
 public void Dispose(){
 Send("quit");closed=true;
 try{child?.StandardInput.Close();}catch{}
 foreach(var t in textures)UnityEngine.Object.Destroy(t);
 }
}
