using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalCollectible : MonoBehaviour
{
    public GameObject successCanvas;
    private bool gameDone = false;

    void Start()
    {
        //Hide the UI since the game is not completed by default
        successCanvas.SetActive(false);
    }

    void Update()
    {
        if (gameDone)
        {
            Time.timeScale = 0;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null)
        {
            gameDone = true;
            successCanvas.SetActive(true);
        }

    }
}
