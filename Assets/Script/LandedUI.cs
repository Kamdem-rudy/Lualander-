using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine;
using System;

public class LandedUI : MonoBehaviour
{
 [SerializeField] private TextMeshProUGUI TitleTextMesh;
 [SerializeField] private TextMeshProUGUI nextButtonTextMeshPro;
 [SerializeField] private TextMeshProUGUI StatsTextMesh;
 [SerializeField] private Button NextButton;


private Action nextButtonClickAction;
private void Awake()
{
        NextButton.onClick.AddListener(() =>
        {
            nextButtonClickAction();
        });
}
 private void Start()
 {
    Lander.Instance.OnLanded += Lander_OnLanded;  
    
    Hide();
 }
 private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e){
        if (e.landingType == Lander.LandingType.Succes)
        {
            TitleTextMesh.text = "SUCCESSFULL LANDING";
            nextButtonTextMeshPro.text = "CONTINUE";
            nextButtonClickAction = GameManager.Instance.GotoNextLevel;
        }
        else
        {
            TitleTextMesh.text = "<color=#ff0000>CRASH!</color>";
            nextButtonTextMeshPro.text = "RETRY";
            nextButtonClickAction = GameManager.Instance.RetryLevel;
        }
        StatsTextMesh.text =
        Mathf.Round(e.landingSpeed) + "\n" +
        Mathf.Round(e.dotVector) + "\n" +
        "x" + e.scoreMultiplier + "\n" +
        e.Score;

        Show();
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
    
}
