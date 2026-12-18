using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class Health : MonoBehaviour
{
    [SerializeField] float regularHealth = 3f;
    [SerializeField] public float currentHealth = 0f; 
    [SerializeField] public float extraLife = 1f;
    [SerializeField] TMP_Text healthText;
    [SerializeField] private Movement Movement;
    void Start()
    {
        currentHealth = regularHealth;
        healthText.text = "Health: " + currentHealth;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag ("Enemy"))
        {
            currentHealth -= 1f;
            Debug.Log("Menos 1 de vida");
            healthText.text = "Health: " + currentHealth;
            if (currentHealth <= 0)
            {
                Movement.enabled = false;
                Debug.Log("Movimiento desactivado/Perdiste");
            }
        }
        else if (collision.CompareTag("Health"))
        {
            currentHealth += 1f;
            Debug.Log("1 Vida extra");
            healthText.text = "Health: " + currentHealth;

        }
    }
    void Update()
    {
        
            if (Keyboard.current.escapeKey.isPressed && Movement.enabled == false) //Reinicio del juego
            {
                currentHealth = regularHealth;
                Movement.enabled = true;
                Debug.Log("Juego reiniciado. + 3 vidas");
                healthText.text = "Health: " + currentHealth;
            }
    }

}
