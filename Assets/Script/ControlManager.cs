//LazyCodeX

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlManager : MonoBehaviour
{
    FloatingJoystick joystick;
    public float horizontal, vertical;
    float cahe;
    void Awake()
    {
        joystick = GameObject.Find("Floating Joystick").GetComponent<FloatingJoystick>();
    }

    private void Update()
    {
            horizontal = joystick.Horizontal;
            vertical = joystick.Vertical;
    }
}
