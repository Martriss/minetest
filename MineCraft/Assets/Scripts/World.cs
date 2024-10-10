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
                _ = new Chunk(x, z, this, 6);
            }

        player.position = new(WorldData.WorldLengthInCubes / 2, WorldData.ChunkHeight / 2, WorldData.WorldLengthInCubes / 2);

    }

    public BlockTypes GetCubeType(Vector3 position)
    {
        int yPos = Mathf.FloorToInt(position.y);
        // Outside of world
        if (position.x < 0 || position.x > WorldData.WorldLengthInCubes - 1 || position.z < 0 || position.z > WorldData.WorldLengthInCubes - 1)
            return BlockTypes.Air;

        int groundHeight = Mathf.FloorToInt(Mathf.PerlinNoise((position.x + internalSeed + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale, (position.z + internalSeed + 0.1f) / WorldData.ChunkWidth * WorldData.NoiseScale) * WorldData.ChunkHeight / 2 + 10);

        if (yPos == groundHeight)
            return BlockTypes.Grass;
        else if (yPos < groundHeight && yPos > groundHeight - 4)
            return BlockTypes.Dirt;
        else if (yPos > groundHeight)
            return BlockTypes.Air;
        else
            return BlockTypes.Stone;
    }
}

// Not sure about this. Feels weird, but it is simpler for now
[System.Serializable]
public class BlockType
{
    public string name;
    public bool isSolid;
    public Sprite icon; //Icon for hotbar

    [Header("Face Texture")]
    public int backFaceTexture;
    public int frontFaceTexture;
    public int topFaceTexture;
    public int bottomFaceTexture;
    public int leftFaceTexture;
    public int rightFaceTexture;

    public int GetTextureID(int faceIndex)
    {
        switch (faceIndex)
        {
            case 0:
                return backFaceTexture;
            case 1:
                return frontFaceTexture;
            case 2:
                return topFaceTexture;
            case 3:
                return bottomFaceTexture;
            case 4:
                return leftFaceTexture;
            case 5:
                return rightFaceTexture;
            default:
                Debug.Log("Invalid face index");
                return 0;
        }
    }
}

public enum BlockTypes : byte
{
    Air = 0,
    Stone = 1,
    Dirt = 2,
    Grass = 3,
    Bedrock = 4,
    Sand = 5,
    Brick = 6,
    Planks = 7,
    Wood = 8
}
