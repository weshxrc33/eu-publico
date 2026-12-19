// Dll : Assembly-CSharp.dll
// Namespace: 
public class RCC_CarControllerV3 : MonoBehaviour, VehicleControllerInterface // TypeDefIndex: 607
{

	// Fields
	protected Rigidbody rigid; // 0x20
	internal bool sleepingRigid; // 0x28
	public bool AIController; // 0x29
	public RCC_WheelCollider FrontLeftWheelCollider; // 0x30
	public Action ChangeGearDele; // 0x38
	public RCC_WheelCollider FrontRightWheelCollider; // 0x40
	public RCC_WheelCollider RearLeftWheelCollider; // 0x48
	public RCC_WheelCollider RearRightWheelCollider; // 0x50
	internal RCC_WheelCollider[] allWheelColliders; // 0x58
	[HideInInspector]
	public Transform[] ExtraRearWheelsTransform; // 0x60
	[HideInInspector]
	public RCC_WheelCollider[] ExtraRearWheelsCollider; // 0x68
	[HideInInspector]
	public bool applyEngineTorqueToExtraRearWheelColliders; // 0x70
	public Transform SteeringWheel; // 0x78
	public RCC_CarControllerV3.WheelType WheelTypeChoise; // 0x80
	[Range(0, 100)]
	public float biasedWheelTorque; // 0x84
	public Transform COM; // 0x88
	public Transform SkinContainer; // 0x90
	public Transform SteeringWheelContainer; // 0x98
	private List<RCC_WheelCollider> m_WheelColliders; // 0xA0
	public bool canControl; // 0xA8
	public bool engineRunning; // 0xA9
	public bool semiAutomaticGear; // 0xAA
	private bool canGoReverseNow; // 0xAB
	public AnimationCurve[] engineTorqueCurve; // 0xB0
	public float[] gearSpeed; // 0xB8
	public float engineTorque; // 0xC0
	public float brakeTorque; // 0xC4
	public float maxEngineRPM; // 0xC8
	public float minEngineRPM; // 0xCC
	[Range(0.75, 2)]
	public float engineInertia; // 0xD0
	public bool useRevLimiter; // 0xD4
	public bool useExhaustFlame; // 0xD5
	public float steerAngle; // 0xD8
	public int SpeedSteerAudio; // 0xDC
	public string SpeedSteerAudioResID; // 0xE0
	public float highspeedsteerAngle; // 0xE8
	public float highspeedsteerAngleAtspeed; // 0xEC
	public float antiRollFrontHorizontal; // 0xF0
	public float antiRollRearHorizontal; // 0xF4
	public float antiRollVertical; // 0xF8
	[HideInInspector]
	public float downForce; // 0xFC
	private float speed; // 0x100
	public Transform RootTrans; // 0x108
	public float defMaxSpeed; // 0x110
	public float maxspeed; // 0x114
	private float mSpeedScale; // 0x118
	protected float mDriverSpeedScale; // 0x11C
	private float m_MaxSpeedChangePrecent; // 0x120
	private float resetTime; // 0x124
	private float orgSteerAngle; // 0x128
	private float fuelInput; // 0x12C
	public int currentGear; // 0x130
	public int totalGears; // 0x134
	[Range(0, 0.5)]
	public float gearShiftingDelay; // 0x138
	public bool changingGear; // 0x13C
	private int direction; // 0x140
	private bool m_ReachSpeedAndTurnMax; // 0x144
	public bool autoGenerateGearCurves; // 0x145
	public bool autoGenerateTargetSpeedsForChangingGear; // 0x146
	private bool mModelVisible; // 0x147
	[HideInInspector]
	private float gasInput; // 0x148
	[HideInInspector]
	private float brakeInput; // 0x14C
	[HideInInspector]
	private float steerInput; // 0x150
	[HideInInspector]
	public float clutchInput; // 0x154
	[HideInInspector]
	public float handbrakeInput; // 0x158
	[HideInInspector]
	public float boostInput; // 0x15C
	[HideInInspector]
	public bool cutGas; // 0x160
	[HideInInspector]
	public float idleInput; // 0x164
	private bool m_IsInWater; // 0x168
	internal float engineRPM; // 0x16C
	internal float rawEngineRPM; // 0x170
	public float EngineRPMShow; // 0x174
	[HideInInspector]
	public RCC_CarControllerV3.IndicatorsOn indicatorsOn; // 0x178
	[HideInInspector]
	public float indicatorTimer; // 0x17C
	private float oldRotation; // 0x180
	public Transform velocityDirection; // 0x188
	public Transform steeringDirection; // 0x190
	public float velocityAngle; // 0x198
	private float angle; // 0x19C
	private float angularVelo; // 0x1A0
	public bool ABS; // 0x1A4
	public bool TCS; // 0x1A5
	public bool ESP; // 0x1A6
	public bool steeringHelper; // 0x1A7
	public bool tractionHelper; // 0x1A8
	[Range(0.05, 0.5)]
	public float ABSThreshold; // 0x1AC
	[Range(0.05, 0.5)]
	public float TCSThreshold; // 0x1B0
	[Range(0, 1)]
	public float TCSStrength; // 0x1B4
	[Range(0.05, 0.5)]
	public float ESPThreshold; // 0x1B8
	[Range(0.1, 1)]
	public float ESPStrength; // 0x1BC
	[Range(0, 1)]
	public float steerHelperLinearVelStrength; // 0x1C0
	[Range(0, 1)]
	public float steerHelperAngularVelStrength; // 0x1C4
	[Range(0, 1)]
	public float tractionHelperStrength; // 0x1C8
	public bool ABSAct; // 0x1CC
	public bool TCSAct; // 0x1CD
	public bool ESPAct; // 0x1CE
	public bool overSteering; // 0x1CF
	public bool underSteering; // 0x1D0
	internal float driftAngle; // 0x1D4
	internal bool driftingNow; // 0x1D8
	private bool applyCounterSteering; // 0x1D9
	public float frontCamber; // 0x1DC
	public float rearCamber; // 0x1E0
	public float frontSlip; // 0x1E4
	public float rearSlip; // 0x1E8
	public float turboBoost; // 0x1EC
	public float NoS; // 0x1F0
	public bool useNOS; // 0x1F4
	public bool useTurbo; // 0x1F5
	private RCC_Camera carCamera; // 0x1F8
	private float m_GearFactor; // 0x200
	public float IdleBrakeInput; // 0x204
	public float ClimbAdditionMinTorque; // 0x208
	public float ClimbAdditionMaxTorque; // 0x20C
	public float ClimbForwardYMinDegree; // 0x210
	public float ClimbForwardYMaxDegree; // 0x214
	public float ClimbUpAddEngineScale; // 0x218
	public float ReverseClimbUpAddEngineScale; // 0x21C
	public float StopDownHillAddBrakeScale; // 0x220
	public float StopGoDownAddBrakeScale; // 0x224
	public float CurAddTorqueShow; // 0x228
	public float ReverseMaxSpeed; // 0x22C
	public float ReverseTorqueScale; // 0x230
	public float FlyAgainstGravityAcceleration; // 0x234
	public float FlyAgainstGravityFrontRatio; // 0x238
	public float FlyAgainstGravityRearRatio; // 0x23C
	public float FlyAnainstGravityRollRatio; // 0x240
	private bool m_isBoosting; // 0x244
	private float m_maxSpeedBackup; // 0x248
	private float m_engineTorqueBackup; // 0x24C
	private float m_highSpeedSteerAngleBackup; // 0x250
	private TssSdtFloat mHighSpeedSteerAngleRate; // 0x258
	private TssSdtFloat mEngineTorqueRate; // 0x260
	private TssSdtFloat mBrakeTorqueRate; // 0x268
	private float originDefMaxSpeed; // 0x270
	private AnimationCurve[] originEngineTorqueCurve; // 0x278
	private float[] originGearSpeed; // 0x280
	public Vector3 mobileDirction; // 0x288
	protected float m_LockSpeed; // 0x294

