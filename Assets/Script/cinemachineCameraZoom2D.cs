using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class cinemachineCameraZoom2D : MonoBehaviour
{

    private const float NORMAL_ORTHOGRAPHIC_SIZE = 10F;
    public static cinemachineCameraZoom2D Instance { get; private set; }
    [SerializeField] private CinemachineCamera cinemachineCamera;
    public float targetOthographicSize = 10f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        float ZoomSpeed = 2f;
        cinemachineCamera.Lens.OrthographicSize = Mathf.Lerp(cinemachineCamera.Lens.OrthographicSize,targetOthographicSize,Time.deltaTime * ZoomSpeed);
    }
    public void SetTargetOrthographicSize(float targetOthographicSize)
    {
        this.targetOthographicSize = targetOthographicSize;
    }
    public void SetNormalOrthographicSize()
    {
        SetTargetOrthographicSize(NORMAL_ORTHOGRAPHIC_SIZE);
    }
}
