using UnityEngine;

public class progen : MonoBehaviour
{
    public GameObject[] chunks;
    public float chunkLength = 20f;

    private Transform playerTransform;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        for (int i = 0; i < chunks.Length; i++)
        {
            chunks[i].SetActive(true);
            chunks[i].transform.position = new Vector3(i * chunkLength, 0, 0);
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        for (int i = 0; i < chunks.Length; i++)
        {
            if (chunks[i].transform.position.x < playerTransform.position.x - (chunkLength * 1.5f))
            {
                RecycleChunk(chunks[i]);
            }
        }
    }

    void RecycleChunk(GameObject chunk)
    {
        float maxX = -Mathf.Infinity;
        foreach (GameObject c in chunks)
        {
            if (c.transform.position.x > maxX)
            {
                maxX = c.transform.position.x;
            }
        }

        chunk.transform.position = new Vector3(maxX + chunkLength, 0, 0);
    }
}