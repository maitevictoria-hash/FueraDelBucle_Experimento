using System.Collections;
using UnityEngine;

public class GlitchPhase : MonoBehaviour
{
    public enum NivelGlitchBloque1
    {
        Nivel1_Suave = 1,
        Nivel2_Medio = 2,
        Nivel3_Intenso = 3
    }

    [Header("Progresión en Niveles 1 a 3")]
    [SerializeField] private NivelGlitchBloque1 nivelActual = NivelGlitchBloque1.Nivel1_Suave;
    [Tooltip("Si está tildado, escala automáticamente la frecuencia y los cambios de dirección del 1 al 3.")]
    [SerializeField] private bool usarEscalaPorNivel = true;

    [Header("Jugador")]
    [SerializeField] private Transform objetivoJugador;

    [Header("Ciclo de pulsos (cambio de dirección)")]
    [SerializeField] private float intervaloEntrePulsos = 5.0f;
    [SerializeField] private float duracionPulso = 1.0f;
    [Tooltip("Cuántas veces alterna la dirección durante un mismo pulso (1 = un cambio, 2+ = va y viene).")]
    [SerializeField] private int cambiosDireccionPorPulso = 1;
    [SerializeField] private bool invertirDireccionHorizontal = true;

    [Header("Aviso visual opcional (sin mover posición)")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorEnPulso = new Color(1f, 0.45f, 0.85f, 1f);
    [SerializeField] private GameObject indicadorVisualGlitch;

    private Vector3 escalaOriginal;
    private Color colorOriginal;
    private Coroutine cicloRoutine;
    private bool enPulso;
    private bool invertidoActualmente;

    private void OnValidate()
    {
        if (cambiosDireccionPorPulso < 1)
        {
            cambiosDireccionPorPulso = 1;
        }

        if (!usarEscalaPorNivel) return;

        switch (nivelActual)
        {
            case NivelGlitchBloque1.Nivel1_Suave:
                intervaloEntrePulsos = 5.0f;
                duracionPulso = 0.9f;
                cambiosDireccionPorPulso = 1;
                break;

            case NivelGlitchBloque1.Nivel2_Medio:
                intervaloEntrePulsos = 3.8f;
                duracionPulso = 1.2f;
                cambiosDireccionPorPulso = 2;
                break;

            case NivelGlitchBloque1.Nivel3_Intenso:
                intervaloEntrePulsos = 2.6f;
                duracionPulso = 1.5f;
                cambiosDireccionPorPulso = 3;
                break;
        }
    }

    private void OnEnable()
    {
        if (usarEscalaPorNivel)
        {
            OnValidate();
        }

        if (objetivoJugador != null)
        {
            escalaOriginal = objetivoJugador.localScale;

            if (spriteJugador == null)
            {
                spriteJugador = objetivoJugador.GetComponentInChildren<SpriteRenderer>();
            }
        }

        if (spriteJugador != null)
        {
            colorOriginal = spriteJugador.color;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(false);
        }

        if (objetivoJugador != null)
        {
            cicloRoutine = StartCoroutine(CicloDePulsos());
        }
    }

    private void OnDisable()
    {
        if (cicloRoutine != null)
        {
            StopCoroutine(cicloRoutine);
            cicloRoutine = null;
        }

        RestaurarEstadoNormal();
    }

    private IEnumerator CicloDePulsos()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            enPulso = true;
            ActivarAvisoVisual(true);

            int totalCambios = Mathf.Max(1, cambiosDireccionPorPulso);
            float paso = duracionPulso / totalCambios;

            for (int i = 0; i < totalCambios; i++)
            {
                invertidoActualmente = !invertidoActualmente;
                yield return new WaitForSeconds(paso);
            }

            RestaurarEstadoNormal();
            enPulso = false;
        }
    }

    private void FixedUpdate()
    {
        if (!enPulso || !invertirDireccionHorizontal || objetivoJugador == null) return;

        Vector3 escalaActual = objetivoJugador.localScale;
        float signoBase = escalaOriginal.x >= 0f ? 1f : -1f;
        float signoFinal = invertidoActualmente ? -signoBase : signoBase;

        escalaActual.x = Mathf.Abs(escalaActual.x) * signoFinal;
        objetivoJugador.localScale = escalaActual;
    }

    private void ActivarAvisoVisual(bool activo)
    {
        if (spriteJugador != null)
        {
            spriteJugador.color = activo ? colorEnPulso : colorOriginal;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(activo);
        }
    }

    private void RestaurarEstadoNormal()
    {
        invertidoActualmente = false;
        ActivarAvisoVisual(false);

        if (objetivoJugador != null)
        {
            objetivoJugador.localScale = escalaOriginal;
        }
    }
}