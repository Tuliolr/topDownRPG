using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInput : MonoBehaviour
{
    private Vector2 inputMovement;

    public event Action OnAttackEvent;
    public event Action OnInteractEvent;


    public void SetInputMovement(InputAction.CallbackContext value)
    {
        inputMovement = value.ReadValue<Vector2>();
        
    }

    public Vector2 GetInputMovement()
    {
        return inputMovement;
    }

     public void SetInputAttack(InputAction.CallbackContext value)
    {
       if (value.performed)
       {
            OnAttack();
       }
       
    }

       public void SetInputInteraction(InputAction.CallbackContext value)
    {
       if (value.performed)
       {
            OnInteract();
       }
       
    }

    public void OnAttack()
    {
        OnAttackEvent?.Invoke();
    }

    public void OnInteract()
    {
        OnInteractEvent?.Invoke();
    }

}
