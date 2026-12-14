using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LowLevelPhysics2D;
using static GameModeRaceMode;

/// <summary>
/// Implements the car
/// </summary>
internal class Car : BasePhysicsObject
{
    //
    // STRUCTS
    // 

    internal struct PhysicsInfo
    {
        // Actual physics data, shared with upgrades
        internal CarModifier data;

        // Characteristics of the *car* 
        internal CarSteeringType steeringType;

        // boost state - maybe should become a state enum
        internal bool boosting;                                     // are we boosting?
        internal float boostCurrent;                                // current amount of boost
        internal bool boostEnding;                                  // lets us slowly ramp down
        internal int numCollisions;                                 // number of collisions with the ground (used to determine if we are in the air) put this code back for now
        internal bool inAir;                                        // are we in the air?

        // movement information - now a torque since we use WheelColliders
        internal float forwardTorque;
        internal float brakeTorque;
        internal float rotationTorque;

        internal float fuelCurrent;

        internal WheelCollider wheelLeftBackCollider;
        internal WheelCollider wheelLeftFrontCollider;
        internal WheelCollider wheelRightBackCollider;
        internal WheelCollider wheelRightFrontCollider;
        
        /// <summary>
        /// curve is currently in editor at the moment :(
        /// </summary>
        internal float jumpTimer;

        /// <summary>
        /// curve is currently in editor at the moment :(
        /// </summary>
        internal float steerTimer;
        
        internal float accelTimer;

        internal float brakeNormalTimer;
    };

    /// <summary>
    /// User-visible car metadata
    /// </summary>
    internal struct CarMetadata
    {
        /// <summary>
        /// The user-visible name of the car. (renamed to avoid collisions)
        /// </summary>
        internal string friendlyName;

        /// <summary>
        /// A description of the car.
        /// </summary>
        internal string description;

        /// <summary>
        /// The text to show on the handling field of the car seleciton screen.
        /// </summary>
        internal string handlingText;

        /// <summary>
        /// The text to show on the speed field of the car selection screen.
        /// </summary>
        internal string speedText;

        /// <summary>
        /// The text to show on the reliability field of the car selection screen.
        /// </summary>
        internal string reliabilityText;
    };

    internal CarMetadata metadata; 

    //
    // ENUMS
    //

    internal enum CarSteeringType
    {
        Automatic = 0,
        Manual = 1,
    }

    internal enum CarDriveType
    {
        RearWheelDrive = 0,
        FrontWheelDrive = 1,
        FourWheelDrive = 2,
    };

    //
    // FIELDS
    // Many of these should be in physicsdata but can't becuase...unity says no... :(
    //
    /* The wheels */
    [SerializeField]
    internal GameObject wheelLeftBack;

    [SerializeField]
    internal GameObject wheelLeftFront;

    [SerializeField]
    internal GameObject wheelRightBack;

    [SerializeField]
    internal GameObject wheelRightFront;

    // More configuration data (Serialised fields cannot be located within structs)
    [SerializeField]
    internal CarSteeringType steeringType;

    [SerializeField]
    internal CarDriveType driveType;

    // the curves

    [SerializeField]
    internal AnimationCurve jumpCurve;

    [SerializeField]
    internal uint jumpCurveNumTicks;

    [SerializeField]
    internal AnimationCurve steeringCurve;

    [SerializeField]
    internal uint steeringCurveNumTicks;

    [SerializeField]
    internal AnimationCurve accelerationCurve;

    [SerializeField]
    internal uint accelerationCurveNumTicks;

    [SerializeField]
    internal AnimationCurve brakeNormalCurve;

    [SerializeField]
    internal uint brakeNormalCurveNumTicks;

    internal List<CarModifier> modifiers { get; private set; } = new();

    public TextAsset configText { get; protected set; } // SKETCH. Why is internal considered the same protection level as protected?

    /// <summary>
    /// Configuration file path
    /// </summary>
    internal string configFilePath;

