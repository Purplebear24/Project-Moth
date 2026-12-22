using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;  

public class MainMotion : MonoBehaviour
{
            [Header("Vertical")]
    [SerializeField] public float regularVertical = 5f;
    [SerializeField] public float currentVertical = 0f;
            [Header("Horizontal")]
    [SerializeField] public float regularHorizontal = 5f;
    [SerializeField] public float currentHorizontal = 0f;
    

    void Start()
    {
        currentVertical = regularVertical;
        currentHorizontal = regularHorizontal;
    }
    
    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;
        if (Keyboard.current.wKey.isPressed)
        {
            vertical = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            vertical = -1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            horizontal = -1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            horizontal = 1f;
        }
        float horizontalAmount = horizontal * currentHorizontal * Time.deltaTime;
        float verticalAmount = vertical * currentVertical * Time.deltaTime;

        transform.Translate(horizontalAmount,0,0);
        transform.Translate(0,verticalAmount,0);

    }

    
}