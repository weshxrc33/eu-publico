// Dll : Assembly-CSharp.dll
// Namespace: 
public class RMCRealisticMotorcycleController : MonoBehaviour, VehicleControllerInterface // TypeDefIndex: 616
{

	// Fields
	protected bool engineRunning; // 0x20
	public bool TryResetCar; // 0x21
	private float resetTime; // 0x24
	protected Rigidbody rigid; // 0x28
	public MotorcycleWheelController FrontWheelCollider; // 0x30
	public MotorcycleWheelController RearWheelCollider; // 0x38
	public Transform Fender; // 0x40
	public Transform SteeringHandlebar; // 0x48
	public Transform FenderContainer; // 0x50
	public Transform SteeringHandlebarContainer; // 0x58
	public Transform COM; // 0x60
	public Transform SkinContainer; // 0x68
	protected bool m_ReachSpeedAndTurnMax; // 0x70
	protected List<WheelColliderInterface> m_WheelColliders; // 0x78
	protected Transform FrontWheelColliderTrans; // 0x80
	protected Transform RearWheelColliderTrans; // 0x88
	public bool changingGear; // 0x90
	public float gearShiftRate; // 0x94
	public float[] gearSpeed; // 0x98
	public int currentGear; // 0xA0
	public int totalGears; // 0xA4
	public Transform chassis; // 0xA8
	public float chassisVerticalLean; // 0xB0
	public float chassisHorizontalLean; // 0xB4
	protected float horizontalLean; // 0xB8
	protected float verticalLean; // 0xBC
	public float MaxVerticalLean; // 0xC0
	public float MaxHorizontalLean; // 0xC4
	public float ChassisLenLerpFactor; // 0xC8
	public AnimationCurve[] engineTorqueCurve; // 0xD0
	public float EngineTorque; // 0xD8
	public float MaxEngineRPM; // 0xDC
	public float MinEngineRPM; // 0xE0
	public float m_SteerAngle; // 0xE4
	public int SpeedSteerAudio; // 0xE8
	public string SpeedSteerAudioResID; // 0xF0
	public float ClimbAdditionMinTorque; // 0xF8
	public float ClimbAdditionMaxTorque; // 0xFC
	public float ClimbForwardYMinDegree; // 0x100
	public float ClimbForwardYMaxDegree; // 0x104
	public float ClimbUpAddEngineScale; // 0x108
	public float ReverseClimbUpAddEngineScale; // 0x10C
	public float StopDownHillAddBrakeScale; // 0x110
	public float StopGoDownAddBrakeScale; // 0x114
	public float CurAddTorqueShow; // 0x118
	public float FlyAgainstGravityAcceleration; // 0x11C
	public float FlyAgainstGravityFrontRatio; // 0x120
	public float FlyAgainstGravityRearRatio; // 0x124
	public bool IsAWD; // 0x128
	public float FastStopSpeed; // 0x12C
	public float FastStopBrake; // 0x130
	private bool m_isBoosting; // 0x134
	private float m_maxSpeedBackup; // 0x138
	private float m_engineTorqueBackup; // 0x13C
	private float m_highSpeedSteerAngleBackup; // 0x140
	private float m_EPSILON; // 0x144
	[HideInInspector]
	protected float Speed; // 0x148
	public float highSpeedSteerAngle; // 0x14C
	public float highSpeedSteerAngleAtSpeed; // 0x150
	public float maxSpeed; // 0x154
	public float Brake; // 0x158
	protected float EngineRPM; // 0x15C
	protected float motorInput; // 0x160
	protected float defsteerAngle; // 0x164
	protected float RotationValue1; // 0x168
	protected float RotationValue2; // 0x16C
	public float EngineRPMShow; // 0x170
	private bool mModelVisible; // 0x174
	public bool UpdateWheelTransforms; // 0x175
	public float IdleBrakeInput; // 0x178
	[HideInInspector]
	public bool brakingNow; // 0x17C
	[HideInInspector]
	protected float steerInput; // 0x180
	[HideInInspector]
	public bool crashed; // 0x184
	protected bool reversing; // 0x185
	protected float mSpeedScale; // 0x188
	protected float mDriverSpeedScale; // 0x18C
	public LayerMask ColliderMask; // 0x190
	public float ReverseMaxSpeed; // 0x194
	public float ReverseTorqueScale; // 0x198
	protected TssSdtFloat mHighSpeedSteerAngleRate; // 0x1A0
	protected TssSdtFloat mEngineTorqueRate; // 0x1A8
	protected TssSdtFloat mBrakeTorqueRate; // 0x1B0
	private bool m_IsInWater; // 0x1B8
	protected float m_GearFactor; // 0x1BC
	public bool Enable3PSimulate; // 0x1C0
	protected float m_LockSpeed; // 0x1C4
	public float CurrentSteerAngle; // 0x1C8
	public Vector3 SteerAxis; // 0x1CC

