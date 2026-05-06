using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public List<GameObject> cameras = new List<GameObject>();
    private float timer = 0f;
    private int currentCamIndex = 0;

    void Start()
    {
        if (cameras.Count < 4)
        {
            Debug.LogWarning("DÝKKAT: " + gameObject.name + " isimli objede yeterli kamera yok! Script kendini kapattý.");
            this.enabled = false;
            return;
        }

        for (int i = 0; i < cameras.Count; i++)
        {
            cameras[i].SetActive(i == 0);
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 1f && timer < 3f && currentCamIndex != 1)
        {
            SwitchCamera(1);
        }
        else if (timer >= 3f && timer < 6f && currentCamIndex != 2)
        {
            SwitchCamera(2);
        }
        else if (timer >= 6f && timer < 9f && currentCamIndex != 3)
        {
            SwitchCamera(3);
        }
        else if (timer >= 9f && timer < 12f && currentCamIndex != 0)
        {
            SwitchCamera(0);
        }
        else if (timer >= 12f && currentCamIndex != 2)
        {
            SwitchCamera(2);
        }
    }

    void SwitchCamera(int newIndex)
    {
        cameras[currentCamIndex].SetActive(false);
        cameras[newIndex].SetActive(true);
        currentCamIndex = newIndex;
    }
}