	// Properties
	private RCC_Settings RCCSettings { get; }
	public Transform VehicleCOM { get; }
	public List<RCC_WheelCollider> WheelColliders { get; }
	public bool autoReverse { get; }
	public bool automaticGear { get; }
	public float SteerAngle { get; }
	public float Velocity { get; }
	public int Direction { get; }
	public bool ReachSpeedAndTurnMax { get; }
	public virtual bool IsGrounded { get; }
	public bool ModelVisible { get; set; }
	public float GasInput { get; }
	public float BrakeInput { get; }
	public float SteerInput { get; }
	internal float _gasInput { get; set; }
	internal float _brakeInput { get; set; }
	internal float _boostInput { get; set; }
	public bool IsInWater { get; set; }
	public float CurEngineRPM { get; }
	public VehicleControllerInfo ControllerInfo { get; }

	// Methods

	// RVA: 0x54E7EDC Offset: 0x54E7EDC VA: 0x54E7EDC
	private RCC_Settings get_RCCSettings() { }

	// RVA: 0x54E801C Offset: 0x54E801C VA: 0x54E801C Slot: 18
	public Transform get_VehicleCOM() { }

	// RVA: 0x54E8024 Offset: 0x54E8024 VA: 0x54E8024
	public List<RCC_WheelCollider> get_WheelColliders() { }

