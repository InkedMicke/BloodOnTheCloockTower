using UnityEngine;

public class GrimoireSceneController : MonoBehaviour
{
    void Start()
    {
        Debug.Log("📌 Configuración recibida:");
        Debug.Log($"Jugadores: {GameConfig.playerCount}");
        Debug.Log($"Viajeros: {GameConfig.travellerCount}");
        Debug.Log($"Guion: {GameConfig.scriptName}");
    }
}
