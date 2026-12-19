using UnityEngine;

public class ControllerPlayers : MonoBehaviour
{
    [SerializeField] private Hub _hub;
    [SerializeField] private GameObject[] _player2canvases;

    private void Start()
    {
        foreach (GameObject canvas in _player2canvases)
            canvas.SetActive(_hub.Game.Players == Players.Two);        
    }
}