	// RVA: 0x54E82FC Offset: 0x54E82FC VA: 0x54E82FC
	public bool get_autoReverse() { }

	// RVA: 0x54E8384 Offset: 0x54E8384 VA: 0x54E8384
	public bool get_automaticGear() { }

	// RVA: 0x54E840C Offset: 0x54E840C VA: 0x54E840C Slot: 7
	public float get_SteerAngle() { }

	// RVA: 0x54E8414 Offset: 0x54E8414 VA: 0x54E8414 Slot: 8
	public float get_Velocity() { }

	// RVA: 0x54E841C Offset: 0x54E841C VA: 0x54E841C Slot: 24
	public float GetCurrentMaxSpeed() { }

	// RVA: 0x54E8434 Offset: 0x54E8434 VA: 0x54E8434 Slot: 25
	public float GetCurrentMaxHighYSpeed() { }

	// RVA: 0x54E844C Offset: 0x54E844C VA: 0x54E844C
	public float GetCurrentReverseMaxSpeed() { }

	// RVA: 0x54E8464 Offset: 0x54E8464 VA: 0x54E8464 Slot: 12
	public int get_Direction() { }

	// RVA: 0x54E846C Offset: 0x54E846C VA: 0x54E846C Slot: 6
	public bool get_ReachSpeedAndTurnMax() { }

	// RVA: 0x54E8474 Offset: 0x54E8474 VA: 0x54E8474 Slot: 48
	public virtual bool get_IsGrounded() { }

	// RVA: 0x54E8670 Offset: 0x54E8670 VA: 0x54E8670 Slot: 4
	public void set_ModelVisible(bool value) { }

	// RVA: 0x54E8678 Offset: 0x54E8678 VA: 0x54E8678 Slot: 5
	public bool get_ModelVisible() { }

	// RVA: 0x54E8680 Offset: 0x54E8680 VA: 0x54E8680 Slot: 9
	public float get_GasInput() { }

	// RVA: 0x54E8688 Offset: 0x54E8688 VA: 0x54E8688 Slot: 10
	public float get_BrakeInput() { }

	// RVA: 0x54E8690 Offset: 0x54E8690 VA: 0x54E8690 Slot: 11
	public float get_SteerInput() { }

	// RVA: 0x54E8698 Offset: 0x54E8698 VA: 0x54E8698
	internal float get__gasInput() { }

	// RVA: 0x54E87C8 Offset: 0x54E87C8 VA: 0x54E87C8
	internal void set__gasInput(float value) { }

	// RVA: 0x54E87D0 Offset: 0x54E87D0 VA: 0x54E87D0
	internal float get__brakeInput() { }

	// RVA: 0x54E88B4 Offset: 0x54E88B4 VA: 0x54E88B4
	internal void set__brakeInput(float value) { }

	// RVA: 0x54E88BC Offset: 0x54E88BC VA: 0x54E88BC
	internal float get__boostInput() { }

	// RVA: 0x54E8914 Offset: 0x54E8914 VA: 0x54E8914
	internal void set__boostInput(float value) { }

	// RVA: 0x54E891C Offset: 0x54E891C VA: 0x54E891C Slot: 16
	public bool get_IsInWater() { }

	// RVA: 0x54E8924 Offset: 0x54E8924 VA: 0x54E8924 Slot: 17
	public void set_IsInWater(bool value) { }

	// RVA: 0x54E892C Offset: 0x54E892C VA: 0x54E892C Slot: 14
	public float get_CurEngineRPM() { }

	// RVA: 0x54E8948 Offset: 0x54E8948 VA: 0x54E8948 Slot: 19
	public VehicleControllerInfo get_ControllerInfo() { }

	// RVA: 0x54E89EC Offset: 0x54E89EC VA: 0x54E89EC Slot: 21
	public void SetControllerInfo(VehicleControllerInfo i) { }

	// RVA: 0x54E8A38 Offset: 0x54E8A38 VA: 0x54E8A38 Slot: 22
	public void SetVehicleEnable(bool isEnable, bool switchController = false) { }

	// RVA: 0x54E8B90 Offset: 0x54E8B90 VA: 0x54E8B90
	protected void Awake() { }

