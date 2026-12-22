using UnityEngine;
using UnityEngine.InputSystem;

public class MyMoney : MonoBehaviour //Este script sirve para guaradar el dinero que obtendremos
{
    public float initialMoney = 100f;//El dinero con el que vamos a comenzar
    public float currentMoney = 0f;//El dinero que tenemos actualmente
    public float neededMoney = 500f;//El dinero que necesitamos para "ganar" la partida
    public float subMoney = 0f;//Substract money/Restar dinero
    public float addMoney = 0f;//Add money/ Anadir dinero
    [SerializeField] private customerCollision customerRelike;//llamando al script del cliente


    void Start()
    {
        Debug.Log("Dinero disponible" + currentMoney);
        Debug.Log("Dinero gastado" + subMoney);
        Debug.Log("Dinero obtenido" + addMoney);
        currentMoney = initialMoney;//iniciamos con este dinero, ya despues lo quitamos porque esto nos reinicia el dinero al cambiar de sala, creo 
    }

    void Update()
    {
        
    }
}
