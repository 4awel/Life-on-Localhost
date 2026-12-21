using UnityEngine;
public partial class Studio{
 Material glass;
 const string Ivory="e7dfd1",Oak="a8876d",Linen="f5ebde",Clay="9a6745";
 GameObject Block(float x,float y,float z,float a,float b,float c,string col=Ivory,float r=.014f)=>Unit("Interior",new(x,y,z),new(a,b,c),col,r);
 void Pane(float x,float y,float z,float w,float h,bool side=false){
 var g=GameObject.CreatePrimitive(PrimitiveType.Quad);Destroy(g.GetComponent<Collider>());
 g.transform.position=new(x,y,z);g.transform.localScale=new(w,h,1);if(side)g.transform.rotation=Quaternion.Euler(0,90,0);
 g.GetComponent<Renderer>().sharedMaterial=glass;
 }
 void Strip(float x,float y,float z,float a,float b,float c,string color="ffe0ae")=>Part("Lighting",x,y,z,a,b,c,color,PrimitiveType.Cube,true);
 void Glow(float x,float y,float z,float power,float radius=4.2f){
 var l=new GameObject("Indirect").AddComponent<Light>();l.transform.position=new(x,y,z);l.range=radius;l.intensity=power;l.color=new Color(1,.83f,.65f);
 }
 void Flowers(float x,float y,float z){
 Oval(new(x,y+.12f,z),new(.17f,.26f,.17f),Ivory);
 for(int j=0;j<7;j++){
 Vector3 p=new(x+.145f*Mathf.Sin(j*2.7f),y+.38f+.024f*j,z+.085f*Mathf.Cos(j*2.7f));
 Rod(new(x,y+.2f,z),p,.005f,"52704e");Oval(p,new(.081f,.054f,.071f),j%2==0?"e48e70":Linen);
 }}
 bool Walk(Vector3 p){
 float x=p.x,z=p.z;
 if(x< -2.63f||x>7.72f||z>4.18f||z< -7.94f)return false;
 if(z>2.69f)return (x>3.64f&&x<4.64f)||z>3.25f;
 if(x>2.7f&&x<3.28f&&(z< -2.48f||z> -1.53f))return false;
 if(x<3)return Clear(p)&&(Mathf.Abs(x)>1.45f||z<-.49f||z>1.75f);
 if(z< -2.73f&&z> -3.27f)return x>3.49f&&x<4.35f;
 if(z<=-3.27f)return x>3.29f&&x<5.4f&&z> -6.03f&&!(x>4.46f&&z> -4.58f)&&!(x<4.16f&&z< -5.15f);
 return !(x>5.38f&&z> -1.32f&&z<1.46f)&&!(x<3.72f&&z>-.95f&&z<1.85f)&&!(x>5.55f&&z< -2.14f);
 }
 void Apartment(){
 glass=new Material(Shader.Find("Localhost/Glass"));
 // Shared balcony and a recessed opening in the bedroom
 Block(2.5f,-.09f,3.8f,11,.17f,1.7f,"675a54");
 for(int k=0;k<14;k++)Block(2.5f,0,3.03f+k*.117f,11,.014f,.111f,"866953");
 foreach(float x in new[]{-2.95f,-1.47f,0f,1.47f,2.95f,3.37f,4.9f,6.43f,7.96f}){
 Block(x,1.48f,2.97f,.048f,2.95f,.094f,Carbon);
 Block(x,.56f,4.53f,.034f,1.12f,.034f,Alloy);
 }
 foreach(float y in new[]{.05f,2.9f})Block(2.5f,y,2.97f,11,.088f,.1f,Carbon);
 Pane(.2f,1.47f,2.95f,6.36f,2.86f);Pane(6.43f,1.47f,2.95f,3.05f,2.86f);
 Pane(2.5f,.56f,4.53f,11,1.1f);Block(2.5f,1.12f,4.53f,11,.05f,.058f,Carbon);
 for(int j=0;j<2;j++){
 float x=j==0?-2.95f:7.96f;Pane(x,.56f,3.75f,1.57f,1.1f,true);Block(x,1.12f,3.75f,.05f,.05f,1.57f,Carbon);
 }
 foreach(float x in new[]{-1.42f,1.42f,4.97f})Block(x,1.09f,2.895f,.025f,.36f,.044f,Alloy);
 // Open doorways
 Block(3,1.5f,.875f,.12f,3,4.25f);Block(3,1.5f,-2.87f,.12f,3,.26f);
 Block(3,2.71f,-2,.12f,.58f,1.5f);
 foreach(float z in new[]{-2.74f,-1.26f})Block(3,1.21f,z,.18f,2.42f,.06f,Carbon);
 Block(3,2.42f,-2,.18f,.06f,1.54f,Carbon);
 Block(5.5f,3,0,5,.12f,6);Block(8,1.5f,0,.1f,3,6);
 for(int j=0;j<24;j++)Block(3.107f+j*.208f,-.036f,0,.207f,.07f,6,j%3==0?"cfbfa8":"d8cbb9");
 Block(6.29f,1.5f,-3,3.44f,3,.13f);Block(3.15f,1.5f,-3,.3f,3,.13f);
 Block(3.94f,2.67f,-3,1.33f,.66f,.13f);
 foreach(float x in new[]{3.3f,4.58f})Block(x,1.18f,-3,.06f,2.36f,.16f,Carbon);
 Block(3.94f,2.35f,-3,1.33f,.06f,.16f,Carbon);
 for(int j=0;j<8;j++){
 float z=-2.62f+j*.75f;
 Block(7.92f,1.41f,z,.083f,2.8f,.741f,Ivory,.006f);
 }
 Strip(7.83f,2.84f,0,.045f,.035f,5.93f);
 Strip(5.52f,2.84f,-2.88f,4.8f,.037f,.047f);
 Block(7.84f,2.54f,0,.025f,.022f,6,Carbon);
 for(int j=0;j<3;j++)Block(6.41f+j*.55f,1.37f,-2.65f,.544f,2.74f,.58f,Ivory,.036f);
 Block(6.57f,.017f,.1f,2.58f,.032f,3.31f,"bbab94");
 Block(6.68f,.18f,.1f,2.29f,.31f,2.02f,Carbon,.065f);
 Block(6.68f,.436f,.1f,2.28f,.29f,2.04f,Linen,.116f);
 Block(6.38f,.577f,.1f,1.74f,.2f,2.102f,"ae8568",.098f);
 Block(5.8f,.68f,.1f,.53f,.064f,2.125f,"e8d9bf",.031f);
 for(int j=0;j<29;j++)Block(5.8f,.714f,-.91f+.072f*j,.505f,.006f,.009f,"d2bfa4");
 foreach(int i in new[]{-1,1}){
 float z=.1f+i*.481f;
 Block(7.62f,.81f,z,.218f,.533f,.91f,Linen,.109f).transform.rotation=Quaternion.Euler(0,0,-12);
 Block(7.39f,.767f,z,.2f,.43f,.78f,Clay,.099f).transform.rotation=Quaternion.Euler(0,0,-22);
 float b=.1f+i*1.41f;
 Block(7.55f,.49f,b,.59f,.14f,.65f,Carbon,.047f);Flowers(7.53f,.56f,b);
 Rod(new(7.45f,2.9f,b),new(7.45f,1.48f,b),.008f,Carbon);
 Part("Opal",7.45f,1.43f,b,.19f,.19f,.19f,"ffdf99",PrimitiveType.Sphere,true);
 Glow(7.1f,1.37f,b,.41f,2.6f);
 }
 Block(7.16f,.74f,.09f,.18f,.36f,.5f,Linen,.085f);
 Block(3.09f,1.48f,.4f,.086f,1.05f,1.88f,"0a0c13");
 Block(3.32f,.664f,.41f,.53f,.171f,3.03f,Ivory,.063f);
 Block(3.32f,.76f,.41f,.55f,.033f,3.03f,Carbon);
 Flowers(3.34f,.78f,1.56f);Glow(5.04f,2.48f,.11f,2.6f,5);
 Bathroom();GamingChair();
 }
 void Bathroom(){
 const string tile="c8beb2";
 Block(4.35f,-.055f,-4.78f,2.7f,.11f,3.55f,tile);
 Block(4.35f,2.97f,-4.78f,2.7f,.1f,3.55f);
 Block(5.7f,1.5f,-4.78f,.1f,3,3.55f,tile);
 Block(4.35f,1.49f,-6.54f,2.7f,3,.1f,tile);
 for(int i=0;i<36;i++)Block(5.636f,1.42f,-3.06f-i*.095f,.028f,2.84f,.089f,"ddd1bd");
 for(int j=0;j<6;j++){
 Block(4.35f,.004f,-3-j*.6f,2.7f,.004f,.006f,"87786a");
 Block(4.35f,j*.55f,-6.48f,2.7f,.006f,.006f,"87786a");
 }
 Block(5.44f,.98f,-3.87f,.37f,.043f,1.45f,Carbon);
 Flowers(5.45f,1,-3.57f);
 Block(5.46f,.58f,-3.9f,.22f,.62f,.45f,Linen,.085f);
 Oval(new(5.43f,.897f,-3.91f),new(.084f,.014f,.084f),Alloy);
 Block(5.127f,.2f,-3.9f,.57f,.375f,.388f,Linen,.155f);
 Oval(new(5.106f,.39f,-3.9f),new(.72f,.125f,.485f),Linen);
 Oval(new(5.106f,.45f,-3.9f),new(.697f,.038f,.467f),"d3d0c8");
 Oval(new(5.106f,.472f,-3.9f),new(.7f,.045f,.47f),Linen);
 Oval(new(4.32f,.015f,-3.96f),new(.67f,.026f,1.12f),Ivory);
 Block(3.59f,.51f,-6.16f,1.04f,.54f,.56f);
 Block(3.59f,.795f,-6.16f,1.08f,.04f,.6f,Carbon);
 Block(3.59f,.883f,-6.09f,.74f,.15f,.431f,Linen,.07f);
 Oval(new(3.59f,.956f,-6.09f),new(.625f,.013f,.338f),"a6a4a1");
 Rod(new(3.59f,.79f,-6.37f),new(3.59f,1.16f,-6.37f),.033f,Carbon);
 Rod(new(3.59f,1.16f,-6.37f),new(3.59f,1.16f,-6.13f),.031f,Carbon);
 Block(3.59f,1.68f,-6.437f,.93f,1.04f,.058f,Carbon);
 Block(3.59f,1.68f,-6.398f,.875f,.987f,.02f,"96adb6");
 Strip(3.59f,2.244f,-6.35f,.86f,.04f,.034f);
 Pane(4.3f,1.11f,-5.736f,1.47f,2.2f,true);
 Pane(4.977f,1.11f,-5,1.36f,2.2f);
 foreach(float x in new[]{4.3f,5.63f})Block(x,1.11f,-5,.028f,2.22f,.033f,Carbon);
 Block(4.96f,2.21f,-5,1.36f,.034f,.036f,Carbon);
 Block(4.3f,2.21f,-5.742f,.03f,.034f,1.51f,Carbon);
 Block(4.48f,1.13f,-4.943f,.03f,.45f,.04f,Carbon);
 Block(4.95f,1.44f,-6.39f,.033f,1.47f,.03f,Carbon);
 Block(4.95f,2.15f,-6.18f,.038f,.038f,.46f,Carbon);
 Block(4.95f,2.12f,-5.96f,.32f,.042f,.32f,Carbon);
 Block(4.95f,.94f,-6.31f,.54f,.07f,.13f,Carbon);
 for(int j=0;j<2;j++){Strip(4.2f,2.909f,-4.03f-j*1.66f,.16f,.015f,.16f,"fff5df");Glow(4.2f,2.33f,-4.03f-j*1.66f,1.14f,4);}
 }
 void GamingChair(){
 Unit("Seat",new(0,.485f,.02f),new(.602f,.148f,.55f),"222330",.071f);
 Unit("Shell",new(0,.916f,-.267f),new(.538f,.825f,.127f),"171821",.06f).transform.rotation=Quaternion.Euler(-9,0,0);
 Block(0,.86f,-.347f,.347f,.5f,.074f,"353440",.035f).transform.rotation=Quaternion.Euler(-9,0,0);
 for(int j=0;j<8;j++)Block(0,.67f+j*.052f,-.37f-j*.008f,.256f,.018f,.017f,"151621");
 foreach(int s in new[]{-1,1}){
 Block(.246f*s,.93f,-.24f,.112f,.714f,.211f,"282833",.052f).transform.rotation=Quaternion.Euler(-9,0,s*7);
 Rod(new(s*.185f,.618f,-.303f),new(s*.262f,1.198f,-.411f),.012f,Clay,10);
 Rod(new(s*.262f,1.198f,-.411f),new(s*.146f,1.325f,-.39f),.013f,Clay,14);
 Block(.254f*s,.56f,.03f,.098f,.122f,.467f,"3a3845",.048f);
 }
 Block(0,1.285f,-.344f,.424f,.211f,.159f,"282732",.072f);
 Mark("L O C A L",new(0,1.303f,-.426f),.031f);
 for(int j=0;j<5;j++)Oval(new(.311f*Mathf.Sin(j*1.257f),.05f,.05f+.311f*Mathf.Cos(j*1.257f)),new(.082f,.094f,.093f),Rubber);
 }
}
