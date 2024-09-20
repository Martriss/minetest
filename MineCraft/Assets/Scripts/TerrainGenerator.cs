using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    private const int width = 16;
    private const int height = 64;
    public float noiseScale = 0.02f;
    public int seed = 0;
    private int[,,] cubes = new int[width, height, width];
    private Mesh mesh;

    private void Start()
    {
        mesh = new();
        GenerateTerrainData();
        GenerateTerrainMesh();
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.R))
        {
            seed = 0;
            cubes = new int[width, height, width];
            mesh.Clear();
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
            GenerateTerrainData();
            GenerateTerrainMesh();
        }
    }

    private void GenerateTerrainData()
    {
        if (seed == 0)
        {
            seed = Random.Range(0, 10000);
        }
        for (int x = 0; x < width; x++)
            for (int z = 0; z < width; z++)
            {
                int groundHeight = (int)(Mathf.PerlinNoise((x + seed) * noiseScale, (z + seed) * noiseScale) * height / 2 + 10);
                for (int y = 0; y <= groundHeight; y++)
                    cubes[x, y, z] = 1;
            }
    }


    private void GenerateTerrainMesh()
    {
        List<Vector3> vertices = new();
        List<int> triangles = new();

        for (int x = 0; x < width; x++)
            for (int z = 0; z < width; z++)
                for (int y = 0; y < height; y++)
                    if (cubes[x, y, z] == 1)
                    {
                        Vector3 pos = new(x, y, z);
                        int faces = 0;
                        // Top face
                        if (y < height - 1 && cubes[x, y + 1, z] == 0)
                        {
                            vertices.Add(pos + new Vector3(0, 1, 0));
                            vertices.Add(pos + new Vector3(0, 1, 1));
                            vertices.Add(pos + new Vector3(1, 1, 1));
                            vertices.Add(pos + new Vector3(1, 1, 0));
                            faces++;
                        }
                        // Bottom face
                        if (y > 0 && cubes[x, y - 1, z] == 0)
                        {
                            vertices.Add(pos + new Vector3(0, 0, 0));
                            vertices.Add(pos + new Vector3(1, 0, 0));
                            vertices.Add(pos + new Vector3(1, 0, 1));
                            vertices.Add(pos + new Vector3(0, 0, 1));
                            faces++;
                        }
                        // Front face
                        if (z > 0 && cubes[x, y, z - 1] == 0)
                        {
                            vertices.Add(pos + new Vector3(0, 0, 0));
                            vertices.Add(pos + new Vector3(0, 1, 0));
                            vertices.Add(pos + new Vector3(1, 1, 0));
                            vertices.Add(pos + new Vector3(1, 0, 0));
                            faces++;
                        }
                        // Back face
                        if (z < width - 1 && cubes[x, y, z + 1] == 0)
                        {
                            vertices.Add(pos + new Vector3(1, 0, 1));
                            vertices.Add(pos + new Vector3(1, 1, 1));
                            vertices.Add(pos + new Vector3(0, 1, 1));
                            vertices.Add(pos + new Vector3(0, 0, 1));
                            faces++;
                        }
                        // Right face
                        if (x < width - 1 && cubes[x + 1, y, z] == 0)
                        {
                            vertices.Add(pos + new Vector3(1, 0, 0));
                            vertices.Add(pos + new Vector3(1, 1, 0));
                            vertices.Add(pos + new Vector3(1, 1, 1));
                            vertices.Add(pos + new Vector3(1, 0, 1));
                            faces++;
                        }
                        // Left face
                        if (x > 0 && cubes[x - 1, y, z] == 0)
                        {
                            vertices.Add(pos + new Vector3(0, 0, 1));
                            vertices.Add(pos + new Vector3(0, 1, 1));
                            vertices.Add(pos + new Vector3(0, 1, 0));
                            vertices.Add(pos + new Vector3(0, 0, 0));
                            faces++;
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

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.Optimize();
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().mesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;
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
