using UnityEngine;

public class InputPlayer1 : InputPlayer
{
    public override float Handbrake
    {
        get
        {  
            return Input.GetKey(KeyCode.Space) || _isPressedHandbrake ? 1 : 0;
        }
    }

    protected override void Start()
    {
        _playerCar = _hub.Level.Race.Car;
    }

    private void Update()
    {
        Update_GamePad();
        Update_Nitro();
    }

    protected override void Update_GamePad()
    {
        bool brake = Input.GetKey(KeyCode.Joystick1Button4);
        bool force = Input.GetKey(KeyCode.Joystick1Button5);
        float vertical = force ? 1 : AxisVertical;
        if (brake)
            vertical = -1;        

        Vector2 inputVector = new Vector2(AxisHorizontal, vertical);
        _delta = inputVector;
    }

    private float AxisVertical
    {
        get
        {
            if (Mathf.Abs(Input.GetAxis("Vertical")) > 0.01f)
                return Input.GetAxis("Vertical");

            if (Mathf.Abs(Input.GetAxis("VerticalWS")) > 0.01f)
                return Input.GetAxis("VerticalWS");

            if (_hub.Game.Players == Players.One)
            {
                if (Mathf.Abs(Input.GetAxis("VerticalUD")) > 0.01f)
                    return Input.GetAxis("VerticalUD");
            }

            return 0;
        }
    }

    private float AxisHorizontal
    {
        get
        {
            if (Mathf.Abs(Input.GetAxis("Horizontal")) > 0.01f)
                return Input.GetAxis("Horizontal");

            if (Mathf.Abs(Input.GetAxis("HorizontalAD")) > 0.01f)
                return Input.GetAxis("HorizontalAD");

            if (_hub.Game.Players == Players.One)
            {
                if (Mathf.Abs(Input.GetAxis("HorizontalLR")) > 0.01f)
                    return Input.GetAxis("HorizontalLR");
            }

            return 0;
        }        
    }    

    private void Update_Nitro()
    {
        if (Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.Joystick1Button3) || Input.GetKeyDown(KeyCode.Joystick1Button5))
        {
            PointerDownNitro();
        }

        if (Input.GetKeyUp(KeyCode.RightShift) || Input.GetKeyUp(KeyCode.LeftShift) || Input.GetKeyUp(KeyCode.Joystick1Button3) || Input.GetKeyUp(KeyCode.Joystick1Button5))
        {
            PointerUpNitro();
        }
    }

    public override void PointerDownNitro()
    {
        _hub.Level.Race.Car.Nitro.OnManual();
    }

    public override void PointerUpNitro()
    {
        _hub.Level.Race.Car.Nitro.Off();
    }
}
