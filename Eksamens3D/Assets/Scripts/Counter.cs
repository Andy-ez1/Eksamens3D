using UnityEngine;
using TMPro;

public class Counter : MonoBehaviour
{
    public TMP_Text numberText;
    private int number = 25;

    void Start()
    {
        UpdateText();
    }

    public void Subtract()
    {
        number = number - 4;
        Clamp();
        UpdateText();
    }

    public void Multiply()
    {
        number = number * 2;
        Clamp();
        UpdateText();
    }

    void Clamp()
    {
        if (number < 0)
        {
            number = 0;
        }
        if (number > 50)
        {
            number = 50;
        }
    }

    void UpdateText()
    {
        numberText.text = number.ToString();
    }
}