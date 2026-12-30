using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [Header("Número de este nivel (1-10)")]
    public int numeroNivel;

    // [NUEVO] Opcional: forzar modo Glitch si el nombre de la escena no empieza con "Glitch"
    [Header("Opcional: forzar modo Glitch (si no, detecta por nombre de escena)")]
    public bool forzarModoGlitch = false;
    public string prefijoGlitch = "Glitch_";

    public void CompletarNivel()
    {
        // [NUEVO] Detecta si es nivel Glitch por nombre de escena o por el toggle del Inspector
        bool esGlitch = forzarModoGlitch || SceneManager.GetActiveScene().name.StartsWith("Glitch");

        // [NUEVO] Guarda el progreso de Glitch por separado para no pisar el modo normal
        if (esGlitch)
        {
            string claveGlitch = prefijoGlitch + "Nivel" + numeroNivel + "_Completado";
            PlayerPrefs.SetInt(claveGlitch, 1);

            int glitchDesbloqueado = PlayerPrefs.GetInt(prefijoGlitch + "NivelDesbloqueado", 1);
            int siguiente = numeroNivel + 1;

            if (siguiente > glitchDesbloqueado)
            {
                PlayerPrefs.SetInt(prefijoGlitch + "NivelDesbloqueado", siguiente);
            }

            PlayerPrefs.Save();
            Debug.Log("Glitch Nivel " + numeroNivel + " completado. Desbloqueado hasta: " + PlayerPrefs.GetInt(prefijoGlitch + "NivelDesbloqueado", 1));
            return;
        }

        string clave = "Nivel" + numeroNivel + "Completado";
        PlayerPrefs.SetInt(clave, 1);

        //para desbloquear el siguiente nivel
        int nivelDesbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);

        if (numeroNivel >= nivelDesbloqueado)
        {
            PlayerPrefs.SetInt("NivelDesbloqueado", numeroNivel + 1);
        }

        PlayerPrefs.Save();
        Debug.Log("Nivel " + numeroNivel + " marcado como completado.");
    }
}