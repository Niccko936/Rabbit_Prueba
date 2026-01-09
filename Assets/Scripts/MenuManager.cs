using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuManager : MonoBehaviour
{

    public string gameSceneName = "GameScene";


    public GameObject controlsPanel; 


    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }


    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");

        Application.Quit();

   
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    
 


    /// <summary>

 
    public void ToggleControlsPanel()
    {
        if (controlsPanel == null)
        {
            Debug.LogError("El Panel de Controles no está asignado en el Inspector.");
            return;
        }

    
        bool isCurrentlyActive = controlsPanel.activeSelf; 
        controlsPanel.SetActive(!isCurrentlyActive); 
        

    }
}