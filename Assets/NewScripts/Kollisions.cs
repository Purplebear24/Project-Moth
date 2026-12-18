using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class Kollisions : MonoBehaviour
{
[SerializeField] bool relikeCollision;

void OnTriggerEnter2D(Collider2D collision)
    {
       if (collision.CompareTag("relike") && relikeCollision == false)
        {
            relikeCollision = true;
            Debug.Log("Ver stats");

        } 


    }
void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("relike") && relikeCollision == true)
        {
            relikeCollision = false;
            Debug.Log("");
        }

    }


}