	// Properties
	public Transform VehicleCOM { get; }
	public bool ReachSpeedAndTurnMax { get; }
	public virtual List<WheelColliderInterface> WheelColliders { get; }
	private int _totalGears { get; }
	public float SteerAngle { get; }
	public float Velocity { get; }
	public float CurEngineRPM { get; }
	public bool ModelVisible { get; set; }
	public float GasInput { get; }
	public float BrakeInput { get; }
	public float SteerInput { get; }
	public int Direction { get; }
	public virtual bool IsGrounded { get; }
	public bool IsInWater { get; set; }
	public VehicleControllerInfo ControllerInfo { get; }
	protected virtual Transform VehicleTransform { get; }

	// Methods

	// RVA: 0x54F1F7C Offset: 0x54F1F7C VA: 0x54F1F7C Slot: 18
	public Transform get_VehicleCOM() { }

	// RVA: 0x54F1F84 Offset: 0x54F1F84 VA: 0x54F1F84 Slot: 6
	public bool get_ReachSpeedAndTurnMax() { }

	// RVA: 0x54F1F8C Offset: 0x54F1F8C VA: 0x54F1F8C Slot: 48
	public virtual List<WheelColliderInterface> get_WheelColliders() { }

	// RVA: 0x54F2174 Offset: 0x54F2174 VA: 0x54F2174
	private int get__totalGears() { }

	// RVA: 0x54F2180 Offset: 0x54F2180 VA: 0x54F2180 Slot: 7
	public float get_SteerAngle() { }

	// RVA: 0x54F2188 Offset: 0x54F2188 VA: 0x54F2188 Slot: 8
	public float get_Velocity() { }

	// RVA: 0x54F2190 Offset: 0x54F2190 VA: 0x54F2190 Slot: 14
	public float get_CurEngineRPM() { }

	// RVA: 0x54F21AC Offset: 0x54F21AC VA: 0x54F21AC Slot: 4
	public void set_ModelVisible(bool value) { }

	// RVA: 0x54F21B4 Offset: 0x54F21B4 VA: 0x54F21B4 Slot: 5
	public bool get_ModelVisible() { }

	// RVA: 0x54F21BC Offset: 0x54F21BC VA: 0x54F21BC Slot: 9
	public float get_GasInput() { }

	// RVA: 0x54F21DC Offset: 0x54F21DC VA: 0x54F21DC Slot: 10
	public float get_BrakeInput() { }

	// RVA: 0x54F2204 Offset: 0x54F2204 VA: 0x54F2204 Slot: 11
	public float get_SteerInput() { }

	// RVA: 0x54F220C Offset: 0x54F220C VA: 0x54F220C Slot: 12
	public int get_Direction() { }

	// RVA: 0x54F2220 Offset: 0x54F2220 VA: 0x54F2220 Slot: 49
	public virtual bool get_IsGrounded() { }

	// RVA: 0x54F23E8 Offset: 0x54F23E8 VA: 0x54F23E8 Slot: 16
	public bool get_IsInWater() { }

	// RVA: 0x54F23F0 Offset: 0x54F23F0 VA: 0x54F23F0 Slot: 17
	public void set_IsInWater(bool value) { }

	// RVA: 0x54F23F8 Offset: 0x54F23F8 VA: 0x54F23F8 Slot: 19
	public VehicleControllerInfo get_ControllerInfo() { }

	// RVA: 0x54F249C Offset: 0x54F249C VA: 0x54F249C Slot: 21
	public void SetControllerInfo(VehicleControllerInfo i) { }

	// RVA: 0x54F24EC Offset: 0x54F24EC VA: 0x54F24EC Slot: 50
	protected virtual void Start() { }

