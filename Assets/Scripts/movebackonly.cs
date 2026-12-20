using UnityEngine;

public class MoveBackgroundOnly : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    private PlayerController playerControllerScript;

    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    void Update()
    {
        if (playerControllerScript.gameOver == false)
        {
            transform.position += Vector3.back * speed * Time.deltaTime;
        }
    }
}