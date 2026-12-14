
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

public class InputManager : MonoBehaviour, IPlayerActions
{
    public UnityEvent<Vector2> OnMoveInput;

   public UnityEvent<bool> OnSprintInput;

    private GameInputAction _InputAction;

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Interact");
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());
    }

   public void OnSprint(InputAction.CallbackContext context)
   {
      if (context.performed)
      {
         OnSprintInput.Invoke(true);
      } else if (context.canceled)
      {
         OnSprintInput.Invoke(false);
      }
   }

    private void Awake()
    {
        _InputAction = new GameInputAction();
        _InputAction.Enable();
        _InputAction.Player.Enable();
        _InputAction.Player.SetCallbacks(this);
    }

    private void OnDestroy()
    {
        _InputAction?.Dispose();
    }
}
