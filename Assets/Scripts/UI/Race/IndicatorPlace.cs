using TMPro;
using UnityEngine;

public class IndicatorPlace : PlayerUI
{    
    [SerializeField] private TMP_Text _indicator;
    [SerializeField] private TMP_Text _indicatorAll;
    private int _lastDisplayedPlace = -1;
    private bool _hasFinishedDisplayed = false;

    protected override void Start()
    {
        base.Start();
        int enemeies = _hub.Level.Config.Enemies.Length;
        int countPlayers = _hub.Game.Players == Players.One ? enemeies + 1 : enemeies + 2;        
        _indicatorAll.text = countPlayers.ToString();        
    }

    private void Update()
    {
        if (_playerCar.IsFinished)
        {
            if (!_hasFinishedDisplayed)
            {
                _indicator.text = "";
                _hasFinishedDisplayed = true;
            }
            return;
        }

        int currentPlace = _playerCar.Place;

        if (currentPlace != _lastDisplayedPlace)
        {
            _indicator.text = currentPlace.ToString(); ;
            
            _lastDisplayedPlace = currentPlace;
        }        
    }
}