	// RVA: 0x54F2524 Offset: 0x54F2524 VA: 0x54F2524 Slot: 51
	protected virtual void InitInNeed() { }

	// RVA: 0x54F2928 Offset: 0x54F2928 VA: 0x54F2928
	public AudioSource CreateAudioSource(string audioName, float minDistance, float volume, AudioClip audioClip, bool loop, bool playNow, bool destroyAfterFinished) { }

	// RVA: 0x54F2520 Offset: 0x54F2520 VA: 0x54F2520
	public void SoundsInitialize() { }

	// RVA: 0x54F2BC8 Offset: 0x54F2BC8 VA: 0x54F2BC8 Slot: 52
	public virtual void VehicleLazyFixedUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x54F2E2C Offset: 0x54F2E2C VA: 0x54F2E2C Slot: 53
	public virtual void FlyCarAgainstGravity() { }

	// RVA: 0x54F3250 Offset: 0x54F3250 VA: 0x54F3250 Slot: 23
	public void SetMaxSpeedScale(float scale) { }

	// RVA: 0x54F3258 Offset: 0x54F3258 VA: 0x54F3258 Slot: 42
	public void SetHightSpeedSteerAngleRate(float rate) { }

	// RVA: 0x54F3288 Offset: 0x54F3288 VA: 0x54F3288 Slot: 43
	public void SetEngineTorqueRate(float rate) { }

	// RVA: 0x54F32B8 Offset: 0x54F32B8 VA: 0x54F32B8 Slot: 44
	public void SetBrakeTorqueRate(float rate) { }

	// RVA: 0x54F32E8 Offset: 0x54F32E8 VA: 0x54F32E8 Slot: 26
	public void SetDriverSpeedScale(float scale) { }

	// RVA: 0x54F32F0 Offset: 0x54F32F0 VA: 0x54F32F0 Slot: 45
	public float GetEngineTorqueRate() { }

	// RVA: 0x54F32FC Offset: 0x54F32FC VA: 0x54F32FC Slot: 46
	public float GetBrakeTorqueRate() { }

	// RVA: 0x54F3308 Offset: 0x54F3308 VA: 0x54F3308 Slot: 27
	public float GetDriverSpeedScale() { }

	// RVA: 0x54F3310 Offset: 0x54F3310 VA: 0x54F3310 Slot: 28
	public void LockMaxSpeed(float speed) { }

	// RVA: 0x54F3318 Offset: 0x54F3318 VA: 0x54F3318 Slot: 29
	public void UnLockMaxSpeed() { }

	// RVA: 0x54F3324 Offset: 0x54F3324 VA: 0x54F3324 Slot: 24
	public float GetCurrentMaxSpeed() { }

	// RVA: 0x54F333C Offset: 0x54F333C VA: 0x54F333C Slot: 25
	public float GetCurrentMaxHighYSpeed() { }

	// RVA: 0x54F3354 Offset: 0x54F3354 VA: 0x54F3354 Slot: 33
	public void VehicleLasyUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x54F33E4 Offset: 0x54F33E4 VA: 0x54F33E4
	private void ResetCar(float deltaTime) { }

	// RVA: 0x54F36FC Offset: 0x54F36FC VA: 0x54F36FC Slot: 54
	protected virtual void InputHandle() { }

	// RVA: 0x54F3A24 Offset: 0x54F3A24 VA: 0x54F3A24 Slot: 30
	public void UpdateVehicleSpeed(float rpm, float velocity) { }

	// RVA: 0x54F3B80 Offset: 0x54F3B80 VA: 0x54F3B80 Slot: 31
	public void UpdateVehicleSteerAngle(float steerAngle) { }

	// RVA: 0x54F3C00 Offset: 0x54F3C00 VA: 0x54F3C00 Slot: 55
	public virtual void VehicleUpdateInput(bool gas, bool brake, Vector3 steer) { }

	// RVA: 0x54F3CC4 Offset: 0x54F3CC4 VA: 0x54F3CC4 Slot: 56
	public virtual void VehicleUpdateInput(float gas, float brake, Vector3 steer) { }

	// RVA: 0x54F3D68 Offset: 0x54F3D68 VA: 0x54F3D68 Slot: 57
	protected virtual void Engine() { }

	// RVA: 0x54F3F1C Offset: 0x54F3F1C VA: 0x54F3F1C Slot: 58
	protected virtual void ApplyMotorTorque() { }

