using UnityEngine;

public class Spawning : MonoBehaviour
{
    public GameObject enemy;// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(enemy, Generationpoint(), enemy.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private Vector3 Generationpoint()
    {
        float spawnposx = Random.Range(-9, 9);
        float spawnposz = Random.Range(-9, 9);
        Vector3 randompos = new Vector3(spawnposx, 0, spawnposz);
        return randompos;
    }

}
