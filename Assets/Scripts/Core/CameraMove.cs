using TMPro;
using UnityEngine;

public enum CameraState
{
    Follow,
    Izometry,
    InEyes,
    Finish,
    FollowUp
}
public class CameraMove : MonoBehaviour
{
    [SerializeField] private int _player;
    [SerializeField] private Hub _hub;    
    [SerializeField] private float _speed;    
    [SerializeField] private float _distanceMin;
    [SerializeField] private float _distanceMax;
    [SerializeField] private float _distanceToTarget;
    [SerializeField] private float _distanceFaceState;
    [SerializeField] private float _distanceFinishState;    
    [SerializeField] private float _distanceScaler;
    [SerializeField] private float _distanceGame;
    [SerializeField] private float _minimalY;
    //[SerializeField] private float _freeDist;
    [SerializeField] private Vector3 _offsetIzometry;
    [SerializeField] private Vector3 _offsetFollow;
    [SerializeField] private Vector3 _offsetFollowUp;
    [SerializeField] private Vector3 _offsetInEyes;
    //[SerializeField] private Vector3 _offsetFollow;

    private Camera _camera;
    [SerializeField] private Transform _target;
    [SerializeField] private Transform _cameraPosition;
    private CameraState _state;
    private float _followUpY;

    public int TargetState { get; private set; }

    private Vector3 CameraPosition
    {
        get
        {
            //Vector3 heroToCamera = (_target.position - _hub.Hero.CameraTarget.position).normalized;
            //float dist = Mathf.Min(_distanceToTarget, _freeDist);
            Vector3 output = Vector3.zero;

            if (_state == CameraState.Izometry)
                output = _target.position + _offsetIzometry;

            if (_state == CameraState.Follow)
            {
                float y = Mathf.Max(_cameraPosition.position.y, _target.position.y + 1);
                output = new Vector3(_cameraPosition.position.x, y, _cameraPosition.position.z); 
            }

            if (_state == CameraState.FollowUp)
            {
                float y = _followUpY;
                output = new Vector3(_cameraPosition.position.x, y, _cameraPosition.position.z);
            }

            if (output.y < _minimalY)
                output = new Vector3(output.x, _minimalY, output.z);
            //output = _cameraPosition.position;
            return output;
        }
    }

    private void Start()
    {
        _camera = GetComponent<Camera>();
        //_hub.Level.OnLevelComplete += Level_OnLevelComplete;
        //_hub.Level.OnLevelLost += Level_OnLevelLost;
        //_hub.Screen.OnOrientationChanged += Screen_OnOrientationChanged;
        _distanceGame = _distanceToTarget;
        //SetState(CameraState.Game);
        //SetByTargetState();
        GameObject pos = new GameObject();
        pos.name = "CameraPosition";
        pos.transform.parent = _target;
        pos.transform.localPosition = _offsetFollowUp;
        _cameraPosition = pos.transform;

        _state = CameraState.FollowUp;

        if (_player == 1 && _hub.Game.Players == Players.Two)
        {
            //_camera.rect = new Rect(0f, 0f, 0.5f, 1f);//Vertical
            _camera.rect = new Rect(0f, 0.5f, 1f, 1f);//Horizontal
        }

        if (_player == 2 && _hub.Game.Players == Players.Two)
        {
            
            _camera.rect = new Rect(0f, 0f, 1f, 0.5f);//Horizontal
        }
    }

    private void SetIzometry()
    {
        _state = CameraState.Izometry;
        transform.SetParent(null);        
    }

    private void SetFollow()
    {
        _state = CameraState.Follow;
        transform.SetParent(null);        
    }

    private void SetFollowUp()
    {
        _state = CameraState.FollowUp;
        transform.SetParent(null);
    }

    private void SetInEyes()
    {
        _state = CameraState.InEyes;
        transform.SetParent(_target);
        transform.localPosition = _offsetInEyes;
        transform.localRotation = Quaternion.Euler(4, 9, 0);
    }

    private void OnDestroy()
    {
        //_hub.Level.OnLevelComplete -= Level_OnLevelComplete;
        //_hub.Level.OnLevelLost -= Level_OnLevelLost;
        //_hub.Screen.OnOrientationChanged -= Screen_OnOrientationChanged;
    }

    private void Update()
    {
        if (_player == 1 && Input.GetKeyDown(KeyCode.C) || /*Input.GetKeyDown(KeyCode.Joystick1Button2)*/
            _player == 2 && Input.GetKeyDown(KeyCode.KeypadDivide))
        {
            switch (_state)
            {
                case CameraState.FollowUp:
                    SetIzometry();
                    break;
                case CameraState.Izometry:
                    SetFollow();
                    break;
                case CameraState.Follow:
                    SetInEyes();
                    break;
                case CameraState.InEyes:
                    SetFollowUp();
                    break;
                default:
                    break;
            }
        }

        if (_state == CameraState.InEyes)
            return;

        Update_ScrollZoom();
        //Update_FieldOfView();
        if (_state == CameraState.Follow)
            _cameraPosition.localPosition = _offsetFollow;
        
        if (_state == CameraState.FollowUp)
            _cameraPosition.localPosition = _offsetFollowUp;
        //_freeDist = FreeDistance;        
    }

