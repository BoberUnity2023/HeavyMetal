using System.Collections;
using TMPro;
using UnityEngine;

public class LevelEndWindow : WindowBase
{
    [SerializeField] protected Players _player;
    [SerializeField] private Hub _hub;    
    [SerializeField] private TMP_Text _finishText;
    [SerializeField] private TMP_Text _indicatorAddCoins;
    [SerializeField] private GameObject _buttonContinue;
    [SerializeField] private GameObject[] _stars;
    private Car _playerCar;

    protected override void Start()
    {
        Init(_hub.Game);
        base.Start();
        Hide();
        _playerCar = _player == Players.One ? _hub.Race.Car : _hub.Race.Car2;
        StartCoroutine(AfterStart(1));
    }

    private IEnumerator AfterStart(float time)
    {
        yield return new WaitForSeconds(time);
        _hub.Level.Race.OnFinish += Race_OnFinish;
    }

    private void Race_OnFinish(InputType inputType)
    {
        if (_player == Players.One && inputType != InputType.Player)
            return;

        if (_player == Players.Two && inputType != InputType.Player2)
            return;

        Show();
        if (_player == Players.One)
            _hub.Game.UI.Finish();
        _finishText.gameObject.SetActive(true);
        int place = _hub.Result.Place;
        _finishText.text = place.ToString();
        _stars[0].SetActive(place <= 3);
        _stars[1].SetActive(place <= 2);
        _stars[2].SetActive(place == 1);

        if (place <= 3)
        {
            int prize = _hub.Level.Config.FinishCoins[place - 1];
            _indicatorAddCoins.text = "+" + prize;
        }

        if (_player == Players.Two)
        {
            _buttonContinue.SetActive(false);
        }
    }

    public void PressContinue()
    {
        _hub.Game.SceneLoader.LoadScene(2);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _hub.Level.Race.OnFinish -= Race_OnFinish;
    }
}
