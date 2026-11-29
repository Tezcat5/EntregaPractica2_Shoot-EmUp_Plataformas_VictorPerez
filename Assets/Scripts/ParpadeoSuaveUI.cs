using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ParpadeoSuaveUI : MonoBehaviour
{
    [Header("Parpadeo progresivo")]
    public float velocidad = 2.5f;
    [Range(0f, 1f)] public float alfaMinimo = 0.1f;
    [Range(0f, 1f)] public float alfaMaximo = 1f;

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        // Va de 0 a 1 de forma continua y suave
        float t = (Mathf.Sin(Time.time * velocidad) + 1f) * 0.5f;
        canvasGroup.alpha = Mathf.Lerp(alfaMinimo, alfaMaximo, t);
    }
}