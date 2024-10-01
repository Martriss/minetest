using UnityEngine;

public class World : MonoBehaviour
{
    public Transform player;
    public Material material;

    public void Start()
    {
        for (int x = 0; x < WorldData.WorldLengthInChunks; x++)
            for (int z = 0; z < WorldData.WorldLengthInChunks; z++)
            {
                new Chunk(x, z, this, 6);
            }
        player.position = new(WorldData.WorldLengthInCubes / 2, WorldData.ChunkHeight / 2, WorldData.WorldLengthInCubes / 2);

    }

    public int GetCubeType(Vector3 position)
    {
        if (position.x < 0 || position.x > WorldData.WorldLengthInCubes - 1 || position.z < 0 || position.z > WorldData.WorldLengthInCubes - 1)
            return 0;
        int groundHeight = Mathf.FloorToInt(Mathf.PerlinNoise((position.x + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale, (position.z + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale) * WorldData.ChunkHeight / 2 + 10);
        if (Mathf.FloorToInt(position.y) < groundHeight)
        {
            return 1;
        }
        return 0;
    }
}
