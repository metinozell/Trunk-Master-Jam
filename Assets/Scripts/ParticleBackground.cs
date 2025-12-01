using UnityEngine;
using UnityEngine.UI;

public class ParticleBackground : MonoBehaviour
{
    [Header("Particle Settings")]
    public GameObject particlePrefab;
    public int particleCount = 20;
    public Vector2 spawnArea = new Vector2(1080, 1920);
    
    [Header("Particle Colors")]
    public Color[] particleColors = {
        new Color(1f, 0.42f, 0.62f),
        new Color(1f, 0.84f, 0f),
        new Color(0.31f, 0.76f, 0.97f),
        new Color(0.3f, 0.69f, 0.31f)
    };
    
    void Start()
    {
        if (particlePrefab == null)
        {
            particlePrefab = CreateParticlePrefab();
        }
        
        for (int i = 0; i < particleCount; i++)
        {
            CreateParticle();
        }
    }
    
    GameObject CreateParticlePrefab()
    {
        GameObject prefab = new GameObject("Particle");
        Image img = prefab.AddComponent<Image>();
        img.color = Color.white;
        
        RectTransform rt = prefab.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(10, 10);
        
        return prefab;
    }
    
    void CreateParticle()
    {
        GameObject particle = Instantiate(particlePrefab, transform);
        RectTransform rt = particle.GetComponent<RectTransform>();
        
        float x = Random.Range(-spawnArea.x / 2, spawnArea.x / 2);
        float y = Random.Range(-spawnArea.y / 2, spawnArea.y / 2);
        rt.localPosition = new Vector3(x, y, 0);
        
        float size = Random.Range(5f, 15f);
        rt.sizeDelta = new Vector2(size, size);
        
        Image img = particle.GetComponent<Image>();
        img.color = particleColors[Random.Range(0, particleColors.Length)];
        
        FloatingParticle floater = particle.AddComponent<FloatingParticle>();
        floater.speed = Random.Range(10f, 30f);
        floater.amplitude = Random.Range(10f, 30f);
        floater.spawnArea = spawnArea;
    }
}

public class FloatingParticle : MonoBehaviour
{
    public float speed = 20f;
    public float amplitude = 20f;
    public Vector2 spawnArea = new Vector2(1080, 1920);
    
    private RectTransform rectTransform;
    private float randomOffset;
    
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        randomOffset = Random.Range(0f, 100f);
    }
    
    void Update()
    {
        rectTransform.localPosition += Vector3.up * speed * Time.deltaTime;
        
        float x = Mathf.Sin((Time.time + randomOffset) * 2f) * amplitude;
        Vector3 pos = rectTransform.localPosition;
        pos.x = x;
        rectTransform.localPosition = pos;
        
        if (rectTransform.localPosition.y > spawnArea.y / 2 + 100)
        {
            float newX = Random.Range(-spawnArea.x / 2, spawnArea.x / 2);
            rectTransform.localPosition = new Vector3(newX, -spawnArea.y / 2 - 100, 0);
        }
    }
}