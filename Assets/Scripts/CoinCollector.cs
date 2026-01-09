using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para gestionar el cambio de escenas

public class CoinCollector : MonoBehaviour
{
    [Tooltip("El nombre exacto de la escena del menú principal. EJ: 'MenuPrincipal'")]
    public string menuSceneName = "MenuPrincipal"; 

    private void OnTriggerEnter2D(Collider2D other)
    {
       
        if (other.CompareTag("Player"))
        {
           
            SceneManager.LoadScene(menuSceneName);
            
         
            Destroy(gameObject);
        }
    }
}
