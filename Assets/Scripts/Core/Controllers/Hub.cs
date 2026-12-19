using UnityEngine;

public class Hub : SceneController
{    
    [SerializeField] private ControllerLevel _level;
    [SerializeField] private ScreenController _screenController;
    [SerializeField] private InputController _input;    
    [SerializeField] private ControllerSoundLevel _sound;
    [SerializeField] private ControllerOptimization _optimization;
    [SerializeField] private CanvasLevel _canvasLevelPlayer1;
    [SerializeField] private CanvasLevel _canvasLevelPlayer2;
    [SerializeField] private CameraMove _camera;    
    [SerializeField] private Joistick _joistick = null;
    [SerializeField] private WindowSettings _windowSettings;
    [SerializeField] private ResultController _resultController;
    [SerializeField] private RaceStarter _raceStarter;
    [SerializeField] private TimerManager _timerManager;
    [SerializeField] private AudioListenerMovier _audioListenerMovier;    
    //public GameController Game { get; set; }

    public SceneLoader SceneLoader => Game.SceneLoader;       

    public ControllerLevel Level => _level;

    public ScreenController Screen => _screenController;

    public InputController Input => _input;

    public ControllerSoundLevel Sound => _sound;

    public ControllerOptimization Optimization => _optimization;

    public ControllerAnalitycs Analitycs => Game.Analitycs;

    public CanvasLevel CanvasLevelPlayer1 => _canvasLevelPlayer1;

    public CanvasLevel CanvasLevelPlayer2 => _canvasLevelPlayer2;

    public CameraMove Camera => _camera;

    public Joistick Joistick => _joistick;      

    public WindowSettings WindowSettings => _windowSettings;

    public ResultController Result => _resultController;

    public RaceStarter RaceStarter => _raceStarter;

    public TimerManager Timer => _timerManager;

    public AudioListenerMovier AudioListenerMovier => _audioListenerMovier;

    public ControllerRace Race => Level.Race;

    public bool IsPaused { get; set; }

    public void Init(GameController game)
    {
        _game = game;
        CanvasLevelPlayer1.Init();
        CanvasLevelPlayer2.Init();
    }
}
