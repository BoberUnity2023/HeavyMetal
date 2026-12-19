using UnityEngine;
using UnityEngine.UI;

public class IndicatorMines : PlayerUI
{
    [SerializeField] private Image _indicatorMax;
    [SerializeField] private Image _indicatorProgress;
    [SerializeField] private RocketUI[] _rockets;    

    private void Update()
    {
        int count = _playerCar.WeaponMines.Armo;        

        for (int i = 0; i < _rockets.Length; i++)
        {            
            if (i >= _playerCar.WeaponMines.ArmoMax)
                _rockets[i].Hide();
            else
            {
                if (i >= _playerCar.WeaponMines.Armo)
                    _rockets[i].SetEmpty();
                else
                    _rockets[i].SetFull();
            }
        }

        _indicatorMax.fillAmount = (float)_playerCar.WeaponMines.ArmoMax / 4;
        _indicatorProgress.fillAmount = (float)_playerCar.WeaponMines.Armo / _rockets.Length;
    }
}
