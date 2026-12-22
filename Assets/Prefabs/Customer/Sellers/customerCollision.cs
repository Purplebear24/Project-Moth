using UnityEngine;
using UnityEngine.InputSystem;

public class customerCollision : MonoBehaviour
{
public bool customerHasRelike = true;
public bool acept = false;
public bool deny = false;
public bool contact = false;
[SerializeField] private MyMoney playerNegotiation;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && customerHasRelike)
        {
            
            Debug.Log ("Press E to See offer or Q to Deny it");
            Debug.Log("Are you interested?");
            contact = true;
        }
    }

        void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("");
            contact = false;
            acept = false;
            deny = false;
        }
    }

    void Update()
    {
        if (!contact || !customerHasRelike) return;// si estas condiciones no son true, no carga el codigo dentro de las llaves.
        
        if (Keyboard.current.eKey.wasPressedThisFrame)//aceptar compra
        {
            if (acept == false || deny == true)//deny deberia empezar como true y acept como falso para poder editarlo segun nuestra decision.
            {
                Debug.Log ("This one have a price of 100");
                acept = true;
            }
            else
            {
                Debug.Log("Thanks your yout purchase");
                if (playerNegotiation != null)
                {
                    
                    moneyCalculator();
                    Debug.Log("Current Money: $" + playerNegotiation.currentMoney);
                    customerHasRelike = false;
                    acept = false;
                }
            }
        }
        else if (Keyboard.current.qKey.wasPressedThisFrame)//denegar compra
        {
            Debug.Log ("All riht all right, i'll be back later");
        }
        
        void moneyCalculator()
        {
            if (acept && playerNegotiation != null)

            {
                playerNegotiation.currentMoney -= 100f;
            }
        }
    }
}
