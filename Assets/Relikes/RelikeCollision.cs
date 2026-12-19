using UnityEngine;
using UnityEngine.InputSystem;

public class RelikeCollision : MonoBehaviour
{   
    public RelikesScript datosReliquia; //Para poner la ficha con los datos de la reliquia en Unity
    private bool collisiony = false;//creando una variable para saber el estado de la colision, la y al final es por yes

    void Update()
    {
        if (collisiony && Keyboard.current.eKey.isPressed) //Si el jugador esta cerca y presiona e, no sirve, da error
        {
            Interactuar();//es una funcion, ya sabes, son como variables pero que guardan instrucciones en vez de datos
        }
    }

    public void Interactuar()//aqui se crea la funcion y abajo todas las instrucciones
    {
        if (datosReliquia != null) //si los datos de reliquia estan, osea si en la ficha esta lleno este espacio. - + - = +
        {
            Debug.Log("--- LEYENDO INFORMACIÓN DEL OBJETO ---");//se deberia mostrar todo esto
            Debug.Log("Nombre de la reliquia: " + datosReliquia.Name);//llamando a la variable nombre en el script... ya sabes 
            Debug.Log("Precio Base: $" + datosReliquia.basePrice);

            if (datosReliquia.cursed)//El dato buleano en el otro script que decide si una variable es maldita o no, obvio todo esto es en la ficha 
            {
                Debug.Log(" ¡CUIDADO! Esta reliquia está MALDITA.");
                Debug.Log("Regla real/secreta: " + datosReliquia.trate);//si esta maldita se lee la regla y/o condicion
            }
            else
            {
                Debug.Log("Es una reliquia común y corriente.");//si no esta maldita estara normal, no se leera ninguna condicion, este escrita o no
                Debug.Log("Descripción: " + datosReliquia.description);
            }
        }
        else
        {
            Debug.LogWarning("¡Ojo! Olvidaste arrastrar la ficha (.asset) a la casilla 'datosReliquia'.");//ADVERTENCIA(es lo que es)
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))//comprobando la etiqueta jugador
        {
            collisiony = true;
            Debug.Log("Main se acercó a " + gameObject.name + ". Presiona 'E' para interactuar.");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collisiony = false;
            Debug.Log("Main se alejó.");
        }
    }
}