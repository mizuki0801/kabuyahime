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
    private int activeParticles;
    [SerializeField] private int particleBudget = 1200;
    [SerializeField, Range(2, 3)] private int launchMultiplier = 3;
    private int previousType = -1;
    private Texture2D glowTexture;
    private Sprite glowSprite;
    private Texture2D starTexture;
    private Sprite starSprite;
    private readonly Color gold = new Color(1f, .58f, .06f);
    private readonly Color lightGold = new Color(1f, .87f, .55f);
    private readonly Color pink = new Color(1f, .12f, .48f);
    private readonly Color blue = new Color(.12f, .78f, 1f);
    private readonly Color purple = new Color(.65f, .22f, 1f);
    private readonly Color silver = new Color(.9f, .95f, 1f);

    private void Awake()
    {
        effectArea = GetComponent<RectTransform>();
        CreateGlowSprite();
        CreateStarSprite();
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
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - d), 1.15f);
                glowTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        glowTexture.Apply();
        glowSprite = Sprite.Create(glowTexture, new Rect(0, 0, size, size),
            Vector2.one * .5f, 100f, 0, SpriteMeshType.FullRect);
    }
    private void CreateStarSprite()
    {
        const int n = 64;
        starTexture = new Texture2D(n, n, TextureFormat.RGBA32, false);
        starTexture.filterMode = FilterMode.Bilinear;
        starTexture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float a = Mathf.Abs((x - 31.5f) / 31.5f);
            float b = Mathf.Abs((y - 31.5f) / 31.5f);
            float ray = Mathf.Max(Mathf.Exp(-a * 22f) * Mathf.Pow(1f-b, 2f), Mathf.Exp(-b * 22f) * Mathf.Pow(1f-a, 2f));
            float core = Mathf.Exp(-(a*a+b*b)*45f);
            starTexture.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(ray+core)));
        }
        starTexture.Apply();
        starSprite = Sprite.Create(starTexture,new Rect(0,0,n,n),Vector2.one*.5f,100f,0,SpriteMeshType.FullRect);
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
        int bursts = Mathf.Clamp(fireworkCount, 4, 12) * Mathf.Clamp(launchMultiplier, 2, 3);
        float w = effectArea.rect.width;
        float h = effectArea.rect.height;
        Color[] palette = { gold, pink, blue, purple, silver };
        for (int i = 0; i < bursts; i += 3)
        {
            int wave = Mathf.Min(3, bursts - i);
            for (int j = 0; j < wave; j++)
            {
                int index = i + j;
                Vector2 center = new Vector2(((j - 1) * .29f + Random.Range(-.055f, .055f)) * w,
                    Random.Range(-.02f, .34f) * h);
                Color main = type == FireworkType.PinkGold ? (index % 2 == 0 ? pink : purple) : (index % 2 == 0 ? gold : lightGold);
                if (type == FireworkType.GrandFinale) main = palette[index % palette.Length];
                StartCoroutine(LaunchAndBurst(center, type, main, j * .075f, j == 1));
            }
            yield return new WaitForSecondsRealtime(Mathf.Max(.48f, fireworkInterval * 1.6f));
        }
        yield return new WaitForSecondsRealtime(.55f + particleLifetime * 1.4f);
        // 最後は中央の一発だけ。多層の火花を同時に展開する。
        Vector2 middle = new Vector2(0f, h * .12f);
        yield return StartCoroutine(LaunchRocket(middle, lightGold));
        StartCoroutine(CreateFlash(middle, lightGold));
        float radiusScale = Mathf.Min(2.8f, Mathf.Min(w * .48f, h * .37f) / Mathf.Max(1f, explosionRadius));
        // 通常花火より大きく、画面の余白に合わせて調整。
        radiusScale = Mathf.Max(1.8f, radiusScale);
        CreateRing(middle, 120, radiusScale, 1.8f, 1.1f, 2.1f, gold);
        CreateRing(middle, 100, radiusScale * .82f, 1.65f, .8f, 1.7f, lightGold);
        CreateRing(middle, 80, radiusScale * .60f, 1.45f, .6f, 1.4f, pink);
        CreateRing(middle, 60, radiusScale * .38f, 1.3f, .5f, 1.1f, silver);
        CreateRing(middle, 36, radiusScale * .16f, 1.1f, .4f, .8f, lightGold);
        yield return new WaitForSecondsRealtime(Mathf.Max(.3f, particleLifetime * 1.8f) + .1f);
        isPlaying = false;
        Debug.Log("【花火】演出終了");
    }
    private IEnumerator LaunchAndBurst(Vector2 center, FireworkType type, Color color, float delay, bool secondary)
    {
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
        yield return StartCoroutine(LaunchRocket(center, color));
        Burst(center, type, color);
        if (secondary) StartCoroutine(SecondaryBurst(center, color));
    }

    private void Burst(Vector2 center, FireworkType type, Color main)
    {
        StartCoroutine(CreateFlash(center, main));
        float life = type == FireworkType.Willow ? 1.4f : 1f;
        float fall = type == FireworkType.Willow ? 2.5f : .8f;
        float trail = type == FireworkType.Willow ? 2.2f : 1.2f;
        int density = Mathf.Max(12, Mathf.Min(particleCount, Mathf.Clamp(particleBudget, 420, 1800) / 24));
        CreateRing(center, density, 1.2f, life, fall, trail, main);
        CreateRing(center, density / 3, .55f, .9f, .5f, .8f,
            type == FireworkType.PinkGold ? gold : lightGold);
        CreateRing(center, density / 5, 1.48f, 1.15f, .8f, 1.4f, type == FireworkType.PinkGold ? purple : silver);
    }

    private IEnumerator LaunchRocket(Vector2 target, Color color)
    {
        Image rocket = CreateImage("FireworkRocket", effectArea, 20f, color);
        Vector2 start = new Vector2(target.x * .65f, -effectArea.rect.height * .48f);
        float elapsed = 0f;
        const float duration = .38f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            rocket.rectTransform.anchoredPosition = Vector2.Lerp(start, target, 1f - (1f-t)*(1f-t));
            rocket.rectTransform.sizeDelta = new Vector2(18f, 65f * (1f-t) + 18f);
            yield return null;
        }
        Destroy(rocket.gameObject);
    }

    private IEnumerator SecondaryBurst(Vector2 center, Color color)
    {
        yield return new WaitForSecondsRealtime(.32f);
        for (int i = 0; i < 2; i++)
        {
            Vector2 p = center + Random.insideUnitCircle * explosionRadius * .65f;
            StartCoroutine(CreateFlash(p, color));
            CreateRing(p, Mathf.Max(6, particleCount / 6), .32f, .65f, .5f, .6f, lightGold);
        }
    }

    private void CreateRing(Vector2 center, int count, float radius, float life, float fall, float trail, Color color)
    {
        count = Mathf.Clamp(count, 1, 120);
        float offset = Random.Range(0f, 360f);
        count = Mathf.Min(count, Mathf.Max(0, Mathf.Clamp(particleBudget, 420, 1800) - activeParticles));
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
        activeParticles++;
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
        bool sparkle = Random.value < .32f;
        if (sparkle) core.sprite = starSprite;
        Color endColor = Color.Lerp(color, lightGold, .55f);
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
            Color hue = Color.Lerp(color, endColor, t);
            glow.color = new Color(hue.r, hue.g, hue.b, fade * flicker);
            Color hot = Color.Lerp(Color.white, hue, .72f);
            core.color = new Color(hot.r, hot.g, hot.b, fade * flicker);
            if (sparkle) core.rectTransform.localRotation = Quaternion.Euler(0,0,phase*36f+elapsed*45f);
            glow.rectTransform.sizeDelta = Vector2.one * size * glowSize * shrink;
            core.rectTransform.sizeDelta = Vector2.one * size * shrink * (sparkle ? 2.5f : .85f);
            for (int i = 0; i < count; i++)
            {
                float ratio = (i + 1f) / count;
                float past = elapsed - trailDuration * ratio;
                trails[i].enabled = past >= 0f;
                if (past < 0f) continue;
                trails[i].rectTransform.anchoredPosition = GetPosition(center, dir, distance, past / life, fall) - position;
                trails[i].rectTransform.sizeDelta = Vector2.one * size * Mathf.Lerp(1.5f, .4f, ratio) * shrink;
                trails[i].color = new Color(hue.r, hue.g, hue.b, fade * (1f - ratio * .65f));
            }
            yield return null;
        }
        activeParticles--;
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
        activeParticles = 0;
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name == "FireworkParticle" || child.name == "FireworkFlash" || child.name == "FireworkRocket") Destroy(child.gameObject);
        }
        isPlaying = false;
    }
    private void OnDestroy()
    {
        if (starSprite != null) Destroy(starSprite);
        if (starTexture != null) Destroy(starTexture);
        if (glowSprite != null) Destroy(glowSprite);
        if (glowTexture != null) Destroy(glowTexture);
    }
}
