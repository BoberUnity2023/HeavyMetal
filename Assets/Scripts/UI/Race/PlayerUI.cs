using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] protected Players _player;
    [SerializeField] protected Hub _hub;    
    protected Car _playerCar;

    protected virtual void Start()
    {
        //_hub = FindFirstObjectByType<Hub>();
        _playerCar = _player == Players.One ? _hub.Race.Car : _hub.Race.Car2;
    }
}
