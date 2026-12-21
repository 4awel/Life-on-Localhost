using UnityEngine;
using System.Collections.Generic;
public partial class Studio{
 Transform face,torso,catShadow;
 readonly Transform[] eyes=new Transform[2],legs=new Transform[4],ears=new Transform[2],tail=new Transform[12];
 Material fur;
 float strokeEnd,catTime,gait;
 float dinner=-1;
 Transform biscuits;
 readonly Vector3[] route={
 new(-1.26f,0,-1.33f),new(.88f,0,-1.76f),new(1.95f,0,-.42f),new(1.96f,0,1.51f),new(1.63f,0,-1.91f),new(-1.26f,0,-1.33f)
 };
 void FeedMiso(){
 bank-=3;catMood=100;dinner=0;biscuits.gameObject.SetActive(true);
 Notify(Tr("Мисо идёт к миске","Miso is coming for dinner"));
 }
 AudioSource purr;
 bool stroking;
 Vector3 petFrom,petTo;
 void Stroke(){
 petFrom=cam.transform.position;
 var dir=petFrom-cat.position;dir.y=0;
 if(dir.sqrMagnitude<.01f)dir=Vector3.back;
 petTo=cat.position+dir.normalized*.68f+Vector3.up*.52f;
 petTo.x=Mathf.Clamp(petTo.x,-2.36f,2.52f);petTo.z=Mathf.Clamp(petTo.z,-2.52f,2.56f);
 strokeEnd=Time.time+3;purr.Play();stroking=true;
 }
 static readonly Color ginger=new Color(.91f,.405f,.115f),stripe=new Color(.386f,.103f,.032f),milk=new Color(1,.852f,.667f);
 static float SoftStep(float x)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(x));
 Transform Pivot(Transform parent,string title,Vector3 at){
 var t=new GameObject(title).transform;t.SetParent(parent,false);t.localPosition=at;return t;
 }
 Transform Detail(Transform parent,Vector3 at,Vector3 size,string color,float tilt=0){
 var t=Oval(Vector3.zero,size,color).transform;t.SetParent(parent,false);t.localPosition=at;
 t.localRotation=Quaternion.Euler(0,0,tilt);return t;
 }
 // Cross sections are (height, half width, depth radius, forward displacement).
 Transform Sculpt(Transform parent,string label,Vector3 at,Vector4[] profile,System.Func<Vector3,Color> paint,int sides=56){
 var t=Pivot(parent,label,at);
 var vertices=new List<Vector3>();var colors=new List<Color>();var tris=new List<int>();
 int rings=(profile.Length-1)*5;
 for(int k=0;k<=rings;k++){
 int j=Mathf.Min(k/5,profile.Length-2);float a=k/5f-j;
 var A=profile[Mathf.Max(0,j-1)];var B=profile[j];var C=profile[j+1];var D=profile[Mathf.Min(j+2,profile.Length-1)];
 var r=.5f*(2*B+(C-A)*a+(2*A-5*B+4*C-D)*a*a+(-A+3*B-3*C+D)*a*a*a);
 for(int i=0;i<sides;i++){
 float u=i*2*Mathf.PI/sides;
 Vector3 p=new(Mathf.Sin(u)*r.y,r.x,Mathf.Cos(u)*r.z+r.w);
 vertices.Add(p);colors.Add(paint(p));
 if(k==0)continue;
 int x=(k-1)*sides+i,y=(k-1)*sides+(i+1)%sides;
 tris.AddRange(new[]{x,y,y+sides,x,y+sides,x+sides});
 }}
 var m=new Mesh{name=label};m.SetVertices(vertices);m.SetColors(colors);m.SetTriangles(tris,0);m.RecalculateNormals();
 t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=fur;
 return t;
 }
 void Whisker(Transform parent,Vector3 from,Vector3 to,float width,string c){
 var t=Pivot(parent,"Whisker",Vector3.zero);var line=t.gameObject.AddComponent<LineRenderer>();
 line.useWorldSpace=false;line.positionCount=9;line.startWidth=width;line.endWidth=.00014f;line.sharedMaterial=Finish(c);
 for(int j=0;j<=8;j++){float v=j/8f;line.SetPosition(j,Vector3.Lerp(from,to,v)+Vector3.up*(.011f*Mathf.Sin(v*Mathf.PI)));}
 }
 void BuildMiso(){
 cat=Pivot(null,"Мисо",new(-1.35f,.018f,-1.31f));fur=new Material(Shader.Find("Localhost/Coat"));
 torso=Pivot(cat,"Spine",new(0,.224f,0));
 var body=Sculpt(torso,"Tabby coat",Vector3.zero,new Vector4[]{
 new(-.247f,0,0,.008f),new(-.205f,.087f,.09f,.008f),new(-.134f,.112f,.118f,0),new(-.02f,.101f,.104f,.006f),new(.104f,.095f,.119f,.009f),new(.166f,.088f,.131f,-.009f),new(.22f,.061f,.105f,-.036f),new(.248f,0,0,-.055f)},p=>{
 float band=Mathf.Sin(p.y*86+p.z*25+Mathf.Sin(p.z*58));
 var col=Color.Lerp(ginger,stripe,SoftStep((band-.4f)*2)*SoftStep((.065f-p.z)*11));
 return Color.Lerp(col,milk,SoftStep((p.z+.28f*p.y-.062f)*58));});
 body.localRotation=Quaternion.Euler(90,0,0);
 face=Pivot(torso,"Head",new(0,.118f,.2f));
 Sculpt(face,"Cheeks",Vector3.zero,new Vector4[]{
 new(-.099f,0,0,.033f),new(-.084f,.064f,.056f,.02f),new(-.057f,.105f,.084f,.009f),new(-.021f,.121f,.099f,0),new(.02f,.115f,.098f,-.003f),new(.067f,.093f,.079f,-.007f),new(.094f,.052f,.05f,-.007f),new(.1f,0,0,0)},p=>{
 float x=Mathf.Abs(p.x),y=p.y;
 float band=Mathf.Cos(x*162-y*22+Mathf.Sin(y*68)*.48f);
 float mark=Mathf.Max(SoftStep((band-.25f)*2)*SoftStep((y-.027f)*56),SoftStep((x-.075f)*60)*SoftStep((Mathf.Cos(y*169-x*41)-.25f)*2));
 return Color.Lerp(Color.Lerp(ginger,stripe,mark*.88f),milk,SoftStep((.013f-x-y*.92f)*115)*SoftStep((p.z-.029f)*25));
 },96);
 for(int i=0;i<2;i++){
 float s=i==0?-1:1;
 var ear=ears[i]=Pivot(face,"Ear",new(.073f*s,.049f,-.016f));
 var shape=new Vector4[]{new(-.013f,.047f,.034f,0),new(.019f,.046f,.029f,0),new(.068f,.026f,.017f,-.004f),new(.107f,.005f,.006f,-.009f),new(.11f,0,0,-.009f)};
 Sculpt(ear,"Ear shell",Vector3.zero,shape,p=>Color.Lerp(ginger,stripe,SoftStep((p.y-.066f)*24)),32);
 var pink=Sculpt(ear,"Inner ear",new(0,.005f,.015f),shape,p=>Color.Lerp(new Color(.41f,.112f,.085f),new Color(.97f,.46f,.34f),p.y*10),32);
 pink.localScale=new(.73f,.79f,.72f);pink.localRotation=Quaternion.Euler(-5,0,0);
 var eye=eyes[i]=Pivot(face,"Eye",new(s*.049f,.002f,.086f));
 eye.localRotation=Quaternion.Euler(0,s*21,s*8);
 Detail(eye,new(0,.002f,0),new(.062f,.054f,.022f),"382319");
 Detail(eye,new(0,0,.003f),new(.055f,.048f,.022f),"94bc80");
 Detail(eye,new(0,.002f,.008f),new(.034f,.046f,.018f),"10161a");
 Detail(eye,new(-.008f,.012f,.018f),new(.011f,.011f,.004f),"fffafa");
 Detail(eye,new(.01f,-.009f,.016f),new(.005f,.005f,.003f),"fff2cb");
 Detail(face,new(s*.025f,-.043f,.088f),new(.061f,.049f,.05f),"ffe3c3");
 for(int n=0;n<3;n++){
 Detail(face,new(s*(.031f+.006f*n),-.043f-.003f*(n%2),.111f-.002f*n),Vector3.one*.0034f,"956244");
 Whisker(face,new(s*.036f,-.043f-.005f*n,.109f),new(s*(.193f-n*.012f),-.02f-.028f*n,.143f-.014f*n),.0014f,"ffe4be");
 }
 Whisker(face,new(0,-.051f,.112f),new(s*.024f,-.064f,.106f),.0025f,"56292b");
 }
 Detail(face,new(0,-.064f,.077f),new(.074f,.046f,.052f),"ffe5c7");
 Detail(face,new(0,-.033f,.113f),new(.032f,.018f,.015f),"c76966");
 Detail(face,new(0,-.042f,.112f),new(.013f,.015f,.009f),"ac5456");
 Detail(torso,new(0,.044f,.19f),new(.205f,.046f,.179f),"176a67");
 Detail(torso,new(0,.037f,.278f),new(.012f,.026f,.012f),"ca8f36");
 Detail(torso,new(0,.015f,.281f),new(.041f,.043f,.012f),"efbb55");
 for(int i=0;i<4;i++){
 bool rear=i>=2;float side=i%2==0?1:-1;
 var leg=legs[i]=Pivot(cat,"Paw",new(.063f*side,.223f,rear?-.156f:.147f));
 Sculpt(leg,"Stocking",Vector3.zero,new Vector4[]{
 new(-.215f,.021f,.024f,0),new(-.19f,.032f,.032f,0),new(-.14f,.029f,.029f,rear?-.03f:0),new(-.086f,.041f,.048f,rear?.003f:-.018f),new(-.034f,rear?.055f:.044f,rear?.078f:.057f,0),new(.047f,.037f,.04f,0),new(.078f,0,0,0)},p=>Color.Lerp(milk,Color.Lerp(ginger,stripe,.55f*SoftStep(Mathf.Sin(p.y*109)*2)),SoftStep((p.y+.151f)*81)),28);
 Detail(leg,new(0,-.2f,.017f),new(.078f,.049f,.094f),"ffe7c8");
 for(int j=-1;j<2;j++)Detail(leg,new(j*.019f,-.205f,.049f),new(.029f,.031f,.036f),"ffe8cf");
 }
 for(int j=0;j<tail.Length;j++){
 var bone=tail[j]=Pivot(j==0?torso:tail[j-1],"Tail",j==0?new(0,.021f,-.195f):new(0,.036f,0));


 }
 CreateTail();
 purr=cat.gameObject.AddComponent<AudioSource>();purr.spatialBlend=.75f;purr.minDistance=1;
 var sound=new float[72000];
 for(int j=0;j<sound.Length;j++){float t=j/24000f;sound[j]=.12f*Mathf.Sin(502*t+Mathf.Sin(t*13))*Mathf.Pow(.5f+.5f*Mathf.Sin(t*161),2)*Mathf.Sin(t*1.047f);}
 purr.clip=AudioClip.Create("Purring",sound.Length,1,24000,false);purr.clip.SetData(sound,0);
 catShadow=ShadowSpot("Miso shadow",cat.position,.51f,.79f,.57f);
 }
 void MoveMiso(){
 float dt=Time.deltaTime,t=Time.time;bool happy=t<strokeEnd;
 if(!happy&&dinner==-1)catTime+=dt;
 float k=catTime%36;
 var old=cat.position;
 float f=Mathf.Clamp((k-2)/4,0,4.999f);int a=(int)f;
 var pos=Vector3.Lerp(route[a],route[a+1],SoftStep(f-a));
 float rest=0;
 if(k>22){
 float u=SoftStep(Mathf.Min(k-22,36-k)/2);
 pos=Vector3.Lerp(route[0],new(-2.28f,0,-.89f),u);
 rest=SoftStep((u-.92f)*14);
 pos.y=u*.134f+.13f*Mathf.Sin(u*Mathf.PI);
 }
 float meal=0;
 if(dinner==-2){
 pos=Vector3.MoveTowards(new Vector3(old.x,0,old.z),route[0],dt*.63f);
 if(Vector3.Distance(pos,route[0])<.03f)dinner=-1;
 }
 if(dinner>=0){
 rest=0;
 Vector3 bowl=new(-1.92f,0,-1.58f);
 Vector3 target=bowl;
 if(old.x>-.82f&&old.z> -1.12f)target=old.x>.04f?new(1.93f,0,-1.58f):new(-1.4f,0,-1.64f);
 pos=Vector3.MoveTowards(new Vector3(old.x,0,old.z),target,happy?0:dt*.8f);
 if(Vector3.Distance(pos,bowl)<.06f){
 dinner+=happy?0:dt;meal=SoftStep(dinner*2)*SoftStep((4-dinner)*2);
 if(dinner>4){dinner=-2;catTime=0;biscuits.gameObject.SetActive(false);}
 }
 }
 pos.y+=Mathf.Abs(pos.x)<1.76f&&Mathf.Abs(pos.z)<1.43f?.017f:.003f;
 cat.position=pos;
 var delta=pos-old;delta.y=0;
 float speed=Mathf.Clamp01(delta.magnitude/Mathf.Max(dt,.001f)*2.8f);
 var look=cam.transform.position-pos;look.y=0;
 if(speed<.08f)delta=look;
 if(meal>0)delta=Vector3.left;
 if(rest>0)delta=new Vector3(.82f,0,.57f);
 if(delta.sqrMagnitude>.000001f)cat.rotation=Quaternion.Slerp(cat.rotation,Quaternion.LookRotation(delta),1-Mathf.Exp(-dt*6));
 gait+=dt*speed*12;
 for(int i=0;i<4;i++){
 float angle=gait+(i==0||i==3?0:Mathf.PI);
 legs[i].localRotation=Quaternion.Euler(24*speed*Mathf.Sin(angle)+rest*(i<2?-52:56),0,0);
 var p=legs[i].localPosition;legs[i].localScale=new(1,1-rest*.35f,1);p.y=.223f-rest*.104f+speed*.022f*Mathf.Max(0,Mathf.Cos(angle));legs[i].localPosition=p;
 }
 torso.localRotation=Quaternion.Euler(meal*25f,0,0);
 torso.localPosition=new(0,.224f-.101f*rest-.036f*meal+.004f*Mathf.Sin(3*t)+.006f*speed*Mathf.Cos(gait*2),0);
 face.localRotation=Quaternion.Euler(happy?-26:-9-17*(1-speed)+rest*38+meal*(55+6*Mathf.Sin(10*t)),Mathf.Sin(t*2)*8,happy?Mathf.Sin(t*4)*13:3*Mathf.Sin(t));
 for(int i=0;i<2;i++){
 float blink=happy||rest>.9f?.1f:Mathf.Clamp(Mathf.Abs(t%4.3f-2)*12,.07f,1);
 eyes[i].localScale=new(1,blink,1);
 ears[i].localRotation=Quaternion.Euler(0,0,(i==0?1:-1)*(17+Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*3+i)),24)*14));
 }
 for(int j=0;j<tail.Length;j++)tail[j].localRotation=Quaternion.Euler(j==0?-53-rest*44:j<6?10-rest*10:4-rest*4,rest*14,Mathf.Sin(t*2-j*.32f)*(j==0?16:4)*(1-rest));
 ShapeTail();
 catShadow.gameObject.SetActive(rest<.01f);catShadow.position=pos+Vector3.up*.003f;catShadow.rotation=cat.rotation;
 }

 Mesh tailMesh;
 Vector3[] tailVertices=new Vector3[26*20];
 void CreateTail(){
 var t=Pivot(cat,"Plume",Vector3.zero);
 tailMesh=new Mesh();tailMesh.MarkDynamic();
 var tris=new List<int>();var colors=new List<Color>();
 for(int j=0;j<26;j++)for(int i=0;i<20;i++){
 colors.Add(j>=21?milk:j%6<=1?stripe:ginger);
 if(j==0)continue;
 int x=(j-1)*20+i,y=(j-1)*20+(i+1)%20;
 tris.AddRange(new[]{x,y,y+20,x,y+20,x+20});
 }
 tailMesh.vertices=tailVertices;tailMesh.SetTriangles(tris,0);tailMesh.SetColors(colors);
 t.gameObject.AddComponent<MeshFilter>().sharedMesh=tailMesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=fur;
 }
 void ShapeTail(){
 for(int j=0;j<26;j++){
 int k=Mathf.Min(j/2,11);
 Vector3 pos=cat.InverseTransformPoint(tail[k].TransformPoint(0,(j-2*k)*.018f,0));
 Quaternion rot=Quaternion.Inverse(cat.rotation)*Quaternion.Slerp(tail[k].rotation,tail[Mathf.Min(k+1,11)].rotation,j%2*.5f);
 float width=(.036f-.00042f*j)*(j==25?0:j==24?.74f:1);
 for(int i=0;i<20;i++){
 float a=i*Mathf.PI/10;
 tailVertices[j*20+i]=pos+rot*new Vector3(Mathf.Sin(a)*width,0,Mathf.Cos(a)*width);
 }}
 tailMesh.vertices=tailVertices;tailMesh.RecalculateNormals();tailMesh.RecalculateBounds();
 }
}
