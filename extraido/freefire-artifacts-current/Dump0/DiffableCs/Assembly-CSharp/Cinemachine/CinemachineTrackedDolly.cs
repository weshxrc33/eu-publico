// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[SaveDuringPlay(, , )]
public class CinemachineTrackedDolly : CinemachineComponentBase // TypeDefIndex: 1455
{

	// Fields
	[Tooltip("The path to which the camera will be constrained.  This must be non-null.")]
	public CinemachinePathBase m_Path; // 0x58
	[Tooltip("The position along the path at which the camera will be placed.  This can be animated directly, or set automatically by the Auto-Dolly feature to get as close as possible to the Follow target.  The value is interpreted according to the Position Units setting.")]
	public float m_PathPosition; // 0x60
	[Tooltip("How to interpret Path Position.  If set to Path Units, values are as follows: 0 represents the first waypoint on the path, 1 is the second, and so on.  Values in-between are points on the path in between the waypoints.  If set to Distance, then Path Position represents distance along the path.")]
	public CinemachinePathBase.PositionUnits m_PositionUnits; // 0x64
	[Tooltip("Where to put the camera relative to the path position.  X is perpendicular to the path, Y is up, and Z is parallel to the path.  This allows the camera to be offset from the path itself (as if on a tripod, for example).")]
	public Vector3 m_PathOffset; // 0x68
	[Range(0, 20)]
	[Tooltip("How aggressively the camera tries to maintain its position in a direction perpendicular to the path.  Small numbers are more responsive, rapidly translating the camera to keep the target's x-axis offset.  Larger numbers give a more heavy slowly responding camera. Using different settings per axis can yield a wide range of camera behaviors.")]
	public float m_XDamping; // 0x74
	[Tooltip("How aggressively the camera tries to maintain its position in the path-local up direction.  Small numbers are more responsive, rapidly translating the camera to keep the target's y-axis offset.  Larger numbers give a more heavy slowly responding camera. Using different settings per axis can yield a wide range of camera behaviors.")]
	[Range(0, 20)]
	public float m_YDamping; // 0x78
	[Range(0, 20)]
	[Tooltip("How aggressively the camera tries to maintain its position in a direction parallel to the path.  Small numbers are more responsive, rapidly translating the camera to keep the target's z-axis offset.  Larger numbers give a more heavy slowly responding camera. Using different settings per axis can yield a wide range of camera behaviors.")]
	public float m_ZDamping; // 0x7C
	[Tooltip("How to set the virtual camera's Up vector.  This will affect the screen composition, because the camera Aim behaviours will always try to respect the Up direction.")]
	public CinemachineTrackedDolly.CameraUpMode m_CameraUp; // 0x80
	[Tooltip("How aggressively the camera tries to track the target rotation's X angle.  Small numbers are more responsive.  Larger numbers give a more heavy slowly responding camera.")]
	[Range(0, 20)]
	public float m_PitchDamping; // 0x84
	[Range(0, 20)]
	[Tooltip("How aggressively the camera tries to track the target rotation's Y angle.  Small numbers are more responsive.  Larger numbers give a more heavy slowly responding camera.")]
	public float m_YawDamping; // 0x88
	[Tooltip("How aggressively the camera tries to track the target rotation's Z angle.  Small numbers are more responsive.  Larger numbers give a more heavy slowly responding camera.")]
	[Range(0, 20)]
	public float m_RollDamping; // 0x8C
	[Tooltip("Controls how automatic dollying occurs.  A Follow target is necessary to use this feature.")]
	public CinemachineTrackedDolly.AutoDolly m_AutoDolly; // 0x90
	private float m_PreviousPathPosition; // 0xA0
	private Quaternion m_PreviousOrientation; // 0xA4
	private Vector3 m_PreviousCameraPosition; // 0xB4

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }
	private Vector3 AngularDamping { get; }

	// Methods

	// RVA: 0x20052F8 Offset: 0x20052F8 VA: 0x20052F8 Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x2005390 Offset: 0x2005390 VA: 0x2005390 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x2005398 Offset: 0x2005398 VA: 0x2005398 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x2005C64 Offset: 0x2005C64 VA: 0x2005C64
	private Quaternion GetCameraOrientationAtPathPoint(Quaternion pathOrientation, Vector3 up) { }

	// RVA: 0x2005ECC Offset: 0x2005ECC VA: 0x2005ECC
	private Vector3 get_AngularDamping() { }

	// RVA: 0x2005F78 Offset: 0x2005F78 VA: 0x2005F78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
public enum CameraUpMode // TypeDefIndex: 1453
{

	// Fields
	public int value__; // 0x0
	public const CinemachineTrackedDolly.CameraUpMode Default = 0;
	public const CinemachineTrackedDolly.CameraUpMode Path = 1;
	public const CinemachineTrackedDolly.CameraUpMode PathNoRoll = 2;
	public const CinemachineTrackedDolly.CameraUpMode FollowTarget = 3;
	public const CinemachineTrackedDolly.CameraUpMode FollowTargetNoRoll = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
[Serializable]
public struct AutoDolly // TypeDefIndex: 1454
{

	// Fields
	[Tooltip("If checked, will enable automatic dolly, which chooses a path position that is as close as possible to the Follow target.  Note: this can have significant performance impact")]
	public bool m_Enabled; // 0x0
	[Tooltip("Offset, in current position units, from the closest point on the path to the follow target")]
	public float m_PositionOffset; // 0x4
	[Tooltip("Search up to how many waypoints on either side of the current position.  Use 0 for Entire path.")]
	public int m_SearchRadius; // 0x8
	[Tooltip("We search between waypoints by dividing the segment into this many straight pieces.  The higher the number, the more accurate the result, but performance is proportionally slower for higher numbers")]
	[FormerlySerializedAs("m_StepsPerSegment")]
	public int m_SearchResolution; // 0xC

	// Methods

	// RVA: 0x20ED214 Offset: 0x20ED214 VA: 0x20ED214
	public void .ctor(bool enabled, float positionOffset, int searchRadius, int stepsPerSegment) { }
}
