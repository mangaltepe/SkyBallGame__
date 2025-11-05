using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
        public float jumpforce=10f;
        public float gravitymodifier;
        public bool isonground = true; // Start is called once before the first execution of Update after the MonoBehaviour is created
    
        public bool gameOver = false;
        private Animator playerAn;
    void Start()
    {
    playerAn=GetComponent<Animator>();
    playerRb= GetComponent<Rigidbody>();
    Physics.gravity *= gravitymodifier;
    }

    // Update is called once per frame
    void Update()
    {
    
    if(Input.GetKeyDown(KeyCode.Space) && isonground)
    {
    playerAn.SetTrigger("Jump_trig");
    playerRb.AddForce(Vector3.up * jumpforce,ForceMode.Impulse);
    isonground=false;
    }}
    private void OnCollisionEnter(Collision collision)
    {
     if(collision.gameObject.CompareTag("Ground"))
{
       isonground=true;
    } else if (collision.gameObject.CompareTag("Obstacle"))
    {
    gameOver = true;
    Debug.Log("Game over");
    }}}
