using System;
using System.Collections;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerControllerx : MonoBehaviour
{
    private float speed = 5; // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject focalpoint;
    Rigidbody playerRB;
    private GameObject powerup;
    public Boolean haspower;
    private float power = 15.0f;
    public GameObject signup;
private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            haspower = true;
            signup.gameObject.SetActive(true);
            Destroy(other.gameObject);
            StartCoroutine(PowerUpcountdownroutine());

        }

    }

    IEnumerator PowerUpcountdownroutine()
    {
        yield return new WaitForSeconds(7);
        haspower = false;
        signup.gameObject.SetActive(false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody enemyRB = collision.gameObject.GetComponent<Rigidbody>();
        UnityEngine.Vector3 tersvector = (collision.gameObject.transform.position - transform.position);

        if (collision.gameObject.CompareTag("Enemy") && haspower)
            Debug.Log("çarpıştın" + collision.gameObject.name + "ve power" + haspower);
        enemyRB.AddForce(tersvector * power, ForceMode.Impulse);

    }
   
    void Start()
    {
        playerRB = GetComponent<Rigidbody>();
        focalpoint = GameObject.Find("Focal point");
    }

    // Update is called once per frame
    void Update()
    {
        float forwardinput = Input.GetAxis("Vertical");
        playerRB.AddForce(focalpoint.transform.forward * forwardinput * speed);
        signup.transform.position = transform.position;
    }
}



