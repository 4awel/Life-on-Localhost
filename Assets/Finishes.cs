using UnityEngine;
public partial class Studio{
 Material shadowMat;
 Transform ShadowSpot(string name,Vector3 where,float w,float h,float intensity){
 if(!shadowMat)shadowMat=new Material(Shader.Find("Localhost/Contact"));
 var t=Pivot(null,name,where);var g=GameObject.CreatePrimitive(PrimitiveType.Quad);Destroy(g.GetComponent<Collider>());
 g.transform.SetParent(t,false);g.transform.localRotation=Quaternion.Euler(90,0,0);g.transform.localScale=new(w,h,1);
 var m=new Material(shadowMat);m.color=new Color(1,1,1,intensity);g.GetComponent<Renderer>().sharedMaterial=m;
 return t;
 }
 void Surfaces(){
 var rng=new System.Random(47);
 var oak=new Texture2D(1024,1024,TextureFormat.RGBA32,true);
 var wool=new Texture2D(512,512,TextureFormat.RGBA32,true);
 var grain=new Color32[1024*1024];var weave=new Color32[512*512];
 for(int j=0;j<1024;j++)for(int i=0;i<1024;i++){
 int row=i/48;float v=j+row%3*111;
 float x=i+2.7f*Mathf.Sin(v*.021f+row)+Mathf.Sin(v*.043f+.2f*i);
 float k=.84f+.08f*Mathf.Sin(row*12.7f+(int)(v/353)*37)+.047f*Mathf.Sin(x*3)+.039f*Mathf.Sin(x*1.6f)+.065f*(float)rng.NextDouble();
 if(i%48==0||v%353==0)k*=.74f;
 grain[j*1024+i]=new Color(k,.95f*k,.88f*k);
 if(i>=512||j>=512)continue;
 float f=.75f+.14f*(float)rng.NextDouble()+.07f*Mathf.Sin(2.1f*j)*Mathf.Sin(2.1f*i);
 int edge=Mathf.Min(Mathf.Min(i,511-i),Mathf.Min(j,511-j));
 if(edge==12||edge==14||edge==23||edge<3)f*=1.24f;
 weave[j*512+i]=new Color(f,.938f*f,.885f*f);
 }
 oak.SetPixels32(grain);oak.Apply(true,true);wool.SetPixels32(weave);wool.Apply(true,true);
 void Surface(string name,Texture2D tex,string tone,float gloss){
 var m=GameObject.Find(name).GetComponent<Renderer>().sharedMaterial;
 m.mainTexture=tex;m.color=Hex(tone);m.SetFloat("_Smoothness",gloss);
 }
 Surface("Oak",oak,"edd2b5",.31f);Surface("Rug",wool,"aa9791",.08f);
 Surface("Desk",oak,"54434a",.39f);
 ShadowSpot("Castors",new(0,.019f,-.08f),1.67f,1.56f,.76f);
 ShadowSpot("Desk occlusion",new(0,.018f,.98f),3.7f,1.65f,.47f);
 ShadowSpot("Sofa occlusion",new(-.32f,.004f,-5.56f),3.67f,1.84f,.87f);
 ShadowSpot("Bed occlusion",new(6.7f,.036f,.1f),3.85f,3.8f,.77f);
 ShadowSpot("Cup",new(-.64f,.771f,.78f),.21f,.2f,.77f);
 ShadowSpot("Reading corner",new(-2.27f,.004f,-.89f),1.15f,1.34f,.65f);
 // A woven pet basket, biscuit bowl and a potted banana plant.
 Oval(new(-2.29f,.062f,-.89f),new(.72f,.13f,.87f),"987865");
 Oval(new(-2.29f,.099f,-.89f),new(.57f,.102f,.717f),"e2c7a6");
 for(int a=0;a<44;a++){
 float r=a*2*Mathf.PI/44;
 var bolster=Oval(new(-2.29f+.3f*Mathf.Cos(r),.139f,-.89f+.37f*Mathf.Sin(r)),new(.135f,.16f,.138f),"b99777");
 bolster.transform.rotation=Quaternion.Euler(0,-r*Mathf.Rad2Deg,8);
 }
 Oval(new(-2.23f,.046f,-1.62f),new(.255f,.103f,.255f),"547672");
 Oval(new(-2.23f,.081f,-1.62f),new(.218f,.047f,.218f),"f9d5a5");
 biscuits=Pivot(null,"Kibble",Vector3.zero);
 for(int i=0;i<46;i++){
 float r=Mathf.Sqrt(i)*.014f;
 Oval(new(-2.23f+r*Mathf.Sin(i*2.4f),.104f,-1.62f+r*Mathf.Cos(i*2.4f)),new(.027f,.017f,.024f),i%3==0?"884826":"ab663a").transform.SetParent(biscuits);
 }
 Vector3 pot=new(2.31f,0,2.25f);
 ShadowSpot("Palm",pot+Vector3.up*.003f,1.2f,1.16f,.7f);
 Part("Stoneware",pot.x,.232f,pot.z,.455f,.232f,.455f,"cec2ae",PrimitiveType.Cylinder);
 Part("Compost",pot.x,.465f,pot.z,.412f,.008f,.412f,"372824",PrimitiveType.Cylinder);
 for(int j=0;j<13;j++){
 Vector3 d=new(Mathf.Sin(j*2.4f),0,Mathf.Cos(j*2.4f));
 var start=pot+Vector3.up*(.73f+.061f*j)+d*.088f;
 Rod(pot+Vector3.up*.45f,start,.014f,"596236");
 var v=new Vector3[51];var tris=new int[192];
 for(int i=0;i<=16;i++){
 float t=i/16f;float width=.145f*Mathf.Pow(Mathf.Sin(t*3.14159f),.73f);
 var mid=start+d*(t*(.68f-.023f*j))+Vector3.up*(t*(.76f+.042f*j)-t*t*.835f);
 for(int e=0;e<3;e++)v[i*3+e]=mid+Vector3.Cross(d,Vector3.up)*width*(e-1)+Vector3.up*(e==1?0:width*.31f);
 if(i<16)for(int e=0;e<2;e++){int b=i*3+e;System.Array.Copy(new[]{b,b+3,b+1,b+1,b+3,b+4},0,tris,i*12+6*e,6);}
 }
 var mesh=new Mesh{vertices=v,triangles=tris};mesh.RecalculateNormals();
 var g=new GameObject("Strelitzia");g.AddComponent<MeshFilter>().sharedMesh=mesh;
 var mat=Finish(j%2==0?"467453":"304f36");mat.SetFloat("_Cull",0);g.AddComponent<MeshRenderer>().sharedMaterial=mat;
 }
 }
}
