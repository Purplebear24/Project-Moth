using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;  

public class Movement : MonoBehaviour
{
            [Header("Speed")]
    [SerializeField] public float regularSpeed = 5f;
    [SerializeField] public float currentSpeed = 0f;
            [Header("Steer")]
    [SerializeField] public float regularSteer = 5f;
    [SerializeField] public float currentSteer = 0f;
            [Header("Boost")]
    [SerializeField] public float boostSpeed = 10;
    [SerializeField] public float boostSteer = 10;
    [SerializeField] public bool hasBoost;


    void Start()
    {
        currentSpeed = regularSpeed;
        currentSteer = regularSteer;
    }
    
    void Update()
    {
        float move = 0f;
        float steer = 0f;
        if (Keyboard.current.wKey.isPressed)
        {
            move = 1;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            move = -1;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -1;
        }
        float steerAmount = steer * currentSteer * Time.deltaTime;
        float moveAmount = move * currentSpeed * Time.deltaTime;

        transform.Rotate(0,0,steerAmount);
        transform.Translate(0,moveAmount,0);

    }

    
}
