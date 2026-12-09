using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class boom : MonoBehaviour
{
    [Header("settings")]
    public float duration = 0.5f;
    public float force = 10f;
    public float radius = 3f;
    public LayerMask affectedLayers;

    [Header("visual")]
    public Sprite[] explosionFrames;  
    public float frameRate = 30f;      
    public ParticleSystem particles;   

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        ApplyBoom();

        if (particles != null) particles.Play();

        if (explosionFrames != null && explosionFrames.Length > 0)
            StartCoroutine(Play());
        else
            StartCoroutine(FadeOut());
        Destroy(gameObject, duration);
    }

    void ApplyBoom()
    {
        var colliders = Physics2D.OverlapCircleAll(transform.position, radius, affectedLayers);
        foreach (var hit in colliders)
        {
            var rb = hit.GetComponent<Rigidbody2D>();
            if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
            {
                Vector2 dir = (rb.position - (Vector2)transform.position).normalized;
                float falloff = 1f - Mathf.Clamp01(
                    Vector2.Distance(transform.position, rb.position) / radius);
                rb.AddForce(dir * force * falloff, ForceMode2D.Impulse);
            }
        }
    }

    IEnumerator Play()
    {
        float frameTime = 1f / frameRate;
        for (int i = 0; i < explosionFrames.Length; i++)
        {
            sr.sprite = explosionFrames[i];
            yield return new WaitForSeconds(frameTime);
        }
        sr.enabled = false;
    }

    IEnumerator FadeOut()
    {
        float t = 0f;
        Color c = sr.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / duration);
            sr.color = c;
            yield return null;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