    //todo: move to "BaseObject" class

    /// <summary>
    /// Holds the physics information.
    /// </summary>
    internal PhysicsInfo physics;

    //
    // Misc car-only stuff that the modifiers don't need
    //

    /// <summary>
    /// EXPORT THE DAMN MODEL PROPERLY
    /// </summary>
    private float modelFixCameraAdjY;

    /// <summary>
    /// Percentage of the camera angle. -1 < x < 1, applied as soon as there is an input
    /// </summary>
    float cameraTurnPercentage;

    // car select screen stuff
    /// <summary>
    /// The race has ended, disable the inputs
    /// </summary>
    internal bool disableInputs;

    // damage stuff

    /// <summary>
    /// the car's health. applies to both enemy and player cars
    /// </summary>
    internal float health; 

    //
    // METHODS
    //

    private void LoadConfigInternal()
    {
        ConfigParser.Parse(configText.text);

        physics.data = new();
        physics.data.Load();

        // additional data needed for cars only
        steeringType = (CarSteeringType)Enum.Parse(typeof(CarSteeringType), ConfigParser.GetValue("Handling", "SteeringType"));
        
        metadata.friendlyName = ConfigParser.GetValue("Info", "Name");
        metadata.description = ConfigParser.GetValue("Info", "Description");
        metadata.handlingText = ConfigParser.GetValue("Info", "HandlingText");
        metadata.speedText = ConfigParser.GetValue("Info", "SpeedText");
        metadata.reliabilityText = ConfigParser.GetValue("Info", "ReliabilityText");

        // If we need X and Z i'm taking matters into my own hands
        float.TryParse(ConfigParser.GetValue("Camera", "ModelFixCameraAdjY"), out modelFixCameraAdjY);
   
        Debug.Assert(configText, "You didn't load a configuration for this car!!!");

        // modifiers are always loaded later 

        // setup stuff not dependent on gameobjects here
        physics.boostCurrent = physics.data.boostMax;
        physics.fuelCurrent = physics.data.fuelMax;

        health = 100;
    }

    /// <summary>
    /// Loads the car configuration 
    /// </summary>
    internal void LoadConfig()
    {
        configFilePath = CarManager.CAR_PATH + GameUtils.GetNonCloneName(name);
        configText = AssetManager.LoadAsset<TextAsset>(configFilePath);
        LoadConfigInternal(); 
    }

    /// <summary>
    /// Loads the car configuration from a string so that we don't need to reload it when we spawn prefabs
    /// </summary>
    /// <param name="configStr"></param>
    internal void LoadConfigFromString(string configStr)
    {
        configText = new(configStr);
        LoadConfigInternal(); 
    }

    protected override void Start()
    {
        // prevent crash
        if (!configText)
            return;

        base.Start();
        FindComponents();
        
    }

    /// <summary>
    /// this method exists in order to avoid callin unity messages from dead car cloning
    /// </summary>
    internal void FindComponents()
    {
        physRigidbody.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // find the wheels

        // check the wheels actually have colliders
        physics.wheelLeftBackCollider = wheelLeftBack.GetComponent<WheelCollider>();
        physics.wheelLeftFrontCollider = wheelLeftFront.GetComponent<WheelCollider>();
        physics.wheelRightBackCollider = wheelRightBack.GetComponent<WheelCollider>();
        physics.wheelRightFrontCollider = wheelRightFront.GetComponent<WheelCollider>();

        Debug.Assert(wheelLeftBack && wheelLeftFront && wheelRightBack && wheelRightFront, "Please set the wheels up in the editor!!");
        Debug.Assert(physics.wheelLeftBackCollider && physics.wheelLeftFrontCollider && physics.wheelRightBackCollider && physics.wheelRightFrontCollider, "All car wheels must have WheelColliders!");
    }

