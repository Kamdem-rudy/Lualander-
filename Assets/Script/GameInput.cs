using UnityEngine;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    private InputActions inputActions;

    private void OnDestroy()
    {
        inputActions.Disable();
    }
    private void Awake()
    {
        Instance = this;
        inputActions = new InputActions();
        inputActions.Enable();
    }

    public bool IsUpActionsPressed()
    {
        return inputActions.Player.LanderUP.IsPressed();
    }
    public bool IsLeftActionsPressed()
    {
        return inputActions.Player.LanderLeft.IsPressed();
    }
    public bool IsRightActionsPressed()
    {
        return inputActions.Player.LanderRight.IsPressed();
    }
    public Vector2 GetMovementInputVector2()
    {
        return inputActions.Player.Movement.ReadValue<Vector2>();
    }
}
