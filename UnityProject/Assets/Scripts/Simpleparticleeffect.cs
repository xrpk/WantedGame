using UnityEngine;

public class SimpleParticleEffect : MonoBehaviour
{
    public Color particleColor = Color.green;
    public int particleCount = 20;
    public float particleSpeed = 200f;
    public float particleLifetime = 1f;
    public float particleSize = 10f;

    void Start()
    {
        CreateParticles();
        Destroy(gameObject, particleLifetime + 0.5f);
    }

    void CreateParticles()
    {
        for (int i = 0; i < particleCount; i++)
        {
            GameObject particle = new GameObject("Particle");
            particle.transform.SetParent(transform);
            particle.transform.position = transform.position;

            // Add Image component for visual
            UnityEngine.UI.Image image = particle.AddComponent<UnityEngine.UI.Image>();
            image.color = particleColor;
            
            RectTransform rt = particle.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(particleSize, particleSize);

            // Add particle behavior
            ParticleBehavior behavior = particle.AddComponent<ParticleBehavior>();
            behavior.Initialize(particleSpeed, particleLifetime);
        }
    }
}

public class ParticleBehavior : MonoBehaviour
{
    private Vector2 velocity;
    private float lifetime;
    private float elapsed = 0f;
    private UnityEngine.UI.Image image;
    private RectTransform rectTransform;

    public void Initialize(float speed, float life)
    {
        lifetime = life;
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
        
        image = GetComponent<UnityEngine.UI.Image>();
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        
        // Move particle
        rectTransform.anchoredPosition += velocity * Time.deltaTime;
        
        // Slow down over time
        velocity *= 0.95f;
        
        // Fade out
        if (image != null)
        {
            Color color = image.color;
            color.a = 1f - (elapsed / lifetime);
            image.color = color;
        }

        // Destroy when lifetime expired
        if (elapsed >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}