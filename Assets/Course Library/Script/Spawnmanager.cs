using Unity.Collections;
using UnityEngine;

public class Spawnmanager : MonoBehaviour
{
    public GameObject obstacleprefabs;
    private Vector3 spawnpos = new Vector3(25, 0,0);
    private float spawndelay=3;
    private float delayrate=2;
   private PlayerController playerControllerscript; 
        void Start()
    {
        InvokeRepeating("Spawnobstacle",spawndelay,delayrate);
         playerControllerscript=GameObject.Find("Player").GetComponent<PlayerController>(); 
    }

    // Update is called once per frame
    void Update()
    {

    }
    void Spawnobstacle(){
    if(playerControllerscript.gameOver==false)
       Instantiate(obstacleprefabs,spawnpos,obstacleprefabs.transform.rotation);
    }
}