	// RVA: 0x54F466C Offset: 0x54F466C VA: 0x54F466C Slot: 59
	public virtual void Braking() { }

	// RVA: 0x54F49BC Offset: 0x54F49BC VA: 0x54F49BC Slot: 60
	protected virtual void WheelAlign() { }

	// RVA: 0x54F5414 Offset: 0x54F5414 VA: 0x54F5414 Slot: 61
	protected virtual void RotateHandlebarFenders() { }

	// RVA: 0x54F2C98 Offset: 0x54F2C98 VA: 0x54F2C98
	public void ShiftGears() { }

	[IteratorStateMachine]
	// RVA: 0x54F584C Offset: 0x54F584C VA: 0x54F584C
	private IEnumerator ChangingGear(int gear) { }

	// RVA: 0x54F58D4 Offset: 0x54F58D4 VA: 0x54F58D4 Slot: 62
	protected virtual void Lean() { }

	// RVA: 0x54F2E28 Offset: 0x54F2E28 VA: 0x54F2E28
	public void SkidAudio() { }

	// RVA: 0x54F5C58 Offset: 0x54F5C58 VA: 0x54F5C58
	private void OnCollisionEnter(Collision collision) { }

	// RVA: 0x54F5C5C Offset: 0x54F5C5C VA: 0x54F5C5C Slot: 63
	public virtual void SetVehicleEnable(bool isEnable, bool switchController = false) { }

	// RVA: 0x54F5DF8 Offset: 0x54F5DF8 VA: 0x54F5DF8 Slot: 64
	public virtual void KillEngine() { }

	// RVA: 0x54F5E60 Offset: 0x54F5E60 VA: 0x54F5E60 Slot: 65
	public virtual void StartEngine() { }

	// RVA: 0x54F5EAC Offset: 0x54F5EAC VA: 0x54F5EAC Slot: 66
	public virtual int GetWheelType(GameObject go) { }

	// RVA: 0x54F3B18 Offset: 0x54F3B18 VA: 0x54F3B18
	private int GetGearBySpeed(float velocity) { }

	// RVA: 0x54F5FA4 Offset: 0x54F5FA4 VA: 0x54F5FA4 Slot: 15
	public float CaculateVehicleRevs() { }

	// RVA: 0x54F60B0 Offset: 0x54F60B0 VA: 0x54F60B0 Slot: 39
	public void StartBoost(float torque, float maxSpeed, float angle, bool ingoreVelocityChange = false) { }

	// RVA: 0x54F5E34 Offset: 0x54F5E34 VA: 0x54F5E34 Slot: 40
	public void StopBoost() { }

	// RVA: 0x54F61C8 Offset: 0x54F61C8 VA: 0x54F61C8 Slot: 67
	public virtual void BindVehicleSkin(VehicleSkinInfoBase skin_info) { }

	// RVA: 0x54F68E8 Offset: 0x54F68E8 VA: 0x54F68E8 Slot: 41
	public void SetJumpHeightRate(float rate) { }

	// RVA: 0x54F68EC Offset: 0x54F68EC VA: 0x54F68EC Slot: 47
	public void ForceStop() { }

	// RVA: 0x54F453C Offset: 0x54F453C VA: 0x54F453C
	protected float GetClimbAddEngineOrBrakeTorque() { }

	// RVA: 0x54F3180 Offset: 0x54F3180 VA: 0x54F3180
	protected float GetCarForwardYAngle() { }

	// RVA: 0x54F6958 Offset: 0x54F6958 VA: 0x54F6958 Slot: 68
	protected virtual Transform get_VehicleTransform() { }

	// RVA: 0x54F6960 Offset: 0x54F6960 VA: 0x54F6960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ChangingGear>d__152 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 615
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RMCRealisticMotorcycleController <>4__this; // 0x20
	public int gear; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x62A50AC Offset: 0x62A50AC VA: 0x62A50AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x62A50D8 Offset: 0x62A50D8 VA: 0x62A50D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x62A50DC Offset: 0x62A50DC VA: 0x62A50DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x62A51B8 Offset: 0x62A51B8 VA: 0x62A51B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x62A51C0 Offset: 0x62A51C0 VA: 0x62A51C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x62A5200 Offset: 0x62A5200 VA: 0x62A5200 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
