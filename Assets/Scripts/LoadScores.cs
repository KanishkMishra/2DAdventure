using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;


public class LoadScores : MonoBehaviour
{
    public TMP_Text score1, score2, score3, name1, name2, name3;
    private string emptyScore = "--:--";
    private string emptyName = "AAA";
    void Start()
    {
        score1.text = floatToClock(PlayerPrefs.GetFloat("Score1"));
        score2.text = floatToClock(PlayerPrefs.GetFloat("Score2"));
        score3.text = floatToClock(PlayerPrefs.GetFloat("Score3"));

        name1.text = PlayerPrefs.GetString("Name1");
        name2.text = PlayerPrefs.GetString("Name2");
        name3.text = PlayerPrefs.GetString("Name3");

        if (score1.text=="16:40" || score1.text == "00:00")
        {
            score1.text = emptyScore;
        }

        if (score2.text == "16:40" || score2.text == "00:00")
        {
            score2.text = emptyScore;
        }

        if (score3.text == "16:40" || score3.text == "00:00")
        {
            score3.text = emptyScore;
        }

        if (name1.text == "")
        {
            name1.text = emptyName;
        }
        if (name2.text == "")
        {
            name2.text = emptyName;
        }
        if (name3.text == "")
        {
            name3.text = emptyName;
        }

        name1.text = name1.text.Substring(0, 3);
        name2.text = name2.text.Substring(0, 3);
        name3.text = name3.text.Substring(0, 3);
    }

    string floatToClock(float _currentTime) {
        TimeSpan time = TimeSpan.FromSeconds(_currentTime);
        string _text = time.Minutes.ToString("D2") + ":" + time.Seconds.ToString("D2");
        return _text;
    }
}
