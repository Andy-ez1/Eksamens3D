using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RandomScore : MonoBehaviour
{
    public TMP_Text numberText;
    public TMP_Text bestText;

    private int currentNumber = 0;
    private List<int> bestScores = new List<int>();

    void Start()
    {
        LoadScores();
        ShowBest();
    }

    public void Randomize()
    {
        currentNumber = Random.Range(0, 10001);
        numberText.text = currentNumber.ToString();
    }

    public void Save()
    {
        bestScores.Add(currentNumber);
        bestScores.Sort();
        bestScores.Reverse();

        while (bestScores.Count > 5)
        {
            bestScores.RemoveAt(bestScores.Count - 1);
        }

        SaveScores();
        ShowBest();
    }

    void ShowBest()
    {
        string text = "Best:\n";
        for (int i = 0; i < bestScores.Count; i++)
        {
            text = text + bestScores[i] + "\n";
        }
        bestText.text = text;
    }

    void SaveScores()
    {
        for (int i = 0; i < 5; i++)
        {
            if (i < bestScores.Count)
            {
                PlayerPrefs.SetInt("Score" + i, bestScores[i]);
            }
            else
            {
                PlayerPrefs.SetInt("Score" + i, 0);
            }
        }
        PlayerPrefs.Save();
    }

    void LoadScores()
    {
        for (int i = 0; i < 5; i++)
        {
            int value = PlayerPrefs.GetInt("Score" + i, 0);
            bestScores.Add(value);
        }
        bestScores.Sort();
        bestScores.Reverse();
    }
}