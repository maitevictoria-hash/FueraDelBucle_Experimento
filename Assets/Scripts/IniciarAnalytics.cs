using System;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UnityConsent;

public class IniciarAnalytics : MonoBehaviour
{
    async void Start()
    {
        try
        {
            // [CAMBIO] Consentimiento antes de inicializar para evitar que el primer lote quede bloqueado
            EstablecerConsentimiento(true);

            // 1. Inicializa el SDK de Unity Services
            if (UnityServices.State == ServicesInitializationState.Uninitialized)
            {
                await UnityServices.InitializeAsync();
            }

            Debug.Log("[Analytics] Inicializado y consentimiento otorgado correctamente.");

            // 2. Libera la cola de eventos que se dispararon antes de estar listo
            Eventos.NotificarServiciosListos();

            // [CAMBIO] Fuerza el despacho inmediato del lote inicial
            //AnalyticsService.Instance.Flush();
        }
        catch (Exception e)
        {
            Debug.LogError($"[Analytics] Error al inicializar: {e.Message}");
        }
    }

    public void EstablecerConsentimiento(bool tieneConsentimiento)
    {
        ConsentState estadoConsentimiento = new ConsentState
        {
            AnalyticsIntent = tieneConsentimiento ? ConsentStatus.Granted : ConsentStatus.Denied,
            AdsIntent = ConsentStatus.Denied
        };

        EndUserConsent.SetConsentState(estadoConsentimiento);
    }
}