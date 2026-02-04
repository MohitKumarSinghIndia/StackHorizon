using UnityEngine;

public class MenuPanel : MonoBehaviour
{
    public void OnStart()
    {
        GameManager.Instance.StartGame();
    }
}
