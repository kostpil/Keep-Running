using UnityEngine;

public class ScrollRoad : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 0.5f;

    private Renderer rend;
    private PlayerController playerControllerScript;

    void Start()
    {
        rend = GetComponent<Renderer>();
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void Update()
    {
        if (playerControllerScript.gameOver == false)
        {
            float offset = Time.time * scrollSpeed;
            rend.material.mainTextureOffset = new Vector2(0, offset);
        }
    }
}