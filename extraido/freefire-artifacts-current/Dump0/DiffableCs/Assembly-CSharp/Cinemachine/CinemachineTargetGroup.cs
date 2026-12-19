// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[ExecuteAlways(, , BuffIconNodes = , mAreaOccupied = )]
[AddComponentMenu(m_AnimChangeDuration = , ItemMaterialNode1_NoAlpha = , , HideAndDontSave = , InstanceID = , m_Ptr = , Exclude = , Range = , Exclude = , , m_AddComponentMenu = , )]
public class CinemachineTargetGroup : MonoBehaviour // TypeDefIndex: 1446
{

	// Fields
	[Tooltip("How the group's position is calculated.  Select GroupCenter for the center of the bounding box, and GroupAverage for a weighted average of the positions of the members.")]
	public CinemachineTargetGroup.PositionMode m_PositionMode; // 0x20
	[Tooltip("How the group's rotation is calculated.  Select Manual to use the value in the group's transform, and GroupAverage for a weighted average of the orientations of the members.")]
	public CinemachineTargetGroup.RotationMode m_RotationMode; // 0x24
	[Tooltip("When to update the group's transform based on the position of the group members")]
	public CinemachineTargetGroup.UpdateMethod m_UpdateMethod; // 0x28
	[Tooltip("The target objects, together with their weights and radii, that will contribute to the group's average position, orientation, and size.")]
	[NoSaveDuringPlay]
	public CinemachineTargetGroup.Target[] m_Targets; // 0x30
	[CompilerGenerated]
	private Bounds <BoundingBox>k__BackingField; // 0x38
	private float mMaxWeight; // 0x50
	private Vector3 mAveragePos; // 0x54

	// Properties
	public Bounds BoundingBox { get; set; }
	public BoundingSphere Sphere { get; }
	public bool IsEmpty { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1FFF4E0 Offset: 0x1FFF4E0 VA: 0x1FFF4E0
	public Bounds get_BoundingBox() { }

	[CompilerGenerated]
	// RVA: 0x1FFF4F4 Offset: 0x1FFF4F4 VA: 0x1FFF4F4
	private void set_BoundingBox(Bounds value) { }

	// RVA: 0x1FFF508 Offset: 0x1FFF508 VA: 0x1FFF508
	public BoundingSphere get_Sphere() { }

	// RVA: 0x1FFF5EC Offset: 0x1FFF5EC VA: 0x1FFF5EC
	public bool get_IsEmpty() { }

	// RVA: 0x1FFF700 Offset: 0x1FFF700 VA: 0x1FFF700
	public int FindMember(Transform t) { }

	// RVA: 0x1FFF7E4 Offset: 0x1FFF7E4 VA: 0x1FFF7E4
	public BoundingSphere GetWeightedBoundsForMember(int index) { }

	// RVA: 0x1FFF9A4 Offset: 0x1FFF9A4 VA: 0x1FFF9A4
	public Bounds GetViewSpaceBoundingBox(Matrix4x4 observer) { }

	// RVA: 0x1FFF834 Offset: 0x1FFF834 VA: 0x1FFF834
	private static BoundingSphere WeightedMemberBounds(CinemachineTargetGroup.Target t, Vector3 avgPos, float maxWeight) { }

	// RVA: 0x1FFFC00 Offset: 0x1FFFC00 VA: 0x1FFFC00
	private void DoUpdate() { }

	// RVA: 0x1FFFD14 Offset: 0x1FFFD14 VA: 0x1FFFD14
	private Vector3 CalculateAveragePosition(out float maxWeight) { }

	// RVA: 0x200020C Offset: 0x200020C VA: 0x200020C
	private Quaternion CalculateAverageOrientation() { }

	// RVA: 0x1FFFF1C Offset: 0x1FFFF1C VA: 0x1FFFF1C
	private Bounds CalculateBoundingBox(Vector3 avgPos, float maxWeight) { }

	// RVA: 0x20003A8 Offset: 0x20003A8 VA: 0x20003A8
	private void OnValidate() { }

	// RVA: 0x20003F8 Offset: 0x20003F8 VA: 0x20003F8
	private void FixedUpdate() { }

	// RVA: 0x200040C Offset: 0x200040C VA: 0x200040C
	private void Update() { }

	// RVA: 0x20004AC Offset: 0x20004AC VA: 0x20004AC
	private void LateUpdate() { }

	// RVA: 0x20004C0 Offset: 0x20004C0 VA: 0x20004C0
	public void GetViewSpaceAngularBounds(Matrix4x4 observer, out Vector2 minAngles, out Vector2 maxAngles, out Vector2 zRange) { }

	// RVA: 0x2000A2C Offset: 0x2000A2C VA: 0x2000A2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
[Serializable]
public class Target // TypeDefIndex: 1442
{

	// Fields
	[Tooltip("The target objects.  This object's position and orientation will contribute to the group's average position and orientation, in accordance with its weight")]
	public Transform target; // 0x10
	[Tooltip("How much weight to give the target when averaging.  Cannot be negative")]
	public float weight; // 0x18
	[Tooltip("The radius of the target, used for calculating the bounding box.  Cannot be negative")]
	public float radius; // 0x1C

	// Methods

	// RVA: 0x2000AA4 Offset: 0x2000AA4 VA: 0x2000AA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
public enum PositionMode // TypeDefIndex: 1443
{

	// Fields
	public int value__; // 0x0
	public const CinemachineTargetGroup.PositionMode GroupCenter = 0;
	public const CinemachineTargetGroup.PositionMode GroupAverage = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
public enum RotationMode // TypeDefIndex: 1444
{

	// Fields
	public int value__; // 0x0
	public const CinemachineTargetGroup.RotationMode Manual = 0;
	public const CinemachineTargetGroup.RotationMode GroupAverage = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UpdateMethod // TypeDefIndex: 1445
{

	// Fields
	public int value__; // 0x0
	public const CinemachineTargetGroup.UpdateMethod Update = 0;
	public const CinemachineTargetGroup.UpdateMethod FixedUpdate = 1;
	public const CinemachineTargetGroup.UpdateMethod LateUpdate = 2;
}
