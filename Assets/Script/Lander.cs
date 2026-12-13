using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class Lander : MonoBehaviour{

    private const float GRAVITY_NORMAL = 0.7f;

    public static Lander Instance {get; private  set;}
    public event EventHandler OnUpForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnLeftForce;
    public event EventHandler OnBeforeForce;
    public event EventHandler OnCoinPickUp;
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public State state;
    }
    public event EventHandler<OnLandedEventArgs> OnLanded;
    public class OnLandedEventArgs : EventArgs
    {
        public LandingType landingType;
        public int Score;
        public float dotVector;
        public float landingSpeed;
        public float scoreMultiplier;
    };

    public enum LandingType
    {
        Succes,
        WrongLandingArea,
        TooSteepLanding,
        TooFastLanding,
    }

    public enum State
    {
        WaitingToStart,
        Normal,
        GameOver,
    }

    private Rigidbody2D landerRigidbody2D;
    float fuelAmountMax = 10f;
    float fuelAmount;
    private State state;
    private void Awake()
    {
    Instance = this;
    state = State.WaitingToStart;

    fuelAmount = fuelAmountMax;
    landerRigidbody2D = GetComponent<Rigidbody2D>();
    landerRigidbody2D.gravityScale = 0f;
    }   

    private void FixedUpdate() {
        OnBeforeForce?.Invoke(this, EventArgs.Empty);

        switch (state)
        {            
            default:
                case State.WaitingToStart:
            if (GameInput.Instance.IsUpActionsPressed() ||
                GameInput.Instance.IsLeftActionsPressed() ||
                GameInput.Instance.IsRightActionsPressed() ||
                GameInput.Instance.GetMovementInputVector2() != Vector2.zero
                )
                {
                    landerRigidbody2D.gravityScale = GRAVITY_NORMAL;
                    SetState(State.Normal);
                }
            break;
                case State.Normal:
            break;
                case State.GameOver:
                break;


        }

        if (fuelAmount <= 0f)
        {
            return;
        }

        float GamepadDeadZone = .2f;
        if (GameInput.Instance.IsUpActionsPressed() || GameInput.Instance.GetMovementInputVector2().y > GamepadDeadZone)
            {
                float force = 700f;
            landerRigidbody2D.AddForce(force * transform.up * Time.deltaTime);
            
            OnUpForce?.Invoke(this, EventArgs.Empty);
            }
        if (GameInput.Instance.IsLeftActionsPressed() || GameInput.Instance.GetMovementInputVector2().x < -GamepadDeadZone)
            {
                float turnSpeed = 100f;
            landerRigidbody2D.AddTorque( turnSpeed * Time.deltaTime);
            OnLeftForce?.Invoke(this, EventArgs.Empty);
            }
        if (GameInput.Instance.IsRightActionsPressed() || GameInput.Instance.GetMovementInputVector2().x > GamepadDeadZone)
            {
                float turnSpeed = -100f;
            landerRigidbody2D.AddTorque( turnSpeed * Time.deltaTime);
            OnRightForce?.Invoke(this, EventArgs.Empty);
            }
        if (GameInput.Instance.IsUpActionsPressed() ||
            GameInput.Instance.IsLeftActionsPressed() ||
            GameInput.Instance.IsRightActionsPressed()
            )
        {
            Fuelconsumption();
            landerRigidbody2D.gravityScale = GRAVITY_NORMAL;
        }
            
        }
    private void OnCollisionEnter2D(Collision2D collision2D)
    {
        float relativeVelocityMagnitude = collision2D.relativeVelocity.magnitude;
        if (!collision2D.gameObject.TryGetComponent(out LandingPad landingPad))
        {
            Debug.Log($"Crash on the Terrain!");
            OnLanded?.Invoke(this, new OnLandedEventArgs
        {
            landingType = LandingType.WrongLandingArea,
            dotVector = 0f,
            landingSpeed = relativeVelocityMagnitude ,
            scoreMultiplier = 0,
            Score = 0,
        });
            SetState(State.GameOver);
            return;
        }

        float softLandingVelocityMagnitude = 4f;
        
            Debug.Log(collision2D.relativeVelocity.magnitude);
        if (relativeVelocityMagnitude > softLandingVelocityMagnitude)
        // comparaison de la vitesse de collision
        {
            Debug.Log("Too hard landing");
            OnLanded?.Invoke(this, new OnLandedEventArgs
        {
            landingType = LandingType.TooFastLanding,
            dotVector = 0f,
            landingSpeed = relativeVelocityMagnitude ,
            scoreMultiplier = landingPad.GetScoreMultiplier(),
            Score = 0,
        });
        SetState(State.GameOver);
        return;
        }
        float dotVector = Vector2.Dot(Vector2.up, transform.up);
        float minDotVector = .90f;
        //comparasion de l'angle de lander vs obstacles
            Debug.Log(dotVector);
        if (dotVector < minDotVector)
        {
            Debug.Log($"Too steep angle!");
            OnLanded?.Invoke(this, new OnLandedEventArgs
            {
                landingType = LandingType.TooSteepLanding,
                dotVector = dotVector,
                landingSpeed = relativeVelocityMagnitude,
                scoreMultiplier = landingPad.GetScoreMultiplier(),
                Score = 0,
            });
        }

        float maxScoreAmountLandingAngle = 100;
        float scoreDotVectorMultiplier = 10f;
        float landingAngleScore = maxScoreAmountLandingAngle - Mathf.Abs(dotVector - 1f) * scoreDotVectorMultiplier * maxScoreAmountLandingAngle;
        float maxScoreAmountlandindSpeed = 100;
        float landingSpeedScore = (softLandingVelocityMagnitude - relativeVelocityMagnitude) * maxScoreAmountlandindSpeed;

        Debug.Log("Speed-score :" +landingSpeedScore);
        Debug.Log("Angle-score :"+ landingAngleScore);

        int Score = Mathf.RoundToInt(landingAngleScore + landingSpeedScore) * landingPad.GetScoreMultiplier();
        Debug.Log("Succesfull Landing");
        Debug.Log("Score :" +Score);
        OnLanded?.Invoke(this, new OnLandedEventArgs
        {
            landingType = LandingType.Succes,
            dotVector = dotVector,
            landingSpeed = relativeVelocityMagnitude,
            scoreMultiplier = landingPad.GetScoreMultiplier(),
            Score = Score,
        });
    }

    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.gameObject.TryGetComponent(out FuelPickup fuelPickup))
        {
            float addFuelAmount = 10f;
            fuelAmount += addFuelAmount;
            if(fuelAmount > fuelAmountMax)
            {
                fuelAmount = fuelAmountMax;
            }
            fuelPickup.SelfDestroy();
            Debug.Log($"Fuel :" +fuelAmount);
        }
        SetState(State.GameOver);

        if (collider2D.gameObject.TryGetComponent(out CoinPickUp coinPickup))
        {   
            OnCoinPickUp?.Invoke(this, EventArgs.Empty);
            coinPickup.SelfDestroy();
            Debug.Log($"contact avec : " +collider2D.gameObject.name );
        }   
        return;
    }

    private void SetState(State state)
    {
        this.state =  state;
        OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
        {
           state = state 
        });
    }
    private void Fuelconsumption()
    {
        float fuelConsumptionAmount = 1f;
            fuelAmount -= fuelConsumptionAmount * Time.deltaTime;
    }    
    public float GetFuel()
    {
        return fuelAmount;
    }
    public float GetSpeedX()
    {
        return landerRigidbody2D.linearVelocityX;
    }
        public float GetSpeedY()
    {
        return landerRigidbody2D.linearVelocityY;
    }

    public float GetFuelAmountNormalized()
    {
        return fuelAmount /fuelAmountMax;
    }
}