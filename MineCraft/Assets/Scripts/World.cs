using UnityEngine;

class World : MonoBehaviour
{
    int length = 5;
    public Material material;
    public void Start()
    {
        for (int x = 0; x < length; x++)
            for (int z = 0; z < length; z++)
            {
                new Chunk(x, z, material);
            }
    }
}
