using UnityEngine;
using UnityEngine.UI;

public class IndicatorNitro : PlayerUI
{
    [SerializeField] private Image _indicatorNitro;
    [SerializeField] private GameObject _iconOn;

    private void Update()
    {
        _indicatorNitro.fillAmount = _playerCar.Nitro.FillProgress * 4;
        _iconOn.SetActive(_playerCar.Nitro.FillProgress > 0);
    }
}
