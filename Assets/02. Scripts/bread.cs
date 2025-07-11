using UnityEngine;

public class CharacterDirection : MonoBehaviour
{
    public Sprite Up;
    public Sprite Down;
    public Sprite Left;
    public Sprite Right;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            sr.sprite = Up;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            sr.sprite = Down;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            sr.sprite = Left;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            sr.sprite = Right;
        }
    }
}
