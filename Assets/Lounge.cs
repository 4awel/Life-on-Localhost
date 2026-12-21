using UnityEngine;
public partial class Studio {
 bool Clear(Vector3 p){
  if(Mathf.Abs(p.z+3)<.32f&&p.x<1.38f)return false;
  if(p.x>-1.99f&&p.x<1.35f&&p.z< -4.72f&&p.z> -7.52f)return false;
  return true;
 }
 // A subdivided box with round edges retains the flat seat and back panels.
 Mesh Cushion(){
 var vs=new System.Collections.Generic.List<Vector3>();
 var ns=new System.Collections.Generic.List<Vector3>();
 var ts=new System.Collections.Generic.List<int>();
 const int n=16;
 foreach(var a in new[]{Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back}){
 Vector3 u=a.y==0?Vector3.up:Vector3.right,v=Vector3.Cross(a,u);
 for(int j=0;j<=n;j++)for(int i=0;i<=n;i++){
 var p=a+u*(2f*i/n-1)+v*(2f*j/n-1);
 var q=new Vector3(Mathf.Clamp(p.x,-.74f,.74f),Mathf.Clamp(p.y,-.52f,.52f),Mathf.Clamp(p.z,-.74f,.74f));
 var normal=(p-q).normalized;
 int k=vs.Count;
 vs.Add((q+.32f*normal)*.5f+p.normalized*.043f);ns.Add((normal+.32f*p).normalized);
 if(i<n&&j<n)ts.AddRange(new[]{k,k+1,k+n+1,k+1,k+n+2,k+n+1});
 }
 }
 var mesh=new Mesh{name="Upholstery"};mesh.SetVertices(vs);mesh.SetNormals(ns);mesh.SetTriangles(ts,0);return mesh;
 }
 void Lounge(){
 var cushion=Cushion();
 const string white="eee6d9",black="19191d",brass="af8350",stone="cbbfae",grey="938e8b";
 GameObject Box(float x,float y,float z,float w,float h,float d,string c)=>Part("Loft",x,y,z,w,h,d,c);
 void Round(float x,float y,float z,float w,float h,float d,string c)=>Part("Ceramic",x,y,z,w,h,d,c,PrimitiveType.Cylinder);
 void Soft(float x,float y,float z,float w,float h,float d,string c,float tilt=0){
  var g=Part("Soft",x,y,z,w,h,d,c,PrimitiveType.Sphere);
  if(c==grey||c=="a39e9a"||c=="97684a")g.GetComponent<MeshFilter>().sharedMesh=cushion;
  g.transform.rotation=Quaternion.Euler(h>w*.6f?-9:0,0,tilt);
 }
 void Lamp(float x,float y,float z,float intensity,Color color){
  var l=new GameObject("Indirect light").AddComponent<Light>();l.transform.position=new Vector3(x,y,z);l.range=5;l.intensity=intensity;l.color=color;
 }
 void Tube(Vector3 a,Vector3 b,float width,string c,bool lit=false){
 var v=b-a;var mid=(a+b)*.5f;
 var g=Part("Pendant",mid.x,mid.y,mid.z,width,v.magnitude*.51f,width,c,PrimitiveType.Cylinder,lit);
 g.transform.up=v.normalized;
 }
 Box(0,-.061f,-6,6,.12f,6,stone);Box(0,3,-6,6,.1f,6,white);
 for(int j=0;j<=5;j++){
 Box(-3+j*1.2f,0,-6,.004f,.002f,6,"96897f");
 Box(0,0,-3-j*1.2f,6,.002f,.004f,"96897f");
 }
 Box(-.94f,1.45f,-3,4.12f,2.9f,.14f,white);
 Box(-.73f,1.39f,-3.09f,2.24f,1.29f,.07f,black);
 Box(-.73f,1.39f,-3.134f,2.19f,1.24f,.024f,"10111b");
 Box(-.73f,.6f,-3.22f,2.92f,.15f,.34f,white);
 Box(-.73f,.69f,-3.22f,2.96f,.03f,.36f,black);
 foreach(int side in new[]{-1,1}){
 for(int j=0;j<8;j++)Box(2.98f*side,1.47f,-3.375f-.75f*j,.1f,2.94f,.742f,white);
 Box(2.92f*side,2.58f,-6,.035f,.023f,6,black);
 Part("Cove",2.89f*side,2.88f,-6,.062f,.044f,6,"ffe2b4",PrimitiveType.Cube,true);
 }
 Box(2.9f,1.18f,-7.15f,.1f,2.36f,1.14f,black);
 Box(2.826f,1.1f,-6.73f,.05f,.52f,.033f,brass);
 Box(0,1.46f,-9,6,2.92f,.08f,black);
 for(int i=0;i<8;i++){
 float x=-1.85f+i*.628f;
 Box(x,.43f,-8.66f,.617f,.86f,.59f,white);
 Box(x,2.14f,-8.75f,.619f,1.25f,.42f,white);
 }
 Box(.35f,.89f,-8.64f,5.04f,.06f,.68f,black).GetComponent<Renderer>().sharedMaterial.SetFloat("_Smoothness",.92f);
 for(int j=0;j<70;j++)Box(-2.11f+j*.072f,1.21f,-8.94f,.067f,.6f,.07f,"222435");
 Part("Task light",.35f,1.507f,-8.57f,5,.018f,.016f,"bcddff",PrimitiveType.Cube,true);
 Box(-2.55f,1.08f,-8.58f,.78f,2.16f,.74f,"28282d");
 Box(-2.55f,.81f,-8.2f,.77f,.02f,.02f,"09090d");
 Box(-2.55f,1.78f,-8.2f,.22f,.17f,.015f,black);
 Box(-.32f,.92f,-8.64f,.77f,.02f,.43f,"57585d");
 Box(-.32f,.935f,-8.64f,.72f,.016f,.38f,"0e0e14");
 Tube(new(-.32f,.92f,-8.84f),new(-.32f,1.29f,-8.84f),.03f,black);
 Tube(new(-.32f,1.29f,-8.84f),new(-.32f,1.29f,-8.62f),.03f,black);
 Tube(new(-.32f,1.29f,-8.62f),new(-.32f,1.2f,-8.62f),.03f,black);
 // Rounded peninsula with place settings
 Box(-.32f,.48f,-6.48f,2.32f,.96f,.81f,white);
 Box(-.32f,.98f,-6.48f,2.32f,.045f,.85f,black);
 foreach(int side in new[]{-1,1}){
 float x=-.32f+side*1.16f;
 Round(x,.48f,-6.48f,.81f,.48f,.81f,white);Round(x,.98f,-6.48f,.85f,.0225f,.85f,black);
 x=-.32f+side*.66f;
 Box(x,1.008f,-6.55f,.55f,.01f,.43f,stone);
 Round(x,1.019f,-6.55f,.29f,.008f,.29f,white);Round(x,1.045f,-6.55f,.185f,.021f,.185f,white);
 Round(x,.36f,-7.05f,.045f,.36f,.045f,black);Round(x,.04f,-7.05f,.41f,.02f,.41f,black);
 Soft(x,.71f,-7.05f,.5f,.14f,.5f,grey);Soft(x,.84f,-7.24f,.5f,.42f,.11f,grey);
 }
 Soft(-.32f,1.14f,-6.5f,.22f,.31f,.22f,stone);
 for(int k=0;k<8;k++){
 var tip=new Vector3(-.32f+Mathf.Sin(k*4f)*.18f,1.4f+k*.034f,-6.5f+Mathf.Cos(k)*.1f);
 Tube(new(-.32f,1.18f,-6.5f),tip,.009f,"566343");
 Soft(tip.x,tip.y,tip.z,.092f,.073f,.09f,white);
 }
 Box(-.32f,2.32f,-6.48f,2.45f,.03f,.035f,black);
 foreach(int s in new[]{-1,1})Box(-.32f+s*.92f,2.64f,-6.48f,.009f,.64f,.009f,black);
 Vector3 Loop(float a)=>new(-1.54f+a*.13f+.235f*Mathf.Sin(a),2.13f+.283f*Mathf.Cos(a),-6.48f+.10f*Mathf.Cos(a));
 for(int i=0;i<120;i++)Tube(Loop(i*Mathf.PI/20),Loop((i+1)*Mathf.PI/20),.034f,"fff5df",true);
 Box(-.32f,.012f,-4.95f,3.54f,.022f,2.03f,"c4b8aa");
 Box(-.32f,.08f,-5.56f,2.18f,.13f,.64f,black);
 Box(-.32f,.206f,-5.56f,2.35f,.22f,.79f,grey);
 Box(-.32f,.51f,-5.91f,2.38f,.62f,.22f,grey);
 for(int j=-1;j<2;j++){
 float x=-.32f+j*.745f;
 Soft(x,.375f,-5.49f,.687f,.23f,.82f,"a39e9a");
 Soft(x,.613f,-5.79f,.69f,.64f,.274f,"a39e9a");
 if(j!=0){Soft(x,.63f,-5.54f,.43f,.48f,.17f,"97684a",j*16);Soft(-.32f+j*1.2f,.456f,-5.55f,.186f,.65f,.86f,grey);}
 }
 for(int j=0;j<3;j++){
 float x=.73f+j*.14f;
 Round(x,1.038f,-8.72f,.113f,.116f,.113f,j==0?stone:black);Round(x,1.168f,-8.72f,.118f,.015f,.118f,brass);
 }
 for(int j=0;j<2;j++){
 float x=-1.52f+.22f*j;
 Round(x,.931f,-8.53f,.196f,.006f,.196f,"626267");
 Round(x,.94f,-8.53f,.175f,.005f,.175f,black);
 }
 Lamp(-.32f,1.95f,-6.48f,1.32f,new Color(1,.82f,.62f));
 Lamp(.34f,1.35f,-8.14f,.43f,new Color(.63f,.78f,1));
 Lamp(1.75f,2.45f,-4.75f,1.24f,new Color(1,.9f,.76f));
 Lamp(-1.8f,2.41f,-4.55f,1.4f,new Color(1,.89f,.75f));
 }
}
