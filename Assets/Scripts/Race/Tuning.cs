using System;
using UnityEngine;

[Serializable] public class TiresArray
{ 
    [SerializeField] private GameObject[] _tires;
    public GameObject[] Tires => _tires;
}

public class Tuning : MonoBehaviour
{
    [SerializeField] private GameObject[] _engines;
    [SerializeField] private GameObject[] _shields;
    //[SerializeField] private GameObject _defaultWeapon;
    //[SerializeField] private GameObject[] _weapons;    
    [SerializeField] private TiresArray[] _tireArrays;
    [SerializeField] private GameObject[] _shield;
    private Car _car;
    private GameController _game;

    public void Init(Car car, GameController game)
    {        
        _car = car;
        _game = game;
        CheckByConfig();
        SetTuning();
    }

    public void SetTuning()
    {
        int engine = _game.Saves.GetTuning(_car.CarType, TuningType.Engine);
        int shields = _game.Saves.GetTuning(_car.CarType, TuningType.Shields);
        int tires = _game.Saves.GetTuning(_car.CarType, TuningType.Tires);
        int weapons = _game.Saves.GetTuning(_car.CarType, TuningType.Weapons);
        int nitro = _game.Saves.GetTuning(_car.CarType, TuningType.Nitro);
        int mines = _game.Saves.GetTuning(_car.CarType, TuningType.Mines);
        int shield = _game.Saves.GetTuning(_car.CarType, TuningType.Shield);

        SetEngine(engine);
        SetShields(shields);
        SetTires(tires);
        SetWeapons(weapons);
        SetNitro(nitro);
        SetMines(mines);
        SetShield(shield);
    }

    public void SetEngine(int engine)
    {
        for (int i = 0; i < _engines.Length; i++)
        {
            _engines[i].SetActive(i == engine - 1);            
        }

        if (_car.Mode == Mode.Track && !_car.IsAI)
        {
            ConfigCar configCar = _game.ConfigGame.Car(_car.CarType);
            int tuningTorque = engine * (int)configCar.Tuning.Engine.Power;
            _car.Control.TuningTorque = tuningTorque;            
        }
    }

    public void SetShields(int shields)
    {
        for (int i = 0; i < _shields.Length; i++)
        {
            _shields[i].SetActive(i < shields);
        }
    }

    public void SetTires(int tires)
    {
        if (_car.Mode == Mode.Track)
        {
            for (int i = 0; i < _car.WheelSkids.Length; i++)
            {
                _car.WheelSkids[i].TuningFactor = 1 + tires * 0.1f;               
            }
        }

        if ( _car.Mode == Mode.Garage)
        {
            float height = tires < 2 ? 0 : 0.15f;
            _car.transform.localPosition = Vector3.up * height;
        }

        for (int i = 0; i < _tireArrays.Length; i++)
        {
            bool isActive = tires == i;
            
            GameObject[] tiresList = _tireArrays[i].Tires;
            int tiresCount = tiresList.Length;

            for (int j = 0; j < tiresCount; j++)
            {
                if (tiresList[j] != null)
                    tiresList[j].SetActive(isActive);
            }
        }
    }

    public void SetWeapons(int weapons)
    {
        _car.RocketGun.SetTuningWeapon(weapons);
    }

    public void SetNitro(int nitro)
    {
        ConfigCar configCar = _game.ConfigGame.Car(_car.CarType);
        float time = configCar.Tuning.Nitro.Power * nitro;
        _car.Nitro.AddTuningTime(time);
    }

    public void SetMines(int weapons)
    {
        ConfigCar configCar = _game.ConfigGame.Car(_car.CarType);
        float time = configCar.Tuning.Mines.Power * weapons;
        _car.WeaponMines.SetTuningWeapon(weapons);
    }

    public void SetShield(int shields)
    {
        //TODO
    }

    private void CheckByConfig()
    {
        if (Application.platform != RuntimePlatform.WindowsEditor)
            return;

        string carType = _car.CarType.ToString();
        ConfigCar configCar = _game.ConfigGame.Car(_car.CarType);
        int engineMax = configCar.Tuning.Engine.CountMax;
        if (_engines.Length != engineMax)
            Debug.LogError("No Equal Settings Car! " + carType + " Engine: Prefab: " + _engines.Length + "/ Config: " + engineMax);

        int shieldsMax = configCar.Tuning.Shields.CountMax;
        if (_shields.Length != shieldsMax)
            Debug.LogError("No Equal Settings Car!:" + carType + " Shields: Prefab: " + _shields.Length + "/ Config: " + shieldsMax);

        int weaponsMax = configCar.Tuning.Weapon.CountMax;
        int armoPrefabMax = _game.ConfigGame.WeaponPrefabs[0].Tunings.Length;
        if (armoPrefabMax - 1 != weaponsMax)
            Debug.LogError("No Equal Settings Car!" + carType + "  Weapon: Prefab: " + (armoPrefabMax - 1) + "/ Config: " + weaponsMax);

        int tiresMax = configCar.Tuning.Tires.CountMax;
        if (_tireArrays.Length - 1 != tiresMax)
            Debug.LogError("No Equal Settings Car!" + carType + "  Tires: Prefab: " + (_tireArrays.Length - 1) + "/ Config: " + tiresMax);

        int shieldMax = configCar.Tuning.Shield.CountMax;
        if (_shield.Length != shieldMax)
            Debug.LogError("No Equal Settings Car!:" + carType + " Shield: Prefab: " + _shield.Length + "/ Config: " + shieldMax);

    }
}
