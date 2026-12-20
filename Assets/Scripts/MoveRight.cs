using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float leftBoundary = -15f; 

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

        if (transform.position.z < leftBoundary)
        {
            Destroy(gameObject);
        }
    }
}