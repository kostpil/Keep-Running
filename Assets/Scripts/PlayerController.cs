using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    private AudioSource playerAudio;
    private BoxCollider playerCollider;
    private GameManager gameManager;
    private AudioSource cameraAudio;

    [SerializeField] private ParticleSystem explosionParticle;
    [SerializeField] private ParticleSystem dirtParticle;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip crashSound;
    [SerializeField] private AudioClip crouchSound;

    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float gravityModifier = 5f;

    private Vector3 originalColliderSize;
    private Vector3 originalColliderCenter;

    public bool isOnGround = true;
    public bool gameOver = false;
    private bool isCrouching = false;

    void Start()
    {
        Time.timeScale = 1f;

        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        playerCollider = GetComponent<BoxCollider>();

        cameraAudio = Camera.main.GetComponent<AudioSource>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        originalColliderSize = playerCollider.size;
        originalColliderCenter = playerCollider.center;

        Physics.gravity = new Vector3(0, -9.81f * gravityModifier, 0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow) && isOnGround && !gameOver && !isCrouching)
        {
            playerRb.velocity = Vector3.zero;
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
            dirtParticle.Stop();
            playerAudio.PlayOneShot(jumpSound, 4.0f);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) && isOnGround && !gameOver && !isCrouching)
        {
            StartCoroutine(CrouchRoutine());
        }
    }

    IEnumerator CrouchRoutine()
    {
        isCrouching = true;
        playerAnim.SetBool("isCrouching", true);

        if (crouchSound != null)
        {
            playerAudio.PlayOneShot(crouchSound, 1.0f);
        }

        playerCollider.size = new Vector3(originalColliderSize.x, originalColliderSize.y / 2f, originalColliderSize.z);
        playerCollider.center = new Vector3(originalColliderCenter.x, originalColliderCenter.y / 2f, originalColliderCenter.z);

        Vector3 currentRot = transform.eulerAngles;
        transform.eulerAngles = new Vector3(25, currentRot.y, currentRot.z);

        yield return new WaitForSeconds(1.0f);

        playerCollider.size = originalColliderSize;
        playerCollider.center = originalColliderCenter;
        transform.eulerAngles = new Vector3(0, currentRot.y, currentRot.z);

        playerAnim.SetBool("isCrouching", false);
        isCrouching = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle") && !gameOver)
        {
            gameOver = true;
            Debug.Log("Game Over!");

            if (cameraAudio != null)
            {
                cameraAudio.Stop();
            }

            playerAudio.PlayOneShot(crashSound, 1.0f);
            explosionParticle.Play();
            dirtParticle.Stop();

            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);

            StartCoroutine(GameOverRoutine());
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Reward") && !gameOver)
        {
            gameManager.AddScore(1);

            Destroy(other.gameObject);

        }
    }

    IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        gameManager.ShowGameOver();
        Time.timeScale = 0f;
    }
}