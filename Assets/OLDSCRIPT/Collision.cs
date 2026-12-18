
using UnityEngine;
using TMPro;
public class Collision : MonoBehaviour
{
    [SerializeField] float points = 0f;
    [SerializeField] bool hasPackage;
    [SerializeField] private Movement Movement;
    [SerializeField] private TimeBar TimeBar;
    [SerializeField] TMP_Text pointsText;
    void Start()
    {
        pointsText.text = "Score = 0";
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag ("Package") && hasPackage == false)//Lo que pasara si el objeto colisionado tiene la etiqueta Package
        {
            points += 100;
            hasPackage = true;
            Debug.Log("Score =" + points);
            pointsText.text = "Score =" + points;
            Destroy (collision.gameObject, 3);
            
        }
    
        
        if (collision.CompareTag("Boost"))//Lo que pasara si el objeto colisionado tiene la etiqueta Boost
        {
            Movement.hasBoost = true;
            Movement.currentSpeed = Movement.boostSpeed;
            Movement.currentSteer = Movement.boostSteer;
        }
        if (collision.CompareTag("Customer") && hasPackage == true)//Lo que pasara si el objeto solisionado tiene la etiqueta Customer y la variable hasPackage es true
        {
            hasPackage = false;
            points += 200;
            TimeBar.currentTime += TimeBar.extraTime;
            Debug.Log("Paquete entregado, recoge otro");
            pointsText.text = "Score =" + points;
            collision.GetComponent<SpriteRenderer>().enabled = false;//Desaparecer el sprite del objeto colisionado 
            collision.GetComponent<Collider2D>().enabled = false;// Desaparecer el colisionador del objeto colisionado

        }
        
    }


}