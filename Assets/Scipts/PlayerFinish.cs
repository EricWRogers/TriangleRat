using UnityEngine;
using UnityEngine.SceneManagement; //Use of scenes needed

public class PlayerFinish : MonoBehaviour
{
    public GameObject winPanel;
    public string nextScene;

    void OnTriggerEnter(Collider _other)
    {
        if (_other.gameObject.tag == "Player")
        {
            Debug.Log("Game object collision has been recieved.");
            Time.timeScale = 0.0f;
            winPanel.SetActive(true);
        }
    }

    public void NextLevel()
    {
        Debug.Log("User has selected to go to the Next Level.");
        SceneManager.LoadScene(nextScene);
    }


    // Update is called once per frame
    public void MainMenu()
    {
        Debug.Log("User has selected to go back to Main Menu.");
        SceneManager.LoadScene("Wills_Scene");
    }
}
