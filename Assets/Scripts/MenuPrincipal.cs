using System.Collections;
using UnityEngine;

public class MenuPrincipal : MonoBehaviour
{
    public enum DificultadGlitchBloque2
    {
        Nivel4 = 4,
        Nivel5 = 5,
        Nivel6 = 6
    }

    [Header("Escala del Modo 2 (Niveles 4 a 6)")]
    [SerializeField] private DificultadGlitchBloque2 nivel = DificultadGlitchBloque2.Nivel4;
    [SerializeField] private bool usarEscalaPorNivel = true;

    [Header("Jugador")]
    [SerializeField] private Rigidbody2D rb2d;

    [Header("Ciclo de gravedad")]
    [SerializeField] private float intervaloEntrePulsos = 3.2f;
    [SerializeField] private float duracionPulso = 1.6f;
    [Tooltip("Multiplicador de gravityScale cuando la gravedad se vuelve más liviana.")]
    [SerializeField][Range(0.25f, 1.0f)] private float multiplicadorLiviana = 0.55f;
    [Tooltip("Multiplicador de gravityScale cuando la gravedad se vuelve más pesada.")]
    [SerializeField][Range(1.0f, 2.2f)] private float multiplicadorPesada = 1.45f;
    [SerializeField] private bool alternarLivianaYPesada = true;

    [Header("Impulso suave opcional (sin tirar al vacío)")]
    [SerializeField] private bool aplicarImpulsoVerticalSuave = false;
    [SerializeField][Range(0f, 6f)] private float impulsoVerticalSuave = 2.2f;

    private float gravedadOriginal;
    private bool gravedadGuardada;
    private bool usarPesadaSiguiente;
    private Coroutine rutina;

    private void OnValidate()
    {
        if (!usarEscalaPorNivel) return;

        switch (nivel)
        {
            case DificultadGlitchBloque2.Nivel4:
                intervaloEntrePulsos = 3.4f;
                duracionPulso = 1.5f;
                multiplicadorLiviana = 0.65f;
                multiplicadorPesada = 1.30f;
                alternarLivianaYPesada = false;
                impulsoVerticalSuave = 1.8f;
                break;

            case DificultadGlitchBloque2.Nivel5:
                intervaloEntrePulsos = 2.6f;
                duracionPulso = 1.7f;
                multiplicadorLiviana = 0.55f;
                multiplicadorPesada = 1.45f;
                alternarLivianaYPesada = true;
                impulsoVerticalSuave = 2.2f;
                break;

            case DificultadGlitchBloque2.Nivel6:
                intervaloEntrePulsos = 2.0f;
                duracionPulso = 1.9f;
                multiplicadorLiviana = 0.45f;
                multiplicadorPesada = 1.60f;
                alternarLivianaYPesada = true;
                impulsoVerticalSuave = 2.6f;
                break;
        }
    }

    private void OnEnable()
    {
        if (usarEscalaPorNivel)
        {
            OnValidate();
        }

        if (rb2d == null)
        {
            rb2d = GetComponent<Rigidbody2D>();
        }

        if (rb2d != null)
        {
            gravedadOriginal = rb2d.gravityScale;
            gravedadGuardada = true;
            rutina = StartCoroutine(CicloGravedad());
        }
    }

    private void OnDisable()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        RestaurarGravedad();
    }

    private IEnumerator CicloGravedad()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            if (rb2d == null) continue;

            float factorElegido;
            if (alternarLivianaYPesada)
            {
                factorElegido = usarPesadaSiguiente ? multiplicadorPesada : multiplicadorLiviana;
                usarPesadaSiguiente = !usarPesadaSiguiente;
            }
            else
            {
                factorElegido = multiplicadorLiviana;
            }

            rb2d.gravityScale = gravedadOriginal * factorElegido;

            if (aplicarImpulsoVerticalSuave && impulsoVerticalSuave > 0f)
            {
                float nuevoVy = Mathf.Max(rb2d.linearVelocity.y, impulsoVerticalSuave);
                rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, nuevoVy);
            }

            yield return new WaitForSeconds(duracionPulso);

            RestaurarGravedad();
        }
    }

    private void RestaurarGravedad()
    {
        if (rb2d != null && gravedadGuardada)
        {
            rb2d.gravityScale = gravedadOriginal;
        }
    }
}