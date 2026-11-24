using UnityEngine;

public class LimitesPantalla : MonoBehaviour
{
    private Camera camaraPrincipal;
    private float mitadAnchoSprite;
    private float mitadAltoSprite;

    void Start()
    {
        camaraPrincipal = Camera.main;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            mitadAnchoSprite = sr.bounds.extents.x;
            mitadAltoSprite = sr.bounds.extents.y;
        }
    }

    void LateUpdate()
    {
        if (camaraPrincipal == null) return;

        Vector3 min = camaraPrincipal.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 max = camaraPrincipal.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, min.x + mitadAnchoSprite, max.x - mitadAnchoSprite);
        pos.y = Mathf.Clamp(pos.y, min.y + mitadAltoSprite, max.y - mitadAltoSprite);
        transform.position = pos;
    }
}