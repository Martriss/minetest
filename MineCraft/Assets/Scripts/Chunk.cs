using System.Collections.Generic;
using UnityEngine;

public class Chunk
{
    World world;
    GameObject chunkObject;
    MeshFilter meshFilter;
    MeshCollider meshCollider;
    private MeshRenderer meshRenderer;
    private BlockTypes[,,] cubes = new BlockTypes[WorldData.ChunkWidth, WorldData.ChunkHeight, WorldData.ChunkWidth];

    public Chunk(int x, int z, World world)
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


        GenerateTerrainData();
        GenerateTerrainMesh();
    }

    private void GenerateTerrainData()
    {
        for (int x = 0; x < WorldData.ChunkWidth; x++)
            for (int z = 0; z < WorldData.ChunkWidth; z++)
                for (int y = 0; y < WorldData.ChunkHeight; y++)
                    cubes[x, y, z] = world.GetCubeType(new Vector3(x, y, z) + chunkObject.transform.position);
    }

    private void GenerateTerrainMesh()
    {
        List<Vector3> vertices = new();
        List<int> triangles = new();
        List<Vector2> uvs = new();

        for (int x = 0; x < WorldData.ChunkWidth; x++)
            for (int z = 0; z < WorldData.ChunkWidth; z++)
                for (int y = 0; y < WorldData.ChunkHeight; y++)
                    if (cubes[x, y, z] != BlockTypes.Air)
                    {
                        Vector3 pos = new(x, y, z);
                        int faces = 0;
                        // Top face
                        if (world.GetCubeType(new Vector3(x, y + 1, z) + chunkObject.transform.position) == BlockTypes.Air)
                        {
                            vertices.Add(pos + new Vector3(0, 1, 0));
                            vertices.Add(pos + new Vector3(0, 1, 1));
                            vertices.Add(pos + new Vector3(1, 1, 1));
                            vertices.Add(pos + new Vector3(1, 1, 0));
                            faces++;
                            uvs.Add(new(0.0f, 0.0f));
                            uvs.Add(new(0.0f, 1.0f));
                            uvs.Add(new(1.0f, 0.0f));
                            uvs.Add(new(1.0f, 1.0f));
                        }
                        // Bottom face
                        if (world.GetCubeType(new Vector3(x, y - 1, z) + chunkObject.transform.position) == BlockTypes.Air)
                        {
                            vertices.Add(pos + new Vector3(0, 0, 0));
                            vertices.Add(pos + new Vector3(1, 0, 0));
                            vertices.Add(pos + new Vector3(1, 0, 1));
                            vertices.Add(pos + new Vector3(0, 0, 1));
                            faces++;
                            uvs.Add(new(0.0f, 0.0f));
                            uvs.Add(new(0.0f, 1.0f));
                            uvs.Add(new(1.0f, 0.0f));
                            uvs.Add(new(1.0f, 1.0f));
                        }
                        // Front face
                        if (world.GetCubeType(new Vector3(x, y, z - 1) + chunkObject.transform.position) == BlockTypes.Air)
                        {
                            vertices.Add(pos + new Vector3(0, 0, 0));
                            vertices.Add(pos + new Vector3(0, 1, 0));
                            vertices.Add(pos + new Vector3(1, 1, 0));
                            vertices.Add(pos + new Vector3(1, 0, 0));
                            faces++;
                            uvs.Add(new(0.0f, 0.0f));
                            uvs.Add(new(0.0f, 1.0f));
                            uvs.Add(new(1.0f, 0.0f));
                            uvs.Add(new(1.0f, 1.0f));
                        }
                        // Back face
                        if (world.GetCubeType(new Vector3(x, y, z + 1) + chunkObject.transform.position) == BlockTypes.Air)
                        {
                            vertices.Add(pos + new Vector3(1, 0, 1));
                            vertices.Add(pos + new Vector3(1, 1, 1));
                            vertices.Add(pos + new Vector3(0, 1, 1));
                            vertices.Add(pos + new Vector3(0, 0, 1));
                            faces++;
                            uvs.Add(new(0.0f, 0.0f));
                            uvs.Add(new(0.0f, 1.0f));
                            uvs.Add(new(1.0f, 0.0f));
                            uvs.Add(new(1.0f, 1.0f));
                        }
                        // Right face
                        if (world.GetCubeType(new Vector3(x + 1, y, z) + chunkObject.transform.position) == BlockTypes.Air)
                        {
                            vertices.Add(pos + new Vector3(1, 0, 0));
                            vertices.Add(pos + new Vector3(1, 1, 0));
                            vertices.Add(pos + new Vector3(1, 1, 1));
                            vertices.Add(pos + new Vector3(1, 0, 1));
                            faces++;
                            uvs.Add(new(0.0f, 0.0f));
                            uvs.Add(new(0.0f, 1.0f));
                            uvs.Add(new(1.0f, 0.0f));
                            uvs.Add(new(1.0f, 1.0f));
                        }
                        // Left face
                        if (world.GetCubeType(new Vector3(x - 1, y, z) + chunkObject.transform.position) == BlockTypes.Air)
                        {
                            vertices.Add(pos + new Vector3(0, 0, 1));
                            vertices.Add(pos + new Vector3(0, 1, 1));
                            vertices.Add(pos + new Vector3(0, 1, 0));
                            vertices.Add(pos + new Vector3(0, 0, 0));
                            faces++;
                            uvs.Add(new(0.0f, 0.0f));
                            uvs.Add(new(0.0f, 1.0f));
                            uvs.Add(new(1.0f, 0.0f));
                            uvs.Add(new(1.0f, 1.0f));
                        }

                        int baseIndex = vertices.Count - 4 * faces;
                        for (int i = 0; i < faces; i++)
                            triangles.AddRange(new int[] {
                                baseIndex + (i * 4),       // bottom left
                                baseIndex + (i * 4) + 1,   // bottom right
                                baseIndex + (i * 4) + 2,   // top right
                                baseIndex + (i * 4),       // bottom left
                                baseIndex + (i * 4) + 2,   // top right
                                baseIndex + (i * 4) + 3    // top left
                            });
                    }

        Mesh mesh = new()
        {
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray(),
            uv = uvs.ToArray()
        };
        // mesh.Optimize();
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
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
