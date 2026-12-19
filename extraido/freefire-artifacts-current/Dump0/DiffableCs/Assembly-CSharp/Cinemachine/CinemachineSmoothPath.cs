// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[AddComponentMenu("Cinemachine/CinemachineSmoothPath")]
[SaveDuringPlay]
[DocumentationSorting]
public class CinemachineSmoothPath : CinemachinePathBase // TypeDefIndex: 1441
{

	// Fields
	[Tooltip("If checked, then the path ends are joined to form a continuous loop.")]
	public bool m_Looped; // 0x50
	[Tooltip("The waypoints that define the path.  They will be interpolated using a bezier curve.")]
	public CinemachineSmoothPath.Waypoint[] m_Waypoints; // 0x58
	private CinemachineSmoothPath.Waypoint[] m_ControlPoints1; // 0x60
	private CinemachineSmoothPath.Waypoint[] m_ControlPoints2; // 0x68
	private bool m_IsLoopedCache; // 0x70

	// Properties
	public override float MinPos { get; }
	public override float MaxPos { get; }
	public override bool Looped { get; }
	public override int DistanceCacheSampleStepsPerSegment { get; }

	// Methods

	// RVA: 0x1FFE738 Offset: 0x1FFE738 VA: 0x1FFE738 Slot: 4
	public override float get_MinPos() { }

	// RVA: 0x1FFE740 Offset: 0x1FFE740 VA: 0x1FFE740 Slot: 5
	public override float get_MaxPos() { }

	// RVA: 0x1FFE780 Offset: 0x1FFE780 VA: 0x1FFE780 Slot: 6
	public override bool get_Looped() { }

	// RVA: 0x1FFE788 Offset: 0x1FFE788 VA: 0x1FFE788 Slot: 13
	public override int get_DistanceCacheSampleStepsPerSegment() { }

	// RVA: 0x1FFE790 Offset: 0x1FFE790 VA: 0x1FFE790
	private void OnValidate() { }

	// RVA: 0x1FFE7C4 Offset: 0x1FFE7C4 VA: 0x1FFE7C4 Slot: 14
	public override void InvalidateDistanceCache() { }

	// RVA: 0x1FFE804 Offset: 0x1FFE804 VA: 0x1FFE804
	private void UpdateControlPoints() { }

	// RVA: 0x1FFEBFC Offset: 0x1FFEBFC VA: 0x1FFEBFC
	private float GetBoundingIndices(float pos, out int indexA, out int indexB) { }

	// RVA: 0x1FFED54 Offset: 0x1FFED54 VA: 0x1FFED54 Slot: 8
	public override Vector3 EvaluatePosition(float pos) { }

	// RVA: 0x1FFEF30 Offset: 0x1FFEF30 VA: 0x1FFEF30 Slot: 9
	public override Vector3 EvaluateTangent(float pos) { }

	// RVA: 0x1FFF14C Offset: 0x1FFF14C VA: 0x1FFF14C Slot: 10
	public override Quaternion EvaluateOrientation(float pos) { }

	// RVA: 0x1FFF468 Offset: 0x1FFF468 VA: 0x1FFF468
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
[Serializable]
public class Waypoint // TypeDefIndex: 1440
{

	// Fields
	[Tooltip("Position in path-local space")]
	public Vector3 position; // 0x10
	[Tooltip("Defines the roll of the path at this waypoint.  The other orientation axes are inferred from the tangent and world up.")]
	public float roll; // 0x1C

	// Properties
	internal Vector4 AsVector4 { get; }

	// Methods

	// RVA: 0x1FFEB68 Offset: 0x1FFEB68 VA: 0x1FFEB68
	internal Vector4 get_AsVector4() { }

	// RVA: 0x1FFEB74 Offset: 0x1FFEB74 VA: 0x1FFEB74
	internal static CinemachineSmoothPath.Waypoint FromVector4(Vector4 v) { }

	// RVA: 0x1FFF4D8 Offset: 0x1FFF4D8 VA: 0x1FFF4D8
	public void .ctor() { }
}