    private void FixedUpdate()
    {
        FixedUpdate_TryMove();
    }

    public void SetTarget(Transform target)
    {
        _target = target;
        _followUpY = _target.position.y + _offsetFollowUp.y;
    }

    public void SetCanMove(bool value)
    {
        enabled = value;
    }

    public void SetState(CameraState state)
    {
        //Debug.Log("Camera.SetState(" + state.ToString() + ")");
        if (state == _state)
            return;

        _state = state;        
        

        if (_state == CameraState.Finish)
        {
            _distanceGame = _distanceToTarget;
            //SetTarget(_hub.Hero.CameraTargetLevelComplete);
            _distanceMin = _distanceFinishState;
            _distanceToTarget = _distanceFinishState;
        }
    }

    public void Restart(Vector3 position)
    {
        transform.position = position;
        //SetState(CameraState.Game);
    }

    public void FixedUpdate_TryMove()
    {
        if (_target == null)
            return;

        if (_state == CameraState.InEyes)
            return;

        Vector3 a = transform.position;
        Vector3 b = CameraPosition;
        float t = Time.fixedDeltaTime * _speed;
        transform.position = Vector3.Lerp(a, b, t);        

        Quaternion qa = transform.rotation;
        Quaternion qb = _target.rotation;
        transform.rotation = Quaternion.Lerp(qa, qb, t);

        transform.LookAt(_target);
    }

    private void Update_ScrollZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        _distanceToTarget = Mathf.Clamp(_distanceToTarget += scroll, _distanceMin, _distanceMax);
    }

    private void Update_FieldOfView()
    {
        float aspectRatio = _hub.Screen.AspectRatio;
        float angle = -50f * aspectRatio + 148;
        _camera.fieldOfView = Mathf.Clamp(angle, 60, 120);
    }

    private void Level_OnLevelLost()
    {
        //SetState(CameraState.Face);
    }

    private void Level_OnLevelComplete(int cakes)
    {
        SetState(CameraState.Finish);
    }  

    private void Screen_OnOrientationChanged(ScreenOrientation orientation)
    {
        if (orientation == ScreenOrientation.Vertical)
        {
            _distanceToTarget *= _distanceScaler;
            _distanceMin *= _distanceScaler;
            _distanceMax *= _distanceScaler;            
        }

        if (orientation == ScreenOrientation.Horizontal)
        {
            _distanceToTarget /= _distanceScaler;
            _distanceMin /= _distanceScaler;
            _distanceMax /= _distanceScaler;            
        }
    }

    /*private float FreeDistance
    {
        get
        {
            RaycastHit hit;

            Vector3 direction = transform.position - _hub.Hero.CameraTarget.transform.position;
            if (Physics.Raycast(_hub.Hero.CameraTarget.transform.position, direction, out hit, 100, _layerMask))
            {
                //Debug.DrawRay(transform.position, transform.TransformDirection(-Vector3.up) * hit.distance, Color.yellow);
                return hit.distance;
            }
            else
            {
                //Debug.DrawRay(_hub.Hero.CameraTarget.transform.position, direction * 100, Color.red);
                //Debug.LogWarning("Camera. Did not Hit");
                return 1000;
            }
        }
    }*/    

    public void SetNextTargetState()
    {
        //if (_state != CameraState.Game)
        //    return;
        TargetState++;

        if (TargetState > 3) 
            TargetState = 0;

        SetByTargetState();
    }

    public void SetByTargetState(int state)
    {
        
        TargetState = state;        
        SetByTargetState();
    }

    public void SetByTargetState()
    {
        if (TargetState == 0)
        {
            //if (_hub.Level.GameType == GameType.Podnos)
            //{
            //    _hub.Hero.CameraPosition.localPosition = new Vector3(4, 2, 3);
            //    _hub.Hero.CameraPosition.localRotation = Quaternion.Euler(15, -105, 0);
            //    _hub.Hero.CameraTarget.localPosition = new Vector3(0, 0.8f, 2.5f);
            //    _distanceToTarget = 2.5f;
            //    _distanceGame = 2.5f;
            //}

            //if (_hub.Level.GameType == GameType.Race)
            //{
            _target.localPosition = new Vector3(0, 2.5f, -2.5f);
            _target.localRotation = Quaternion.Euler(25, -3, 0);
            _target.localPosition = new Vector3(0, 0.5f, 0.5f);
            _distanceToTarget = 4.8f;
            _distanceGame = 7.5f;
            _speed = 1.2f;
            //}
        }

        if (TargetState == 1)
        {
            
        }
    }
}
