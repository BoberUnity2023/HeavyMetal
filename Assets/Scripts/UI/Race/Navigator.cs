using UnityEngine;
using UnityEngine.UI;

public class Navigator : PlayerUI
{
    [SerializeField] private Image _back;
    [SerializeField] private float _showTime;
    private float _backTime;

    private void Update()
    {
        if (_playerCar.IsFinished ||
            _playerCar.LapsCounter.IsWayCompleted ||
            _playerCar.Speed < 1)
        {
            _back.gameObject.SetActive(false);            
            return;
        }

        bool isPointBack = _playerCar.LapsCounter.RelativePointPosition.z < 0;
        if (!isPointBack)
        {
            _back.gameObject.SetActive(false);
            _backTime = 0;
            return;
        }

        _backTime += Time.deltaTime;
        _back.gameObject.SetActive(_backTime > _showTime);
    }
}
