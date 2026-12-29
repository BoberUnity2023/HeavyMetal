using UnityEngine;

public class InputPlayer2 : InputPlayer
{
    public override float Handbrake
    {
        get
        {
            return Input.GetKey(KeyCode.KeypadMultiply) ? 1 : 0;
        }
    }

    protected override void Start()
    {
        _playerCar = _hub.Level.Race.Car2;
    }

    private void Update()
    {
        Update_GamePad();
        Update_Nitro();
    }

    protected override void Update_GamePad()
    {
        bool brake = Input.GetKey(KeyCode.Joystick2Button4);
        bool force = Input.GetKey(KeyCode.Joystick2Button5);

        Vector2 stick1 = _hub.Input.Gamepad2.leftStick.ReadValue();
        Vector2 stick2 = _hub.Input.Gamepad2.rightStick.ReadValue();

        float vertical = force ? 1 : AxisVertical(stick2);

        if (brake)
            vertical = -1;        

        Vector2 inputVector = new Vector2(AxisHorizontal(stick1), vertical);
        _delta = inputVector;
    }

    private float AxisVertical(Vector2 stick2)
    {
        if (Mathf.Abs(stick2.y) > 0.01f)
            return stick2.y;

        return Input.GetAxis("VerticalUD");
    }

    private float AxisHorizontal(Vector2 stick1)
    {
        if (Mathf.Abs(stick1.x) > 0.01f)
            return stick1.x;

        return Input.GetAxis("HorizontalLR");
    }

    private void Update_Nitro()
    {
        if (Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyDown(KeyCode.Joystick2Button3) || Input.GetKeyDown(KeyCode.Joystick2Button5))
        {
            PointerDownNitro();
        }

        if (Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyUp(KeyCode.Joystick2Button3) || Input.GetKeyUp(KeyCode.Joystick2Button5))
        {
            PointerUpNitro();
        }
    }

    public override void PointerDownNitro()
    {
        _hub.Level.Race.Car2.Nitro.OnManual();
    }

    public override void PointerUpNitro()
    {
        _hub.Level.Race.Car2.Nitro.Off();
    }
}
