using UnityEngine;
using System.Collections.Generic;
public partial class Studio {
 const string Carbon="171921",Alloy="484c5c",Rubber="101117";
 readonly Dictionary<string,Material> finishes=new();
 readonly Dictionary<Vector3,Mesh> shells=new();
 readonly List<Material> leds=new();
 Transform hardware;
 Material Finish(string c){
 if(finishes.TryGetValue(c,out var m))return m;
 m=new Material(Shader.Find("Universal Render Pipeline/Lit"));
 ColorUtility.TryParseHtmlString("#"+c,out var color);m.color=color;
 m.SetFloat("_Smoothness",c==Rubber?.17f:.42f);
 if(c==Alloy)m.SetFloat("_Metallic",.46f);
 return finishes[c]=m;
 }
 Material RGB(int n){
 while(leds.Count<=n)leds.Add(new Material(Shader.Find("Universal Render Pipeline/Unlit")));
 return leds[n];
 }
 int lighting;
 void LightKeys(){
 if(!phone&&focus<0&&Input.GetKeyDown(KeyCode.B))lighting=(lighting+1)%3;
 for(int i=0;i<leds.Count;i++){
 Color c=Color.HSVToRGB(Mathf.Repeat(.52f+.026f*i+Time.time*.057f,1),.78f,1);
 leds[i].color=lighting==2?new Color(.12f,.135f,.16f):lighting==1?new Color(.6f,.87f,1):c;
 }
 }
 Mesh Shell(Vector3 size,float radius){
 if(shells.TryGetValue(size,out var mesh))return mesh;
 Vector3 h=size/2;float r=Mathf.Min(radius,h.x,h.y,h.z);
 var vs=new List<Vector3>();var ns=new List<Vector3>();var ts=new List<int>();
 foreach(var axis in new[]{Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back}){
 var u=axis.y==0?Vector3.up:Vector3.right;var v=Vector3.Cross(axis,u);
 float U=Mathf.Abs(Vector3.Dot(u,h)),V=Mathf.Abs(Vector3.Dot(v,h));
 float Edge(int j,float a)=>j<4?-a+r*j/3:a-r*(7-j)/3;
 for(int j=0;j<8;j++)for(int i=0;i<8;i++){
 var p=Vector3.Scale(axis,h)+u*Edge(i,U)+v*Edge(j,V);
 var limit=h-Vector3.one*r;
 var q=Vector3.Max(-limit,Vector3.Min(limit,p));var n=(p-q).normalized;
 int k=vs.Count;vs.Add(q+n*r);ns.Add(n);
 if(i<7&&j<7)ts.AddRange(new[]{k,k+1,k+9,k,k+9,k+8});
 }}
 mesh=new Mesh{name="Bevel"};mesh.SetVertices(vs);mesh.SetNormals(ns);mesh.SetTriangles(ts,0);return shells[size]=mesh;
 }
 GameObject Unit(string name,Vector3 p,Vector3 dims,string c,float radius=.003f,int led=-1){
 var g=new GameObject(name);g.transform.SetParent(hardware);g.transform.position=p;
 g.AddComponent<MeshFilter>().sharedMesh=Shell(dims,radius);
 g.AddComponent<MeshRenderer>().sharedMaterial=led<0?Finish(c):RGB(led);return g;
 }
 GameObject Oval(Vector3 p,Vector3 size,string c,int led=-1){
 var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);Destroy(g.GetComponent<Collider>());
 g.transform.SetParent(hardware);g.transform.position=p;g.transform.localScale=size;
 g.GetComponent<Renderer>().sharedMaterial=led<0?Finish(c):RGB(led);return g;
 }
 void Rod(Vector3 a,Vector3 b,float d,string c,int led=-1){
 var g=Unit("Rail",(a+b)*.5f,new(d,d,(b-a).magnitude+d*.3f),c,d*.4f,led);
 g.transform.forward=b-a;
 }
 void Mark(string text,Vector3 p,float height,bool flat=false){
 var g=new GameObject(text);g.transform.SetParent(hardware);g.transform.position=p;
 if(flat)g.transform.rotation=Quaternion.Euler(90,0,0);
 var t=g.AddComponent<TextMesh>();t.text=text;t.anchor=TextAnchor.MiddleCenter;t.fontSize=48;t.characterSize=height*.19f;t.color=new Color(.8f,.86f,.94f);
 }
 void Panel(int s,float x){
 Unit("Anodized shell",new(x,1.184f,1.218f),new(.702f,.418f,.042f),Alloy,.009f);
 Unit("Glass surround",new(x,1.185f,1.196f),new(.699f,.414f,.009f),Rubber,.004f);
 Unit("Chin",new(x,.988f,1.191f),new(.697f,.018f,.004f),Carbon);
 Mark("L O C A L H O S T",new(x,.988f,1.1886f),.006f);
 Unit("Power",new(x+.311f,.987f,1.1885f),new(.012f,.002f,.001f),Carbon,.001f,0);
 Unit("VESA",new(x,1.18f,1.25f),new(.17f,.17f,.04f),Carbon,.015f);
 Unit("Clamp",new(x*.6f,.788f,1.394f),new(.105f,.034f,.124f),Alloy);
 Rod(new(x*.6f,.8f,1.39f),new(x*.6f,1.085f,1.39f),.048f,Carbon);
 Rod(new(x*.6f,.84f,1.39f),new(x,1.04f,1.27f),.051f,Alloy);
 Rod(new(x,1.04f,1.27f),new(x,1.2f,1.27f),.055f,Carbon);
 float a=.814f*s;
 Unit("Studio speaker",new(a,.915f,1.21f),new(.152f,.285f,.16f),"282831",.017f);
 foreach(float y in new[]{.878f,.992f}){
 float d=y<.9f?.115f:.052f;
 Oval(new(a,y,1.129f),new(d,d,.017f),Alloy);
 Oval(new(a,y,1.124f),new(d*.92f,d*.92f,.015f),Rubber);
 Oval(new(a,y,1.119f),new(d*.66f,d*.66f,.014f),"363742");
 Oval(new(a,y,1.113f),new(d*.36f,d*.36f,.019f),Carbon);
 }
 Unit("Level",new(a,.803f,1.128f),new(.024f,.002f,.003f),Carbon,.001f,s<0?0:17);
 }
 void Peripherals(){
 Unit("Desk pad",new(0,.775f,.83f),new(1.05f,.009f,.46f),Rubber);
 Unit("Woven surface",new(0,.78f,.83f),new(1.042f,.003f,.452f),"292937");
 Unit("Keyboard",new(-.093f,.796f,.834f),new(.449f,.026f,.183f),Alloy,.011f);
 Unit("Plate",new(-.093f,.809f,.834f),new(.441f,.009f,.177f),Rubber);
 string[] rows={"CTRL:1.5 ALT:1.3 CMD:1.3 SPACE:5.3 CMD:1.3 FN:1.2 < V >","SHIFT:2.2 Z X C V B N M , . / SHIFT:1.85 ^","CAPS:1.8 A S D F G H J K L ; ' ENTER:2.3","TAB:1.6 Q W E R T Y U I O P [ ] |:1.45","~ 1 2 3 4 5 6 7 8 9 0 - + DEL:2.1","ESC F1 F2 F3 F4 F5 F6 F7 F8 F9 F10 F11 F12 INS"};
 for(int j=0;j<6;j++){
 float x=-.302f,z=.764f+j*.027f+(j==5?.006f:0);
 foreach(var token in rows[j].Split(' ')){
 var pair=token.Split(':');var label=pair[0];float w=.0267f*(pair.Length==1?1:float.Parse(pair[1],System.Globalization.CultureInfo.InvariantCulture));
 float mid=x+w/2;int index=Mathf.RoundToInt((mid+.31f)*40)+j;
 Unit("LED",new(mid,.815f,z),new(w-.0007f,.004f,.026f),Carbon,.002f,index);
 Unit("Switch",new(mid,.822f,z),new(w-.0035f,.011f,.0235f),label=="ESC"||label=="ENTER"?"ae4a51":label.Length>2||j==5?"424554":"292a35",.003f);
 Mark(label=="SPACE"?"————":label,new(mid,.8277f,z),label.Length>1?.006f:.0085f,true);
 x+=w+(j==5&&(label=="ESC"||label=="F4"||label=="F8")?.007f:0);
 }}
 for(int i=0;i<21;i++)Unit("Diffuser",new(-.303f+i*.021f,.796f,.7425f),new(.021f,.002f,.002f),Carbon,.0007f,i);
 Oval(new(.111f,.821f,.905f),new(.026f,.021f,.026f),Alloy);
 // Mouse chassis, illuminated skirt, split switches, scroll wheel and thumb buttons
 Unit("Skirt",new(.281f,.79f,.818f),new(.074f,.013f,.133f),Rubber,.006f,14);
 Unit("Chassis",new(.281f,.801f,.818f),new(.076f,.019f,.135f),Carbon,.009f);
 Unit("Palm",new(.281f,.812f,.797f),new(.077f,.044f,.099f),"343644",.022f);
 foreach(int i in new[]{-1,1}){
 Unit("Click",new(.281f+i*.0188f,.816f,.849f),new(.036f,.022f,.071f),"393c48",.009f).transform.rotation=Quaternion.Euler(12,0,0);
 Unit("Side switch",new(.242f,.811f,.815f+i*.012f),new(.005f,.006f,.02f),Alloy);
 }
 Unit("Wheel well",new(.281f,.82f,.853f),new(.014f,.014f,.037f),Rubber,.006f).transform.rotation=Quaternion.Euler(12,0,0);
 Oval(new(.281f,.827f,.851f),new(.011f,.013f,.021f),Carbon,11);
 Oval(new(.281f,.827f,.851f),new(.007f,.014f,.022f),Rubber);
 Mark("V",new(.281f,.8343f,.79f),.012f,true);
 Unit("Wrist rest",new(-.093f,.791f,.68f),new(.445f,.022f,.089f),"393743",.011f);
 // Phone and charging dock
 restingPhone=new GameObject("Phone on desk").transform;
 var previous=hardware;hardware=restingPhone;
  Unit("Phone frame",new(.444f,.789f,.83f),new(.083f,.012f,.164f),Alloy,.006f);
 Unit("OLED",new(.444f,.795f,.83f),new(.078f,.002f,.158f),"090912");
 Mark(System.DateTime.Now.ToString("HH:mm"),new(.444f,.7965f,.865f),.017f,true);
 hardware=previous;
  Unit("Soundbar",new(0,.808f,1.202f),new(.356f,.068f,.087f),Carbon,.012f);
 for(int j=0;j<34;j++)Unit("Meter",new(-.14f+j*.0085f,.809f,1.157f),new(.003f,.008f+.017f*Mathf.Abs(Mathf.Sin(j*.72f)),.002f),Carbon,.001f,j/2);
 Unit("Camera",new(.357f,1.406f,1.2f),new(.103f,.032f,.037f),Carbon,.01f);
 Oval(new(.357f,1.407f,1.18f),new(.023f,.023f,.008f),Alloy);
 Oval(new(.357f,1.407f,1.177f),new(.017f,.017f,.009f),"111b29");
 // Headphone stand
 Unit("Stand",new(-1.057f,.782f,.913f),new(.137f,.022f,.138f),Carbon);
 Rod(new(-1.057f,.789f,.913f),new(-1.057f,1.07f,.913f),.017f,Alloy);
 Vector3 Arc(float a)=>new(-1.057f+.093f*Mathf.Cos(a),.988f+.094f*Mathf.Sin(a),.859f);
 Rod(new(-1.057f,1.069f,.913f),new(-1.057f,1.069f,.859f),.019f,Alloy);
 for(int j=0;j<22;j++)Rod(Arc(j*Mathf.PI/22),Arc((j+1)*Mathf.PI/22),.018f,Carbon);
 foreach(int s in new[]{-1,1}){
 Oval(new(-1.057f+s*.077f,.937f,.859f),new(.059f,.129f,.104f),Rubber);
 Oval(new(-1.057f+s*.099f,.937f,.859f),new(.025f,.105f,.092f),Alloy);
 }
 // Front intake, rotor and RGB trim
 Unit("Tower fascia",new(1.07f,1.01f,.878f),new(.218f,.47f,.009f),"101017");
 for(int n=0;n<3;n++){
 float y=.86f+n*.15f;
 Oval(new(1.065f,y,.873f),new(.135f,.135f,.009f),Carbon,5*n);
 Oval(new(1.065f,y,.868f),new(.123f,.123f,.007f),Rubber);
 for(int j=0;j<9;j++){
 float t=j*Mathf.PI*2/9;
 Oval(new(1.065f+.034f*Mathf.Sin(t),y+.034f*Mathf.Cos(t),.865f),new(.023f,.047f,.003f),"303142").transform.rotation=Quaternion.Euler(0,0,21-40*j);
 }
 Oval(new(1.065f,y,.863f),new(.034f,.034f,.007f),Carbon);
 }
 Unit("Desk clock",new(-.43f,.815f,1.078f),new(.145f,.078f,.044f),Carbon,.008f);
 Mark(System.DateTime.Now.ToString("HH:mm"),new(-.43f,.815f,1.055f),.034f);
 LightKeys();
 }
}
