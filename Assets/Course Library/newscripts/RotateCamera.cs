using UnityEngine;

public class Cmaera : MonoBehaviour
{
public float rotationspeed ;
  // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalinput = Input.GetAxis("Horizontal");
        transform.Rotate (Vector3.up* horizontalinput * rotationspeed * Time.deltaTime);
    }
}
