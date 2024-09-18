using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    public GameObject cube;
    public int width = 20;
    public int depth = 20;
    public int height = 20;
    public float noiseScale = 0.1f;

    // Start is called before the first frame update
    void Start()
    {
        for (int x = -width / 2; x <= width / 2; x++)
            for (int z = -depth / 2; z <= depth / 2; z++)
            {
                float y = Mathf.PerlinNoise(x * noiseScale, z * noiseScale) * height;
                Instantiate(cube, new Vector3(x, (int)y, z), Quaternion.identity, this.transform);
            }
    }
}
