using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class WeddingCakeEffect : MonoBehaviour
{
    [Header("花火設定")]
    [SerializeField] private int particleCount = 60;
    [SerializeField] private int fireworkCount = 8;
    [SerializeField] private float explosionRadius = 180f;
    [SerializeField] private float particleLifetime = 2f;
    [SerializeField] private float fireworkInterval = 0.5f;
    [SerializeField] private float particleSize = 10f;
    [Header("豪華演出")]
    [SerializeField] private float glowSize = 3f;
    [SerializeField] private int trailCount = 3;
    [SerializeField] private float trailLength = 0.25f;
    [SerializeField] private float gravity = 80f;
    [Header("テスト")]
    [SerializeField] private bool playOnStart = true;

    private enum FireworkType { GoldenChrysanthemum, PinkGold, Willow, GrandFinale }
    private RectTransform effectArea;
    private bool isPlaying;
    private int previousType = -1;
    private Texture2D glowTexture;
    private Sprite glowSprite;
    private readonly Color gold = new Color(1f, .75f, .15f);
    private readonly Color lightGold = new Color(1f, .95f, .65f);
    private readonly Color pink = new Color(1f, .3f, .65f);
    private readonly Color blue = new Color(.3f, .7f, 1f);
    private readonly Color purple = new Color(.75f, .4f, 1f);
    private readonly Color silver = new Color(.9f, .95f, 1f);

    private void Awake()
    {
        effectArea = GetComponent<RectTransform>();
        CreateGlowSprite();
    }
    private IEnumerator Start()
    {
        yield return null;
        if (playOnStart) PlayEffect();
    }
    private void CreateGlowSprite()
    {
        const int size = 64;
        glowTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        glowTexture.filterMode = FilterMode.Bilinear;
        glowTexture.wrapMode = TextureWrapMode.Clamp;
        Vector2 center = Vector2.one * ((size - 1) / 2f);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center) / (size / 2f);
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - d), 2f);
                glowTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        glowTexture.Apply();
        glowSprite = Sprite.Create(glowTexture, new Rect(0, 0, size, size),
            Vector2.one * .5f, 100f, 0, SpriteMeshType.FullRect);
    }
    public void PlayEffect()
    {
        if (!Application.isPlaying || isPlaying || !isActiveAndEnabled) return;
        int selected = Random.Range(0, previousType < 0 ? 4 : 3);
        if (previousType >= 0 && selected >= previousType) selected++;
        previousType = selected;
        StartCoroutine(FireworkSequence((FireworkType)selected));
    }
    private IEnumerator FireworkSequence(FireworkType type)
    {
        isPlaying = true;
        Debug.Log("【花火】抽選結果：" + type);
        int bursts = Mathf.Clamp(fireworkCount, 1, 16);
        for (int i = 0; i < bursts; i++)
        {
            Vector2 center = new Vector2(Random.Range(-.35f, .35f) * effectArea.rect.width,
                Random.Range(-.25f, .35f) * effectArea.rect.height);
            switch (type)
            {
                case FireworkType.GoldenChrysanthemum:
                    StartCoroutine(CreateFlash(center, gold));
                    CreateRing(center, particleCount, 1.15f, 1f, 1f, 1f, gold);
                    CreateRing(center, particleCount / 3, .45f, .75f, .5f, .7f, lightGold);
                    break;
                case FireworkType.PinkGold:
                    StartCoroutine(CreateFlash(center, pink));
                    CreateRing(center, particleCount, 1.2f, 1f, .6f, 1f, pink);
                    CreateRing(center, particleCount / 2, .6f, 1f, .6f, 1f, gold);
                    break;
                case FireworkType.Willow:
                    StartCoroutine(CreateFlash(center, lightGold));
                    CreateRing(center, particleCount, 1.1f, 1.4f, 2.5f, 2.2f, gold);
                    CreateRing(center, particleCount / 3, .7f, 1.3f, 2f, 1.8f, lightGold);
                    break;
                case FireworkType.GrandFinale:
                    Color[] colors = { gold, pink, blue, purple, silver };
                    Color main = colors[i % colors.Length];
                    StartCoroutine(CreateFlash(center, main));
                    CreateRing(center, particleCount, 1.3f, 1f, 1f, 1.2f, main);
                    CreateRing(center, particleCount / 2, .65f, 1f, .7f, 1f, colors[(i + 2) % colors.Length]);
                    if (i == bursts - 1)
                        for (int j = 0; j < 3; j++)
                        {
                            Vector2 p = new Vector2((j - 1) * effectArea.rect.width * .3f, effectArea.rect.height * .25f);
                            StartCoroutine(CreateFlash(p, colors[j]));
                            CreateRing(p, particleCount / 2, 1.35f, 1f, 1f, 1.3f, colors[j]);
                        }
                    break;
            }
            if (i < bursts - 1) yield return new WaitForSecondsRealtime(Mathf.Max(.1f, fireworkInterval));
        }
        yield return new WaitForSecondsRealtime(Mathf.Max(.25f, particleLifetime * (type == FireworkType.Willow ? 1.4f : 1f)) + .05f);
        isPlaying = false;
        Debug.Log("【花火】演出終了");
    }
    private void CreateRing(Vector2 center, int count, float radius, float life, float fall, float trail, Color color)
    {
        count = Mathf.Clamp(count, 1, 120);
        float offset = Random.Range(0f, 360f);
        for (int i = 0; i < count; i++)
        {
            float a = (360f / count * i + offset + Random.Range(-2f, 2f)) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            StartCoroutine(AnimateParticle(center, dir, color, explosionRadius * radius,
                particleLifetime * life, gravity * fall, trailLength * trail));
        }
    }
    private Image CreateImage(string objectName, Transform parent, float size, Color color)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one;
        rect.sizeDelta = Vector2.one * size;
        Image img = obj.GetComponent<Image>();
        img.sprite = glowSprite;
        img.color = color;
        img.raycastTarget = false;
        img.maskable = false;
        return img;
    }
    private IEnumerator CreateFlash(Vector2 center, Color color)
    {
        Image flash = CreateImage("FireworkFlash", effectArea, 100f, color);
        flash.rectTransform.anchoredPosition = center;
        float elapsed = 0f;
        while (elapsed < .25f)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / .25f);
            flash.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(30f, 180f, t);
            color.a = 1f - t;
            flash.color = color;
            yield return null;
        }
        Destroy(flash.gameObject);
    }
    private Vector2 GetPosition(Vector2 center, Vector2 dir, float distance, float t, float fall)
    {
        t = Mathf.Clamp01(t);
        return center + dir * distance * (1f - Mathf.Pow(1f - t, 3f)) + Vector2.down * fall * t * t;
    }
    private IEnumerator AnimateParticle(Vector2 center, Vector2 dir, Color color, float radius, float life, float fall, float trailDuration)
    {
        GameObject root = new GameObject("FireworkParticle", typeof(RectTransform));
        root.transform.SetParent(effectArea, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.sizeDelta = Vector2.zero;
        rect.anchoredPosition = center;
        rect.localScale = Vector3.one;
        float size = Mathf.Max(1f, particleSize) * Random.Range(.7f, 1.3f);
        int count = Mathf.Clamp(trailCount, 0, 8);
        Image[] trails = new Image[count];
        for (int i = 0; i < count; i++) trails[i] = CreateImage("Trail_" + i, root.transform, size, color);
        Image glow = CreateImage("Glow", root.transform, size * glowSize, color);
        Image core = CreateImage("Core", root.transform, size, Color.white);
        float elapsed = 0f;
        float distance = Random.Range(radius * .75f, radius);
        float phase = Random.Range(0f, 10f);
        life = Mathf.Max(.1f, life);
        while (elapsed < life)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / life);
            Vector2 position = GetPosition(center, dir, distance, t, fall);
            rect.anchoredPosition = position;
            float fade = Mathf.Pow(1f - t, .8f);
            float flicker = .75f + .25f * Mathf.Sin(elapsed * 35f + phase);
            float shrink = Mathf.Lerp(1f, .35f, t);
            glow.color = new Color(color.r, color.g, color.b, fade * flicker);
            core.color = new Color(1f, 1f, .95f, fade * flicker);
            glow.rectTransform.sizeDelta = Vector2.one * size * glowSize * shrink;
            core.rectTransform.sizeDelta = Vector2.one * size * shrink;
            for (int i = 0; i < count; i++)
            {
                float ratio = (i + 1f) / count;
                float past = elapsed - trailDuration * ratio;
                trails[i].enabled = past >= 0f;
                if (past < 0f) continue;
                trails[i].rectTransform.anchoredPosition = GetPosition(center, dir, distance, past / life, fall) - position;
                trails[i].rectTransform.sizeDelta = Vector2.one * size * Mathf.Lerp(1.5f, .4f, ratio) * shrink;
                trails[i].color = new Color(color.r, color.g, color.b, fade * (1f - ratio * .8f));
            }
            yield return null;
        }
        Destroy(root);
    }
    [ContextMenu("Test Fireworks - Random")]
    private void TestRandom() { PlayEffect(); }
    [ContextMenu("Test - Golden Chrysanthemum")]
    private void TestGolden() { TestSpecific(FireworkType.GoldenChrysanthemum); }
    [ContextMenu("Test - Pink Gold")]
    private void TestPinkGold() { TestSpecific(FireworkType.PinkGold); }
    [ContextMenu("Test - Willow")]
    private void TestWillow() { TestSpecific(FireworkType.Willow); }
    [ContextMenu("Test - Grand Finale")]
    private void TestGrandFinale() { TestSpecific(FireworkType.GrandFinale); }
    private void TestSpecific(FireworkType type)
    {
        if (!Application.isPlaying || isPlaying || !isActiveAndEnabled) return;
        StartCoroutine(FireworkSequence(type));
    }
    private void OnDisable()
    {
        StopAllCoroutines();
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == "FireworkParticle" || child.name == "FireworkFlash") Destroy(child.gameObject);
        }
        isPlaying = false;
    }
    private void OnDestroy()
    {
        if (glowSprite != null) Destroy(glowSprite);
        if (glowTexture != null) Destroy(glowTexture);
    }
}
