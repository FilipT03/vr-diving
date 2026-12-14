using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DiveComputer : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI depthText;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI goalText;

    [Header("References")]
    [SerializeField] private Transform depthReferenceTransform;
    [Tooltip("What water depth should the start position represent.")]
    [SerializeField] private float startDepth;


    private float startYPosition;

    private void Awake()
    {
        startYPosition = depthReferenceTransform.position.y;
    }

    private void Update()
    {
        float depth = startDepth + depthReferenceTransform.position.y - startYPosition;
        depthText.text = depth.ToString("F1", CultureInfo.InvariantCulture) + "m";

        float sceneSeconds = Time.timeSinceLevelLoad;
        TimeSpan timeSpan = TimeSpan.FromSeconds(sceneSeconds);
        timeText.text = timeSpan.ToString(@"hh\:mm\:ss");
    }
}
