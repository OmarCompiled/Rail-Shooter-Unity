using JetBrains.Rider.Unity.Editor;
using TreeEditor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    private InputActionMap playerActions;
    private InputAction thrustAction;
    private InputAction moveAction;
    new private Rigidbody rigidbody;

    void OnEnable()
    {
        thrustAction?.Enable();
        moveAction?.Enable();
    }

    void Awake()
    {
        rigidbody       = GetComponent<Rigidbody>();
        playerActions   = InputSystem.actions.FindActionMap("Player");
        thrustAction    = playerActions.FindAction("Thrust");
        moveAction      = playerActions.FindAction("Move");
    }

    void Start()
    {
        rigidbody.linearDamping = 1.0f;
    }

    void FixedUpdate()
    {
        ProcessThrusting(Time.fixedDeltaTime);
    }

    void ProcessThrusting(float deltaTime)
    {
        if(thrustAction.IsPressed())
        {
            rigidbody.constraints = RigidbodyConstraints.None;
            rigidbody.AddForce(500.0f * deltaTime * Vector3.up, ForceMode.Force);    
            Debug.Log("Thrust");
        }
        else if(rigidbody.linearVelocity.y <= 0.3f)
        {
            Vector3 velocity = rigidbody.linearVelocity;
            rigidbody.linearVelocity = new Vector3(velocity.x, 0.0f, velocity.z);
        }
    }

    void ProcessMovement(float deltaTime)
    {
        
    }

    void OnDisable()
    {
        thrustAction?.Disable();
        moveAction?.Disable();
    }
}