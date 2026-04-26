//LazyCodeX

using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour {

    public float speed = 20.0f; 

    public ControlManager controlmanager;
    Vector2 InputAxes;

    [Header("Audio Settings")]
    public AudioSource gameplayMusic;
    public AudioSource sfxSource;
    public AudioClip collisionSound;

    public GameObject PauseMenuobj;
    public GameObject GameOverMenu;

    // Removed ScoreObj and HighScoreObj references
    private int score = 0; 
    private int highScore = 0;
    private bool alive = true; 
    private bool Paused = false; 
    private bool GameLost = false; 

    private Quaternion calibration; 
    bool revCon = false;
    
    // Removed Cameramovement cammov
    public float hor, vert;

    // Custom style for the GUI
    private GUIStyle guiStyle = new GUIStyle();

    void Start()
    {
        calibration = new Quaternion(PlayerPrefs.GetFloat("quadx"), PlayerPrefs.GetFloat("quady"), PlayerPrefs.GetFloat("quadz"), PlayerPrefs.GetFloat("quadw"));

        highScore = PlayerPrefs.GetInt("HighScore");
        revCon = PlayerPrefs.GetInt("revCon") == 1 ? true : false;

        if (gameplayMusic != null && !gameplayMusic.isPlaying)
        {
            gameplayMusic.Play();
        }

        // Setup GUI Style
        guiStyle.fontSize = 25;
        guiStyle.normal.textColor = Color.white;
        guiStyle.fontStyle = FontStyle.Bold;
    }

    // --- NEW ONGUI DISPLAY ---
    void OnGUI()
    {
        // Display Score (Top Left)
        GUI.Label(new Rect(20, 20, 200, 40), "Score: " + score, guiStyle);
        
        // Display High Score (Top Right)
        GUIStyle rightAlign = new GUIStyle(guiStyle);
        rightAlign.alignment = TextAnchor.UpperRight;
        GUI.Label(new Rect(Screen.width - 220, 20, 200, 40), "High Score: " + highScore, rightAlign);
    }

    Vector3 FixAcceleration (Vector3 acceleration)
    {
        Vector3 fixedAcceleration = calibration * acceleration;
        return (fixedAcceleration);
    }

    void Update()
    {
        Vector3 dir; 
        Vector3 fixeddir; 
        Vector3 position; 

        if (!alive && !GameLost) 
        {
            GameLost = true; 
            Time.timeScale = 0.0f; 

            if (gameplayMusic != null) gameplayMusic.Stop();

            GameOverMenu.SetActive(true); 

            if (score > PlayerPrefs.GetInt("HighScore")) 
            {
                PlayerPrefs.SetInt("HighScore", score);
                highScore = score; // Update local highscore for display
            }
        }

        if (!Paused && !GameLost) 
        {
            dir = new Vector3(0.0f, 0.0f, 0.0f); 
            position = transform.position; 

            speed += 0.25f * Time.deltaTime; 

            GetInput();

            dir.x += InputAxes.x;
            dir.y += InputAxes.y;

            dir += Input.acceleration; 
            fixeddir = FixAcceleration(dir); 

            fixeddir.x = Mathf.Clamp(fixeddir.x * 3.0f, -1.5f, 1.5f);
            fixeddir.y = Mathf.Clamp(fixeddir.y * 3.0f, -1.5f, 1.5f);

            if (revCon)
                fixeddir.y = -fixeddir.y;

            zrotation = Mathf.Lerp(zrotation, -fixeddir.x / 10.0f, Time.deltaTime * 3f);
            xrotation = Mathf.Lerp(xrotation, -fixeddir.y / 10.0f, Time.deltaTime * 3f);

            position.x += fixeddir.x * speed * Time.deltaTime; 
            position.z += speed * Time.deltaTime; 
            position.y += fixeddir.y * speed * 0.66f * Time.deltaTime; 

            transform.position = position;
            transform.rotation = new Quaternion(xrotation, transform.rotation.y, zrotation, transform.rotation.w);

            score = (int)(position.z); 
            RenderSettings.ambientIntensity = 0.5f - ((float)score / 10000.0f); 
        }
    }

    void OnCollisionEnter(Collision collisionInfo)
    {
        if (alive) 
        {
            if (sfxSource != null && collisionSound != null)
            {
                sfxSource.PlayOneShot(collisionSound);
            }
            alive = false;
        }
    }

    public void PauseMenu()
    {
        if (!GameLost)
        {
            if (PauseMenuobj.activeSelf == true)
            {
                PauseMenuobj.SetActive(false);
                Paused = false;
                Time.timeScale = 1.0f;
                if (gameplayMusic != null) gameplayMusic.UnPause();
            }
            else
            {
                PauseMenuobj.SetActive(true);
                Paused = true;
                Time.timeScale = 0.0f;
                if (gameplayMusic != null) gameplayMusic.Pause();
            }
        }
    }

    public void RetryButton() { SceneManager.LoadScene("Flaw"); }
    public void MainMenuButton() { SceneManager.LoadScene("MainMenu"); }

    void GetInput()
    {
        InputAxes.x = controlmanager.horizontal;
        InputAxes.y = controlmanager.vertical;
    }
    
    // Variables for rotation logic
    private float zrotation = 0.0f;
    private float xrotation = 0.0f;
}