// Dll : Assembly-CSharp.dll
// Namespace: 
public class MotorcycleWheelController : MonoBehaviour, WheelColliderInterface // TypeDefIndex: 614
{

	// Fields
	public RMCRealisticMotorcycleController m_Controller; // 0x20
	public WheelCollider m_WheelCollider; // 0x28
	public Transform m_WheelTransform; // 0x30
	public bool isGrounded; // 0x38
	private float rot; // 0x3C
	public bool VehicleHighSpeedFrictionController; // 0x40
	public float XFrictionSpeedStartMul; // 0x44
	public float XFrictionSpeedMaxMul; // 0x48
	public float XFrictionValueMinMul; // 0x4C
	private WheelFrictionCurve sidewaysFrictionCurve; // 0x50
	private float orgSidewaysStiffness; // 0x64

	// Properties
	public bool IsGrounded { get; }

	// Methods

	// RVA: 0x54F1254 Offset: 0x54F1254 VA: 0x54F1254 Slot: 5
	public bool get_IsGrounded() { }

	// RVA: 0x54F125C Offset: 0x54F125C VA: 0x54F125C
	private void Awake() { }

	// RVA: 0x54F1348 Offset: 0x54F1348 VA: 0x54F1348 Slot: 4
	public void AttachWheelModel(Transform model) { }

	// RVA: 0x54F14C4 Offset: 0x54F14C4 VA: 0x54F14C4
	public void EnableWheelCollider(bool e) { }

	// RVA: 0x54F1584 Offset: 0x54F1584 VA: 0x54F1584
	private void Update() { }

	// RVA: 0x54F1C24 Offset: 0x54F1C24 VA: 0x54F1C24
	private void FixedUpdate() { }

	// RVA: 0x54F1D2C Offset: 0x54F1D2C VA: 0x54F1D2C
	public void UpdateWheelCollider() { }

	// RVA: 0x54F1E10 Offset: 0x54F1E10 VA: 0x54F1E10 Slot: 6
	public WheelHit UpdateGrounded() { }

	// RVA: 0x54F1E7C Offset: 0x54F1E7C VA: 0x54F1E7C Slot: 7
	public void ClearTorque() { }

	// RVA: 0x54F1F4C Offset: 0x54F1F4C VA: 0x54F1F4C
	public void .ctor() { }
}
