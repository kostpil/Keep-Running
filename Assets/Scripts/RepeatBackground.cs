using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPosition;
    [SerializeField] private float resetDistance = 50f; 

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Ελέγχουμε την απόσταση Z
        if (transform.position.z < startPosition.z - resetDistance)
        {
            transform.position = startPosition;
        }
    }
}