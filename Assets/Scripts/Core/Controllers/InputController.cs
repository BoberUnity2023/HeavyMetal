using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;


public class InputController : MonoBehaviour
{
    [SerializeField] private Hub _hub;
    [SerializeField] private InputPlayer1 _inputPlayer1;
    [SerializeField] private InputPlayer2 _inputPlayer2;
    [SerializeField] private Gamepad _gamepad1;
    [SerializeField] private Gamepad _gamepad2;
    [SerializeField] private bool _btn0;
    [SerializeField] private bool _btn1;
    [SerializeField] private bool _btn2;
    [SerializeField] private bool _btn3;
    [SerializeField] private bool _btn4;
    [SerializeField] private bool _btn5;

    [SerializeField] private bool _btn6;
    [SerializeField] private bool _btn7;
    [SerializeField] private bool _btn8;
    [SerializeField] private bool _btn9;
    [SerializeField] private bool _btn10;

    [SerializeField] private bool _btn11;
    [SerializeField] private bool _btn12;
    [SerializeField] private bool _btn13;
    [SerializeField] private bool _btn14;
    [SerializeField] private bool _btn15;
    [SerializeField] private float _horizontal;
    [SerializeField] private float _vertical;
    [SerializeField] private float _fire1;
    [SerializeField] private float _fire2;

    [SerializeField] private float _horizontal2;
    [SerializeField] private float _vertical2;
    [SerializeField] private bool _btn0_2;
    [SerializeField] private bool _btn1_2;
    [SerializeField] private bool _btn2_2;
    [SerializeField] private bool _btn3_2;
    [SerializeField] private bool _btn4_2;
    [SerializeField] private bool _btn5_2;


    public InputPlayer1 PlayerInput => _inputPlayer1;
    public InputPlayer2 Player2Input => _inputPlayer2;

    public Gamepad Gamepad1 => _gamepad1;
    public Gamepad Gamepad2 => _gamepad2;

    private void Start()
    {
        string[] names = Input.GetJoystickNames();
        for (int i = 0; i < names.Length; i++)
        {
            Debug.Log($"Слот Joystick {i + 1}: '{names[i]}'");
        }

        var gamepads = Gamepad.all;

        // --- ИГРОК 1 (первый подключённый геймпад) ---
        if (gamepads.Count > 0)
        {
            _gamepad1 = gamepads[0];            
        }
       
        // --- ИГРОК 2 (второй подключённый геймпад, независимо от слота Windows) ---
        if (gamepads.Count > 1 && _hub.Game.Players == Players.Two)
        {
            _gamepad2 = gamepads[1];            
        } 
        else
            _inputPlayer2.enabled = false;
    }    

    private void Update()
    {
        var gamepads = Gamepad.all;

        // --- ИГРОК 1 (первый подключённый геймпад) ---
        if (_gamepad1 != null)
        { 
            // Кнопки Xbox 360 (соответствие индексов Joystick1Button0..15)
            _btn0 = _gamepad1.buttonSouth.isPressed;        // A
            _btn1 = _gamepad1.buttonEast.isPressed;         // B
            _btn2 = _gamepad1.buttonWest.isPressed;         // X
            _btn3 = _gamepad1.buttonNorth.isPressed;        // Y
            _btn4 = _gamepad1.leftShoulder.isPressed;       // LB
            _btn5 = _gamepad1.rightShoulder.isPressed;      // RB
            _btn6 = _gamepad1.selectButton.isPressed;       // Back / View
            _btn7 = _gamepad1.startButton.isPressed;        // Start / Menu
            _btn8 = _gamepad1.leftStickButton.isPressed;    // L3 (нажатие левого стика)
            _btn9 = _gamepad1.rightStickButton.isPressed;   // R3 (нажатие правого стика)

            // Крестовина (D-Pad) — в Xbox 360 на Windows часто мапится на кнопки 10..13 или оси
            _btn10 = _gamepad1.dpad.up.isPressed;
            _btn11 = _gamepad1.dpad.down.isPressed;
            _btn12 = _gamepad1.dpad.left.isPressed;
            _btn13 = _gamepad1.dpad.right.isPressed;
            _btn14 = _gamepad1.leftTrigger.isPressed;       // LT как цифровая кнопка (если нужно)
            _btn15 = _gamepad1.rightTrigger.isPressed;      // RT как цифровая кнопка (если нужно)

            // Оси (левый стик + триггеры)
            Vector2 stick1 = _gamepad1.leftStick.ReadValue();
            _horizontal = stick1.x;
            _vertical = stick1.y;

            // Курки (LT / RT от 0.0 до 1.0) для Fire1 и Fire2
            _fire1 = _gamepad1.rightTrigger.ReadValue();
            _fire2 = _gamepad1.leftTrigger.ReadValue();
        }
        else
        {
            // Сброс значений, если первый геймпад отключили во время игры
            _btn0 = _btn1 = _btn2 = _btn3 = _btn4 = _btn5 = false;
            _btn6 = _btn7 = _btn8 = _btn9 = _btn10 = _btn11 = false;
            _btn12 = _btn13 = _btn14 = _btn15 = false;
            _horizontal = _vertical = _fire1 = _fire2 = 0f;
        }

        // --- ИГРОК 2 (второй подключённый геймпад, независимо от слота Windows) ---
        if (_gamepad2 != null)
        {
            Vector2 stick2 = _gamepad2.leftStick.ReadValue();
            _horizontal2 = stick2.x;
            _vertical2 = stick2.y;

            _btn0_2 = _gamepad2.buttonSouth.isPressed;      // A
            _btn1_2 = _gamepad2.buttonEast.isPressed;       // B
            _btn2_2 = _gamepad2.buttonWest.isPressed;       // X
            _btn3_2 = _gamepad2.buttonNorth.isPressed;      // Y
            _btn4_2 = _gamepad2.leftShoulder.isPressed;     // LB
            _btn5_2 = _gamepad2.rightShoulder.isPressed;    // RB
        }
        else
        {
            _horizontal2 = _vertical2 = 0f;
            _btn0_2 = _btn1_2 = _btn2_2 = _btn3_2 = _btn4_2 = _btn5_2 = false;
        }
    }


public void LoadScene(int buildIndex)
    {
        _hub.SceneLoader.LoadScene(buildIndex);
    }

    public void LoadLevel(int level)
    {
        int buildIndex = level + 1;
        LoadScene(buildIndex);
    }

    public void LoadLevelNext()
    {
        //_hub.Game.CurrentLevel++;
        //int buildIndex = _hub.Game.Levels.Level(_hub.Game.CurrentLevel).SceneBuildIndex;//SceneManager.GetActiveScene().buildIndex + 1;
        //LoadScene(buildIndex);
        LoadScene(1);
    }

    public void LoadLevelRestart()
    {
        int buildIndex = SceneManager.GetActiveScene().buildIndex;
        LoadScene(buildIndex);
    }
}
