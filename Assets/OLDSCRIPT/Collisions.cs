using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class shopCollisions : MonoBehaviour
{
[SerializeField] bool machineCollision;
[SerializeField] TMP_Text buttonPress;

void OnTriggerEnter2D(Collider2D collision)
    {
       if (collision.CompareTag("Machine") && machineCollision == false)
        {
            machineCollision = true;
            Debug.Log("Entraste a la maquina");
            buttonPress.text = "Press E to ineract";

        } 


    }
void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Machine") && machineCollision == true)
        {
            machineCollision = false;
            Debug.Log("Saliste de la maquina");
            buttonPress.text = "";
        }

    }
void Update()
    {
        if (machineCollision == true)
        {
            if (Keyboard.current.eKey.isPressed)
            {
                SceneManager.LoadScene ("ArcadeMachine");
            }
        }

    }

}
