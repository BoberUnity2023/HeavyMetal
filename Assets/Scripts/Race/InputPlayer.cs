using UnityEngine;

public abstract class InputPlayer : MonoBehaviour, ICarInputable
{
    [SerializeField] protected Hub _hub;

    protected Car _playerCar;
    protected Vector2 _delta;

    protected bool _isPressedHandbrake;


    public float Steer 
    { 
        get 
        { 
            return _delta.x; 
        } 
    }

    public float Force
    {
        get
        {
            return _delta.y;
        }
    }

    public float Brake
    {
        get
        {
            if (_playerCar.Control.IsAccelerating)
                return 0;

            if (_delta.y >= 0)
            {
                if (_playerCar.Speed > 0)
                    return 0;

                return _delta.y;//Тормоза при нажатии Вперёд - заднем ходе
            }

            return -_delta.y;
        }
    }

    public abstract float Handbrake { get; } 

    public float Reverse
    {
        get
        {
            if (_delta.y >= 0)
                return 0;

            if (!_playerCar.Control.IsAccelerating)
                return 0;

            return -_delta.y;
        }
    }

    public bool IsNitro => _playerCar.Nitro.IsOn;

    protected abstract void Start();

    protected abstract void Update_GamePad();  

    
    /*
    public void PointerDownLeft()
    {
        _isPressedLeft = true;
    }

    public void PointerUpLeft()
    {
        _isPressedLeft = false;
    }

    public void PointerDownRight()
    {
        _isPressedRight = true;
    }

    public void PointerUpRight()
    {
        _isPressedRight = false;
    }

    public void PointerDownForce()
    {
        _isPressedForce = true;
    }

    public void PointerUpForce()
    {
        _isPressedForce = false;
    }

    public void PointerDownBrake()
    {
        _isPressedBrake = true;
    }

    public void PointerUpBrake()
    {
        _isPressedBrake = false;
    }*/

    public void PointerDownHandbrake()
    {
        _isPressedHandbrake = true;
    }

    public void PointerUpHandbrake()
    {
        _isPressedHandbrake = false;
    }

    public abstract void PointerDownNitro();


    public abstract void PointerUpNitro();    
}
