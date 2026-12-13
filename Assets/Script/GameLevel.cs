using UnityEngine;

public class GameLevel : MonoBehaviour
{
    [SerializeField] private int levelNumber;
    [SerializeField] private Transform LanderStartPositionTransform;
    [SerializeField] private Transform CameraStartTargetTransform;
    [SerializeField] private float zoomedOutOrthograpicSize;

    public int GetLevelNumber()
    {
        return levelNumber;
    }

    public Vector3 GetLanderStartPosition()
    {
        return LanderStartPositionTransform.position;
    }
    public Transform GetCameraStartTargetTransform()
    {
        return CameraStartTargetTransform;
    }
    public float GetZoomedOutOrthographicSize()
    {
        return zoomedOutOrthograpicSize;
    }
}
