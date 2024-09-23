using UnityEngine;

public static class WorldData
{
    public static readonly int ChunkWidth = 16;
    public static readonly int ChunkHeight = 64;
    public static readonly int GroundHeight = 30;
    public static readonly int GroundMaxVariation = 14;
    public static readonly int WorldLengthInChunks = 8;
    public static readonly float NoiseScale = 0.25f;

    public static int WorldLengthInCubes
    {

        get { return WorldLengthInChunks * ChunkWidth; }

    }
}
