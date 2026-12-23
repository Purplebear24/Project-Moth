using UnityEngine;
using UnityEngine.InputSystem;

public class customerCollision : MonoBehaviour
{
public bool customerHasRelike = true;
public bool acept = false;
public bool deny = false;
public bool contact = false;
[SerializeField] private MyMoney playerNegotiation;//Para usar e interactuar con el dinero del jugador

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && customerHasRelike)//
        {
            
            Debug.Log ("Press E to See offer or Q to Deny it");
            Debug.Log("Are you interested?");
            contact = true;//Hace qeu contacto sea real para usarlo en el update
        }
    }

        void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))//Para desactivar todo cuando el jugador este fuera del alcance, puede que poner un return sirva
        {
            Debug.Log("");
            contact = false;
            acept = false;
            deny = false;
        }
    }

    void Update()
    {
        if (!contact || !customerHasRelike) return;//si estas condiciones no son true, no carga el codigo dentro de las llaves.
        
        if (Keyboard.current.eKey.wasPressedThisFrame)//aceptar compra
        {
            if (acept == false || deny == true)//deny deberia empezar como true y acept como falso para poder editarlo segun nuestra decision.
            {
                Debug.Log ("This one have a price of 100");
                acept = true;
            }
            else
            {
                Debug.Log("Thanks your yout purchase");//Da las gracias si acept es true o deny es false, como acept cambia a true entonces pasara
                if (playerNegotiation != null)//Si el script existe o esta habilitado pasara lo de abajo
                {
                    
                    moneyCalculator();//Funcion, revisa abajo
                    Debug.Log("Current Money: $" + playerNegotiation.currentMoney);//El dinero actual dara el resultado del dinero qeu ya restamos o sumamos
                    customerHasRelike = false;
                    acept = false;//Acept se vuelve false para que no se pueda comprar otra vez
                }
            }
        }
        else if (Keyboard.current.qKey.wasPressedThisFrame)//denegar compra si se apreta la q
        {
            Debug.Log ("All riht all right, i'll be back later");//Es todo lo que falta
        }
        
        void moneyCalculator()//Nueva funcion para calcular el dinero 
        {
            if (acept && playerNegotiation != null)//Cuando acept sea true y el script exista o este habilitado, pasara lo de abajo

            {
                playerNegotiation.currentMoney -= 100f;//Hay que mejorar esto, No solo se deben restar 100, se debe restar lo de la reliquia, pero por ahora funciona todo bien.
            }
        }
    }
}
