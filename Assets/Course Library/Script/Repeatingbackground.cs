 using UnityEngine;

public class Repeatingbackground : MonoBehaviour
{
    private Vector3 startpos;
    private float repeatwidth;
    void Start()
    {
        startpos=transform.position;
        repeatwidth=GetComponent<BoxCollider>().size.x;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < startpos.x-repeatwidth)
        {
        transform.position = startpos;
        }
    }
} 
