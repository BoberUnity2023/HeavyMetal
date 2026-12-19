using UnityEngine;

public class UIPlayerScaler : MonoBehaviour
{
    [SerializeField] private Hub _hub;
    [SerializeField] private Transform[] _scaledUis;

    void Start()
    {
        if (_hub.Game.Players == Players.Two)
        {
            foreach (Transform item in _scaledUis)
            {
                item.localScale = Vector3.one * 1.7f;
            }
        }
    }
}
