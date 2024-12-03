using UnityEngine;

public class PlayerCam : MonoBehaviour
{

    public float sensX;
    public float sensY;

    public Transform orientation;

    float xRotation;
    float yRotation;

    public Transform highlightCube;
    private Vector3Int adjacentBlockPosition;
    public float maxRayDistance = 5f;
    public World world;
    public HotBar hotBar;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //rotate cam and orientation
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

        PlaceHilghlightBlock();
        GetMouseInputs();
    }

    public void GetMouseInputs()
    {
        if (highlightCube.gameObject.activeSelf)
        {
            // Destroy block.
            if (Input.GetMouseButtonDown(0))
            {
                world.GetChunkFromVector3(Vector3Int.FloorToInt(highlightCube.position)).EditVoxel(Vector3Int.FloorToInt(highlightCube.position), BlockTypes.Air);
            }

            // Place block.
            if (Input.GetMouseButtonDown(1))
                world.GetChunkFromVector3(adjacentBlockPosition).EditVoxel(adjacentBlockPosition, (BlockTypes)hotBar.SelectedItem);
        }
    }

    private void PlaceHilghlightBlock()
    {
        Ray ray = new(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance))
        {
            Vector3Int pos = Vector3Int.FloorToInt(hit.point - hit.normal * 0.5f);
            if (world.GetCubeType(pos) != BlockTypes.Air)
            {
                highlightCube.position = new Vector3(Mathf.FloorToInt(pos.x), Mathf.FloorToInt(pos.y), Mathf.FloorToInt(pos.z));

                highlightCube.gameObject.SetActive(true);
                adjacentBlockPosition = Vector3Int.FloorToInt(hit.point + hit.normal * 0.5f);

                return;
            }
        }

        highlightCube.gameObject.SetActive(false);
    }
}
