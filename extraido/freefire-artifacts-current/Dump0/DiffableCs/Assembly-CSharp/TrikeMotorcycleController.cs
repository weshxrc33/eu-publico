// Dll : Assembly-CSharp.dll
// Namespace: 
public class TrikeMotorcycleController : RMCRealisticMotorcycleController // TypeDefIndex: 429
{

	// Fields
	public MotorcycleWheelController SideWheelCollider; // 0x1D8
	protected float RotationValue3; // 0x1E0
	protected Transform SideWheelColliderTrans; // 0x1E8
	public float SideWheelLeanThreshold; // 0x1F0
	private float m_ChassisBaseHeight; // 0x1F4
	private float m_RearWheersDistance; // 0x1F8
	public float LeanPosAdjustFactor; // 0x1FC
	public float antiRollRearHorizontal; // 0x200
	public bool RotateSteeringHandlerAlongGlobalY; // 0x204
	private const float EngineRpmMul = 0.18849556;

	// Properties
	public override bool IsGrounded { get; }
	public override List<WheelColliderInterface> WheelColliders { get; }

	// Methods

	// RVA: 0x352F2C8 Offset: 0x352F2C8 VA: 0x352F2C8 Slot: 49
	public override bool get_IsGrounded() { }

	// RVA: 0x352F53C Offset: 0x352F53C VA: 0x352F53C Slot: 48
	public override List<WheelColliderInterface> get_WheelColliders() { }

	// RVA: 0x352F79C Offset: 0x352F79C VA: 0x352F79C Slot: 66
	public override int GetWheelType(GameObject go) { }

	// RVA: 0x352F8F4 Offset: 0x352F8F4 VA: 0x352F8F4 Slot: 50
	protected override void Start() { }

	// RVA: 0x352FAC8 Offset: 0x352FAC8 VA: 0x352FAC8 Slot: 52
	public override void VehicleLazyFixedUpdate(float gameTime, float deltaTime) { }

	// RVA: 0x352FD70 Offset: 0x352FD70 VA: 0x352FD70 Slot: 53
	public override void FlyCarAgainstGravity() { }

	// RVA: 0x3530078 Offset: 0x3530078 VA: 0x3530078 Slot: 54
	protected override void InputHandle() { }

	// RVA: 0x35301BC Offset: 0x35301BC VA: 0x35301BC Slot: 57
	protected override void Engine() { }

	// RVA: 0x3530370 Offset: 0x3530370 VA: 0x3530370 Slot: 58
	protected override void ApplyMotorTorque() { }

	// RVA: 0x353064C Offset: 0x353064C VA: 0x353064C
	private void ApplyMotorTorque(WheelCollider wheel, float torque) { }

	// RVA: 0x3530668 Offset: 0x3530668 VA: 0x3530668 Slot: 59
	public override void Braking() { }

	// RVA: 0x3530904 Offset: 0x3530904 VA: 0x3530904 Slot: 60
	protected override void WheelAlign() { }

	// RVA: 0x3530944 Offset: 0x3530944 VA: 0x3530944
	private void WheelAlign(WheelCollider wheelCol, Transform wheelColTrans, Transform wheelTrans, ref float rot) { }

	// RVA: 0x3530D58 Offset: 0x3530D58 VA: 0x3530D58 Slot: 61
	protected override void RotateHandlebarFenders() { }

	// RVA: 0x3530FA8 Offset: 0x3530FA8 VA: 0x3530FA8 Slot: 62
	protected override void Lean() { }

	// RVA: 0x352FB14 Offset: 0x352FB14 VA: 0x352FB14
	private void AntiRollBars() { }

	// RVA: 0x3531070 Offset: 0x3531070 VA: 0x3531070 Slot: 63
	public override void SetVehicleEnable(bool isEnable, bool switchController = false) { }

	// RVA: 0x35310D0 Offset: 0x35310D0 VA: 0x35310D0
	public void .ctor() { }
}
