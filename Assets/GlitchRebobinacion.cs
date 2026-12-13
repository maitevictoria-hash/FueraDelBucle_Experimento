using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GlitchRebobinacion : MonoBehaviour
{
    private struct PuntoHistorial
    {
        public float tiempo;
        public Vector3 posicion;
        public Vector3 escala;
    }

    [Header("Jugador")]
    [SerializeField] private Transform objetivoJugador;

    [Header("Ciclo de rebobinado (garantiza avance)")]
    [Tooltip("Segundos de avance normal antes de cada rebobinado. Debe ser mayor a Segundos A Rebobinar.")]
    [SerializeField] private float intervaloEntrePulsos = 5.5f;
    [Tooltip("Cuántos segundos hacia atrás en tu recorrido te devuelve (ej: 1.5s te deja 4s de avance neto).")]
    [SerializeField] private float segundosARebobinar = 1.5f;
    [Tooltip("Cuánto dura la animación visual de rebobinado hacia atrás.")]
    [SerializeField] private float duracionAnimacionRebobinado = 0.45f;

    [Header("Protección anti-bucle")]
    [Tooltip("Distancia mínima que tenés que haber avanzado respecto al último rebobinado para que vuelva a activarse.")]
    [SerializeField] private float avanceMinimoRequerido = 1.8f;
    [Tooltip("Si está tildado, borra el historial viejo después de cada rebobinado para nunca volver dos veces al mismo punto.")]
    [SerializeField] private bool limpiarHistorialTrasRebobinar = true;

    [Header("Aviso visual opcional")]
    [SerializeField] private SpriteRenderer spriteJugador;
    [SerializeField] private Color colorEnRebobinado = new Color(0.75f, 0.3f, 1f, 1f);
    [SerializeField] private GameObject indicadorVisualGlitch;

    private Rigidbody2D rb2d;
    private Color colorOriginal;
    private Coroutine cicloRoutine;
    private readonly List<PuntoHistorial> historial = new List<PuntoHistorial>();
    private Vector3 ultimaPosicionRebobinada;
    private bool tieneUltimaPosicionRebobinada;
    private bool rebobinando;

    private void OnValidate()
    {
        if (segundosARebobinar < 0.3f) segundosARebobinar = 0.3f;
        if (intervaloEntrePulsos <= segundosARebobinar + 1.0f)
        {
            intervaloEntrePulsos = segundosARebobinar + 1.5f;
        }
    }

    private void OnEnable()
    {
        OnValidate();
        historial.Clear();
        tieneUltimaPosicionRebobinada = false;

        if (objetivoJugador != null)
        {
            rb2d = objetivoJugador.GetComponent<Rigidbody2D>();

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
            cicloRoutine = StartCoroutine(CicloDeRebobinado());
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

    private void FixedUpdate()
    {
        if (rebobinando || objetivoJugador == null) return;

        historial.Add(new PuntoHistorial
        {
            tiempo = Time.time,
            posicion = objetivoJugador.position,
            escala = objetivoJugador.localScale
        });

        float limiteTiempo = Time.time - (segundosARebobinar + 2.0f);
        while (historial.Count > 0 && historial[0].tiempo < limiteTiempo)
        {
            historial.RemoveAt(0);
        }
    }

    private IEnumerator CicloDeRebobinado()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervaloEntrePulsos);

            if (objetivoJugador == null || historial.Count < 2) continue;

            if (tieneUltimaPosicionRebobinada)
            {
                float distanciaDesdeUltimoRebobinado = Vector2.Distance(objetivoJugador.position, ultimaPosicionRebobinada);
                if (distanciaDesdeUltimoRebobinado < avanceMinimoRequerido)
                {
                    continue;
                }
            }

            yield return StartCoroutine(EjecutarRebobinadoSuave());
        }
    }

    private IEnumerator EjecutarRebobinadoSuave()
    {
        rebobinando = true;
        ActivarAvisoVisual(true);

        float tiempoObjetivo = Time.time - segundosARebobinar;
        int indiceDestino = 0;

        for (int i = historial.Count - 1; i >= 0; i--)
        {
            if (historial[i].tiempo <= tiempoObjetivo)
            {
                indiceDestino = i;
                break;
            }
        }

        List<PuntoHistorial> tramoARebobinar = new List<PuntoHistorial>();
        for (int i = historial.Count - 1; i >= indiceDestino; i--)
        {
            tramoARebobinar.Add(historial[i]);
        }

        RigidbodyType2D tipoOriginal = RigidbodyType2D.Dynamic;
        if (rb2d != null)
        {
            tipoOriginal = rb2d.bodyType;
            rb2d.linearVelocity = Vector2.zero;
            rb2d.bodyType = RigidbodyType2D.Kinematic;
        }

        if (tramoARebobinar.Count > 1 && duracionAnimacionRebobinado > 0.05f)
        {
            float pasoTiempo = duracionAnimacionRebobinado / tramoARebobinar.Count;
            for (int i = 0; i < tramoARebobinar.Count; i++)
            {
                if (objetivoJugador == null) break;
                objetivoJugador.position = tramoARebobinar[i].posicion;
                objetivoJugador.localScale = tramoARebobinar[i].escala;
                yield return new WaitForSeconds(pasoTiempo);
            }
        }
        else if (tramoARebobinar.Count > 0 && objetivoJugador != null)
        {
            PuntoHistorial destino = tramoARebobinar[tramoARebobinar.Count - 1];
            objetivoJugador.position = destino.posicion;
            objetivoJugador.localScale = destino.escala;
        }

        if (rb2d != null)
        {
            rb2d.bodyType = tipoOriginal;
            rb2d.linearVelocity = Vector2.zero;
        }

        if (objetivoJugador != null)
        {
            ultimaPosicionRebobinada = objetivoJugador.position;
            tieneUltimaPosicionRebobinada = true;
        }

        if (limpiarHistorialTrasRebobinar)
        {
            historial.Clear();
        }

        RestaurarEstadoNormal();
        rebobinando = false;
    }

    private void ActivarAvisoVisual(bool activo)
    {
        if (spriteJugador != null)
        {
            spriteJugador.color = activo ? colorEnRebobinado : colorOriginal;
        }

        if (indicadorVisualGlitch != null)
        {
            indicadorVisualGlitch.SetActive(activo);
        }
    }

    private void RestaurarEstadoNormal()
    {
        ActivarAvisoVisual(false);
    }
}