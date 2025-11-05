using UnityEngine;

public class Moveleft : MonoBehaviour
{
    private float speed =5f;
    public float leftbound = -15;
    private PlayerController playerControllerscript;
    void Start()
    {
        playerControllerscript=GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(playerControllerscript.gameOver==false)
        transform.Translate(Vector3.left * Time.deltaTime * speed);
        if (transform.position.x < leftbound && gameObject.CompareTag("Obstacle"))
        {
        Destroy(gameObject);
        }
    }
}
