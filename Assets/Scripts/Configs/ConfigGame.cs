using UnityEngine;

public enum GameVersion
{
    Demo,
    Full
}

[CreateAssetMenu(fileName = "Game", menuName = "Configs/ConfigGame")]

public class ConfigGame : ScriptableObject
{
    [SerializeField] private GameVersion _gameVersion;
    [SerializeField] private Platform _platform;
    [SerializeField] private GameLanguage _language;
    [SerializeField] private int _startCoins;
    [SerializeField] private bool _isOpenAllLevels;
    [SerializeField] private ConfigCar[] _cars;
    [SerializeField] private Weapon[] _weaponPrefabs;

    public GameVersion GameVersion => _gameVersion;

    public Platform Platform => _platform;

    public GameLanguage Language => _language;

    public int StartCoins => _startCoins;

    public bool IsOpenAllLevels => _isOpenAllLevels;

    public ConfigCar[] Cars => _cars;  

    public Weapon[] WeaponPrefabs => _weaponPrefabs;

    public ConfigCar Car(CarType carType)
    {        
        foreach (ConfigCar car in _cars)
        {
            if (car.CarType == carType)
                return car;
        }

        Debug.LogError("Config " + carType.ToString() + " was not founded!");
        return null;
    } 
    
    public int MaxPower
    {
        get
        {
            int output = 0;
            foreach(ConfigCar car in _cars)
            {
                int maxPower = car.MotorTorque + (int)(car.Tuning.Engine.Power * car.Tuning.Engine.CountMax);
                output = Mathf.Max(output, maxPower);
            }

            return output;
        }
    }
}