	// RVA: 0x54E932C Offset: 0x54E932C VA: 0x54E932C Slot: 49
	public virtual void KillEngine() { }

	// RVA: 0x54E93A0 Offset: 0x54E93A0 VA: 0x54E93A0 Slot: 50
	public virtual void StartEngine() { }

	// RVA: 0x54E93EC Offset: 0x54E93EC VA: 0x54E93EC Slot: 51
	public virtual void VehicleUpdateInput(bool gas, bool brake, Vector3 steer) { }

	// RVA: 0x54E959C Offset: 0x54E959C VA: 0x54E959C Slot: 52
	public virtual void VehicleUpdateInput(float gas, float brake, Vector3 steer) { }

	// RVA: 0x54E9638 Offset: 0x54E9638 VA: 0x54E9638 Slot: 33
	public void VehicleLasyUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x54E9DDC Offset: 0x54E9DDC VA: 0x54E9DDC
	private void Inputs() { }

	// RVA: 0x54E9DE0 Offset: 0x54E9DE0 VA: 0x54E9DE0 Slot: 53
	public virtual void VehicleLazyFixedUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x54EC7EC Offset: 0x54EC7EC VA: 0x54EC7EC Slot: 23
	public void SetMaxSpeedScale(float scale) { }

	// RVA: 0x54EC7F4 Offset: 0x54EC7F4 VA: 0x54EC7F4 Slot: 42
	public void SetHightSpeedSteerAngleRate(float rate) { }

	// RVA: 0x54EC824 Offset: 0x54EC824 VA: 0x54EC824 Slot: 43
	public void SetEngineTorqueRate(float rate) { }

	// RVA: 0x54EC854 Offset: 0x54EC854 VA: 0x54EC854 Slot: 44
	public void SetBrakeTorqueRate(float rate) { }

	// RVA: 0x54EC884 Offset: 0x54EC884 VA: 0x54EC884 Slot: 45
	public float GetEngineTorqueRate() { }

	// RVA: 0x54EC890 Offset: 0x54EC890 VA: 0x54EC890 Slot: 46
	public float GetBrakeTorqueRate() { }

	// RVA: 0x54EC89C Offset: 0x54EC89C VA: 0x54EC89C Slot: 26
	public void SetDriverSpeedScale(float scale) { }

	// RVA: 0x54EC8A4 Offset: 0x54EC8A4 VA: 0x54EC8A4 Slot: 27
	public float GetDriverSpeedScale() { }

	// RVA: 0x54EC8AC Offset: 0x54EC8AC VA: 0x54EC8AC Slot: 28
	public void LockMaxSpeed(float speed) { }

	// RVA: 0x54EC8B4 Offset: 0x54EC8B4 VA: 0x54EC8B4 Slot: 29
	public void UnLockMaxSpeed() { }

	// RVA: 0x54EA4E4 Offset: 0x54EA4E4 VA: 0x54EA4E4
	private void Engine(float fixedDeltaTime) { }

	// RVA: 0x54EC9DC Offset: 0x54EC9DC VA: 0x54EC9DC
	private void ApplyMotorTorque(RCC_WheelCollider wc, float torque) { }

	// RVA: 0x54EC3F4 Offset: 0x54EC3F4 VA: 0x54EC3F4
	private void ESPCheck(float velocity, float steering) { }

	// RVA: 0x54E94AC Offset: 0x54E94AC VA: 0x54E94AC
	private void ApplyBrakeTorque(RCC_WheelCollider wc, float brake) { }

	// RVA: 0x54EB83C Offset: 0x54EB83C VA: 0x54EB83C
	private void ApplySteering(RCC_WheelCollider wc) { }

	// RVA: 0x54EADA4 Offset: 0x54EADA4 VA: 0x54EADA4
	private void Braking() { }

	// RVA: 0x54EC8C0 Offset: 0x54EC8C0 VA: 0x54EC8C0
	private float GetClimbAddEngineOrBrakeTorque() { }

	// RVA: 0x54EC6E0 Offset: 0x54EC6E0 VA: 0x54EC6E0
	private float GetCarForwardYAngle() { }

	// RVA: 0x54EC798 Offset: 0x54EC798 VA: 0x54EC798
	private float GetCarForwardZAngle() { }

	// RVA: 0x54EB044 Offset: 0x54EB044 VA: 0x54EB044
	private void AntiRollBars() { }

	// RVA: 0x54EB990 Offset: 0x54EB990 VA: 0x54EB990
	private void SteerHelper() { }

