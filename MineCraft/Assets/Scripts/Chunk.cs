using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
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

    private bool CheckVoxel(Vector3 pos)
    {
        int x = Mathf.FloorToInt(pos.x);
        int y = Mathf.FloorToInt(pos.y);
        int z = Mathf.FloorToInt(pos.z);

        return !IsVoxelInChunk(x, y, z)
            ? world.blockTypes[(int)world.GetCubeType(pos + Position)].isSolid
            : world.blockTypes[(int)cubes[x, y, z]].isSolid;
    }
    private void AddVoxelToMeshData(Vector3 position)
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
}

/*
Cube vertices
    front
        (0,0,0)
        (0,1,0)
        (1,1,0)
        (1,0,0)
    top
        (0,1,0)
        (0,1,1)
        (1,1,1)
        (1,1,0)
    right
        (1,0,0)
        (1,1,0)
        (1,1,1)
        (1,0,1)
    left
        (0,0,1)
        (0,1,1)
        (0,1,0)
        (0,0,0)
    back
        (1,0,1)
        (1,1,1)
        (0,1,1)
        (0,0,1)
    bottom
        (0,0,0)
        (1,0,0)
        (1,0,1)
        (0,0,1)

Cube triangles
    front
        0, 2, 1, 
        0, 3, 2,
    top
        2, 3, 4,
        2, 4, 5,
    right
        1, 2, 5,
        1, 5, 6,
    left
        0, 7, 4,
        0, 4, 3,
    back
        5, 4, 7,
        5, 7, 6,
    bottom
        0, 6, 7,
        0, 1, 6
*/
