//LazyCodeX




using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class MenuManager : MonoBehaviour
{
    public GameObject SettingsMenu;
    public GameObject HighScore;
    public GameObject ToggleObject;

    public Image SoundImage;
    public Sprite soundOn, soundOff;

    private bool GameLaunched = false;
    private Text hscoretext;

    private Quaternion calibrationQuaternion;

    void AccCalibration()
    {
        Vector3 accelerationSnapshot = Input.acceleration;

        Quaternion rotateQuaternion = Quaternion.FromToRotation(
            new Vector3(0.0f, 0.0f, -1.0f),
            accelerationSnapshot
        );

        calibrationQuaternion = Quaternion.Inverse(rotateQuaternion);

        PlayerPrefs.SetFloat("quadx", calibrationQuaternion.x);
        PlayerPrefs.SetFloat("quady", calibrationQuaternion.y);
        PlayerPrefs.SetFloat("quadz", calibrationQuaternion.z);
        PlayerPrefs.SetFloat("quadw", calibrationQuaternion.w);
    }

    void Start()
    {
        Time.timeScale = 1.0f;

        hscoretext = HighScore.GetComponent<Text>();
        hscoretext.text = "HIGH SCORE " + PlayerPrefs.GetInt("HighScore");

        AccCalibration();

        ToggleObject.GetComponent<Toggle>().isOn = PlayerPrefs.GetInt("revCon") == 1;
        CheckButton();
    }

    public void ReversedControls()
    {
        PlayerPrefs.SetInt("revCon",
            ToggleObject.GetComponent<Toggle>().isOn ? 0 : 1);
    }

    public void LaunchGame()
    {
        GameLaunched = true;
    }

    public void ShowParam()
    {
        SettingsMenu.SetActive(!SettingsMenu.activeSelf);
    }

    public void SetAcc()
    {
        AccCalibration();
    }

    void Update()
    {
        if (GameLaunched)
        {
            float fog = RenderSettings.fogEndDistance;

            if (fog <= 0.0f)
            {
                SceneManager.LoadScene("Flaw");
            }
            else
            {
                fog -= 150.0f * Time.deltaTime;
            }

            RenderSettings.fogEndDistance = fog;
        }
    }

    public void SoundButton()
    {
        if (PlayerPrefs.GetInt("sound") == 0)
            PlayerPrefs.SetInt("sound", 1);
        else
            PlayerPrefs.SetInt("sound", 0);

        CheckButton();
    }

    void CheckButton()
    {
        if (PlayerPrefs.GetInt("sound") == 0)
        {
            AudioListener.pause = true;
            SoundImage.overrideSprite = soundOff;
        }
        else
        {
            AudioListener.pause = false;
            SoundImage.overrideSprite = soundOn;
        }
    }
}