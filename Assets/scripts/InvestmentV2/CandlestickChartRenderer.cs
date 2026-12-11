using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable] public class CandleBarV2 { public string ts,date; public float open,high,low,close; public long volume; }
public class CandlestickChartRenderer : MonoBehaviour
{
    public Color risingColor=new Color32(45,155,95,255), fallingColor=new Color32(210,65,65,255);
    public TMP_FontAsset labelFont;
    private readonly List<GameObject> objects=new List<GameObject>();
    public void Clear(){foreach(var o in objects)if(o){o.SetActive(false);Destroy(o);}objects.Clear();}
    public void Draw(CandleBarV2[] bars)
    {
        Clear();if(bars==null || bars.Length==0)return;
        Canvas.ForceUpdateCanvases();var r=(RectTransform)transform;
        float w=r.rect.width-80,h=r.rect.height-36;if(w<=0 || h<=0)return;
        float left=8, bottom=22, volumeH=h*.19f, priceBottom=bottom+volumeH+8, priceH=h-volumeH-8;
        float min=float.PositiveInfinity,max=float.NegativeInfinity;long vol=1;
        foreach(var b in bars){min=Mathf.Min(min,b.low);max=Mathf.Max(max,b.high);vol=Math.Max(vol,b.volume);}
        float pad=Mathf.Max((max-min)*.05f,.01f);min-=pad;max+=pad;
        Func<float,float> y=p=>priceBottom+(p-min)/(max-min)*priceH;
        for(int i=0;i<=4;i++){float p=Mathf.Lerp(min,max,i/4f);Rect(left,y(p),w,1,new Color(0,0,0,.12f));Label(left+w+3,y(p)-9,65,18,p.ToString("N0"));}
        float step=w/bars.Length;
        for(int i=0;i<bars.Length;i++){
            var b=bars[i];float x=left+(i+.5f)*step;Color c=b.close>=b.open?risingColor:fallingColor;
            float bw=Mathf.Max(.7f,step*.65f);
            Rect(x-.5f,y(b.low),1,Mathf.Max(1,y(b.high)-y(b.low)),c);
            Rect(x-bw/2,Mathf.Min(y(b.open),y(b.close)),bw,Mathf.Max(1,Mathf.Abs(y(b.open)-y(b.close))),c);
            c.a=.55f;Rect(x-bw/2,bottom,bw,volumeH*(float)((double)b.volume/vol),c);
        }
        for(int i=0;i<Mathf.Min(4,bars.Length);i++){int idx=bars.Length==1?0:Mathf.RoundToInt(i*(bars.Length-1f)/(Mathf.Min(4,bars.Length)-1));var b=bars[idx];string s=string.IsNullOrEmpty(b.ts)?b.date:b.ts;if(!string.IsNullOrEmpty(s)){if(s.Length>=10)s=s.Substring(5,5);Label(Mathf.Clamp(left+idx*step-20,left,left+w-45),0,45,20,s);}}
    }
    RectTransform Make(string name,float x,float y,float w,float h){var o=new GameObject(name,typeof(RectTransform));objects.Add(o);o.transform.SetParent(transform,false);var r=(RectTransform)o.transform;r.anchorMin=r.anchorMax=Vector2.zero;r.pivot=Vector2.zero;r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);return r;}
    void Rect(float x,float y,float w,float h,Color c){var a=Make("ChartShape",x,y,w,h).gameObject.AddComponent<Image>();a.color=c;a.raycastTarget=false;}
    void Label(float x,float y,float w,float h,string s){var a=Make("ChartLabel",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();if(labelFont)a.font=labelFont;a.text=s;a.fontSize=12;a.color=new Color32(85,65,45,255);a.raycastTarget=false;a.alignment=TextAlignmentOptions.MidlineLeft;}
}
