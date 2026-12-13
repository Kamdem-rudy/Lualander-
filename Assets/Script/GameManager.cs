using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}


    [SerializeField] static int levelNumber = 1;
    [SerializeField] private List<GameLevel> gameLevelList;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    private int Score;
    private float time;
    private bool isTimeActive;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Lander.Instance.OnCoinPickUp += Lander_OnCoinPickUp;
        Lander.Instance.OnLanded += Lander_OnLanded;
        Lander.Instance.OnStateChanged += Lander_OnStateChanged;

        LoadCurrentLevel();
    }

    private void Lander_OnStateChanged(object sender, Lander.OnStateChangedEventArgs e)
    {
        isTimeActive = e.state == Lander.State.Normal;

        if(e.state == Lander.State.Normal)
        {
            cinemachineCamera.Target.TrackingTarget = Lander.Instance.transform;
            cinemachineCameraZoom2D.Instance.SetNormalOrthographicSize();
        }
    }
    private void Update()
    {
        if (isTimeActive)
        {
            time += Time.deltaTime;
        }
    }
    private void LoadCurrentLevel()
    {
        foreach ( GameLevel gamelevel in gameLevelList)
                {
            if (gamelevel.GetLevelNumber() == levelNumber)
                    {
                       GameLevel spawnedGameLevel = Instantiate(gamelevel, Vector3.zero, Quaternion.identity);
                       Lander.Instance.transform.position = spawnedGameLevel.GetLanderStartPosition();
                       cinemachineCamera.Target.TrackingTarget = spawnedGameLevel.GetCameraStartTargetTransform();
                       cinemachineCameraZoom2D.Instance.SetTargetOrthographicSize(spawnedGameLevel.GetZoomedOutOrthographicSize());
                    }
                }
    }
    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        AddScore(e.Score);
    }
    private void Lander_OnCoinPickUp(object sender, System.EventArgs e)
    {
        AddScore(500);
    }
    public void AddScore(int addScoreAmount)
    {
        Score += addScoreAmount;
        Debug.Log($"Score : {Score}");
    }

    public int GetScore()
    {
        return Score;
    }
    public float GetTime()
    {
        return time;
    }
    public void GotoNextLevel()
    {
        levelNumber++;
        SceneManager.LoadScene(0);
    }
    public void RetryLevel()
    {
        SceneManager.LoadScene(0);
    }
    public int GetlevelNumber()
    {
        return levelNumber;
    }

}
