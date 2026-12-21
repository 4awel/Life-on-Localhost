using UnityEngine;
public partial class Studio{
 readonly Transform[] televisions=new Transform[2];
 readonly Material[] panels=new Material[2];
 Vector3 standAt;
 int place,bond=65,watchedDay;
 float distanceTV,aimTV,showBondUntil;
 int gained;
 void BuildTVs(){
 for(int i=0;i<2;i++){
 bool bed=i==1;
 float width=bed?1.809f:2.16f;
 var center=bed?new Vector3(3.14f,1.48f,.4f):new Vector3(-.73f,1.39f,-3.151f);
 var tv=Part("Cinema",center.x,center.y,center.z,width,width*9/16,.004f,"10111a");
 Destroy(tv.GetComponent<Collider>());
 var t=televisions[i]=tv.transform;
 t.rotation=Quaternion.Euler(0,bed?-90:0,0);
 var mat=panels[i]=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
 mat.mainTextureScale=new(-1,1);mat.mainTextureOffset=new(1,0);mat.color=Hex("10111b");
 tv.GetComponent<Renderer>().sharedMaterial=mat;
 var sound=Unit("TV soundbar",center+t.forward*(-.058f)+Vector3.down*(bed?.655f:.652f),new(.84f,.064f,.078f),Carbon,.017f);
 sound.transform.rotation=t.rotation;
 }
 }
 void StartTV(bool bed){
 standAt=cam.transform.position;place=bed?1:0;focus=3;zoom=0;
 aimTV=distanceTV=0;last=Vector2.negativeInfinity;
 pc.Tick(3);pc.Send("tvOn");
 panels[place].color=Color.white;panels[place].mainTexture=pc.Television;
 gained=watchedDay==day?0:Mathf.Min(5,100-bond);
 watchedDay=day;bond+=gained;showBondUntil=Time.unscaledTime+5;
 TVPose();
 }
 void TVPose(){
 var t=televisions[place];float k=distanceTV;
 var far=place==1?new Vector3(7.015f,1.04f,.16f):new Vector3(-.46f,1.18f,-5.58f);
 float width=t.localScale.x;
 float near=Mathf.Max(.344f,.55f/cam.aspect)*width/Mathf.Tan(20*Mathf.Deg2Rad);
 var close=t.position-t.forward*near;
 cam.transform.position=Vector3.Lerp(far,close,k);
 cam.transform.rotation=Quaternion.LookRotation(t.position-cam.transform.position);
 cam.fieldOfView=Mathf.Lerp(65,40,k);
 }
 void LeaveTV(){
 pc.Send("tvOff");panels[place].mainTexture=null;panels[place].color=Hex("10111b");
 focus=-1;held=false;pc.Tick(-1);cam.transform.position=standAt;
 cam.transform.rotation=Quaternion.Euler(pitch,yaw,0);cam.fieldOfView=65;
 }
 void WatchTV(){
 if(Input.GetKeyDown(KeyCode.Escape)){LeaveTV();return;}
 if(Input.GetKeyDown(KeyCode.F5))pc.Send("reload");
 if(Input.GetKeyDown(KeyCode.F6))aimTV=aimTV>.5f?0:1;
 if(Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift))
 aimTV=Mathf.Clamp01(aimTV+Input.mouseScrollDelta.y*.12f);
 distanceTV=Mathf.MoveTowards(distanceTV,aimTV,Time.unscaledDeltaTime*2.7f);
 TVPose();pc.Tick(3);
 }
 void TVControls(){
 var ev=Event.current;
 float w=Screen.width;
 Fill(0,0,w,32,"111224ec");
 if(Tap(5,2,48,28,"←"))pc.Send("back");
 if(Tap(57,2,87,28,"Google"))pc.Send("google");
 if(Tap(148,2,44,28,"−"))aimTV=Mathf.Max(0,aimTV-.25f);
 if(Tap(196,2,44,28,"+"))aimTV=Mathf.Min(1,aimTV+.25f);
 if(w>780)TextAt(251,0,w-490,32,Tr("F6 · масштаб     Shift + колесо · плавно","F6 · zoom     Shift + wheel · fine zoom"),14);
 if(place==1&&Tap(w-225,2,98,28,Tr("Спать","Sleep"))){LeaveTV();summary=true;return;}
 if(Tap(w-123,2,119,28,Tr("Esc · встать","Esc · get up"))){LeaveTV();return;}
 if(Time.unscaledTime<showBondUntil){
 Fill(w*.5f-161,Screen.height-49,322,40,"221825ef");
 TextAt(w*.5f-148,Screen.height-47,305,34,Tr("Вместе с Алиной","Watching with Alina")+(gained>0?"   +"+gained:"")+"    ·    "+bond+" / 100",16,"ffbaca",true);
 }
 if(ev.type==EventType.ScrollWheel&&ev.shift){ev.Use();return;}
 pc.Keyboard(ev);
 if(ev.mousePosition.y<=32&&!held)return;
 var t=televisions[place];
 var ray=cam.ScreenPointToRay(new Vector3(ev.mousePosition.x,Screen.height-ev.mousePosition.y,0));
 if(new Plane(t.forward,t.position-t.forward*.002f).Raycast(ray,out var d)){
 var local=t.InverseTransformPoint(ray.GetPoint(d));
 DisplayPointer(ev,.5f+local.x,.5f-local.y);
 }
 }
}
