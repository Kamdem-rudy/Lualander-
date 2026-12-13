using UnityEngine;

public class LanderVisual : MonoBehaviour
{
  [SerializeField] private ParticleSystem LeftThrusterParticleSystem;
  [SerializeField] private ParticleSystem MiddleThrusterParticleSystem;
  [SerializeField] private ParticleSystem RightThrusterParticleSystem;
  [SerializeField] private GameObject landerExplosionVfx;
  

  private Lander lander;

  private void Awake()
    {
        lander = GetComponent<Lander>();

        lander.OnUpForce += Lander_OnUpForce;
        lander.OnLeftForce += Lander_OnLeftForce;
        lander.OnRightForce += Lander_OnRightForce;
        lander.OnBeforeForce += Lander_OnBeforeForce;

        SetEnableThrusterParticleSystem(LeftThrusterParticleSystem,false);
        SetEnableThrusterParticleSystem(MiddleThrusterParticleSystem,false);
        SetEnableThrusterParticleSystem(RightThrusterParticleSystem,false);
    }
    private void Start()
    {
        lander.OnLanded += Lander_OnLanded;
    }
    private void Lander_OnLanded(object sender, Lander.OnLandedEventArgs e)
    {
        switch (e.landingType)
        {
            case Lander.LandingType.TooFastLanding:
            case Lander.LandingType.TooSteepLanding:
            case Lander.LandingType.WrongLandingArea:
                Instantiate(landerExplosionVfx, transform.position,Quaternion.identity);
                gameObject.SetActive(false);
            break;
        }
    }   
  private void Lander_OnUpForce(object sender,System.EventArgs e)
    {
        SetEnableThrusterParticleSystem(LeftThrusterParticleSystem,true);
        SetEnableThrusterParticleSystem(MiddleThrusterParticleSystem,true);
        SetEnableThrusterParticleSystem(RightThrusterParticleSystem,true);
    } 
    private void Lander_OnLeftForce(object sender,System.EventArgs e)
    {
        SetEnableThrusterParticleSystem(MiddleThrusterParticleSystem,true);
        SetEnableThrusterParticleSystem(RightThrusterParticleSystem,true);
    } 
    private void Lander_OnRightForce(object sender,System.EventArgs e)
    {
        SetEnableThrusterParticleSystem(LeftThrusterParticleSystem,true);
        SetEnableThrusterParticleSystem(MiddleThrusterParticleSystem,true);
    }  
        private void Lander_OnBeforeForce(object sender,System.EventArgs e)
    {
        SetEnableThrusterParticleSystem(LeftThrusterParticleSystem,false);
        SetEnableThrusterParticleSystem(MiddleThrusterParticleSystem,false);
        SetEnableThrusterParticleSystem(RightThrusterParticleSystem,false);
    }
    private void SetEnableThrusterParticleSystem(ParticleSystem particleSystem, bool enabled)
    {
        ParticleSystem.EmissionModule emissionModule = particleSystem.emission;
        emissionModule.enabled = enabled;
    }
}