    private void CheckAboveKillFloor()
    {
        //TODO: Failtypes
                // - Refactor gamestate.afiled to immediately put us in to fail with the known state
                // - Refactor onlegacygui

        GameModeRaceMode raceMode = GameManager.mode as GameModeRaceMode;

        if (transform.position.y < raceMode.race.killFloorY)
            raceMode.race.Fail(RaceFailReason.OutOfMap, 0);
    }

    private void RunInputJump()
    {
        bool jumpInput = Keyboard.current.spaceKey.isPressed;

        ApplyInputJump(jumpInput);
    }

    internal void ApplyInputJump(bool jumpInput)
    {
        if (jumpInput && physics.jumpTimer != 0) // don't allow repeating jumps
            return;

        if (!jumpInput && physics.jumpTimer == 0) // don't allow jumping if we aren't holding the button down
            return;

        // evaluate the curve to get the amount of force to add

        physics.jumpTimer += (1.0f / (float)jumpCurveNumTicks);

        if (physics.jumpTimer < 1)
        {
            float force = jumpCurve.Evaluate(physics.jumpTimer) * physics.data.jumpIntensity;
            Debug.Log("Adding " + force + " force");
            physRigidbody.AddForce(new Vector3(0, force, 0));

        }

        // 0-1: jumping
        // 1-2: post jump cooldown
        if (physics.jumpTimer >= 2)
            physics.jumpTimer = 0;
    }

    private void RunInputMove()
    {
        bool accelerateInput = Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed;
        bool brakeNormalInput = Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed;
        bool steerLeftInput = Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed;
        bool steerRightInput = Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed;

        ApplyInputMove(accelerateInput, brakeNormalInput, steerLeftInput, steerRightInput);
    }

