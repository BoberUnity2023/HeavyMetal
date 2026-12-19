using UnityEngine;
using UnityEngine.UI;

public class IndicatorRocket : PlayerUI
{
    [SerializeField] private Image _indicatorMax;
    [SerializeField] private Image _indicatorProgress;
    [SerializeField] private RocketUI[] _rockets;    

    private void Update()
    {
        int count = _playerCar.RocketGun.Armo;        

        for (int i = 0; i < _rockets.Length; i++)
        {            
            if (i >= _playerCar.RocketGun.ArmoMax)
                _rockets[i].Hide();
            else
            {
                if (i >= _playerCar.RocketGun.Armo)
                    _rockets[i].SetEmpty();
                else
                    _rockets[i].SetFull();
            }
        }

        _indicatorMax.fillAmount = (float)_playerCar.RocketGun.ArmoMax / 8;
        _indicatorProgress.fillAmount = (float)_playerCar.RocketGun.Armo/ _rockets.Length;
    }
}
