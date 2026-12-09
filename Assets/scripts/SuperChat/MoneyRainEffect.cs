using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class MoneyRainEffect : MonoBehaviour
{
    [SerializeField] private bool playOnStart;
    [SerializeField] private float duration = 4f;
    [SerializeField] private int rainCount = 100;
    [SerializeField] private float rainSize = 12f;
    [SerializeField] private Sprite billSprite;
    private RectTransform area, layer;
    private Sprite generated;
    private void Start() { if (playOnStart) PlayEffect(); }
    public void PlayEffect()
    {
        if (!isActiveAndEnabled) return;
        StopAllCoroutines(); Clear();
        area = GetComponent<RectTransform>();
        if (billSprite == null && generated == null) generated = MakeBill();
        StartCoroutine(Sequence());
    }
    private IEnumerator Sequence()
    {
        Canvas.ForceUpdateCanvases(); yield return null;
        float w = area.rect.width, h = area.rect.height;
        if (w < 1 || h < 1) yield break;
        layer = new GameObject("BillRainLayer", typeof(RectTransform)).GetComponent<RectTransform>();
        layer.SetParent(area, false); layer.anchorMin = Vector2.zero; layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero; layer.SetAsLastSibling();
        int count = Mathf.Clamp(rainCount, 1, 250);
        float total = Mathf.Max(1f, duration), spawn = total * .48f;
        for (int i = 0; i < count; i++)
        {
            StartCoroutine(Fall(w,h,Random.Range(total*.38f,total*.50f)));
            yield return new WaitForSecondsRealtime(spawn/count);
        }
        yield return new WaitForSecondsRealtime(total-spawn); Clear();
    }
    private IEnumerator Fall(float w,float h,float life)
    {
        if (layer == null) yield break;
        Image img = new GameObject("FallingBill",typeof(RectTransform),typeof(CanvasRenderer),typeof(Image)).GetComponent<Image>();
        img.transform.SetParent(layer,false); img.sprite = billSprite != null ? billSprite : generated;
        img.raycastTarget=false; img.maskable=false; img.preserveAspect=true;
        RectTransform r=img.rectTransform; r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);
        float size=Mathf.Max(1f,rainSize)*Random.Range(3.5f,7f);
        r.sizeDelta=new Vector2(size,size*.48f);
        float x=Random.Range(-.48f,.48f)*w, phase=Random.Range(0f,6.28f), spin=Random.Range(-160f,160f), t=0;
        while(t<life && img!=null)
        {
            t+=Time.unscaledDeltaTime; float p=Mathf.Clamp01(t/life);
            r.anchoredPosition=new Vector2(x+Mathf.Sin(t*5f+phase)*size*.45f,Mathf.Lerp(h*.52f+size,-h*.52f-size,p));
            r.localRotation=Quaternion.Euler(0,0,phase*25f+spin*t);
            r.localScale=new Vector3(Mathf.Max(.12f,Mathf.Abs(Mathf.Cos(t*5f+phase))),1,1);
            img.color=new Color(1f,.98f,.88f,Mathf.Clamp01(p*12f)*Mathf.Clamp01((1-p)*6f));
            yield return null;
        }
        if(img) Destroy(img.gameObject);
    }
    private Sprite MakeBill()
    {
        const int w=128,h=60;
        Texture2D tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
        tex.filterMode=FilterMode.Bilinear; tex.wrapMode=TextureWrapMode.Clamp;
        Color paper=new Color(.85f,.89f,.67f), ink=new Color(.30f,.43f,.22f), pale=new Color(.65f,.74f,.45f);
        for(int y=0;y<h;y++) for(int x=0;x<w;x++)
        {
            int edge=Mathf.Min(Mathf.Min(x,w-1-x),Mathf.Min(y,h-1-y));
            Color c=paper;
            if(edge<2 || edge==5 || edge==6) c=ink;
            else if(edge<5) c=pale;
            float dx=(x-64)/17f,dy=(y-30)/21f;
            float d=dx*dx+dy*dy;
            if(d<1) c=d>.83f?ink:pale;
            if(d<.7f && ((y>=18&&y<=37&&Mathf.Abs(x-64)<=1)||(y>=34&&y<=44&&Mathf.Abs(Mathf.Abs(x-64)-(y-34)*.65f)<1.5f)||((y==25||y==30)&&Mathf.Abs(x-64)<8))) c=ink;
            if(((x>13&&x<40)||(x>88&&x<115)) && (y==18||y==23||y==37||y==42)) c=ink;
            tex.SetPixel(x,y,c);
        }
        tex.Apply(); return Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f));
    }
    private void Clear(){if(layer!=null){layer.gameObject.SetActive(false);Destroy(layer.gameObject);layer=null;}}
    private void OnDisable(){StopAllCoroutines();Clear();}
    private void OnDestroy(){if(generated){Destroy(generated.texture);Destroy(generated);}}
}
