using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Pinball : MonoBehaviour
{
    public TMP_Text scoreText;
    public float force = 500f;

    private Rigidbody rb;
    private int score = 0;
    private bool forceUsed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        UpdateScore();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && forceUsed == false)
        {
            rb.AddForce(Vector3.left * force);
            forceUsed = true;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("Pinball");
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Target")
        {
            score = score + 6;
            UpdateScore();
        }
    }

    void UpdateScore()
    {
        scoreText.text = "Score:" + score;
    }
}