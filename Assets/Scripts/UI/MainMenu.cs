using UnityEngine;
using UnityEngine.UI;

public class MainMenu : WindowBase
{
    [SerializeField] private Garage _garage;
    [SerializeField] private Button _buttonNewGame;
    [SerializeField] private Button _buttonContinue;
    [SerializeField] private Button _buttonPlayers1;
    [SerializeField] private Button _buttonPlayers2;

    public override void Show()
    {
        base .Show();
        bool gameStarted = IsGameStarted;
        _buttonContinue.interactable = gameStarted;
        _buttonPlayers1.gameObject.SetActive(_game.Players == Players.One);
        _buttonPlayers2.gameObject.SetActive(_game.Players == Players.Two);
    }

    protected override void SelectFirst(GameObject firstSelected)
    {
        Button button = IsGameStarted ? _buttonContinue : _buttonNewGame;
        base.SelectFirst(button.gameObject);
    }

    public void OnPressNewGame()
    {
        Debug.Log("Press New Game");
        _game.Sound.Play(SoundClip.Click);
        _game.UI.NavigationEnd();
        _garage.RemoveCars();
        PlayerPrefs.DeleteAll();               
        PlayerPrefs.SetInt("GameStarted", 1);
        _game.Saves.Coins = _game.ConfigGame.StartCoins;
        OnPressContinue();
    }

    public void OnPressContinue()
    {
        Debug.Log("Press Continue");
        _game.Sound.Play(SoundClip.Click);
        _game.UI.NavigationEnd();
        Hide();
        _garage.PressGame();
    }

    public void OnPressSettings()
    {
        Debug.Log("Press Settings");
        _game.Sound.Play(SoundClip.Click);
        _game.UI.NavigationEnd();
        Hide();
        _garage.WindowSettings.Show();
    }

    public void OnPressControl()
    {
        Debug.Log("Press Control");
        _game.Sound.Play(SoundClip.Click);
        _game.UI.NavigationEnd();
        Hide();
        _garage.WindowControl.Show();
    }

    public void OnPressPlayers1()
    {
        _buttonPlayers1.gameObject.SetActive(false);
        _buttonPlayers2.gameObject.SetActive(true);
        _game.Players = Players.Two;
    }

    public void OnPressPlayers2()
    {
        _buttonPlayers2.gameObject.SetActive(false);
        _buttonPlayers1.gameObject.SetActive(true);
        _game.Players = Players.One;
    }

    public void OnPressAboutGame()
    {
        Debug.Log("Press About Game");
        _game.Sound.Play(SoundClip.Click);
        _game.UI.NavigationEnd();
        Hide();
        _garage.WindowAboutGame.Show();
    }

    public void OnPressQuitGame()
    {
        Debug.Log("Press Quit");
        _game.Sound.Play(SoundClip.Click);
        Application.Quit();
    }

    private bool IsGameStarted => PlayerPrefs.GetInt("GameStarted", 0) == 1;
}
