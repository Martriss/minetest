using System.Collections.Generic;
using UnityEngine;

public class World : MonoBehaviour
{
    public Transform player;
    public Material material;
    public int seed;
    public List<BlockType> blockTypes;
    private int internalSeed;
    public void Start()
    {
        GenerateWorld();
    }

    public void Update()
    {
        if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.R))
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
            GenerateWorld();
        }
    }

    private void GenerateWorld()
    {
        internalSeed = seed == 0 ? Random.Range(0, 100000) : seed;

        for (int x = 0; x < WorldData.WorldLengthInChunks; x++)
            for (int z = 0; z < WorldData.WorldLengthInChunks; z++)
            {
                new Chunk(x, z, this);
            }

        player.position = new(WorldData.WorldLengthInCubes / 2, WorldData.ChunkHeight / 2, WorldData.WorldLengthInCubes / 2);
    }

    public BlockTypes GetCubeType(Vector3 position)
    {
        if (position.x < 0 || position.x > WorldData.WorldLengthInCubes - 1 || position.z < 0 || position.z > WorldData.WorldLengthInCubes - 1)
            return BlockTypes.Air;
        int groundHeight = Mathf.FloorToInt(Mathf.PerlinNoise((position.x + internalSeed + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale, (position.z + internalSeed + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale) * WorldData.ChunkHeight / 2 + 10);
        if (Mathf.FloorToInt(position.y) < groundHeight)
        {
            return BlockTypes.Ground;
        }
        return BlockTypes.Air;
    }
}

// Not sure about this. Feels weird, but it is simpler for now
[System.Serializable]
public class BlockType
{
    public string name;
    public bool isSolid;
}

public enum BlockTypes
{
    Air,
    Ground
}
