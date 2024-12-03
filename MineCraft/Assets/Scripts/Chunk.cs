using System.Collections.Generic;
using UnityEngine;

public class Chunk
{
    private readonly World world;
    private readonly GameObject chunkObject;
    private readonly MeshFilter meshFilter;
    private readonly MeshCollider meshCollider;
    private readonly MeshRenderer meshRenderer;
    private readonly List<Vector3> vertices = new();
    private readonly List<int> triangles = new();
    private readonly List<Vector2> uvs = new();
    private int vertexIndex = 0;

    public BlockTypes[,,] cubes = new BlockTypes[WorldData.ChunkWidth, WorldData.ChunkHeight, WorldData.ChunkWidth];
    public Vector3 Position => chunkObject.transform.position;
    public bool isVoxelMapPopulated = false;


    public Chunk(int x, int z, World world, int layer)
    {
        this.world = world;
        chunkObject = new()
        {
            name = "Chunk (" + x + " , " + z + " )"
        };
        chunkObject.transform.position = new(x * WorldData.ChunkWidth, 0f, z * WorldData.ChunkWidth);
        chunkObject.transform.SetParent(world.transform);

        meshFilter = chunkObject.AddComponent<MeshFilter>();
        meshCollider = chunkObject.AddComponent<MeshCollider>();
        meshRenderer = chunkObject.AddComponent<MeshRenderer>();
        meshRenderer.material = world.material;

        //make chunk herite the same world layer
        chunkObject.layer = layer;

        GenerateTerrainData();
        UpdateChunk();
    }

    private void GenerateTerrainData()
    {
        for (int x = 0; x < WorldData.ChunkWidth; x++)
            for (int z = 0; z < WorldData.ChunkWidth; z++)
                for (int y = 0; y < WorldData.ChunkHeight; y++)
                    cubes[x, y, z] = world.GetCubeType(new Vector3(x, y, z) + chunkObject.transform.position);
        isVoxelMapPopulated = true;
    }

    private void UpdateChunk()
    {
        ClearMeshData();

        for (int x = 0; x < WorldData.ChunkWidth; x++)
            for (int z = 0; z < WorldData.ChunkWidth; z++)
                for (int y = 0; y < WorldData.ChunkHeight; y++)
                    if (cubes[x, y, z] != BlockTypes.Air)
                        UpdateMeshData(new(x, y, z));
        CreateMesh();
    }

    private bool IsVoxelInChunk(int x, int y, int z)
    {
        return x >= 0 && x <= WorldData.ChunkWidth - 1 && y >= 0 && y <= WorldData.ChunkHeight - 1 && z >= 0 && z <= WorldData.ChunkWidth - 1;
    }

    bool CheckVoxel(Vector3 pos)
    {

        int x = Mathf.FloorToInt(pos.x);
        int y = Mathf.FloorToInt(pos.y);
        int z = Mathf.FloorToInt(pos.z);

        if (!IsVoxelInChunk(x, y, z))
            return world.CheckForVoxel(pos + Position);

        return world.blockTypes[(int)cubes[x, y, z]].isSolid;

    }


    private void UpdateMeshData(Vector3Int position)
    {
        for (int p = 0; p < 6; p++)
            if (!CheckVoxel(position + WorldData.faceChecks[p]))
            {
                byte blockID = (byte)cubes[position.x, position.y, position.z];

                vertices.Add(position + WorldData.voxelVerts[WorldData.voxelTris[p, 0]]);
                vertices.Add(position + WorldData.voxelVerts[WorldData.voxelTris[p, 1]]);
                vertices.Add(position + WorldData.voxelVerts[WorldData.voxelTris[p, 2]]);
                vertices.Add(position + WorldData.voxelVerts[WorldData.voxelTris[p, 3]]);

                AddTexture(world.blockTypes[blockID].GetTextureID(p));

                triangles.Add(vertexIndex);
                triangles.Add(vertexIndex + 1);
                triangles.Add(vertexIndex + 2);
                triangles.Add(vertexIndex + 2);
                triangles.Add(vertexIndex + 1);
                triangles.Add(vertexIndex + 3);
                vertexIndex += 4;
            }
    }

