using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;

 
    private Vector3 spawnPoint;


    private GameObject player;

    void Awake()
    {

        if (instance == null)
        {
            instance = this;

        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {

        player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            spawnPoint = player.transform.position;
        }
        else
        {
            Debug.LogError("No se encontró el objeto con la etiqueta 'Player'.");
        }
    }


    public void RespawnPlayer(GameObject playerToRespawn)
    {
    
        playerToRespawn.transform.position = spawnPoint;

    
        if (!playerToRespawn.activeSelf)
        {
            playerToRespawn.SetActive(true);
        }

        Debug.Log("¡Jugador reaparecido en el punto inicial!");
    }

  
    public void LoadNextLevel()
    {

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

    
        int nextSceneIndex = currentSceneIndex + 1;

 
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
 
            SceneManager.LoadScene(nextSceneIndex);
            Debug.Log("¡Cargando el siguiente nivel! Índice: " + nextSceneIndex);
        }
        else
        {
            Debug.Log("¡Juego completado! Volviendo al inicio.");
            SceneManager.LoadScene(0);
        }
    }
}