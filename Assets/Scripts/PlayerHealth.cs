using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Salud")]
    public int maxHealth = 3;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log("Salud inicial del jugador: " + currentHealth);
    }


    public void TakeDamage(int damageAmount)
    {

        currentHealth -= damageAmount;

        Debug.Log("¡El jugador ha recibido daño! Salud restante: " + currentHealth);

   
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("¡El jugador ha muerto!");
    
        gameObject.SetActive(false); 
    }
}