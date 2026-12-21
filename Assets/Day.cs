using UnityEngine;
using System;
public partial class Studio{
 bool welcome=true,phone,summary,foodReady,hasCoffee=true;
 int mode=2,day=1,bank=1800,orders,completed,phonePage;
 float hunger=85,energy=95,water=90,focusStat=96,delivery=-1,elapsed,lastNotice;
 string notice="";
 float until;
 Transform cat;
 GameObject parcel;
 bool rent,internet;
 int allTasks,allOrders;
 float catMood=75;
 AudioSource bell;
 string Tr(string ru,string en)=>english?en:ru;
 void Notify(string msg){notice=msg;until=Time.unscaledTime+5;}
 void PrepareDay(){
 BuildPhone();
 cam.transform.position=new(-1.32f,1.51f,-1.84f);cam.transform.rotation=Quaternion.Euler(9,12,0);
 cam.fieldOfView=58;
 var obj=new GameObject("Doorbell");bell=obj.AddComponent<AudioSource>();obj.AddComponent<AudioListener>();
 var wave=new float[32000];for(int j=0;j<wave.Length;j++){float t=j/32000f;wave[j]=.12f*Mathf.Sin(6.283f*(t<.42f?880:659)*t)*Mathf.Exp(-5*(t<.42f?t:t-.42f));}
 bell.clip=AudioClip.Create("Chime",wave.Length,1,32000,false);bell.clip.SetData(wave,0);
 parcel=Block(2.51f,.18f,-7.16f,.31f,.36f,.25f,"cb915b");
 Block(2.51f,.365f,-7.16f,.313f,.035f,.258f,"815337").transform.SetParent(parcel.transform);
 Block(2.51f,.217f,-7.026f,.17f,.113f,.01f,Linen).transform.SetParent(parcel.transform);
 parcel.SetActive(false);
 foreach(var m in screens)m.color=Hex("252339");
 BuildMiso();

 }
 void Begin(int m){
 mode=m;welcome=false;cam.transform.position=new(0,1.56f,-2.1f);cam.transform.rotation=Quaternion.identity;
 foreach(var mat in screens)mat.color=Color.white;
 pc=new MonitorLink(screens,mode,english);
 Notify(m==2?Tr("E — кресло   •   Tab — телефон","E seat   •   Tab phone"):Tr("На правом мониторе тебя ждёт команда","Meet the team on the right screen"));
 }
 void DayTick(){
 if(!stroking&&focus<0&&Input.GetKeyDown(KeyCode.Tab)&&!summary)phone=!phone;
 if((phone||summary)&&Input.GetKeyDown(KeyCode.Escape)){phone=summary=false;return;}
 if(summary)return;
 float dt=Time.unscaledDeltaTime;
 elapsed+=dt;
 if(pc.Paid){pc.Paid=false;bank+=120;completed++;allTasks++;Notify(Tr("Задача принята   + $120","Task accepted   + $120"));}
 if(delivery>0&&(delivery-=dt)<=0){foodReady=true;parcel.SetActive(true);bell.Play();Notify(Tr("Заказ у чёрной двери на кухне","Delivery by the black door in the kitchen"));}
 if(mode!=2){
 hunger=Mathf.Max(0,hunger-dt*.043f);energy=Mathf.Max(0,energy-dt*.033f);water=Mathf.Max(0,water-dt*.058f);catMood=Mathf.Max(0,catMood-dt*.025f);
 focusStat=Mathf.Clamp((hunger+water+energy)/3+5,0,100);
 if(elapsed-lastNotice>65&&Mathf.Min(water,hunger,energy)<30){lastNotice=elapsed;Notify(water<30?Tr("Хочу воды…","I'm thirsty…"):hunger<30?Tr("Пора перекусить","Time to eat"):Tr("Хочу спать","I'm tired"));}
 if(energy<=0){if(focus==3)LeaveTV();focus=-1;phone=false;summary=true;}
 }
 MoveMiso();
 if(!stroking&&!phone&&focus<0&&Input.GetKeyDown(KeyCode.F))Interact();
 }
 string action;
 void Interact(bool use=true){
 var p=cam.transform.position;action="";
 if(sitting){action=Tr("Выпить кофе","Drink coffee");if(use){if(hasCoffee){energy=Mathf.Min(100,energy+20);hasCoffee=false;Notify(Tr("Кофе выпит","Coffee break"));}else Notify(Tr("Свари кофе на кухне","Brew coffee in the kitchen"));}}
 else if(p.x>4.78f&&Mathf.Abs(p.z-.1f)<1.99f){action=Tr("Лечь на кровать · ТВ с Алиной","Lie down · TV with Alina");if(use)StartTV(true);}
 else if(p.z< -4.01f&&p.z> -6.03f&&p.x> -2.35f&&p.x<1.73f){action=Tr("Сесть на диван · ТВ с Алиной","Sit on sofa · TV with Alina");if(use)StartTV(false);}
 else if(p.x>3&&p.z< -3){action=p.z< -4.7f?Tr("Принять душ","Shower"):Tr("Туалет","Use toilet");if(use){energy=Mathf.Min(100,energy+4);Notify(Tr("Стало лучше","Feeling better"));}}
 else if(foodReady&&p.z< -5.95f&&p.x>1.84f){action=Tr("Забрать и съесть заказ","Collect and eat");if(use){foodReady=false;parcel.SetActive(false);hunger=100;water=100;Notify(Tr("Сыт и доволен","Full and happy"));}}
 else if(p.z< -7.24f&&p.x< -1.32f){action=Tr("Перекусить","Grab a snack");if(use){hunger=100;Notify(Tr("Отлично!","Delicious!"));}}
 else if(p.z< -7.26f){action=Tr("Выпить воды и сварить кофе","Drink water & brew coffee");if(use){water=100;hasCoffee=true;Notify(Tr("Кофе ждёт на столе","Coffee ready at the desk"));}}
 else if(Vector2.Distance(new(p.x,p.z),new(cat.position.x,cat.position.z))<1.17f){action=Tr("Погладить Мисо","Pet Miso");if(use){Stroke();catMood=Math.Min(100,catMood+12);Notify(Tr("Мисо мурлычет","Miso purrs"));}}
 }
 Color Hex(string v){ColorUtility.TryParseHtmlString("#"+v,out var c);return c;}
 void Fill(float x,float y,float w,float h,string c){var prev=GUI.color;GUI.color=Hex(c);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=prev;}
 void TextAt(float x,float y,float w,float h,string text,int size,string color="f6f1e7",bool bold=false){
 var st=new GUIStyle(GUI.skin.label){fontSize=size,alignment=TextAnchor.MiddleLeft,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,wordWrap=true};
 st.normal.textColor=Hex(color);GUI.Label(new Rect(x,y,w,h),text,st);
 }
 bool Tap(float x,float y,float w,float h,string text,bool hot=false){
 var r=new Rect(x,y,w,h);bool hover=r.Contains(Event.current.mousePosition);
 Fill(x,y,w,h,hot?(hover?"ffdfa1":"f1ba79"):(hover?"414150":"282937"));
 TextAt(x+13,y,w-20,h,text,15,hot?"171722":"f5efe8",true);
 return GUI.Button(r,"",GUIStyle.none);
 }
 void DayUI(){
 if((phone||summary)&&raised<1)return;
 var old=GUI.matrix;float scale=Mathf.Min(Screen.width/1050f,Screen.height/((phone||summary)?760f:650f));
 GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
 float w=Screen.width/scale,h=Screen.height/scale;
 if(welcome){
 Fill(0,0,w,h,"0d101735");Fill(0,0,424,h,"0f1019f6");
 float y=h*.5f-291;
 TextAt(38,y,350,28,"L O C A L H O S T    /    01",13,"f4bd86",true);
 TextAt(36,y+39,395,116,"Life on\nLocalhost",46,"fff6e8",true);
 TextAt(38,y+157,360,40,Tr("Как проведёшь этот день?","How will you spend today?"),20);
 for(int i=0;i<3;i++){
 var a=new[]{Tr("Смена в студии","Studio shift"),Tr("Стажировка","Apprenticeship"),Tr("Своя мастерская","Personal workspace")};
 var b=new[]{Tr("Дейлик, задачи и ревью","Stand-up, tickets & review"),Tr("JavaScript и локальный ИИ","JavaScript & local AI"),Tr("Свои проекты без потребностей","Your projects, needs off")};
 float ty=y+218+94*i;
 if(Tap(38,ty,348,79,"",mode==i))mode=i;
 string ink=mode==i?"221e24":"fff4e8";
 TextAt(55,ty+7,300,30,"0"+(i+1)+"    "+a[i],19,ink,true);TextAt(98,ty+38,282,30,b[i],14,ink);
 }
 if(Tap(38,y+520,263,51,Tr("Начать день     →","Start day     →"),true))Begin(mode);
 if(Tap(312,y+520,74,51,english?"RU":"EN"))english=!english;
 TextAt(w-216,h-70,204,44,DateTime.Now.ToString("HH:mm")+"    /    MIAMI",17,"fff8eb",true);
 }else if(summary||phone){
 float x=w*.5f-177,y=h*.5f-292;
 Fill(x-5,y-5,364,594,"040407");Fill(x+122,y+599,110,4,"a9a9ba");Fill(x,y,354,584,"171823");
 TextAt(x+20,y+10,230,30,DateTime.Now.ToString("HH:mm")+"     •     "+Tr("День ","Day ")+day,14,"f7cc96",true);
 if(Tap(x+294,y+9,43,30,"×")){phone=summary=false;energy=Mathf.Max(1,energy);}
 float a=x+18;
 if(summary){
 TextAt(a,y+64,320,60,Tr("Итоги дня","Day in review"),29,"fff4e8",true);
 TextAt(a,y+143,310,240,Tr("Минут в игре","Minutes played")+"    "+(int)(elapsed/60)+"\n\n"+Tr("Задачи  ·  день / всего","Tasks  ·  today / total")+"    "+completed+" / "+allTasks+"\n\n"+Tr("Заказы  ·  день / всего","Orders  ·  today / total")+"    "+orders+" / "+allOrders+"\n\n"+Tr("Баланс","Balance")+"    $"+bank,20);
 if(Tap(a,y+490,317,54,Tr("Спать до утра","Sleep until morning"),true)){day++;if(day%30==1)rent=internet=false;elapsed=lastNotice=orders=completed=0;night=sync=false;energy=100;summary=false;}
 }else{
 TextAt(a,y+47,317,54,new[]{Tr("Мой день","My day"),Tr("Кошелёк","Wallet"),Tr("Умный дом","Home"),Tr("Алина","Alina")}[phonePage],28,"fff4e8",true);
 for(int i=0;i<4;i++)if(Tap(a+i*80,y+515,76,45,new[]{Tr("День","Day"),Tr("Банк","Bank"),Tr("Дом","Home"),Tr("Чат","Chat")}[i],i==phonePage))phonePage=i;
 if(phonePage==0){
 int i=0;foreach(float v in new[]{hunger,water,energy,focusStat,catMood}){
 float yy=y+109+i*56;TextAt(a,yy,300,27,new[]{Tr("Сытость","Food"),Tr("Вода","Water"),Tr("Бодрость","Energy"),Tr("Концентрация","Focus"),Tr("Мисо","Miso")}[i],15);Fill(a,yy+32,312,5,"363848");Fill(a,yy+32,3.12f*v,5,"80d4be");i++;}
 if(Tap(a,y+400,317,42,dinner>=0?Tr("Мисо обедает","Dinner time"):Tr("Покормить Мисо  ·  $3","Feed Miso  ·  $3"))&&bank>=3&&dinner<0)FeedMiso();
 if(Tap(a,y+450,317,42,Tr("Итоги и сон","Summary & sleep")))summary=true;
 }
 if(phonePage==1){
 TextAt(a,y+105,300,66,"$ "+bank,36,"88e5bd",true);
 if(Tap(a,y+203,318,51,delivery>0?Tr("Курьер • ","Courier • ")+Mathf.CeilToInt(delivery)+" s":foodReady?Tr("Заказ у двери","At the door"):Tr("Заказать ужин  ·  $18","Order dinner  ·  $18"),true)&&!foodReady&&delivery<=0&&bank>=18){bank-=18;delivery=25;orders++;allOrders++;}
 TextAt(a,y+281,312,95,Tr("Забери заказ клавишей F у чёрной двери на кухне.","Press F at the black kitchen door to collect dinner."),16);
 if(Tap(a,y+373,318,48,rent?Tr("Аренда оплачена","Rent paid"):Tr("Аренда  ·  $650","Rent  ·  $650"))&&!rent&&bank>=650){bank-=650;rent=true;}
 if(Tap(a,y+430,318,48,internet?Tr("Интернет оплачен","Internet paid"):Tr("Интернет  ·  $25","Internet  ·  $25"))&&!internet&&bank>=25){bank-=25;internet=true;}
 }
 if(phonePage==2){
 if(Tap(a,y+119,317,48,Tr("День / ночь","Day / night"))){night=!night;sync=false;}
 if(Tap(a,y+177,317,48,Tr("Системное время","System time")))sync=true;
 if(Tap(a,y+235,317,48,Tr("Дождь","Rain")))wet=!wet;
 if(Tap(a,y+293,317,48,Tr("Свет над столом","Desk light")))lamp.enabled=!lamp.enabled;
 if(Tap(a,y+351,317,48,Tr("Подсветка RGB","RGB lighting")))lighting=(lighting+1)%3;
 }
 if(phonePage==3){
 TextAt(a+135,y+55,176,25,Tr("Отношения ","Bond ")+bond+" / 100",14,"ffbaca");
 Fill(a+135,y+85,165,5,"463641");Fill(a+135,y+85,1.65f*bond,5,"ff92aa");
 Chat(a,y);
 }
 }
 }else if(focus<0){
 Interact(false);
 TextAt(21,h-47,w-40,32,Time.unscaledTime<until?notice:action.Length>0?"F  ·  "+action:"",16,"fff0d6",true);
 }
 GUI.matrix=old;
 }
}
