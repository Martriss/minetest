using UnityEngine;

public class World : MonoBehaviour
{
    public Material material;
    public void Start()
    {
        for (int x = 0; x < WorldData.WorldLengthInChunks; x++)
            for (int z = 0; z < WorldData.WorldLengthInChunks; z++)
            {
                new Chunk(x, z, this);
            }
    }

    public int GetCubeType(Vector3 position)
    {
        int groundHeight = Mathf.FloorToInt(Mathf.PerlinNoise((position.x + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale, (position.z + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale) * WorldData.ChunkHeight / 2 + 10);
        if (Mathf.FloorToInt(position.y) < groundHeight)
        {
            return 1;
        }
        return 0;
    }
}
