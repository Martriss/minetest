
using UnityEngine;

public class PlayerCam : MonoBehaviour
{

    public float sensX;
    public float sensY;

    public Transform orientation;

    float xRotation;
    float yRotation;

    public Transform highlightCube;
    public float checkIncrement = 0.05f;
    public float maxRayDistance = 5f;
    public World world;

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

        PlaceCursorBlocks();
    }

    private void PlaceCursorBlocks()
    {

        Ray ray = new(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance))
        {
            Vector3Int pos = Vector3Int.FloorToInt(hit.point - hit.normal * 0.5f);
            if (world.GetCubeType(pos) != BlockTypes.Air)
            {
                highlightCube.position = new Vector3(Mathf.FloorToInt(pos.x), Mathf.FloorToInt(pos.y), Mathf.FloorToInt(pos.z));

                highlightCube.gameObject.SetActive(true);

                return;
            }
        }

        highlightCube.gameObject.SetActive(false);
    }
}
