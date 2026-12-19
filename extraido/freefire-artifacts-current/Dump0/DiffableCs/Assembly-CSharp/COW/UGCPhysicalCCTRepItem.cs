// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPhysicalCCTRepItem // TypeDefIndex: 14070
{

	// Fields
	public const int PROP_ID_USEPHYSICALCCT = -359000;
	public const int PROP_ID_SLOPELIMIT = -359001;
	public const int PROP_ID_STEPOFFSET = -359002;
	public const int PROP_ID_SKINWIDTH = -359003;
	public const int PROP_ID_MINMOVEDISTANCE = -359004;
	public const int PROP_ID_CENTEROFFSET = -359005;
	public const int PROP_ID_RADIUS = -359006;
	public const int PROP_ID_HEIGHT = -359007;
	public const int PROP_ID_VELOCITY = -359008;
	public const int PROP_ID_MAXSPEED = -359009;
	public const int PROP_ID_GRAVITY = -359010;
	public const int PROP_ID_MASS = -359011;
	public const int PROP_ID_ISSLIDING = -359012;
	public const int PROP_ID_ISTOPCOLLIDING = -359013;
	public const int PROP_ID_ISSIDECOLLIDING = -359014;
	public const int PROP_ID_ISBOTTOMCOLLIDING = -359015;
	public const int PROP_ID_ISSERVERDRIVEN = -359016;
	public const int PROP_ID_USECUSTOMPUSHFORCE = -359017;
	public const int PROP_ID_CUSTOMPUSHFORCE = -359018;
	public const int PROP_ID_ISGROUNDED = -359019;
	public const int PROP_ID_PHYSICALLAYER = -359020;
	public const int PROP_ID_ENABLEROTATEWITHGRAVITY = -359021;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnUsePhysicalCCTChangeEvent; // 0x18
	public Action<float> OnSlopeLimitChangeEvent; // 0x20
	public Action<float> OnStepOffsetChangeEvent; // 0x28
	public Action<float> OnSkinWidthChangeEvent; // 0x30
	public Action<float> OnMinMoveDistanceChangeEvent; // 0x38
	public Action<Vector3> OnCenterOffsetChangeEvent; // 0x40
	public Action<float> OnRadiusChangeEvent; // 0x48
	public Action<float> OnHeightChangeEvent; // 0x50
	public Action<Vector3> OnVelocityChangeEvent; // 0x58
	public Action<float> OnMaxSpeedChangeEvent; // 0x60
	public Action<Vector3> OnGravityChangeEvent; // 0x68
	public Action<float> OnMassChangeEvent; // 0x70
	public Action<bool> OnIsSlidingChangeEvent; // 0x78
	public Action<bool> OnIsTopCollidingChangeEvent; // 0x80
	public Action<bool> OnIsSideCollidingChangeEvent; // 0x88
	public Action<bool> OnIsBottomCollidingChangeEvent; // 0x90
	public Action<bool> OnIsServerDrivenChangeEvent; // 0x98
	public Action<bool> OnUseCustomPushForceChangeEvent; // 0xA0
	public Action<float> OnCustomPushForceChangeEvent; // 0xA8
	public Action<bool> OnIsGroundedChangeEvent; // 0xB0
	public Action<int> OnPhysicalLayerChangeEvent; // 0xB8
	public Action<bool> OnEnableRotateWithGravityChangeEvent; // 0xC0
	[CompilerGenerated]
	private bool <UsePhysicalCCT>k__BackingField; // 0xC8
	[CompilerGenerated]
	private float <SlopeLimit>k__BackingField; // 0xCC
	[CompilerGenerated]
	private float <StepOffset>k__BackingField; // 0xD0
	[CompilerGenerated]
	private float <SkinWidth>k__BackingField; // 0xD4
	[CompilerGenerated]
	private float <MinMoveDistance>k__BackingField; // 0xD8
	[CompilerGenerated]
	private Vector3 <CenterOffset>k__BackingField; // 0xDC
	[CompilerGenerated]
	private float <Radius>k__BackingField; // 0xE8
	[CompilerGenerated]
	private float <Height>k__BackingField; // 0xEC
	[CompilerGenerated]
	private Vector3 <Velocity>k__BackingField; // 0xF0
	[CompilerGenerated]
	private float <MaxSpeed>k__BackingField; // 0xFC
	[CompilerGenerated]
	private Vector3 <Gravity>k__BackingField; // 0x100
	[CompilerGenerated]
	private float <Mass>k__BackingField; // 0x10C
	[CompilerGenerated]
	private bool <IsSliding>k__BackingField; // 0x110
	[CompilerGenerated]
	private bool <IsTopColliding>k__BackingField; // 0x111
	[CompilerGenerated]
	private bool <IsSideColliding>k__BackingField; // 0x112
	[CompilerGenerated]
	private bool <IsBottomColliding>k__BackingField; // 0x113
	[CompilerGenerated]
	private bool <IsServerDriven>k__BackingField; // 0x114
	[CompilerGenerated]
	private bool <UseCustomPushForce>k__BackingField; // 0x115
	[CompilerGenerated]
	private float <CustomPushForce>k__BackingField; // 0x118
	[CompilerGenerated]
	private bool <IsGrounded>k__BackingField; // 0x11C
	[CompilerGenerated]
	private int <PhysicalLayer>k__BackingField; // 0x120
	[CompilerGenerated]
	private bool <EnableRotateWithGravity>k__BackingField; // 0x124
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x128

	// Properties
	public bool UsePhysicalCCT { get; set; }
	public float SlopeLimit { get; set; }
	public float StepOffset { get; set; }
	public float SkinWidth { get; set; }
	public float MinMoveDistance { get; set; }
	public Vector3 CenterOffset { get; set; }
	public float Radius { get; set; }
	public float Height { get; set; }
	public Vector3 Velocity { get; set; }
	public float MaxSpeed { get; set; }
	public Vector3 Gravity { get; set; }
	public float Mass { get; set; }
	public bool IsSliding { get; set; }
	public bool IsTopColliding { get; set; }
	public bool IsSideColliding { get; set; }
	public bool IsBottomColliding { get; set; }
	public bool IsServerDriven { get; set; }
	public bool UseCustomPushForce { get; set; }
	public float CustomPushForce { get; set; }
	public bool IsGrounded { get; set; }
	public int PhysicalLayer { get; set; }
	public bool EnableRotateWithGravity { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7779A7C Offset: 0x7779A7C VA: 0x7779A7C
	public bool get_UsePhysicalCCT() { }

	[CompilerGenerated]
	// RVA: 0x7779A84 Offset: 0x7779A84 VA: 0x7779A84
	private void set_UsePhysicalCCT(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779A8C Offset: 0x7779A8C VA: 0x7779A8C
	public float get_SlopeLimit() { }

	[CompilerGenerated]
	// RVA: 0x7779A94 Offset: 0x7779A94 VA: 0x7779A94
	private void set_SlopeLimit(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779A9C Offset: 0x7779A9C VA: 0x7779A9C
	public float get_StepOffset() { }

	[CompilerGenerated]
	// RVA: 0x7779AA4 Offset: 0x7779AA4 VA: 0x7779AA4
	private void set_StepOffset(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779AAC Offset: 0x7779AAC VA: 0x7779AAC
	public float get_SkinWidth() { }

	[CompilerGenerated]
	// RVA: 0x7779AB4 Offset: 0x7779AB4 VA: 0x7779AB4
	private void set_SkinWidth(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779ABC Offset: 0x7779ABC VA: 0x7779ABC
	public float get_MinMoveDistance() { }

	[CompilerGenerated]
	// RVA: 0x7779AC4 Offset: 0x7779AC4 VA: 0x7779AC4
	private void set_MinMoveDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779ACC Offset: 0x7779ACC VA: 0x7779ACC
	public Vector3 get_CenterOffset() { }

	[CompilerGenerated]
	// RVA: 0x7779AD8 Offset: 0x7779AD8 VA: 0x7779AD8
	private void set_CenterOffset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7779AE4 Offset: 0x7779AE4 VA: 0x7779AE4
	public float get_Radius() { }

	[CompilerGenerated]
	// RVA: 0x7779AEC Offset: 0x7779AEC VA: 0x7779AEC
	private void set_Radius(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779AF4 Offset: 0x7779AF4 VA: 0x7779AF4
	public float get_Height() { }

	[CompilerGenerated]
	// RVA: 0x7779AFC Offset: 0x7779AFC VA: 0x7779AFC
	private void set_Height(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779B04 Offset: 0x7779B04 VA: 0x7779B04
	public Vector3 get_Velocity() { }

	[CompilerGenerated]
	// RVA: 0x7779B10 Offset: 0x7779B10 VA: 0x7779B10
	private void set_Velocity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7779B1C Offset: 0x7779B1C VA: 0x7779B1C
	public float get_MaxSpeed() { }

	[CompilerGenerated]
	// RVA: 0x7779B24 Offset: 0x7779B24 VA: 0x7779B24
	private void set_MaxSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779B2C Offset: 0x7779B2C VA: 0x7779B2C
	public Vector3 get_Gravity() { }

	[CompilerGenerated]
	// RVA: 0x7779B3C Offset: 0x7779B3C VA: 0x7779B3C
	private void set_Gravity(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x7779B4C Offset: 0x7779B4C VA: 0x7779B4C
	public float get_Mass() { }

	[CompilerGenerated]
	// RVA: 0x7779B54 Offset: 0x7779B54 VA: 0x7779B54
	private void set_Mass(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779B5C Offset: 0x7779B5C VA: 0x7779B5C
	public bool get_IsSliding() { }

	[CompilerGenerated]
	// RVA: 0x7779B64 Offset: 0x7779B64 VA: 0x7779B64
	private void set_IsSliding(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779B6C Offset: 0x7779B6C VA: 0x7779B6C
	public bool get_IsTopColliding() { }

	[CompilerGenerated]
	// RVA: 0x7779B74 Offset: 0x7779B74 VA: 0x7779B74
	private void set_IsTopColliding(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779B7C Offset: 0x7779B7C VA: 0x7779B7C
	public bool get_IsSideColliding() { }

	[CompilerGenerated]
	// RVA: 0x7779B84 Offset: 0x7779B84 VA: 0x7779B84
	private void set_IsSideColliding(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779B8C Offset: 0x7779B8C VA: 0x7779B8C
	public bool get_IsBottomColliding() { }

	[CompilerGenerated]
	// RVA: 0x7779B94 Offset: 0x7779B94 VA: 0x7779B94
	private void set_IsBottomColliding(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779B9C Offset: 0x7779B9C VA: 0x7779B9C
	public bool get_IsServerDriven() { }

	[CompilerGenerated]
	// RVA: 0x7779BA4 Offset: 0x7779BA4 VA: 0x7779BA4
	private void set_IsServerDriven(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779BAC Offset: 0x7779BAC VA: 0x7779BAC
	public bool get_UseCustomPushForce() { }

	[CompilerGenerated]
	// RVA: 0x7779BB4 Offset: 0x7779BB4 VA: 0x7779BB4
	private void set_UseCustomPushForce(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779BBC Offset: 0x7779BBC VA: 0x7779BBC
	public float get_CustomPushForce() { }

	[CompilerGenerated]
	// RVA: 0x7779BC4 Offset: 0x7779BC4 VA: 0x7779BC4
	private void set_CustomPushForce(float value) { }

	[CompilerGenerated]
	// RVA: 0x7779BCC Offset: 0x7779BCC VA: 0x7779BCC
	public bool get_IsGrounded() { }

	[CompilerGenerated]
	// RVA: 0x7779BD4 Offset: 0x7779BD4 VA: 0x7779BD4
	private void set_IsGrounded(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779BDC Offset: 0x7779BDC VA: 0x7779BDC
	public int get_PhysicalLayer() { }

	[CompilerGenerated]
	// RVA: 0x7779BE4 Offset: 0x7779BE4 VA: 0x7779BE4
	private void set_PhysicalLayer(int value) { }

	[CompilerGenerated]
	// RVA: 0x7779BEC Offset: 0x7779BEC VA: 0x7779BEC
	public bool get_EnableRotateWithGravity() { }

	[CompilerGenerated]
	// RVA: 0x7779BF4 Offset: 0x7779BF4 VA: 0x7779BF4
	private void set_EnableRotateWithGravity(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7779BFC Offset: 0x7779BFC VA: 0x7779BFC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7779C04 Offset: 0x7779C04 VA: 0x7779C04
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7779C10 Offset: 0x7779C10 VA: 0x7779C10
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777A07C Offset: 0x777A07C VA: 0x777A07C
	public void OnDestroy() { }

	// RVA: 0x777A2C4 Offset: 0x777A2C4 VA: 0x777A2C4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
