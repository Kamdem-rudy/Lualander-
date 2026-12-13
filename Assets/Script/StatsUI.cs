using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsTextMesh;
    [SerializeField] private GameObject speedUpArrowGameObject;
    [SerializeField] private GameObject speedDownArrowGameObject;
    [SerializeField] private GameObject speedLeftArrowGameObject;
    [SerializeField] private GameObject speedRightArrowGameObject;
    [SerializeField] private Image FuelBar;
    private void Update()
    {
        UpdateStatsTextMesh();
    }
    private void UpdateStatsTextMesh()
    {

        speedUpArrowGameObject.SetActive(Lander.Instance.GetSpeedY() > 0 );
        speedDownArrowGameObject.SetActive(Lander.Instance.GetSpeedY() <= 0 ); 
        speedLeftArrowGameObject.SetActive(Lander.Instance.GetSpeedX() > 0 );
        speedRightArrowGameObject.SetActive(Lander.Instance.GetSpeedX() <= 0 );

        FuelBar.fillAmount = Lander.Instance.GetFuelAmountNormalized();

    statsTextMesh.text = 
        GameManager.Instance.GetlevelNumber() + "\n" +
        GameManager.Instance.GetScore() + "\n" +
        Mathf.Abs(Mathf.Round(GameManager.Instance.GetTime())) + "\n" + 
        Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedX()*10f )) + "\n" +
        Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedY() *10f )) ;
        
    }
}
