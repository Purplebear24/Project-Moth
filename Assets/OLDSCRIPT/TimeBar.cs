using UnityEngine;
using UnityEngine.UI;//libreria para el UI/Interfas del juego/programa
using UnityEngine.SceneManagement;


public class TimeBar : MonoBehaviour
{
    [SerializeField] private Image timerBar; //este es una variable vacia para poner el objeto de la barra de tiempo, que es una imagen
    [SerializeField] public float currentTime = 0;
    [SerializeField] float maxTime = 20;
    [SerializeField] public float extraTime = 5;
    [SerializeField] private Movement Movement;
    
    void Start()
    {
        currentTime = maxTime;
    }

    void Update()
    {
        if (currentTime >0)
        {
            currentTime -= Time.deltaTime;
            timerBar.fillAmount = currentTime / maxTime;
        }
        else
        {
            EndGame();
        }
    }
    void EndGame()//Funcion personalizada para el fin del juego
    {
        timerBar.fillAmount = 0;
        Debug.Log("Tiempo terminado");
        Movement.enabled = false;
        SceneManager.LoadScene ("Shop");


    }
}