    internal void ApplyInputMove(bool accelerateInput, bool brakeNormalInput, bool steerLeftInput, bool steerRightInput)
    {

        bool moveInput = (accelerateInput || brakeNormalInput);
        bool steerInput = (steerLeftInput || steerRightInput);

        // use for fuel checks
        bool anyInput = (moveInput || steerInput);

        if (!brakeNormalInput)
            physics.brakeTorque = 0;

        if (anyInput)
        {
            // we don't want to reset these timers until the player actually stops holding down the button 
            if (!accelerateInput && physics.accelTimer > 0)
                physics.accelTimer = 0;

            if (!brakeNormalInput && physics.brakeNormalTimer > 0)
                physics.brakeNormalTimer = 0;

            // check if we stopped boosting
            bool didWeStopBoosting = physics.boosting;
            physics.boosting = Keyboard.current.shiftKey.isPressed;
            physics.boostEnding = (didWeStopBoosting && !physics.boosting); // keyup is only true for a single frame and isn't reliable in fixedupdate

            // handle boost shutdown
            if (physics.boosting)
            {
                physics.boostCurrent -= physics.data.boostDepletionPerTick;

                if (physics.boostCurrent < (physics.data.boostMax - physics.data.boostRegenPerTick))
                    physics.boostCurrent += physics.data.boostRegenPerTick;
            }

            // boost isn't finished until we slow down after boost is done
            if (physics.boostEnding
                && (Mathf.Abs(physics.forwardTorque) < physics.data.maxForwardTorque))
            {
                physics.boostEnding = false;
            }

            float forwardAccelHandlingForThisFrame = (physics.inAir) ? physics.data.accelerationForwardAir : physics.data.accelerationForward;
            float brakeNormalAccelHandlingForThisFrame = (physics.inAir) ? physics.data.brakeForwardAir : physics.data.brakeForward;
            float steeringAccelHandlingForThisFrame = (physics.inAir) ? physics.data.accelerationSteeringAir : physics.data.accelerationSteering;

            // if we ARE boosting, apply boost accel.
            // if we RECENTLY STOPPED boosting, apply zero accel.
            // otherwise, apply 
            if (physics.boosting)
            {
                forwardAccelHandlingForThisFrame = (physics.inAir) ? physics.data.boostAccelerationForwardAir : physics.data.boostAccelerationForward;
                brakeNormalAccelHandlingForThisFrame = (physics.inAir) ? physics.data.boostBrakeForward : physics.data.boostBrakeForwardAir;
                steeringAccelHandlingForThisFrame = (physics.inAir) ? physics.data.boostAccelerationSteeringAir : physics.data.boostAccelerationSteering;
            }
            else if (physics.boostEnding)
                forwardAccelHandlingForThisFrame = steeringAccelHandlingForThisFrame = brakeNormalAccelHandlingForThisFrame = 0.0f;  // only apply natural deceleration of boost is ending

            // New code does this calculation automatically - Jan 28, 2025 
            // determine amount to apply


            float forwardAccelerationForThisTick = forwardAccelHandlingForThisFrame * Time.fixedDeltaTime;
            float brakeNormalAccelerationForThisTick = brakeNormalAccelHandlingForThisFrame * Time.fixedDeltaTime;
            float steeringAccelerationForThisTick = steeringAccelHandlingForThisFrame * Time.fixedDeltaTime;

            // if the boost is ending - we want to decelerate
            // we also want to rapidly change direction if we are steering

            if (accelerateInput)
            {
                if (physics.accelTimer < 1)
                    physics.accelTimer += (1.0f / (float)accelerationCurveNumTicks);

                if (physics.accelTimer > 1)
                    physics.accelTimer = 1;

                forwardAccelerationForThisTick *= accelerationCurve.Evaluate(physics.accelTimer);
                physics.forwardTorque -= forwardAccelerationForThisTick;
            }

            if (brakeNormalInput)
            {
                if (physics.brakeNormalTimer < 1)
                    physics.brakeNormalTimer += (1.0f / (float)brakeNormalCurveNumTicks);

                if (physics.brakeNormalTimer > 1)
                    physics.brakeNormalTimer = 1;

                brakeNormalAccelerationForThisTick *= brakeNormalCurve.Evaluate(physics.brakeNormalTimer);
                physics.brakeTorque += (brakeNormalAccelerationForThisTick * physics.data.brakeNormalIntensity);
            }


            if (steerLeftInput || steerRightInput)
            {
                physics.steerTimer += (1.0f / (float)steeringCurveNumTicks);

                if (physics.steerTimer < 1)
                {
                    float steerFactor = steeringCurve.Evaluate(physics.steerTimer) * physics.data.steeringIntensity;
                    steeringAccelerationForThisTick *= steerFactor;
                }
                else
                    physics.steerTimer = 0;
            }


            // multiply so the car can have a smaller turning circle as it gets faster
            float steeringChangeFactor = steeringAccelerationForThisTick;

            if (steerLeftInput)
            {
                physics.rotationTorque -= steeringChangeFactor; // normalised?

                // camera angle handling
                cameraTurnPercentage -= 0.001f * ((1.0f - 0.001f) * physics.data.cameraTurnFactor);

                if (cameraTurnPercentage < -1.0f)
                    cameraTurnPercentage = -1.0f;
            }

            if (steerRightInput)
            {
                physics.rotationTorque += steeringChangeFactor; // normalised?

                // camera angle handling
                cameraTurnPercentage += 0.001f * ((1.0f - 0.001f) * physics.data.cameraTurnFactor);

                if (cameraTurnPercentage > 1.0f)
                    cameraTurnPercentage = 1.0f;
            }

            // decay camera angle towards zero
            if (!steerLeftInput && !steerRightInput)
            {
                cameraTurnPercentage *= 0.95f;

                if (Math.Abs(cameraTurnPercentage) < float.Epsilon)
                    cameraTurnPercentage = 0;
            }


        }

        // Debug.Log("Brake Torque on Rigidbody " + physics.brakeTorque + " Forward Torque on Rigidbody " + physics.forwardTorque);

        //
        // APPLICATION OF THE MOMENTUM OF THE CAR
        //

        // this code is awful 

        // apply some natural decay
        if (!anyInput
            || physics.boostEnding) // should we lock this?
        {
            if (physics.inAir)
                physics.forwardTorque *= physics.data.decelerationAir;
            else
                physics.forwardTorque *= physics.data.deceleration;
        }

        if (!steerInput)
            physics.rotationTorque *= physics.data.decelerationSteering; // should be a curve too ?!

        float maxForwardTorque = physics.data.maxForwardTorque;

        // test
        // if the player is boosting we don't want them 
        if (physics.boosting || physics.boostEnding)
            maxForwardTorque = physics.data.maxForwardTorqueBoost;

        // anti-big rigs (apply this one at a time)
        if (physics.forwardTorque > maxForwardTorque)
            physics.forwardTorque = maxForwardTorque;
        else if (physics.forwardTorque < -maxForwardTorque)
            physics.forwardTorque = -maxForwardTorque;

        float maxBrakeTorque = physics.data.maxBrakeTorque;

        // test
        // if the player is boosting we don't want them 
        if (physics.boosting || physics.boostEnding)
            maxBrakeTorque = physics.data.maxBrakeTorqueBoost;

        // anti-big rigs (apply this one at a time)
        if (physics.brakeTorque > maxBrakeTorque)
            physics.brakeTorque = maxBrakeTorque;
        else if (physics.brakeTorque < -maxBrakeTorque)
            physics.brakeTorque = -maxBrakeTorque;

        //
        // APPLY MOTION
        //

        if (physRigidbody.linearVelocity.magnitude < physics.data.maxVelocity)
        {
            bool needFrontWheelDrive = (driveType == (CarDriveType.FrontWheelDrive) || (driveType == (CarDriveType.FourWheelDrive)));
            bool needRearWheelDrive = (driveType == (CarDriveType.RearWheelDrive) || (driveType == (CarDriveType.FourWheelDrive)));

            // unity uses absolute values lol
            float currentMotorValue = (moveInput) ? physics.forwardTorque : 0;
            float currentBrakeValue = (brakeNormalInput) ? physics.brakeTorque : 0;

            if (needFrontWheelDrive)
            {
                physics.wheelLeftFrontCollider.motorTorque = physics.wheelRightFrontCollider.motorTorque = currentMotorValue;
                physics.wheelLeftFrontCollider.brakeTorque = physics.wheelRightFrontCollider.brakeTorque = currentBrakeValue;
            }

            if (needRearWheelDrive)
            {
                physics.wheelLeftBackCollider.motorTorque = physics.wheelRightBackCollider.motorTorque = currentMotorValue;
                physics.wheelLeftBackCollider.brakeTorque = physics.wheelRightBackCollider.brakeTorque = currentBrakeValue;
            }
        }

        // car rotation 

        // apply a final factor to the steering to ensure the steering feels roughly the same at different velocity
        float steeringRampFactor = Math.Clamp(physRigidbody.linearVelocity.magnitude / physics.data.maxSteeringVelocity,
            physics.data.minSteeringAmount, physics.data.maxSteeringAmount);

        transform.localEulerAngles = new Vector3(
            transform.localEulerAngles.x,
            // always divide by 60 as fixedupdate updates 60 times per second
            transform.localEulerAngles.y + (physics.rotationTorque / 20.0f) * steeringRampFactor * 360.0f * Time.fixedDeltaTime,
            transform.localEulerAngles.z);

        // rotate the wheels (todo: move3 everything into an array)
        // setting position has some unfortunate consequences
        // due to how this code works the resting position must be 0 rotation

        float wheelRotation = physics.rotationTorque * physics.data.wheelTurnIntensity;

        if (wheelLeftBack.transform.localEulerAngles.y < -physics.data.maxWheelTurnAngle)
            wheelRotation = -physics.data.maxWheelTurnAngle;
        else if (wheelLeftBack.transform.localEulerAngles.y > physics.data.maxWheelTurnAngle)
            wheelRotation = physics.data.maxWheelTurnAngle;

        wheelLeftBack.transform.localEulerAngles = new Vector3(wheelLeftBack.transform.localEulerAngles.x, wheelRotation, wheelLeftBack.transform.localEulerAngles.z);
        wheelLeftFront.transform.localEulerAngles = new Vector3(wheelLeftFront.transform.localEulerAngles.x, wheelRotation, wheelLeftFront.transform.localEulerAngles.z);
        wheelRightBack.transform.localEulerAngles = new Vector3(wheelRightBack.transform.localEulerAngles.x, wheelRotation, wheelRightBack.transform.localEulerAngles.z);
        wheelRightFront.transform.localEulerAngles = new Vector3(wheelRightFront.transform.localEulerAngles.x, wheelRotation, wheelRightFront.transform.localEulerAngles.z);

        //
        // Fuel handling 
        //

        float fuelUseMultiplier = Math.Clamp(physRigidbody.linearVelocity.magnitude / physics.data.maxFuelUseVelocity,
        physics.data.minFuelUseAmount, physics.data.maxFuelUseAmount);

        if (physics.data.decelerationFuelCutoff
            && !anyInput)
        {
            fuelUseMultiplier = 0f;
        }

        physics.fuelCurrent -= (physics.data.fuelDepletionPerTick * fuelUseMultiplier);
    }


