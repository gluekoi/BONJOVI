using UnityEngine;

public class QuitManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void QuitGame()
    {
        Debug.Log("Game quitting");
        Application.Quit();
    }
}
