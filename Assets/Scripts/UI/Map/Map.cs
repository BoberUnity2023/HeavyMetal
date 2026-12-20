using UnityEngine;

public class Map : PlayerUI
{
    [SerializeField] private Transform _pointPlayer;
    [SerializeField] private Transform _pointPlayerOther;
    [SerializeField] private Transform[] _pointEnemies;
    [SerializeField] private GameObject[] _maps;
    [SerializeField] private Vector2[] _offsets;
    private Car _playerOther;

    protected override void Start()
    {
        base.Start(); 
        ShowMap();
    }

    private void Update()
    {        
        //Vector2 offset = _offsets[_hub.Game.CurrentLevel - 1];
        
        Car player = _playerCar;
        SetPointToCar(_pointPlayer, player);
        
        if (_hub.Game.Players == Players.Two)
        { 
            SetPointToCar(_pointPlayerOther, _playerOther); 
        }

        for (int i = 0; i < _hub.Level.Race.Enemies.Count; i++)
        {
            Car enemy = _hub.Level.Race.Enemies[i];
            SetPointToCar(_pointEnemies[i], enemy);
            //_pointEnemies[i].localPosition = new Vector3(-enemy.position.x + offset.x, -enemy.position.z + offset.y, 0);
        }

        if (_hub.Game.Players == Players.Two && _player == Players.One)
        {
            SetPointToCar(_pointEnemies[2], _hub.Race.Car2);
        }

        if (_hub.Game.Players == Players.Two && _player == Players.Two)
        {
            SetPointToCar(_pointEnemies[2], _hub.Race.Car);
        }
    }

    private void SetPointToCar(Transform point, Car car)
    {
        int track = _hub.Level.Config.Track - 1;
        Vector2 offset = _offsets[track/*_hub.Game.CurrentLevel - 1*/];
        point.localPosition = new Vector3(-car.transform.position.x + offset.x, -car.transform.position.z + offset.y, 0);
    }

    private void ShowMap()
    {
        int track = _hub.Level.Config.Track - 1;
        for (int i = 0; i < _maps.Length; i++)
        {
            _maps[i].SetActive(i == track/*_hub.Game.CurrentLevel - 1*/);
        }

        if (_hub.Game.Players == Players.One)
            _pointPlayerOther.gameObject.SetActive(false);

        if (_hub.Game.Players == Players.Two)        
            _playerOther = _player == Players.One ? _hub.Race.Car2 : _hub.Race.Car;
    }
}
