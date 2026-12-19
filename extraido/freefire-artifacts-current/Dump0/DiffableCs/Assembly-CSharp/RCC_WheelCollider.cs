// Dll : Assembly-CSharp.dll
// Namespace: 
public class RCC_WheelCollider : MonoBehaviour, WheelColliderInterface // TypeDefIndex: 613
{

	// Fields
	public RCC_CarControllerV3 carController; // 0x20
	public bool fixWheelOverlap; // 0x28
	private Rigidbody rigid; // 0x30
	private WheelCollider _wheelCollider; // 0x38
	private List<RCC_WheelCollider> allWheelColliders; // 0x40
	public Transform wheelModel; // 0x48
	[HideInInspector]
	public Vector3 WheelModelOffset; // 0x50
	private Transform WheelModelRotation; // 0x60
	private float wheelRotation; // 0x68
	private float camber; // 0x6C
	internal float steerAngle; // 0x70
	internal bool isGrounded; // 0x74
	public bool isGroundedShow; // 0x75
	internal float totalSlip; // 0x78
	internal float rpm; // 0x7C
	internal float wheelRPMToSpeed; // 0x80
	private float wheelSlipAmountSideways; // 0x84
	private float wheelSlipAmountForward; // 0x88
	private float orgSidewaysStiffness; // 0x8C
	private float orgForwardStiffness; // 0x90
	public WheelFrictionCurve forwardFrictionCurve; // 0x94
	public WheelFrictionCurve sidewaysFrictionCurve; // 0xA8
	internal float tractionHelpedSidewaysStiffness; // 0xBC
	private float minForwardStiffness; // 0xC0
	private float maxForwardStiffness; // 0xC4
	private float minSidewaysStiffness; // 0xC8
	private float maxSidewaysStiffness; // 0xCC
	public float ForwardSlip; // 0xD0
	public float SidewaySlip; // 0xD4
	public LayerMask ColliderMask; // 0xD8
	internal bool disableModelTransUpdate; // 0xDC
	private float m_ScaleY; // 0xE0
	public bool VehicleHighSpeedFrictionController; // 0xE4
	public float XFrictionSpeedStartMul; // 0xE8
	public float XFrictionSpeedMaxMul; // 0xEC
	public float XFrictionValueMinMul; // 0xF0
	private float mOrgRadius; // 0xF4
	public int raysNumber; // 0xF8
	public float rayStartAngle; // 0xFC
	public float raysMaxAngle; // 0x100
	public float wheelWidth; // 0x104
	public float wheelColliderMaxScale; // 0x108
	private bool m_HasFixedUpdate; // 0x10C
	public bool doWheelAlign; // 0x10D

	// Properties
	public WheelCollider wheelCollider { get; set; }
	public bool IsGrounded { get; }
	public float motorTorque { get; set; }
	public float brakeTorque { get; set; }

	// Methods

	// RVA: 0x54ECD48 Offset: 0x54ECD48 VA: 0x54ECD48
	public WheelCollider get_wheelCollider() { }

	// RVA: 0x54EEF4C Offset: 0x54EEF4C VA: 0x54EEF4C
	public void set_wheelCollider(WheelCollider value) { }

	// RVA: 0x54EEF54 Offset: 0x54EEF54 VA: 0x54EEF54 Slot: 5
	public bool get_IsGrounded() { }

	// RVA: 0x54EEF5C Offset: 0x54EEF5C VA: 0x54EEF5C
	public void set_motorTorque(float value) { }

	// RVA: 0x54EF038 Offset: 0x54EF038 VA: 0x54EF038
	public float get_motorTorque() { }

	// RVA: 0x54EF104 Offset: 0x54EF104 VA: 0x54EF104
	public void set_brakeTorque(float value) { }

	// RVA: 0x54EF1E0 Offset: 0x54EF1E0 VA: 0x54EF1E0
	public float get_brakeTorque() { }

	// RVA: 0x54EF2AC Offset: 0x54EF2AC VA: 0x54EF2AC
	private void Awake() { }

	// RVA: 0x54EF5AC Offset: 0x54EF5AC VA: 0x54EF5AC
	private void Start() { }

	// RVA: 0x54EF640 Offset: 0x54EF640 VA: 0x54EF640
	private void Update() { }

	// RVA: 0x54EFFD4 Offset: 0x54EFFD4 VA: 0x54EFFD4
	private void FixedUpdate() { }

	// RVA: 0x54F033C Offset: 0x54F033C VA: 0x54F033C Slot: 6
	public WheelHit UpdateGrounded() { }

	// RVA: 0x54F0018 Offset: 0x54F0018 VA: 0x54F0018
	public void UpdateWheelCollider() { }

	// RVA: 0x54F0530 Offset: 0x54F0530 VA: 0x54F0530
	private void FixWheelOverlap() { }

	// RVA: 0x54F0D04 Offset: 0x54F0D04 VA: 0x54F0D04
	private WheelFrictionCurve SetFrictionCurves(WheelFrictionCurve curve, float extremumSlip, float extremumValue, float asymptoteSlip, float asymptoteValue) { }

	// RVA: 0x54EF8B8 Offset: 0x54EF8B8 VA: 0x54EF8B8
	public void WheelAlign() { }

	// RVA: 0x54EFE90 Offset: 0x54EFE90 VA: 0x54EFE90
	public void WheelCamber() { }

	// RVA: 0x54F03AC Offset: 0x54F03AC VA: 0x54F03AC
	private void Frictions(bool contacted, float forwardSlip) { }

	// RVA: 0x54F0DA0 Offset: 0x54F0DA0 VA: 0x54F0DA0
	private void Drift(float forwardSlip) { }

	// RVA: 0x54F1064 Offset: 0x54F1064 VA: 0x54F1064
	private bool isSkidding() { }

	// RVA: 0x54E8AC0 Offset: 0x54E8AC0 VA: 0x54E8AC0
	public void EnableWheelCollider(bool e) { }

	// RVA: 0x54EDBCC Offset: 0x54EDBCC VA: 0x54EDBCC Slot: 4
	public void AttachWheelModel(Transform model) { }

	// RVA: 0x54F110C Offset: 0x54F110C VA: 0x54F110C Slot: 7
	public void ClearTorque() { }

	// RVA: 0x54F1138 Offset: 0x54F1138 VA: 0x54F1138
	public void .ctor() { }
}
