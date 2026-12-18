using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketGun : MonoBehaviour
{
    [SerializeField] private Transform _rayPosition;
    [SerializeField] private Transform[] _armoPlaces;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private int _startPatrons;
    [SerializeField] private float _tryAIShootTime;    
    private Car _car;
    private List<Weapon> _weapons = new List<Weapon>();
    private float _aiShootTimer;
    private int _armo;
    private int _tuningArmo;
    private bool _isInited;

    public int Armo => _armo;

    public int ArmoMax => _startPatrons + _tuningArmo;    

    public void Init(Car car)
    {
        _car = car;

        Weapon prefab = _car.Game.ConfigGame.WeaponPrefabs[0];
        CreateWeapon(prefab, _armoPlaces[0]);
        CreateWeapon(prefab, _armoPlaces[1]);

        if (_car.Mode == Mode.Track)
        {
            enabled = true;

            _isInited = true;
            _armo = _startPatrons;
            _car.LapsCounter.OnLapStart += LapsCounter_OnLapStart;
            _aiShootTimer = UnityEngine.Random.Range(_tryAIShootTime/2, _tryAIShootTime);
            //StartCoroutine(WaitAITryShoot(_tryAIShootTime));
        }
    }    

    private void CreateWeapon(Weapon prefab, Transform armoPlace)
    {        
        Weapon weapon = Instantiate(prefab, armoPlace.position, armoPlace.rotation, transform);
        weapon.Init(_car);
        _weapons.Add(weapon);        
    }

    public void SetTuningWeapon(int weapons)
    {
        _tuningArmo = weapons;
        _armo = ArmoMax;

        int weaponCount = _weapons.Count;
        for (int i = 0; i < weaponCount; i++)
        {
            _weapons[i].SetTuning(weapons);
        }
    }

    private void OnDestroy()
    {
        if (_isInited)
        { 
            _car.LapsCounter.OnLapStart -= LapsCounter_OnLapStart;
            _car.Hub.Timer.Remove(Shoot);
        }
    }

    private void LapsCounter_OnLapStart(int obj)
    {
        _armo = ArmoMax;
    }

    private void Update()
    {        
        if (Time.timeScale == 0 || _car.Hub.IsPaused)
            return;

        Update_AI();
        Update_Player();
    }

    private void Update_AI()
    {
        if (_car.IsAI)
        {
            // Если бот не виден на экране, нет смысла пускать лучи и стрелять — экономим CPU
            if (!_car.IsVisible)//TODO?
                return;

            _aiShootTimer += Time.deltaTime;
            if (_aiShootTimer >= _tryAIShootTime)
            {
                _aiShootTimer = 0f;
                if (!_car.Hub.Level.Race.Car.IsFinished)
                {
                    TryAIShoot();
                }
            }            
        }
    }

    private void Update_Player()
    {
        if (!_car.IsAI)
        {
            if (_car.InputType == InputType.Player)
            {
                if (Input.GetKeyDown(KeyCode.E) ||
                Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter) ||
                Input.GetKeyDown(KeyCode.Joystick1Button0))
                {
                    TryShoot();
                }
            }

            if (_car.InputType == InputType.Player2)
            {                
                if (Input.GetKeyDown(KeyCode.KeypadEnter) ||
                Input.GetKeyDown(KeyCode.Joystick2Button0))
                {
                    TryShoot();
                }
            }
        }
    }

    private void TryAIShoot()
    {
        if (_armo > 0 &&
            _car.IsAI)
        {
            if (RayDistance < 45)
                TryShoot();
        }
    }

    private void TryShoot()
    {        
        if (_armo == 0)
            return;

        if (_car.IsFinished || !_car.Hub.Level.IsPlaying)
            return;

        if (_car.IsAI)
            _car.Hub.Timer.Add(Shoot, _tryAIShootTime/2);
        else
            Shoot();
    }

    private void Shoot()
    {
        int weaponCount = _weapons.Count;
        bool shooted = false;
        for (int i = 0; i < weaponCount; i++)
        {
            shooted = _weapons[i].TryShoot();
        }

        if (shooted)
        {
            _armo--;
        }
    }
    
    private bool CanShooted(Car enemy)
    {
        Vector3 toEnemy = transform.InverseTransformPoint(enemy.transform.position);
        return toEnemy.magnitude < 40 && //Distance
                toEnemy.z > 3 && //IsForward no back
                toEnemy.x / toEnemy.z < 0.25f; //IsForward no side            
    }

    private float RayDistance
    {
        get
        {
            RaycastHit hit;
            Vector3 from = _rayPosition.position + transform.forward * 3;
            Vector3 direction = transform.forward;
            LayerMask layerMask = _layerMask;// 1 << 11;//Layer Car

            if (Physics.Raycast(from, direction, out hit, 100, layerMask))
            {                
                return hit.distance; 
            }

            return 100;
        }
    }    

    //private IEnumerator WaitAITryShoot(float time)
    //{        
    //    yield return new WaitForSeconds(time);
    //    TryAIShoot();

    //    if (!_car.Hub.Level.Race.Car.IsFinished)
    //        StartCoroutine(WaitAITryShoot(_tryAIShootTime));
    //}
}
