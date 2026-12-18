using System;
using UnityEngine;

public enum InputType
{
    Player,
    AI,
    Player2
}

public enum Mode
{
    Garage,
    Track
}

public class Car : MonoBehaviour
{
    [SerializeField] private CarType _carType;    
    [SerializeField] private CarControl _control;
    [SerializeField] private CarAI _aIInput;
    [SerializeField] private Suspension _suspension;
    [SerializeField] private Tuning _tuning;
    [SerializeField] private LapsCounter _lapsCounter;
    [SerializeField] private RocketGun _rocketGun;
    [SerializeField] private WeaponMines _weaponMines;
    [SerializeField] private DamageCounter _damageCounter;
    [SerializeField] private DecalOpacityController _decalOpacityController;
    [SerializeField] private ReturnOnRoad _returnOnRoad;
    [SerializeField] private Visible _visible;
    [SerializeField] private Nitro _nitro;
    [SerializeField] private CarOil _oil;
    [SerializeField] private CarPaint _paint;
    [SerializeField] private SkidSound _skidSound;
    [SerializeField] private EngineSound _engineSound;
    [SerializeField] private StopLights _stopLights;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private GameObject[] _prefabsSparks;
    private Hub _hub;
    private GameController _game;
    private Transform _podnosPosition;
    private Transform _heroPosition;    
    private ICarInputable _input;
    private InputType _inputType;
    private Mode _mode;
    private Vector3 _localVelocity;
    private WayPath _wayPath;
    private WheelControl[] _wheels;
    private WheelSkid[] _wheelSkids = new WheelSkid[4];
    private float _speedFactor;
    private float _slideForce;   
    private float _speed;

    public event Action<Mode> OnInit;

    public CarType CarType => _carType;    

    public Hub Hub => _hub;

    public GameController Game => _game;

    public ConfigCar Config => _hub.Game.ConfigGame.Car(_carType);

    public CarControl Control => _control;

    public CarAI AIInput => _aIInput;

    public Suspension Suspension => _suspension;

    public Tuning Tuning => _tuning;

    public LapsCounter LapsCounter => _lapsCounter;

    public RocketGun RocketGun => _rocketGun;

    public WeaponMines WeaponMines => _weaponMines;

    public DamageCounter DamageCounter => _damageCounter;

    public DecalOpacityController DecalOpacityController => _decalOpacityController;

    public ReturnOnRoad ReturnOnRoad => _returnOnRoad;

    public CarPaint Paint => _paint;

    public Nitro Nitro => _nitro;

    public CarOil Oil => _oil;

    public Rigidbody Rigidbody => _rigidbody;

    public GameObject[] PrefabsSparks => _prefabsSparks;

    public Transform PodnosPosition => _podnosPosition;

    public Transform HeroPosition => _heroPosition;    

    public ICarInputable Input => _input;

    public InputType InputType => _inputType;  

    public Mode Mode => _mode;
    
    public WayPath WayPath => _wayPath;

    public WheelControl[] Wheels => _wheels;

    public WheelSkid[] WheelSkids => _wheelSkids;

    public Vector3 LocalVelocity => _localVelocity;

    public float Speed => _speed;

    public float SpeedFactor => _speedFactor; //From 0 to 1

    public float SlideForce => _slideForce;

    public bool IsVisible => _visible.IsVisible;

    public bool IsAI => _inputType == InputType.AI;    

    public bool IsFinished;

    public bool IsCrashed;

    public bool IsOnEscalator { get; set; }

    public float Force { get; set; }

    public void Init(Hub hub, InputType inputType, int id, Mode mode)
    {
        _hub = hub;
        _game = _hub.Game;
        _inputType = inputType; 
        _mode = mode;
        enabled = true;

        bool _isAI = InputType == InputType.AI;

        if (_isAI)
            _input = AIInput;

        if (InputType == InputType.Player)
            _input = _hub.Input.PlayerInput;

        if (InputType == InputType.Player2)
            _input = _hub.Input.Player2Input;



        //_input = _isAI ? AIInput : _hub.Input.PlayerInput;

        if (!IsAI)
            Hub.AudioListenerMovier.Init(transform);

        _wayPath = _hub.Level.CurrentLevelObjects.WayPath(id);
        LapsCounter.SetWayPath(_wayPath);

        _wheels = GetComponentsInChildren<WheelControl>();

        for (int i = 0; i < 4; i++)
        {
            _wheelSkids[i] = Wheels[i].GetComponent<WheelSkid>();
        }

        _control.Init(this);
        _aIInput.Init(this);
        _suspension.Init(this);
        _lapsCounter.Init(this);
        _rocketGun.Init(this);
        _weaponMines.Init(this);
        _damageCounter.Init(this);
        _decalOpacityController.Init(this);
        _returnOnRoad.Init(this);
        _paint.Init(this);
        _nitro.Init(this);
        _skidSound.Init(this);
        _engineSound.Init(this);
        _stopLights.Init(this);
        _tuning.Init(this, Hub.Game);
        _oil.Init(this);
        OnInit?.Invoke(mode);
    }

    public void Init(Mode mode, GameController game)
    {
        _game = game;
        _mode = mode;
        if (_mode == Mode.Garage)
        {
            Rigidbody.isKinematic = true;

            SetLightByGarage();

            _wheels = GetComponentsInChildren<WheelControl>();
            foreach (WheelControl wheel in Wheels)
            {
                wheel.enabled = false;
            }
        }

        _rocketGun.Init(this);
        _weaponMines.Init(this);
        _decalOpacityController.Init(this);
        Tuning.Init(this, game);
        OnInit?.Invoke(mode);
    }

    private void FixedUpdate()
    {
        _speed = Vector3.Dot(transform.forward, _rigidbody.linearVelocity); //from -Max to Max
        _speedFactor = Mathf.InverseLerp(0, Control.MaxSpeed, Mathf.Abs(Speed));      // From 0 to 1 
        FixedUpdate_CalculateSlideForce();
        _localVelocity = transform.InverseTransformDirection(Rigidbody.linearVelocity);
    }    

    private void FixedUpdate_CalculateSlideForce()
    {
        float force = 0;
        int count = _wheelSkids.Length;

        for (int i = 0; i < count; i++)
        {
            if (_wheelSkids[i] != null)
                force += _wheelSkids[i].Intensity;
        }

        if (Speed < 1)
            force *= Speed;

        _slideForce = force /= 4;
    }

    private void SetLightByGarage()
    {
        Light[] lights = GetComponentsInChildren<Light>();
        foreach (Light light in lights)
        {
            if (light.type == LightType.Spot || light.type == LightType.Point)
                light.range = 0.0f;
        }
    }

    public int Place
    {
        get
        {
            int output = 1;
            int points = LapsCounter.Points;

            foreach (Car car in Hub.Level.Race.Cars)
            {
                bool isI = car == this;
                if (!isI)
                {
                    if (car.LapsCounter.Points > points)
                        output++;

                    if (car.LapsCounter.Points == points)
                    {
                        float distThis = Vector3.Distance(transform.position, LapsCounter.CurrentPointPosition);
                        float distEnemy = Vector3.Distance(car.transform.position, car.LapsCounter.CurrentPointPosition);

                        if (distThis > distEnemy)
                            output++;
                    }
                }
            }

            return output;
        }
    }

    public int GroundedWheels
    {
        get
        {
            int output = 0;
            foreach (WheelSkid wheel in _wheelSkids)
            {
                if (wheel.IsGrounded)
                    output++;
            }
            return output;
        }
    }
}
