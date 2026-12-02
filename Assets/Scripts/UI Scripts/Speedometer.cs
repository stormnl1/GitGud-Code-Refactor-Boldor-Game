using UnityEngine;
using TMPro;
using System;

public class Speedometer : MonoBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private GameObject speedArrowRotationPoint;

    [SerializeField] private float Speed;
    [SerializeField] private float Rotation;
    private Quaternion startingRotation;
        

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingRotation = speedArrowRotationPoint.transform.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        SpeedText();
        SpeedArrowRotation();
        Debug.Log($"Speed: {Speed}, Rotation: {Rotation}");
    }

    private void SpeedText()
    {
        Speed = player.linearVelocity.magnitude * 3.6f; // gets players velocity multiplied by 3.6 to convert to km/h
        int _speed = Convert.ToInt32(Speed); //converts Speed to int
        speedText.text = _speed.ToString() + "km/h"; 
    }

    private void SpeedArrowRotation()
    {
        Rotation = -Mathf.Clamp(Speed, 0f, 180f);
        speedArrowRotationPoint.transform.localRotation = startingRotation * Quaternion.Euler(0f, 0f, Rotation);
    }
}