    private void UpdateCamera()
    {
        // car was incorrectly exported and bad bad artists won't re-export
        // Fix when model correctly imported
        Vector3 carRot = transform.rotation.eulerAngles;
        float newEulerY = ((carRot.y + modelFixCameraAdjY) % 360) + (physics.data.maxTurnCameraAngle * cameraTurnPercentage);

        Camera.main.transform.localEulerAngles = new Vector3(Camera.main.transform.localEulerAngles.x,
                newEulerY,
                Camera.main.transform.localEulerAngles.z
                );

        /* also move a bit forward depending on our overall speed */
        Camera.main.transform.position = transform.position + (transform.forward * physics.data.cameraRelativeZ);
        /* Dumb ass way of doing it - there's a better way. */
        Camera.main.transform.position += physics.data.cameraRelativeX * transform.right;
        Camera.main.transform.position += new Vector3(0.0f, physics.data.cameraRelativeY, 0.0f);
    }

    // FixedUpdate contains our controls so they feel decent regardless of fraemrate
    protected virtual void FixedUpdate()
    {
        if (GameManager.GetGameState() != GameManager.GameModeEnum.RaceMode)
            return;

            // Check if the race is active so we can move (using temporary UI)
        GameMode mode = GameManager.mode;
        GameModeRaceMode raceMode = GameManager.mode as GameModeRaceMode;

        if (physics.fuelCurrent <= 0)
        {
            physics.fuelCurrent = 0;
            raceMode.race.Fail(RaceFailReason.OutOfFuel); // we still need to split this out
            disableInputs = true; 
        }

        CheckAboveKillFloor();

        if (!disableInputs
            && raceMode.race.state == RaceState.Active)
        {
            RunInputJump(); // this is separate so make it its own tihng
            RunInputMove(); // the main input stuff
        }

        //always update the camera
        UpdateCamera();
    }

