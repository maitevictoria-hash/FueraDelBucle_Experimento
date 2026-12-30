using System;
using System.Collections.Generic;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using AnalyticsEvent = Unity.Services.Analytics.Event;

public class Eventos : MonoBehaviour
{
    public static Eventos Singleton;

    private static readonly Queue<AnalyticsEvent> colaEventos = new Queue<AnalyticsEvent>();
    private static bool recoleccionIniciada = false;

    public static bool ModoGlitchActivo { get; private set; }

    private void Awake()
    {
        if (Singleton == null)
        {
            Singleton = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void SetModoGlitch(bool activo)
    {
        ModoGlitchActivo = activo;
    }

    public static void NotificarServiciosListos()
    {
        recoleccionIniciada = true;

        while (colaEventos.Count > 0)
        {
            try
            {
                AnalyticsEvent eventoEncolado = colaEventos.Dequeue(); // [CAMBIO] Guardamos referencia para loguear qué se vacía
                AnalyticsService.Instance.RecordEvent(eventoEncolado);
                Debug.Log($"[Analytics] Evento encolado enviado: {eventoEncolado.GetType().Name}"); // [CAMBIO] Diagnóstico de cola
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Analytics] No se pudo enviar un evento encolado: {e.Message}");
            }
        }

        // [CAMBIO] Forzamos el envío del lote al terminar de vaciar la cola
        try
        {
            AnalyticsService.Instance.Flush();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[Analytics] No se pudo hacer Flush al vaciar cola: {e.Message}");
        }
    }

    #region Clases de Eventos Personalizados (Original)

    public class LevelStartEvent : AnalyticsEvent
    {
        public LevelStartEvent() : base("LevelStart") { }
        public int level { set { SetParameter("level", value); } }
        public bool music { set { SetParameter("music", value); } }
        public bool sound { set { SetParameter("sound", value); } }
    }

    public class LevelCompleteEvent : AnalyticsEvent
    {
        public LevelCompleteEvent() : base("LevelComplete") { }
        public int level { set { SetParameter("level", value); } }
        public int time { set { SetParameter("time", value); } }
        public int phaseAvoid { set { SetParameter("phaseAvoid", value); } }
        public int dash { set { SetParameter("dash", value); } }
        public float pushRpt { set { SetParameter("pushRpt", value); } }
        public float killRpt { set { SetParameter("killRpt", value); } }
        public bool music { set { SetParameter("music", value); } }
        public bool sound { set { SetParameter("sound", value); } }
    }

    public class GameOverEvent : AnalyticsEvent
    {
        public GameOverEvent() : base("GameOver") { }
        public int level { set { SetParameter("level", value); } }
        public int time { set { SetParameter("time", value); } }
        public int phaseAvoid { set { SetParameter("phaseAvoid", value); } }
        public int cordX { set { SetParameter("cordX", value); } }
        public int cordY { set { SetParameter("cordY", value); } }
        public string killer { set { SetParameter("killer", value); } }
        public float pushRpt { set { SetParameter("pushRpt", value); } }
        public float killRpt { set { SetParameter("killRpt", value); } }
        public bool music { set { SetParameter("music", value); } }
        public bool sound { set { SetParameter("sound", value); } }
    }

    public class RateEvent : AnalyticsEvent
    {
        public RateEvent() : base("Rate") { }
        public int lore { set { SetParameter("lore", value); } }
        public int art { set { SetParameter("art", value); } }
        public int fun { set { SetParameter("fun", value); } }
    }

    #endregion

    #region Clases de Eventos Personalizados (Glitch)

    public class GlitchModeStartEvent : AnalyticsEvent
    {
        public GlitchModeStartEvent() : base("GlitchModeStart") { }
        public int level { set { SetParameter("level", value); } }
        public bool music { set { SetParameter("music", value); } }
        public bool sound { set { SetParameter("sound", value); } }
    }

    public class GlitchLevelStartEvent : AnalyticsEvent
    {
        public GlitchLevelStartEvent() : base("GlitchLevelStart") { }
        public int level { set { SetParameter("level", value); } }
        public bool music { set { SetParameter("music", value); } }
        public bool sound { set { SetParameter("sound", value); } }
    }

    public class GlitchLevelCompleteEvent : AnalyticsEvent
    {
        public GlitchLevelCompleteEvent() : base("GlitchLevelComplete") { }
        public int level { set { SetParameter("level", value); } }
        public int time { set { SetParameter("time", value); } }
        public int phaseAvoid { set { SetParameter("phaseAvoid", value); } }
        public int dash { set { SetParameter("dash", value); } }
        public float pushRpt { set { SetParameter("pushRpt", value); } }
        public float killRpt { set { SetParameter("killRpt", value); } }
        public bool music { set { SetParameter("music", value); } }
        public bool sound { set { SetParameter("sound", value); } }
    }

    public class GlitchGameOverEvent : AnalyticsEvent
    {
        public GlitchGameOverEvent() : base("GlitchGameOver") { }
        public int level { set { SetParameter("level", value); } }
        public int time { set { SetParameter("time", value); } }
        public int phaseAvoid { set { SetParameter("phaseAvoid", value); } }
        public int cordX { set { SetParameter("cordX", value); } }
        public int cordY { set { SetParameter("cordY", value); } }
        public string killer { set { SetParameter("killer", value); } }
        public float pushRpt { set { SetParameter("pushRpt", value); } }
        public float killRpt { set { SetParameter("killRpt", value); } }
        public bool music { set { SetParameter("music", value); } }
        public bool sound { set { SetParameter("sound", value); } }
    }

    #endregion

    #region Constantes

    public const string KillerVacio = "vacio";
    public const string KillerPatch = "patch";
    public const string KillerRepeater1 = "rpt1";
    public const string KillerRepeater2 = "rpt2";
    public const string KillerSentinel1 = "sen1";
    public const string KillerSentinel2 = "sen2";
    public const int SinNivel = 0;

    #endregion

    #region Variables y Contadores Estáticos

    private static int repeatersDelNivel;
    private static int repeatersEmpujados;
    private static int repeatersPisados;
    private static int dashesDelNivel;
    private static int evitadosConPhase;
    private static string ultimoKiller = "enemigo";

    #endregion

    #region Métodos de Utilidad

    public static int NivelActual() => NivelDeEscena(SceneManager.GetActiveScene().name);

    public static int NivelDeEscena(string nombreEscena) => NivelDeEscena(nombreEscena, out _);

    public static int NivelDeEscena(string nombreEscena, out bool esGlitch)
    {
        esGlitch = false;
        if (string.IsNullOrEmpty(nombreEscena)) return SinNivel;

        string limpio = nombreEscena.Trim();

        if (limpio.StartsWith("Glitch", StringComparison.OrdinalIgnoreCase))
        {
            esGlitch = true;
            string resto = limpio.Substring("Glitch".Length).Trim();
            if (int.TryParse(resto, out int nGlitch) && nGlitch >= 1 && nGlitch <= 10)
                return nGlitch;
            return SinNivel;
        }

        if (limpio.StartsWith("Nivel", StringComparison.OrdinalIgnoreCase))
        {
            string resto = limpio.Substring("Nivel".Length).Trim();
            if (int.TryParse(resto, out int nNormal) && nNormal >= 1 && nNormal <= 10)
                return nNormal;
        }

        return SinNivel;
    }

    private static bool EsEscenaGlitchActual()
    {
        string nombre = SceneManager.GetActiveScene().name;
        return !string.IsNullOrEmpty(nombre) &&
               nombre.Trim().StartsWith("Glitch", StringComparison.OrdinalIgnoreCase);
    }

    public static bool MusicaSonando() => Volumen.Musica > 0f;
    public static bool EfectosSonando() => Volumen.Efectos > 0f;
    private static string Booleano(bool valor) => valor ? "true" : "false";
    public static int TiempoDelNivel() => Mathf.RoundToInt(Time.timeSinceLevelLoad);
    public static int ColumnaDeMuerte(float x) => Mathf.Clamp(Mathf.RoundToInt(x / 30f), 0, 30);
    public static int FilaDeMuerte(float y) => Mathf.Clamp(Mathf.RoundToInt(y / 10f), 0, 10);

    #endregion

    #region Control de Métricas

    public static string killerEnemigo() => ultimoKiller;
    public static void SetKiller(string killer) => ultimoKiller = killer;
    public static void ContarRepeater() => repeatersDelNivel++;

    public static void ContarRepeaterEmpujado()
    {
        repeatersEmpujados++;
        Debug.Log($"[Analytics] Repeater al vacio | {repeatersEmpujados}/{repeatersDelNivel}");
    }

    public static float PorcentajeEmpujados() => repeatersDelNivel <= 0 ? 0f : Mathf.Clamp01((float)repeatersEmpujados / repeatersDelNivel);

    public static void ContarRepeaterPisado()
    {
        repeatersPisados++;
        Debug.Log($"[Analytics] Repeater pisado | {repeatersPisados}/{repeatersDelNivel}");
    }

    public static float PorcentajePisados() => repeatersDelNivel <= 0 ? 0f : Mathf.Clamp01((float)repeatersPisados / repeatersDelNivel);

    public static void ContarDash() => dashesDelNivel++;

    public static void ContarPhaseEvito()
    {
        evitadosConPhase++;
        Debug.Log($"[Analytics] Phase evito dano | phaseAvoid={evitadosConPhase}");
    }

    public static int DashesDelNivel() => dashesDelNivel;
    public static int PhaseAvoid() => evitadosConPhase;

    private static void ReiniciarContadores()
    {
        repeatersDelNivel = 0;
        repeatersEmpujados = 0;
        repeatersPisados = 0;
        dashesDelNivel = 0;
        evitadosConPhase = 0;
    }

    #endregion

    #region Envío Seguro de Eventos

    private static void Enviar(AnalyticsEvent evento)
    {
        if (UnityServices.State != ServicesInitializationState.Initialized || !recoleccionIniciada)
        {
            colaEventos.Enqueue(evento);
            Debug.Log($"[Analytics] Encolado (servicios no listos): {evento.GetType().Name}"); // [CAMBIO] Diagnóstico de cola
            return;
        }

        try
        {
            AnalyticsService.Instance.RecordEvent(evento);
            Debug.Log($"[Analytics] RecordEvent directo: {evento.GetType().Name}"); // [CAMBIO] Confirma envío directo
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[Analytics] No se pudo enviar el evento: {e.Message}");
        }
    }

    public static void LogGlitchModeStart(int level = 0)
    {
        GlitchModeStartEvent ev = new GlitchModeStartEvent
        {
            level = level,
            music = MusicaSonando(),
            sound = EfectosSonando()
        };
        Debug.Log($"[Analytics] GlitchModeStart | level={level}");
        Enviar(ev);
    }

    public static void LogLevelStart(int level)
    {
        if (level == SinNivel) return;
        ReiniciarContadores();

        bool usarGlitch = ModoGlitchActivo || EsEscenaGlitchActual();
        SetModoGlitch(usarGlitch);

        if (usarGlitch)
        {
            Enviar(new GlitchLevelStartEvent { level = level, music = MusicaSonando(), sound = EfectosSonando() });
            Debug.Log($"[Analytics] GlitchLevelStart | level={level} | escena={SceneManager.GetActiveScene().name}");
        }
        else
        {
            Enviar(new LevelStartEvent { level = level, music = MusicaSonando(), sound = EfectosSonando() });
            Debug.Log($"[Analytics] LevelStart | level={level} | escena={SceneManager.GetActiveScene().name}");
        }
    }

    public static void LogLevelComplete(int level)
    {
        if (level == SinNivel) return;

        bool usarGlitch = ModoGlitchActivo || EsEscenaGlitchActual();
        SetModoGlitch(usarGlitch);

        if (usarGlitch)
        {
            Enviar(new GlitchLevelCompleteEvent
            {
                level = level,
                time = TiempoDelNivel(),
                phaseAvoid = PhaseAvoid(),
                dash = DashesDelNivel(),
                pushRpt = PorcentajeEmpujados(),
                killRpt = PorcentajePisados(),
                music = MusicaSonando(),
                sound = EfectosSonando()
            });
            Debug.Log($"[Analytics] GlitchLevelComplete | level={level} | escena={SceneManager.GetActiveScene().name}");
        }
        else
        {
            Enviar(new LevelCompleteEvent
            {
                level = level,
                time = TiempoDelNivel(),
                phaseAvoid = PhaseAvoid(),
                dash = DashesDelNivel(),
                pushRpt = PorcentajeEmpujados(),
                killRpt = PorcentajePisados(),
                music = MusicaSonando(),
                sound = EfectosSonando()
            });
            Debug.Log($"[Analytics] LevelComplete | level={level} | escena={SceneManager.GetActiveScene().name}");
        }
    }

    public static void LogGameOver(int level, float xJugador, string killer = "enemigo")
    {
        LogGameOver(level, xJugador, 0f, killer);
    }

    public static void LogGameOver(int level, float xJugador, float yJugador, string killer)
    {
        if (level == SinNivel) return;

        bool usarGlitch = ModoGlitchActivo || EsEscenaGlitchActual();
        SetModoGlitch(usarGlitch);

        if (usarGlitch)
        {
            Enviar(new GlitchGameOverEvent
            {
                level = level,
                time = TiempoDelNivel(),
                phaseAvoid = PhaseAvoid(),
                cordX = ColumnaDeMuerte(xJugador),
                cordY = FilaDeMuerte(yJugador),
                killer = killer,
                pushRpt = PorcentajeEmpujados(),
                killRpt = PorcentajePisados(),
                music = MusicaSonando(),
                sound = EfectosSonando()
            });
            Debug.Log($"[Analytics] GlitchGameOver | level={level} | killer={killer} | escena={SceneManager.GetActiveScene().name}");
        }
        else
        {
            Enviar(new GameOverEvent
            {
                level = level,
                time = TiempoDelNivel(),
                phaseAvoid = PhaseAvoid(),
                cordX = ColumnaDeMuerte(xJugador),
                cordY = FilaDeMuerte(yJugador),
                killer = killer,
                pushRpt = PorcentajeEmpujados(),
                killRpt = PorcentajePisados(),
                music = MusicaSonando(),
                sound = EfectosSonando()
            });
            Debug.Log($"[Analytics] GameOver | level={level} | killer={killer} | escena={SceneManager.GetActiveScene().name}");
        }
    }

    public static void LogRate(int lore, int art, int fun)
    {
        Enviar(new RateEvent { lore = lore, art = art, fun = fun });
    }

    #endregion

    #region Suscripción a Escenas

    private void OnEnable() => SceneManager.sceneLoaded += AlCargarEscena;
    private void OnDisable() => SceneManager.sceneLoaded -= AlCargarEscena;

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Single) return;

        int nivel = NivelDeEscena(escena.name, out bool esGlitch);
        if (nivel == SinNivel)
        {
            SetModoGlitch(false);
            return;
        }

        SetModoGlitch(esGlitch);
        LogLevelStart(nivel);
    }

    #endregion
}