    private void CreateMesh()
    {
        Mesh mesh = new()
        {
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray(),
            uv = uvs.ToArray(),
        };
        mesh.Optimize();
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
    }

    private void AddTexture(int textureID)
    {
        float y = textureID / WorldData.TextureAtlasSizeInBlocks;
        float x = textureID - (y * WorldData.TextureAtlasSizeInBlocks);

        x *= WorldData.NormalizedBlockTextureSize;
        y *= WorldData.NormalizedBlockTextureSize;

        y = 1f - y - WorldData.NormalizedBlockTextureSize;

        uvs.Add(new Vector2(x, y));
        uvs.Add(new Vector2(x, y + WorldData.NormalizedBlockTextureSize));
        uvs.Add(new Vector2(x + WorldData.NormalizedBlockTextureSize, y));
        uvs.Add(new Vector2(x + WorldData.NormalizedBlockTextureSize, y + WorldData.NormalizedBlockTextureSize));

    }

    public void EditVoxel(Vector3Int pos, BlockTypes newType)
    {
        pos.x -= Mathf.FloorToInt(chunkObject.transform.position.x);
        pos.z -= Mathf.FloorToInt(chunkObject.transform.position.z);

        cubes[pos.x, pos.y, pos.z] = newType;

        UpdateMeshData(pos);

        for (int i = 0; i < 6; i++)
        {
            Vector3Int neighborPos = pos + WorldData.faceChecks[i];
            if (IsVoxelInChunk(neighborPos.x, neighborPos.y, neighborPos.z))
            {
                UpdateMeshData(neighborPos);
            }
        }

        UpdateSurroundingVoxels(pos);

        UpdateChunk();
    }

    void UpdateSurroundingVoxels(Vector3Int pos)
    {
        for (int p = 0; p < 6; p++)
        {
            Vector3Int adjacentVoxel = pos + WorldData.faceChecks[p];

            if (!IsVoxelInChunk(adjacentVoxel.x, adjacentVoxel.y, adjacentVoxel.z))
            {
                Chunk adjacentChunk = world.GetChunkFromVector3(adjacentVoxel + Vector3Int.FloorToInt(Position));
                adjacentChunk?.UpdateChunk();
            }
        }
    }

    private void ClearMeshData()
    {
        vertices.Clear();
        triangles.Clear();
        uvs.Clear();
        vertexIndex = 0;
    }

    public BlockTypes GetVoxelFromGlobalVector3(Vector3 pos)
    {

        int xCheck = Mathf.FloorToInt(pos.x);
        int yCheck = Mathf.FloorToInt(pos.y);
        int zCheck = Mathf.FloorToInt(pos.z);

        xCheck -= Mathf.FloorToInt(chunkObject.transform.position.x);
        zCheck -= Mathf.FloorToInt(chunkObject.transform.position.z);

        return cubes[xCheck, yCheck, zCheck];

    }
}

public class ChunkCoord
{
    public int x;
    public int z;

    public ChunkCoord()
    {
        x = 0;
        z = 0;
    }

    public ChunkCoord(int _x, int _z)
    {
        x = _x;
        z = _z;
    }

    public ChunkCoord(Vector3 pos)
    {
        int xCheck = Mathf.FloorToInt(pos.x);
        int zCheck = Mathf.FloorToInt(pos.z);

        x = xCheck / WorldData.ChunkWidth;
        z = zCheck / WorldData.ChunkWidth;
    }

    public bool Equals(ChunkCoord other)
    {
        if (other == null)
            return false;
        else if (other.x == x && other.z == z)
            return true;
        else
            return false;
    }
}