	// RVA: 0x54EC190 Offset: 0x54EC190 VA: 0x54EC190
	private void TractionHelper() { }

	// RVA: 0x54E9AB8 Offset: 0x54E9AB8 VA: 0x54E9AB8
	private void Clutch(float deltaTime) { }

	// RVA: 0x54E96BC Offset: 0x54E96BC VA: 0x54E96BC
	private void GearBox() { }

	[IteratorStateMachine]
	// RVA: 0x54ECEA0 Offset: 0x54ECEA0 VA: 0x54ECEA0
	internal IEnumerator ChangingGear(int gear) { }

	// RVA: 0x54EB7F8 Offset: 0x54EB7F8 VA: 0x54EB7F8
	private void RevLimiter() { }

	// RVA: 0x54E9C84 Offset: 0x54E9C84 VA: 0x54E9C84
	private void Turbo() { }

	// RVA: 0x54EB74C Offset: 0x54EB74C VA: 0x54EB74C
	private void DriftVariables() { }

	// RVA: 0x54E9C88 Offset: 0x54E9C88 VA: 0x54E9C88
	private void ResetCar(float deltaTime) { }

	// RVA: 0x54ECE30 Offset: 0x54ECE30 VA: 0x54ECE30
	private bool OverTorque() { }

	// RVA: 0x54E9170 Offset: 0x54E9170 VA: 0x54E9170
	public void TorqueCurve() { }

	// RVA: 0x54ECF4C Offset: 0x54ECF4C VA: 0x54ECF4C
	private void OnDisable() { }

	// RVA: 0x54ECF50 Offset: 0x54ECF50 VA: 0x54ECF50 Slot: 30
	public void UpdateVehicleSpeed(float rpm, float velocity) { }

	// RVA: 0x54ED054 Offset: 0x54ED054 VA: 0x54ED054 Slot: 31
	public void UpdateVehicleSteerAngle(float steerAngle) { }

	// RVA: 0x54ED0D0 Offset: 0x54ED0D0 VA: 0x54ED0D0 Slot: 38
	public int GetWheelType(GameObject go) { }

	// RVA: 0x54ED288 Offset: 0x54ED288 VA: 0x54ED288 Slot: 15
	public float CaculateVehicleRevs() { }

	// RVA: 0x54ED418 Offset: 0x54ED418 VA: 0x54ED418 Slot: 39
	public void StartBoost(float torque, float maxSpeed, float angle, bool ingoreVelocityChange = false) { }

	// RVA: 0x54E9374 Offset: 0x54E9374 VA: 0x54E9374 Slot: 40
	public void StopBoost() { }

	// RVA: 0x54ED528 Offset: 0x54ED528 VA: 0x54ED528 Slot: 20
	public void BindVehicleSkin(VehicleSkinInfoBase skin_info) { }

	// RVA: 0x54EE074 Offset: 0x54EE074 VA: 0x54EE074 Slot: 41
	public void SetJumpHeightRate(float rate) { }

	// RVA: 0x54EE078 Offset: 0x54EE078 VA: 0x54EE078 Slot: 47
	public void ForceStop() { }

	// RVA: 0x54EE0E8 Offset: 0x54EE0E8 VA: 0x54EE0E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum WheelType // TypeDefIndex: 604
{

	// Fields
	public int value__; // 0x0
	public const RCC_CarControllerV3.WheelType FWD = 0;
	public const RCC_CarControllerV3.WheelType RWD = 1;
	public const RCC_CarControllerV3.WheelType AWD = 2;
	public const RCC_CarControllerV3.WheelType BIASED = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum IndicatorsOn // TypeDefIndex: 605
{

	// Fields
	public int value__; // 0x0
	public const RCC_CarControllerV3.IndicatorsOn Off = 0;
	public const RCC_CarControllerV3.IndicatorsOn Right = 1;
	public const RCC_CarControllerV3.IndicatorsOn Left = 2;
	public const RCC_CarControllerV3.IndicatorsOn All = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ChangingGear>d__223 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 606
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RCC_CarControllerV3 <>4__this; // 0x20
	public int gear; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x54ECF20 Offset: 0x54ECF20 VA: 0x54ECF20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x54EE2F8 Offset: 0x54EE2F8 VA: 0x54EE2F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x54EE2FC Offset: 0x54EE2FC VA: 0x54EE2FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x54EE4BC Offset: 0x54EE4BC VA: 0x54EE4BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x54EE4C4 Offset: 0x54EE4C4 VA: 0x54EE4C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x54EE504 Offset: 0x54EE504 VA: 0x54EE504 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
