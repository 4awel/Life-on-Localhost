using UnityEngine;
using System.Collections.Generic;
public partial class Studio{
 Transform handset,restingPhone;
 float raised;
 bool ownedCursor,wasVisible,awaiting;
 CursorLockMode oldLock;
 string draft="";
 Vector2 scrollChat;
 readonly List<string> messages=new();
 void BuildPhone(){
 handset=new GameObject("Handheld • One").transform;
 handset.SetParent(cam.transform,false);
 Transform Attach(GameObject g){
 g.transform.SetParent(handset,false);
 g.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 return g.transform;
 }
 void ShellPart(string name,Vector3 p,Vector3 size,string color,float r){
 Attach(Unit(name,p,size,color,r));
 }
 void Bone(Vector3 a,Vector3 b,float width,float depth,string col){
 var t=Attach(Oval((a+b)*.5f,new(width,(a-b).magnitude+width*.69f,depth),col));
 t.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
 }
 const string skin="c88364",tip="df9a7a";
 ShellPart("Titanium",new(0,0,13),new(390,668,32),"a6a4ad",16);
 ShellPart("Black glass",new(0,0,-1),new(380,655,14),"080911",7);
 ShellPart("Side key",new(196,84,12),new(5,73,14),"aaa7b7",2);
 for(int i=0;i<2;i++)ShellPart("Volume",new(-196,150-66*i,12),new(5,49,14),"a5a7b2",2);
 ShellPart("Earpiece",new(0,311,-9),new(78,6,3),"424855",1);
 Attach(Oval(new(58,311,-10),new(13,13,4),"323f60"));
 Bone(new(-360,-610,100),new(-145,-284,70),216,179,"a36954");
 Bone(new(-465,-760,130),new(-230,-408,78),260,220,"292a40");
 Bone(new(-298,-482,77),new(-247,-396,77),251,221,"3a3b52");
 Bone(new(-132,-305,85),new(-27,-65,114),352,161,skin);
 Bone(new(-205,-253,48),new(-224,-103,26),123,126,skin);
 Bone(new(-224,-124,28),new(-250,-24,8),90,91,skin);
 Bone(new(-250,-36,8),new(-220,44,-12),78,81,tip);
 Bone(new(-248,4,-33),new(-231,35,-43),48,15,"efb59e");
 for(int n=0;n<4;n++){
 float y=96-96*n,x=214+9*Mathf.Sin(n);
 Bone(new(67,y-50,91),new(x,y,55),86,79,skin);
 Bone(new(x,y,55),new(x+6,y-11,4),79-n*3,74,skin);
 Bone(new(x+8,y-11,8),new(209,y-19,-12),69-n*3,58,tip);
 }
 handset.gameObject.SetActive(false);
 }
 void RestorePointer(){
 if(!ownedCursor)return;
 Cursor.lockState=oldLock;Cursor.visible=wasVisible;ownedCursor=false;
 }
 void LateUpdate(){
 if(!handset)return;
 var show=phone||summary;
 if(show&&!ownedCursor){
 oldLock=Cursor.lockState;wasVisible=Cursor.visible;ownedCursor=true;
 Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
 }else if(!show)RestorePointer();
 raised=Mathf.MoveTowards(raised,show?1:0,Time.unscaledDeltaTime*4.4f);
 restingPhone.gameObject.SetActive(raised==0);
 handset.gameObject.SetActive(raised>0);
 if(raised>0){
 float offset=1-Mathf.SmoothStep(0,1,raised);
 float scale=Mathf.Min(Screen.width/1050f,Screen.height/760f);
 float unit=.19f*Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f)*2*scale/Screen.height;
 handset.localScale=Vector3.one*unit;
 handset.localPosition=new Vector3(-115*offset*unit,-940*offset*unit,.19f+8*unit);
 handset.localRotation=Quaternion.Euler(28*offset,0,14*offset);
 }
 if(pc!=null&&pc.Message!=null){
 var answer=pc.Message;pc.Message=null;awaiting=false;
 messages.Add(answer);scrollChat.y=float.MaxValue;
 }
 }
 void Chat(float x,float y){
 if(messages.Count==0)messages.Add(Tr("Как прошёл день? Давай вечером вместе посмотрим фильм?","How was your day? Movie tonight?"));
 var st=new GUIStyle(GUI.skin.label){wordWrap=true,fontSize=16,padding=new RectOffset(12,12,9,9)};
 st.normal.textColor=Color.white;
 float Height(string line)=>st.CalcHeight(new GUIContent(line),270)+6;
 float h=0;foreach(var line in messages)h+=Height(line);
 scrollChat=GUI.BeginScrollView(new Rect(x,y+105,317,313),scrollChat,new Rect(0,0,294,h));
 float top=0;
 for(int i=0;i<messages.Count;i++){
 var line=messages[i];float size=Height(line);float left=i%2==0?0:24;
 Fill(left,top,270,size-6,i%2==0?"323346":"37665e");
 GUI.Label(new Rect(left,top,270,size-6),line,st);top+=size;
 }
 GUI.EndScrollView();
 if(awaiting)TextAt(x,y+420,290,30,Tr("Алина печатает…","Alina is typing…"),14,"8ee4cf");
 GUI.SetNextControlName("chatText");
 draft=GUI.TextField(new Rect(x,y+455,238,43),draft,450,new GUIStyle(GUI.skin.textField){fontSize=16,alignment=TextAnchor.MiddleLeft});
 bool enter=Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Return&&GUI.GetNameOfFocusedControl()=="chatText";
 if(enter)Event.current.Use();
 if((Tap(x+245,y+455,71,43,"→",true)||enter)&&!awaiting&&!string.IsNullOrWhiteSpace(draft)){
 messages.Add(draft.Trim());draft="";scrollChat.y=float.MaxValue;
 string history="";
 for(int i=Mathf.Max(0,messages.Count-8);i<messages.Count;i++)history+=(i%2==0?"Алина: ":"Я: ")+messages[i]+"\n";
 awaiting=true;
 pc.Send("phone",System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(
 "Ты Алина, моя девушка в игре. Ответь как в переписке близких людей. Без советов о коде, без ремарок, одна-две живые фразы. У нас есть кошка Мисо. "+(watchedDay==day?"Сегодня мы уже смотрели телевизор вместе. ":"")+Tr("Отвечай на русском.","Reply in English.")+"\n"+history+"Алина:")));
 }
 }
}
