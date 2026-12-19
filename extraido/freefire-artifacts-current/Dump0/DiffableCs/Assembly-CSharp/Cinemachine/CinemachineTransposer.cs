// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[AddComponentMenu(priority = , m_AddComponentMenu = , m_AddComponentMenu = )]
public class CinemachineTransposer : CinemachineComponentBase // TypeDefIndex: 1458
{

	// Fields
	[Tooltip("The coordinate space to use when interpreting the offset from the target.  This is also used to set the camera's Up vector, which will be maintained when aiming the camera.")]
	public CinemachineTransposer.BindingMode m_BindingMode; // 0x58
	[Tooltip("The distance vector that the transposer will attempt to maintain from the Follow target")]
	public Vector3 m_FollowOffset; // 0x5C
	[Tooltip("How aggressively the camera tries to maintain the offset in the X-axis.  Small numbers are more responsive, rapidly translating the camera to keep the target's x-axis offset.  Larger numbers give a more heavy slowly responding camera. Using different settings per axis can yield a wide range of camera behaviors.")]
	[Range(0, 20)]
	public float m_XDamping; // 0x68
	[Range(0, 20)]
	[Tooltip("How aggressively the camera tries to maintain the offset in the Y-axis.  Small numbers are more responsive, rapidly translating the camera to keep the target's y-axis offset.  Larger numbers give a more heavy slowly responding camera. Using different settings per axis can yield a wide range of camera behaviors.")]
	public float m_YDamping; // 0x6C
	[Range(0, 20)]
	[Tooltip("How aggressively the camera tries to maintain the offset in the Z-axis.  Small numbers are more responsive, rapidly translating the camera to keep the target's z-axis offset.  Larger numbers give a more heavy slowly responding camera. Using different settings per axis can yield a wide range of camera behaviors.")]
	public float m_ZDamping; // 0x70
	public CinemachineTransposer.AngularDampingMode m_AngularDampingMode; // 0x74
	[Tooltip("How aggressively the camera tries to track the target rotation's X angle.  Small numbers are more responsive.  Larger numbers give a more heavy slowly responding camera.")]
	[Range(0, 20)]
	public float m_PitchDamping; // 0x78
	[Tooltip("How aggressively the camera tries to track the target rotation's Y angle.  Small numbers are more responsive.  Larger numbers give a more heavy slowly responding camera.")]
	[Range(0, 20)]
	public float m_YawDamping; // 0x7C
	[Tooltip("How aggressively the camera tries to track the target rotation's Z angle.  Small numbers are more responsive.  Larger numbers give a more heavy slowly responding camera.")]
	[Range(0, 20)]
	public float m_RollDamping; // 0x80
	[Tooltip("How aggressively the camera tries to track the target's orientation.  Small numbers are more responsive.  Larger numbers give a more heavy slowly responding camera.")]
	[Range(0, 20)]
	public float m_AngularDamping; // 0x84
	[CompilerGenerated]
	private bool <HideOffsetInInspector>k__BackingField; // 0x88
	private Vector3 m_PreviousTargetPosition; // 0x8C
	private Quaternion m_PreviousReferenceOrientation; // 0x98
	private Quaternion m_targetOrientationOnAssign; // 0xA8
	private Transform m_previousTarget; // 0xB8

	// Properties
	public bool HideOffsetInInspector { get; set; }
	public Vector3 EffectiveOffset { get; }
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }
	protected Vector3 Damping { get; }
	protected Vector3 AngularDamping { get; }

	// Methods

	// RVA: 0x20ED234 Offset: 0x20ED234 VA: 0x20ED234 Slot: 10
	protected virtual void OnValidate() { }

	[CompilerGenerated]
	// RVA: 0x20ED28C Offset: 0x20ED28C VA: 0x20ED28C
	public bool get_HideOffsetInInspector() { }

	[CompilerGenerated]
	// RVA: 0x20ED294 Offset: 0x20ED294 VA: 0x20ED294
	public void set_HideOffsetInInspector(bool value) { }

	// RVA: 0x20ED264 Offset: 0x20ED264 VA: 0x20ED264
	public Vector3 get_EffectiveOffset() { }

	// RVA: 0x20ED29C Offset: 0x20ED29C VA: 0x20ED29C Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x20ED418 Offset: 0x20ED418 VA: 0x20ED418 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x20ED420 Offset: 0x20ED420 VA: 0x20ED420 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x20EDDB4 Offset: 0x20EDDB4 VA: 0x20EDDB4 Slot: 9
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x20ED5D0 Offset: 0x20ED5D0 VA: 0x20ED5D0
	protected void InitPrevFrameStateInfo(ref CameraState curState, float deltaTime) { }

	// RVA: 0x20ED7B4 Offset: 0x20ED7B4 VA: 0x20ED7B4
	protected void TrackTarget(float deltaTime, Vector3 up, Vector3 desiredCameraOffset, out Vector3 outTargetPosition, out Quaternion outTargetOrient) { }

	// RVA: 0x20EEB60 Offset: 0x20EEB60 VA: 0x20EEB60
	protected Vector3 get_Damping() { }

	// RVA: 0x20EE7A0 Offset: 0x20EE7A0 VA: 0x20EE7A0
	protected Vector3 get_AngularDamping() { }

	// RVA: 0x20EEB7C Offset: 0x20EEB7C VA: 0x20EEB7C Slot: 11
	public virtual Vector3 GetTargetCameraPosition(Vector3 worldUp) { }

	// RVA: 0x20EE3C4 Offset: 0x20EE3C4 VA: 0x20EE3C4
	public Quaternion GetReferenceOrientation(Vector3 worldUp) { }

	// RVA: 0x20EEC88 Offset: 0x20EEC88 VA: 0x20EEC88
	private static Quaternion Uppify(Quaternion q, Vector3 up) { }

	// RVA: 0x20EEDEC Offset: 0x20EEDEC VA: 0x20EEDEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
public enum BindingMode // TypeDefIndex: 1456
{

	// Fields
	public int value__; // 0x0
	public const CinemachineTransposer.BindingMode LockToTargetOnAssign = 0;
	public const CinemachineTransposer.BindingMode LockToTargetWithWorldUp = 1;
	public const CinemachineTransposer.BindingMode LockToTargetNoRoll = 2;
	public const CinemachineTransposer.BindingMode LockToTarget = 3;
	public const CinemachineTransposer.BindingMode WorldSpace = 4;
	public const CinemachineTransposer.BindingMode SimpleFollowWithWorldUp = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AngularDampingMode // TypeDefIndex: 1457
{

	// Fields
	public int value__; // 0x0
	public const CinemachineTransposer.AngularDampingMode Euler = 0;
	public const CinemachineTransposer.AngularDampingMode Quaternion = 1;
}
