using System.Collections.Generic;
using UnityEngine;

public class World : MonoBehaviour
{
    public Transform player;
    public Material material;
    public int seed;
    public List<BlockType> blockTypes;
    [SerializeField]
    private int internalSeed;
    Chunk[,] chunks;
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
        chunks = new Chunk[WorldData.WorldLengthInChunks, WorldData.WorldLengthInChunks];

        internalSeed = seed == 0 ? Random.Range(0, 100000) : seed;

        for (int x = 0; x < WorldData.WorldLengthInChunks; x++)
            for (int z = 0; z < WorldData.WorldLengthInChunks; z++)
            {
                chunks[x, z] = new Chunk(x, z, this, 6);
            }

        player.position = new(WorldData.WorldLengthInCubes / 2, 100, WorldData.WorldLengthInCubes / 2);

    }

    public BlockTypes GetCubeType(Vector3 position)
    {
        int yPos = Mathf.FloorToInt(position.y);
        // Outside of world
        if (position.x < 0 || position.x > WorldData.WorldLengthInCubes - 1 || position.z < 0 || position.z > WorldData.WorldLengthInCubes - 1)
            return BlockTypes.Air;
        // Bedrock level
        if (yPos == 0)
            return BlockTypes.Bedrock;

        // Base pass
        int groundHeight = Mathf.FloorToInt(WorldData.ChunkHeight / 2 * Noise.Get2DPerlin(new Vector2(position.x, position.z), internalSeed, WorldData.NoiseScale)) + WorldData.GroundHeight;
        BlockTypes type = BlockTypes.Air;
        if (yPos == groundHeight)
            type = BlockTypes.Grass;
        else if (yPos < groundHeight && yPos > groundHeight - 4)
            type = BlockTypes.Dirt;
        else if (yPos > groundHeight)
            type = BlockTypes.Air;
        else
            type = BlockTypes.Stone;

        // Cave pass
        if (type == BlockTypes.Stone)
        {
            if (Noise.Get3DPerlin(position, internalSeed, 0.1f, 0.5f))
                type = BlockTypes.Air;
        }

        return type;
    }

    public Chunk GetChunkFromVector3(Vector3 pos)
    {
        int x = Mathf.FloorToInt(pos.x / WorldData.ChunkWidth);
        int z = Mathf.FloorToInt(pos.z / WorldData.ChunkWidth);
        return chunks[x, z];
    }

    public bool CheckForVoxel(Vector3 pos)
    {

        ChunkCoord thisChunk = new(pos);

        if (!IsChunkInWorld(thisChunk) || pos.y < 0 || pos.y > WorldData.ChunkHeight)
            return false;

        if (chunks[thisChunk.x, thisChunk.z] != null && chunks[thisChunk.x, thisChunk.z].isVoxelMapPopulated)
            return blockTypes[(int)chunks[thisChunk.x, thisChunk.z].GetVoxelFromGlobalVector3(pos)].isSolid;

        return blockTypes[(int)GetCubeType(pos)].isSolid;

    }

    bool IsChunkInWorld(ChunkCoord coord)
    {
        if (coord.x > 0 && coord.x < WorldData.WorldLengthInChunks - 1 && coord.z > 0 && coord.z < WorldData.WorldLengthInChunks - 1)
            return true;
        else
            return
                false;
    }

    bool IsVoxelInWorld(Vector3 pos)
    {
        if (pos.x >= 0 && pos.x < WorldData.WorldLengthInCubes && pos.y >= 0 && pos.y < WorldData.ChunkHeight && pos.z >= 0 && pos.z < WorldData.WorldLengthInCubes)
            return true;
        else
            return false;
    }
}

// Not sure about this. Feels weird, but it is simpler for now
[System.Serializable]
public class BlockType
{
    public string name;
    public bool isSolid;
    public Sprite icon;
    public GameObject blockPrefab;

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
            case 0: return backFaceTexture;
            case 1: return frontFaceTexture;
            case 2: return topFaceTexture;
            case 3: return bottomFaceTexture;
            case 4: return leftFaceTexture;
            case 5: return rightFaceTexture;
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