    /// <summary>
    /// Called by dominoes when they want to apply a modifier to the car so that all updates can be done at once
    /// </summary>
    /// <returns></returns>
    internal CarModifier GetCarModifiers()
    {
        return physics.data; 
    }

    /// <summary>
    /// Called once all physics modifiers have been applied.
    /// </summary>
    /// <param name="info"></param>
    internal void ApplyModifierSet(CarModifier info)
    {
        // is this needed? probably needed later
        modifiers.Add(info);

        // The worst code ever
        // TODO: turn into an operator...
        physics.data.maxVelocity += info.maxVelocity;
        physics.data.accelerationForward += info.accelerationForward;
        physics.data.accelerationForwardAir += info.accelerationForwardAir;
        physics.data.accelerationSteering += info.accelerationSteering;
        physics.data.accelerationSteeringAir += info.accelerationSteeringAir;
        physics.data.boostAccelerationForward += info.boostAccelerationForward;
        physics.data.boostAccelerationForwardAir += info.boostAccelerationForwardAir;
        physics.data.boostAccelerationSteering += info.boostAccelerationSteering;
        physics.data.boostAccelerationSteeringAir += info.boostAccelerationSteeringAir;
        physics.data.brakeForward += info.brakeForward;
        physics.data.brakeForwardAir += info.brakeForwardAir;
        physics.data.boostBrakeForward += info.boostBrakeForward;
        physics.data.boostBrakeForwardAir += info.boostBrakeForwardAir; 
        physics.data.boostMax += info.boostMax;
        physics.data.deceleration += info.deceleration;
        physics.data.decelerationAir += info.decelerationAir;
        physics.data.decelerationChangeDirection += info.decelerationChangeDirection;
        physics.data.decelerationSteering += info.decelerationSteering;
        physics.data.steeringIntensity += info.steeringIntensity;
        physics.data.maxSteeringTorque += info.maxSteeringTorque;
        physics.data.minSteeringAmount += info.minSteeringAmount;
        physics.data.maxSteeringAmount += info.maxSteeringAmount;   
        physics.data.maxSteeringVelocity += info.maxSteeringVelocity;
        physics.data.maxForwardTorque += info.maxForwardTorque;
        physics.data.maxForwardTorqueBoost += info.maxForwardTorqueBoost;
        physics.data.maxBrakeTorque += info.maxBrakeTorque;
        physics.data.maxBrakeTorqueBoost += info.maxBrakeTorqueBoost;
        physics.data.brakeNormalIntensity += info.brakeNormalIntensity; //e-brake should be different intensity w/different curve but same max
        physics.data.maxTurnCameraAngle += info.maxTurnCameraAngle;
        physics.data.cameraRelativeX += info.cameraRelativeX;
        physics.data.cameraRelativeY += info.cameraRelativeY;
        physics.data.cameraRelativeZ += info.cameraRelativeZ;
        physics.data.cameraTurnFactor += info.cameraTurnFactor;

        physics.data.fuelMax += info.fuelMax;   
        physics.data.fuelDepletionPerTick += info.fuelDepletionPerTick;
        physics.data.decelerationFuelCutoff = info.decelerationFuelCutoff; 
        physics.data.refuelGaragePercent += info.refuelGaragePercent;
        physics.data.minFuelUseAmount += info.minFuelUseAmount;
        physics.data.maxFuelUseAmount += info.maxFuelUseAmount;
        physics.data.maxFuelUseVelocity += info.maxFuelUseVelocity;

        physics.data.maxWheelTurnAngle += info.maxWheelTurnAngle;
        physics.data.wheelTurnIntensity += info.wheelTurnIntensity;
    }

    /// <summary>
    /// Returns true if the car has the modifier set "name"
    /// </summary>
    /// <param name="name">The internal name (file name) modifier set to look for</param>
    /// <returns>A boolean indicating if the car has the modifier set set.</returns>
    internal bool HasModifierSet(string name)
    {
        foreach (CarModifier modifier in modifiers)
        {
            if (modifier.internalModifierName == name)
                return true;
        }

        return false; 
    }

    /// <summary>
    /// Returns true if the car has the modifier set with the user visible name "name"
    /// </summary>
    /// <param name="name">The internal name (file name) modifier set to look for</param>
    /// <returns>A boolean indicating if the car has the modifier set set.</returns>
    internal bool HasModifierSetUserVisibleName(string name)
    {
        foreach (CarModifier modifier in modifiers)
        {
            if (modifier.modifierName == name)
                return true;
        }

        return false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        physics.numCollisions++;
        physics.inAir = (physics.numCollisions == 0);   
    }

    private void OnCollisionExit(Collision collision)
    {
        physics.numCollisions--;
        physics.inAir = (physics.numCollisions == 0);
    }
}