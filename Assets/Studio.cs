using UnityEngine;
using System.IO;
using System;
public partial class Studio:MonoBehaviour{
 MonitorLink pc;
 int focus=-1;
 Material[] screens=new Material[2];
 Vector3 seat=new Vector3(0,1.23f,.32f);
 float zoom;
 Camera cam;
 Light sun,lamp;
 Transform rain;
 bool sitting,night,wet,english,sync=true;
 float yaw,pitch;
 GameObject Part(string name,float x,float y,float z,float w,float h,float d,string color,PrimitiveType type=PrimitiveType.Cube,bool glow=false){
 var g=GameObject.CreatePrimitive(type);g.name=name;
 g.transform.position=new Vector3(x,y,z);g.transform.localScale=new Vector3(w,h,d);
 var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
 ColorUtility.TryParseHtmlString("#"+color,out var c);m.color=c;
 if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*1.3f);}
 g.GetComponent<Renderer>().sharedMaterial=m;return g;
 }
 void Start(){
 cam=new GameObject("View").AddComponent<Camera>();cam.nearClipPlane=.025f;cam.fieldOfView=65;cam.clearFlags=CameraClearFlags.SolidColor;
 cam.transform.position=new Vector3(0,1.56f,-2.1f);
 const string ink="191921",silver="858790",cream="efe4d4";
 Part("Oak",0,-.06f,0,6,.12f,6,"bb987a");
 Part("Ceiling",0,3,0,6,.1f,6,cream);
 Lounge();
 hardware=new GameObject("Studio hardware").transform;
 foreach(int s in new[]{-1,1}){
 if(s<0)Part("Wall",3*s,1.5f,0,.1f,3,6,cream);
 Part("Cove",2.92f*s,2.85f,0,.06f,.06f,6,"ffcf93",PrimitiveType.Cube,true);
 Part("Frame",s*1.55f,1.5f,2.9f,.06f,3,.08f,ink);
 Part("Leg",s*1,.36f,1,.08f,.72f,.55f,ink);
 float x=s*.357f;
 Panel(s,x);
 var screen=Part("LCD",x,1.19f,1.191f,.68f,.3825f,.001f,"ffffff");
 var mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
 screen.GetComponent<Renderer>().sharedMaterial=mat;
 screens[s<0?0:1]=mat;
 mat.mainTextureScale=new Vector2(-1,1);mat.mainTextureOffset=new Vector2(1,0);

 }
 Part("Pot",-.99f,.84f,1.04f,.14f,.075f,.14f,cream,PrimitiveType.Cylinder);
 for(int leaf=0;leaf<9;leaf++){
 var a=leaf*2.4f;
 Part("Leaf",-.99f+Mathf.Sin(a)*.06f,.99f,1.04f+Mathf.Cos(a)*.06f,.06f,.24f,.045f,"478356",PrimitiveType.Sphere).transform.rotation=Quaternion.Euler(35,a*57,0);
 }
 Part("Desk",0,.74f,1,2.45f,.06f,.94f,ink);
 Peripherals();
 Part("Coffee",-.64f,.83f,.78f,.103f,.06f,.103f,cream,PrimitiveType.Cylinder);
 Part("Espresso",-.64f,.891f,.78f,.094f,.001f,.094f,"472117",PrimitiveType.Cylinder);
 Part("PC",1.07f,1.01f,1.1f,.228f,.48f,.44f,ink);
 Part("LED",1.15f,1.02f,.877f,.008f,.42f,.005f,"f47a98",PrimitiveType.Cube,true);
 Apartment();
 BuildTVs();

 Part("Stem",0,.23f,.05f,.08f,.46f,.08f,silver);

 UnityEngine.Random.InitState(12);
 for(int j=0;j<122;j++){
 float x=UnityEngine.Random.Range(-40f,40f),z=UnityEngine.Random.Range(12f,59f),h=UnityEngine.Random.Range(-6f,6.8f);
 float width=UnityEngine.Random.Range(1.2f,3.8f);
 var tower=Part("Tower",x,h-12,z,width,24,2,"34344b");
 var tex=new Texture2D(96,512,TextureFormat.RGBA32,true);
 var pixels=new Color32[96*512];
 for(int i=0;i<pixels.Length;i++)pixels[i]=new Color32(23,26,44,255);
 for(int r=0;r<42;r++)for(int col=0;col<8;col++){
 Color32 c=UnityEngine.Random.value<.32f?UnityEngine.Random.value<.45f?new Color32(240,175,102,255):new Color32(122,162,200,255):new Color32(43,54,76,255);
 for(int iy=0;iy<6;iy++)for(int ix=0;ix<8;ix++)pixels[(r*12+iy)*96+col*12+ix]=c;
 }
 tex.SetPixels32(pixels);tex.Apply(true,true);
 var facade=new Material(Shader.Find("Universal Render Pipeline/Unlit"));facade.mainTexture=tex;
 tower.GetComponent<Renderer>().sharedMaterial=facade;
 tower.transform.rotation=Quaternion.Euler(0,(j%5-2)*8,0);
 if(j%4==0){
 Block(x,h+.28f,z,width*.64f,.56f,1.3f,"222536");
 Strip(x,h-.16f,z-1.06f,width,.038f,.041f,j%8==0?"84ddee":"ffc288");
 Rod(new(x,h,z),new(x,h+1.45f,z),.045f,Alloy);
 Strip(x,h+1.45f,z,.065f,.069f,.065f,"ff5544");
 }
 if(j%3==0)Part("Beacon",x,h+.07f,z,.09f,.09f,.09f,"ff4332",PrimitiveType.Sphere,true);
 }
 Block(0,-11,28,155,.1f,75,"121521");
 for(int k=0;k<7;k++){
 Block(0,-9.6f,8+k*5,130,.4f,2.16f,"1a1b27");
 for(int i=0;i<30;i++)Strip(-44+i*3,-9.35f,8+k*5,.64f,.035f,.09f,k%2==0?"ffe8ab":"fa7155");
 }
 rain=new GameObject("Rain").transform;
 for(int n=0;n<110;n++)Part("Drop",UnityEngine.Random.Range(-3f,3f),UnityEngine.Random.Range(0f,3f),3.1f,.003f,.12f,.003f,"829ec9").transform.parent=rain;
 sun=new GameObject("Sun").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(28,154,0);sun.shadows=LightShadows.Soft;
 lamp=new GameObject("Warm").AddComponent<Light>();lamp.transform.position=new Vector3(-1,2,0);lamp.color=new Color(1,.62f,.35f);lamp.range=5;lamp.intensity=1.45f;
 Decorate();Surfaces();
 if(Application.isPlaying)PrepareDay();
 }
 void OnDestroy(){RestorePointer();pc?.Dispose();}
 void Update(){
 if(welcome){LightKeys();night=true;}else{if(pc==null)return;DayTick();LightKeys();}
 if(focus<0&&!phone&&!summary){
 if(Input.GetKeyDown(KeyCode.T)){sync=false;night=!night;}
 if(Input.GetKeyDown(KeyCode.Y))sync=true;
 if(!welcome&&sync)night=DateTime.Now.Hour>=18||DateTime.Now.Hour<6;
 if(Input.GetKeyDown(KeyCode.R))wet=!wet;
 if(Input.GetKeyDown(KeyCode.L))lamp.enabled=!lamp.enabled;
 if(Input.GetKeyDown(KeyCode.F2))english=!english;
 }
 if(sky){sky.SetFloat("_Night",night?1:0);sky.SetFloat("_Rain",wet?1:0);RenderSettings.fogColor=night?new Color(.23f,.16f,.29f):new Color(.96f,.72f,.59f);}
 glass.SetFloat("_Wet",wet?1:0);rain.gameObject.SetActive(wet);
 if(wet)foreach(Transform drop in rain)drop.position=new Vector3(drop.position.x,Mathf.Repeat(drop.position.y-Time.deltaTime*6,3),3.1f);
 sun.intensity=night?.08f:1.13f;
 cam.backgroundColor=night?new Color(.06f,.06f,.17f):new Color(.91f,.64f,.54f);
 UnityEngine.Rendering.AmbientMode mode=UnityEngine.Rendering.AmbientMode.Flat;
 RenderSettings.ambientMode=mode;RenderSettings.ambientLight=Color.white*(night?.36f:.72f);
 if(welcome||phone||summary)return;
 if(focus==3){WatchTV();return;}
 if(stroking){
 float left=strokeEnd-Time.time;
 float blend=Mathf.SmoothStep(0,1,Mathf.Min((3-left)*2.6f,left*2.6f));
 cam.transform.position=Vector3.Lerp(petFrom,petTo,blend);
 cam.transform.rotation=Quaternion.Slerp(Quaternion.Euler(pitch,yaw,0),Quaternion.LookRotation(cat.position+Vector3.up*.29f-petTo),blend);
 pc.Tick(-1);
 if(left<=0)stroking=false;
 return;
 }
 if(pc.Requested){focus=0;pc.Requested=false;}
 bool modifier=Application.platform==RuntimePlatform.OSXPlayer||Application.platform==RuntimePlatform.OSXEditor
 ?Input.GetKey(KeyCode.LeftCommand)||Input.GetKey(KeyCode.RightCommand)
 :Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl);
 if(sitting&&modifier&&(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.RightArrow))){
 if(held){pc.Send("mouseUp");held=false;}
 focus=Input.GetKeyDown(KeyCode.LeftArrow)?0:1;yaw=pitch=0;
 }
 if(focus>=0){
 if(Input.GetKeyDown(KeyCode.Escape))focus=-1;
 else if(Input.GetKeyDown(KeyCode.F6))focus=1-focus;
 else if(Input.GetKeyDown(KeyCode.F12)){focus=0;pc.Send("dev");}
 else if(Input.GetKeyDown(KeyCode.F5))pc.Send("reload");
 }else{
 if(Input.GetKeyDown(KeyCode.E)&&(sitting||cam.transform.position.magnitude<3.7f&&cam.transform.position.z> -2.95f)){sitting=!sitting;yaw=pitch=0;cam.transform.position=sitting?seat:new Vector3(0,1.56f,-.95f);}
 if(sitting&&Input.GetMouseButtonDown(0)&&Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition),out var hit,2f)&&hit.collider.name=="LCD"){
 focus=hit.point.x<0?0:1;yaw=pitch=0;
 }
 if(Input.GetMouseButton(1)){yaw+=Input.GetAxis("Mouse X")*3;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*3,-80,80);}
 }
 pc.Tick(focus);
 float t=1-Mathf.Exp(-Time.unscaledDeltaTime*14);
 zoom=Mathf.Lerp(zoom,focus>=0?1:0,t);
 cam.fieldOfView=Mathf.Lerp(65,40,zoom);
 cam.transform.rotation=Quaternion.Slerp(cam.transform.rotation,Quaternion.Euler(pitch,yaw,0),t);
 if(sitting){
 float distance=Mathf.Max(.223f,.383f/cam.aspect)/Mathf.Tan(20*Mathf.Deg2Rad);
 var target=focus<0?seat:new Vector3(focus==0?-.357f:.357f,1.19f,1.1905f-distance);
 cam.transform.position=Vector3.Lerp(cam.transform.position,target,t);
 }
 if(!sitting){
 var p=cam.transform.position+Quaternion.Euler(0,yaw,0)*new Vector3(Input.GetAxis("Horizontal"),0,Input.GetAxis("Vertical"))*(Time.deltaTime*2);
 var old=cam.transform.position; var step=new Vector3(p.x,old.y,old.z);if(Walk(step))old=step;step=new Vector3(old.x,old.y,p.z);cam.transform.position=Walk(step)?step:old;
 
 }
 }
 bool held;
 Vector2 last;
 void OnGUI(){
 DayUI();if(welcome||phone||summary)return;
 if(pc==null)return;
 Orientation();
 if(pc.Error!=null)GUI.Box(new Rect(0,32,Screen.width,32),pc.Error);
 if(focus==3){TVControls();return;}
 if(focus<0){
 GUI.Box(new Rect(8,8,Mathf.Min(Screen.width-16,730),28),english?"WASD / RMB look    E seat    Click display    R rain    T day/night    Y sync    L light    Tab phone":"WASD / ПКМ обзор    E кресло    ЛКМ монитор    R дождь    T день/ночь    Y синхр.    L свет    Tab телефон");
 return;
 }
 GUI.Label(new Rect(10,0,500,20),english?"Esc · desk     F6 · switch     F5 · refresh     F12 · DevTools":"Esc · назад     F6 · сменить экран     F5 · обновить     F12 · DevTools");
 if(GUI.Button(new Rect(Screen.width-98,1,92,21),focus==0?"Code →":"← Browser"))focus=1-focus;
 if(focus==0&&GUI.Button(new Rect(Screen.width-154,1,52,21),"←"))pc.Send("back");
 if(zoom<.96f)return;
 Event e=Event.current;
 pc.Keyboard(e);
 float cx=focus==0?-.357f:.357f;
 var ray=cam.ScreenPointToRay(new Vector3(e.mousePosition.x,Screen.height-e.mousePosition.y,0));
 var p=ray.GetPoint((1.1905f-ray.origin.z)/ray.direction.z);
 float u=(p.x-cx)/.68f+.5f,v=.5f-(p.y-1.19f)/.3825f;
 DisplayPointer(e,u,v);
 }
 void DisplayPointer(Event e,float u,float v){
 if(!held&&(u<0||u>1||v<0||v>1))return;
 int x=Mathf.Clamp((int)(1280*u),0,1279),y=Mathf.Clamp((int)(720*v),0,719);
 string btn=e.button==1?"right":"left";
 if(e.type==EventType.MouseDown){held=true;pc.Send("mouseDown","",x,y,e.clickCount,btn);e.Use();}
 else if(e.type==EventType.MouseUp){held=false;pc.Send("mouseUp","",x,y,1,btn);e.Use();}
 else if(e.type==EventType.ScrollWheel){pc.Send("mouseWheel","",x,y,dy:(int)(-e.delta.y*28));e.Use();}
 else if(e.type==EventType.Repaint&&last!=e.mousePosition){last=e.mousePosition;pc.Send("mouseMove","",x,y,mods:held?"leftButtonDown":"");}
 }
 Material sky;
 void Decorate(){
 var shader=Shader.Find("Localhost/Sky");
 if(shader){
 sky=new Material(shader);RenderSettings.skybox=sky;cam.clearFlags=CameraClearFlags.Skybox;
 }
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
 RenderSettings.fogStartDistance=6;RenderSettings.fogEndDistance=64;
 // Walnut slats, recessed shelves and lights
 for(int i=0;i<36;i++){
 float z=2.8f-i*.082f;
 Part("Walnut",-2.924f,1.44f,z,.065f,2.88f,.057f,i%3==0?"755344":"95705a");
 }
 for(int i=0;i<4;i++){
 float y=.54f+i*.53f;
 Part("Shelf",-2.72f,y,1.22f,.41f,.045f,2.38f,"31262a");
 Part("Amber",-2.56f,y-.03f,1.22f,.018f,.012f,2.25f,"ffbf78",PrimitiveType.Cube,true);
 for(int j=0;j<6;j++){
 float h=.18f+.031f*((i+j)%4);
 Part("Books",-2.69f,y+.023f+h/2,.27f+j*.059f+.34f*(i%3),.19f,h,.055f,new[]{"c09c7c","393443","fbebd9","987662"}[(i+j)%4]);
 }
 }
 for(int i=0;i<6;i++)Part("Panel",2.93f,1.42f,2.65f-i*.66f,.05f,2.82f,.652f,"dccfc0");
 Part("Baseboard",2.88f,.07f,0,.03f,.14f,6,"383038");
 for(int j=0;j<5;j++)Part("Chair base",Mathf.Sin(j*1.257f)*.16f,.062f,.05f+Mathf.Cos(j*1.257f)*.16f,.058f,.035f,.34f,"39373c").transform.rotation=Quaternion.Euler(0,72*j,0);
 foreach(int side in new[]{-1,1}){
 Part("Armrest",side*.325f,.69f,.04f,.068f,.052f,.33f,"262632");
 Part("Armrest",side*.325f,.57f,.04f,.035f,.24f,.055f,"41434c");
 Part("Mullion",side*2.52f,1.47f,2.96f,.048f,3,.12f,"191821");
 Part("Acoustic",side*2.25f,1.49f,2.96f,.48f,3,.085f,"cab397");
 Part("Wall wash",side*2f,1.5f,2.88f,.022f,2.85f,.032f,"ffc577",PrimitiveType.Cube,true);
 }
 Part("Headrest",0,1.255f,-.21f,.435f,.225f,.13f,"36363e",PrimitiveType.Sphere);
 Part("Back pad",0,.89f,-.24f,.56f,.71f,.083f,"34323b",PrimitiveType.Sphere);
 Part("Inlay",0,.95f,-.281f,.14f,.011f,.006f,"ba946e");
 Part("Rug",0,.007f,0,3.54f,.014f,2.86f,"81716d");
 for(int i=0;i<3;i++)Part("Border",0,.015f,-1.34f+i*.02f,3.34f,.002f,.009f,"d2bda6");
 Vector3 Handle(float a)=>new(-.688f-.047f*Mathf.Sin(a),.83f+.038f*Mathf.Cos(a),.78f);
 for(int i=0;i<20;i++){
 Rod(Handle(i*Mathf.PI/20),Handle((i+1)*Mathf.PI/20),.012f,"efe4d4");
 }
 Part("Desk edge",0,.745f,.526f,2.43f,.014f,.008f,"90674e");
 Part("Underlight",0,.703f,.58f,2.2f,.007f,.01f,"ffc080",PrimitiveType.Cube,true);
 var fill=new GameObject("Screen glow").AddComponent<Light>();
 fill.transform.position=new Vector3(0,1.19f,.94f);fill.color=new Color(.53f,.7f,1);fill.range=1.6f;fill.intensity=.55f;
 var warm=new GameObject("Shelf glow").AddComponent<Light>();
 warm.transform.position=new Vector3(-2.3f,1.6f,1.15f);warm.color=new Color(1,.49f,.23f);warm.range=3.4f;warm.intensity=.7f;
 }

}
