using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModoPrimero : MonoBehaviour
{
    [Header("Objetivo a rebobinar")]
    [SerializeField] private Transform objetivoJugador;

    [Header("Tiempos del rebobinado")]
    [Tooltip("Cada cuántos segundos ocurre el salto/rebobinado.")]
    [SerializeField] private float intervaloRebobinado = 4.5f;
    [Tooltip("Cuántos segundos hacia atrás en el historial salta.")]
    [SerializeField] private float segundosAtras = 2.0f;
    [Tooltip("Cada cuánto se guarda una muestra de posición.")]
    [SerializeField] private float pasoMuestreo = 0.1f;

    [Header("Opcional: efecto visual al rebobinar")]
    [SerializeField] private GameObject[] activarAlRebobinar;
    [SerializeField] private float duracionEfecto = 0.25f;

    private struct MuestraPosicion
    {
        public float tiempo;
        public Vector3 posicion;
    }

    private readonly List<MuestraPosicion> historial = new List<MuestraPosicion>();
    private float temporizadorMuestreo;
    private float temporizadorRebobinado;

    private void Start()
    {
        if (objetivoJugador != null)
        {
            RegistrarMuestra();
        }
    }

    private void Update()
    {
        if (objetivoJugador == null) return;

        temporizadorMuestreo += Time.deltaTime;
        if (temporizadorMuestreo >= pasoMuestreo)
        {
            temporizadorMuestreo = 0f;
            RegistrarMuestra();
        }

        temporizadorRebobinado += Time.deltaTime;
        if (temporizadorRebobinado >= intervaloRebobinado)
        {
            temporizadorRebobinado = 0f;
            RebobinarPosicion();
        }
    }

    private void RegistrarMuestra()
    {
        historial.Add(new MuestraPosicion
        {
            tiempo = Time.time,
            posicion = objetivoJugador.position
        });

        float limiteAntiguedad = Time.time - Mathf.Max(segundosAtras + 1f, 3f);
        historial.RemoveAll(m => m.tiempo < limiteAntiguedad);
    }

    private void RebobinarPosicion()
    {
        if (historial.Count == 0) return;

        float tiempoObjetivo = Time.time - segundosAtras;
        MuestraPosicion elegida = historial[0];

        for (int i = 0; i < historial.Count; i++)
        {
            if (historial[i].tiempo <= tiempoObjetivo)
            {
                elegida = historial[i];
            }
            else
            {
                break;
            }
        }

        // Si el jugador estuvo quieto en el mismo lugar, buscamos la muestra más lejana disponible
        if (Vector3.Distance(objetivoJugador.position, elegida.posicion) < 0.1f)
        {
            float mayorDistancia = 0f;
            for (int i = 0; i < historial.Count; i++)
            {
                float dist = Vector3.Distance(objetivoJugador.position, historial[i].posicion);
                if (dist > mayorDistancia)
                {
                    mayorDistancia = dist;
                    elegida = historial[i];
                }
            }
        }

        objetivoJugador.position = elegida.posicion;

        Rigidbody rb = objetivoJugador.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
        }

        Rigidbody2D rb2d = objetivoJugador.GetComponent<Rigidbody2D>();
        if (rb2d != null && rb2d.bodyType == RigidbodyType2D.Dynamic)
        {
            rb2d.linearVelocity = Vector2.zero;
        }

        if (activarAlRebobinar != null && activarAlRebobinar.Length > 0)
        {
            StartCoroutine(MostrarEfectoBreve());
        }
    }

    private IEnumerator MostrarEfectoBreve()
    {
        foreach (GameObject go in activarAlRebobinar)
        {
            if (go != null) go.SetActive(true);
        }

        yield return new WaitForSeconds(duracionEfecto);

        foreach (GameObject go in activarAlRebobinar)
        {
            if (go != null) go.SetActive(false);
        }
    }
}