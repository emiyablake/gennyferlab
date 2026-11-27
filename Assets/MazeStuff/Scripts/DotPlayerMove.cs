using UnityEngine;
using UnityEngine.InputSystem;

public class DotPlayerMovement : MonoBehaviour
{  
    [SerializeField] private float dotMoveSpeed = 5f;
    private Rigidbody2D drb;
    private Vector2 dotMoveInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        drb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        drb.linearVelocity = dotMoveInput * dotMoveSpeed; 
    }

    public void DotMove(InputAction.CallbackContext context)
    {
        dotMoveInput = context.ReadValue<Vector2>();
    }

}