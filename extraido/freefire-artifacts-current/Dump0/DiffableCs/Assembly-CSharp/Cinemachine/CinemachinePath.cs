// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[SaveDuringPlay]
[DocumentationSorting]
[AddComponentMenu(priority = , BuffIconNodes = , mAreaOccupied = , ID = , )]
public class CinemachinePath : CinemachinePathBase // TypeDefIndex: 1438
{

	// Fields
	[Tooltip("If checked, then the path ends are joined to form a continuous loop.")]
	public bool m_Looped; // 0x50
	[Tooltip("The waypoints that define the path.  They will be interpolated using a bezier curve.")]
	public CinemachinePath.Waypoint[] m_Waypoints; // 0x58

	// Properties
	public override float MinPos { get; }
	public override float MaxPos { get; }
	public override bool Looped { get; }
	public override int DistanceCacheSampleStepsPerSegment { get; }

	// Methods

	// RVA: 0x1FFDD78 Offset: 0x1FFDD78 VA: 0x1FFDD78 Slot: 4
	public override float get_MinPos() { }

	// RVA: 0x1FFDD80 Offset: 0x1FFDD80 VA: 0x1FFDD80 Slot: 5
	public override float get_MaxPos() { }

	// RVA: 0x1FFDDC0 Offset: 0x1FFDDC0 VA: 0x1FFDDC0 Slot: 6
	public override bool get_Looped() { }

	// RVA: 0x1FFDDC8 Offset: 0x1FFDDC8 VA: 0x1FFDDC8 Slot: 13
	public override int get_DistanceCacheSampleStepsPerSegment() { }

	// RVA: 0x1FFDDD0 Offset: 0x1FFDDD0 VA: 0x1FFDDD0
	private float GetBoundingIndices(float pos, out int indexA, out int indexB) { }

	// RVA: 0x1FFE068 Offset: 0x1FFE068 VA: 0x1FFE068 Slot: 8
	public override Vector3 EvaluatePosition(float pos) { }

	// RVA: 0x1FFE1C0 Offset: 0x1FFE1C0 VA: 0x1FFE1C0 Slot: 9
	public override Vector3 EvaluateTangent(float pos) { }

	// RVA: 0x1FFE380 Offset: 0x1FFE380 VA: 0x1FFE380 Slot: 10
	public override Quaternion EvaluateOrientation(float pos) { }

	// RVA: 0x1FFE684 Offset: 0x1FFE684 VA: 0x1FFE684
	private void OnValidate() { }

	// RVA: 0x1FFE6B8 Offset: 0x1FFE6B8 VA: 0x1FFE6B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
[Serializable]
public class Waypoint // TypeDefIndex: 1437
{

	// Fields
	[Tooltip("Position in path-local space")]
	public Vector3 position; // 0x10
	[Tooltip("Offset from the position, which defines the tangent of the curve at the waypoint.  The length of the tangent encodes the strength of the bezier handle.  The same handle is used symmetrically on both sides of the waypoint, to ensure smoothness.")]
	public Vector3 tangent; // 0x1C
	[Tooltip("Defines the roll of the path at this waypoint.  The other orientation axes are inferred from the tangent and world up.")]
	public float roll; // 0x28

	// Methods

	// RVA: 0x1FFE728 Offset: 0x1FFE728 VA: 0x1FFE728
	public void .ctor() { }
}
