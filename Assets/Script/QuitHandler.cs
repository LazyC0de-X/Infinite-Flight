using UnityEngine;

public class QuitHandler : MonoBehaviour
{
    void Update()
    {
        // Check for "Escape" key
        // On Windows/Mac, this is the Esc key.
        // On Android, this is the hardware 'Back' button.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    public void QuitGame()
    {
        // Log it so you can see it working in the Unity Editor 
        // (Application.Quit does nothing inside the Editor)
        Debug.Log("Quitting Application...");

        // Closes the built application
        Application.Quit();

        // If you are testing in the Unity Editor, this line will stop Play Mode
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}