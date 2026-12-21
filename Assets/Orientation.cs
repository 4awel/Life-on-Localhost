using UnityEngine;
public partial class Studio{
 bool oriented;
 void Orientation(){
 if(mode!=1||oriented||phone||summary)return;
 if(focus==1){oriented=true;return;}
 if(focus>=0&&focus!=0)return;
 float w=Screen.width,h=Screen.height,s=Mathf.Min(w/1100,h/670);
 var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(s,s,1));w/=s;h/=s;
 float y=h-158;
 Fill(26,y,398,122,"191925f4");Fill(26,y,4,122,"89e7ca");
 TextAt(47,y+9,300,22,Tr("СТАЖИРОВКА    /    01","APPRENTICESHIP   /   01"),12,"89e7ca",true);
 TextAt(47,y+33,356,32,!sitting?Tr("Сядь за рабочий стол","Take a seat"):Tr("Открой правый монитор","Open the right display"),19,"fff5df",true);
 TextAt(47,y+65,352,49,!sitting?Tr("Подойди к компьютеру на WASD и нажми E. Для обзора зажми ПКМ.","Walk to the desk with WASD, then press E. Hold RMB to look around."):Tr("Нажми на экран справа или переключись клавишей F6 с левого монитора.","Click the right display or use F6 from the left one."),15);
 if(Tap(379,y+6,37,29,"×"))oriented=true;
 if(focus<0){
 var target=cam.WorldToScreenPoint(sitting?new Vector3(.357f,1.19f,1.19f):new Vector3(0,1.29f,-.2f));
 if(target.z>0){
 float x=target.x/s,top=h-target.y/s;
 Fill(x-8,top-8,16,16,"89e7ca");Fill(x-4,top-4,8,8,"172631");
 }}
 GUI.matrix=old;
 }
}
