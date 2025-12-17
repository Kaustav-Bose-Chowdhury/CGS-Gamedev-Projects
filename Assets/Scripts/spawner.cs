using UnityEngine;

public class spawner : MonoBehaviour
{
    public Object prefab;
    public float spawnDelay=5f;
    public float spawnCount=5f;
    
    private float nextSpawnTime=0f;
    private float count=0f;

    void FixedUpdate()
    {
        if (Time.fixedTime >= nextSpawnTime && count<spawnCount)
        {
            Object.Instantiate(prefab,GetComponent<Transform>().position,Quaternion.identity);
            nextSpawnTime+=spawnDelay;
            count++;
        }
    }
}
