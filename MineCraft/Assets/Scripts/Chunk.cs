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

    private readonly BlockTypes[,,] cubes = new BlockTypes[WorldData.ChunkWidth, WorldData.ChunkHeight, WorldData.ChunkWidth];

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
        GenerateMeshData();
        CreateMesh();
    }

    private void GenerateTerrainData()
    {
        for (int x = 0; x < WorldData.ChunkWidth; x++)
            for (int z = 0; z < WorldData.ChunkWidth; z++)
                for (int y = 0; y < WorldData.ChunkHeight; y++)
                    cubes[x, y, z] = world.GetCubeType(new Vector3(x, y, z) + chunkObject.transform.position);
    }

    private void GenerateMeshData()
    {
        for (int x = 0; x < WorldData.ChunkWidth; x++)
            for (int z = 0; z < WorldData.ChunkWidth; z++)
                for (int y = 0; y < WorldData.ChunkHeight; y++)
                    if (cubes[x, y, z] != BlockTypes.Air)
                        AddVoxelToMeshData(new(x, y, z));
    }

    public Vector3 Position => chunkObject.transform.position;

    private bool IsVoxelInChunk(int x, int y, int z)
    {
        return x >= 0 && x <= WorldData.ChunkWidth - 1 && y >= 0 && y <= WorldData.ChunkHeight - 1 && z >= 0 && z <= WorldData.ChunkWidth - 1;
    }

    private bool CheckVoxel(Vector3Int localPos)
    {
        if (IsVoxelInChunk(localPos.x, localPos.y, localPos.z))
        {
            return world.blockTypes[(int)cubes[localPos.x, localPos.y, localPos.z]].isSolid;
        }

        Vector3 globalPos = localPos + Position;
        return world.blockTypes[(int)world.GetCubeType(globalPos)].isSolid;
    }

    private void AddVoxelToMeshData(Vector3Int position)
    {
        for (int p = 0; p < 6; p++)
            if (!CheckVoxel(position + WorldData.faceChecks[p]))
            {
                byte blockID = (byte)cubes[(int)position.x, (int)position.y, (int)position.z];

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
                Chunk adjacentChunk = world.GetChunkFromVector3(adjacentVoxel + Position);
                adjacentChunk?.UpdateChunk();
            }
            else
            {
                UpdateChunk();
            }
        }
    }


    public void UpdateChunk()
    {
        vertices.Clear();
        triangles.Clear();
        uvs.Clear();
        vertexIndex = 0;

        GenerateMeshData();

        CreateMesh();
    }
}
