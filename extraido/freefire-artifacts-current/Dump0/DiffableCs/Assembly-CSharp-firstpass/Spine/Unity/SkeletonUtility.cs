// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[HelpURL("")]
[ExecuteAlways]
[RequireComponent]
public sealed class SkeletonUtility : MonoBehaviour // TypeDefIndex: 41980
{

	// Fields
	[CompilerGenerated]
	private SkeletonUtility.SkeletonUtilityDelegate OnReset; // 0x20
	public Transform boneRoot; // 0x28
	public bool flipBy180DegreeRotation; // 0x30
	[HideInInspector]
	public SkeletonRenderer skeletonRenderer; // 0x38
	public ISkeletonAnimation skeletonAnimation; // 0x40
	private ISkeletonComponent skeletonComponent; // 0x48
	public List<SkeletonUtilityBone> boneComponents; // 0x50
	public List<SkeletonUtilityConstraint> constraintComponents; // 0x58
	private float positionScale; // 0x60
	private bool hasOverrideBones; // 0x64
	private bool hasConstraints; // 0x65
	private bool needToReprocessBones; // 0x66

	// Properties
	public ISkeletonComponent SkeletonComponent { get; }
	public Skeleton Skeleton { get; }
	public bool IsValid { get; }
	public float PositionScale { get; }

	// Methods

	// RVA: 0x144F408 Offset: 0x144F408 VA: 0x144F408
	public static PolygonCollider2D AddBoundingBoxGameObject(Skeleton skeleton, string skinName, string slotName, string attachmentName, Transform parent, bool isTrigger = true) { }

	// RVA: 0x144F764 Offset: 0x144F764 VA: 0x144F764
	public static PolygonCollider2D AddBoundingBoxGameObject(string name, BoundingBoxAttachment box, Slot slot, Transform parent, bool isTrigger = true) { }

	// RVA: 0x144F984 Offset: 0x144F984 VA: 0x144F984
	public static PolygonCollider2D AddBoundingBoxAsComponent(BoundingBoxAttachment box, Slot slot, GameObject gameObject, bool isTrigger = true) { }

	// RVA: 0x1441194 Offset: 0x1441194 VA: 0x1441194
	public static void SetColliderPointsLocal(PolygonCollider2D collider, Slot slot, BoundingBoxAttachment box, float scale = 1) { }

	// RVA: 0x144FA44 Offset: 0x144FA44 VA: 0x144FA44
	public static Bounds GetBoundingBoxBounds(BoundingBoxAttachment boundingBox, float depth = 0) { }

	// RVA: 0x144FB04 Offset: 0x144FB04 VA: 0x144FB04
	public static Rigidbody2D AddBoneRigidbody2D(GameObject gameObject, bool isKinematic = true, float gravityScale = 0) { }

	[CompilerGenerated]
	// RVA: 0x144FC24 Offset: 0x144FC24 VA: 0x144FC24
	public void add_OnReset(SkeletonUtility.SkeletonUtilityDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x144FCC8 Offset: 0x144FCC8 VA: 0x144FCC8
	public void remove_OnReset(SkeletonUtility.SkeletonUtilityDelegate value) { }

	// RVA: 0x144FD6C Offset: 0x144FD6C VA: 0x144FD6C
	private void Update() { }

	// RVA: 0x144FF58 Offset: 0x144FF58 VA: 0x144FF58
	public ISkeletonComponent get_SkeletonComponent() { }

	// RVA: 0x145002C Offset: 0x145002C VA: 0x145002C
	public Skeleton get_Skeleton() { }

	// RVA: 0x1450118 Offset: 0x1450118 VA: 0x1450118
	public bool get_IsValid() { }

	// RVA: 0x14501DC Offset: 0x14501DC VA: 0x14501DC
	public float get_PositionScale() { }

	// RVA: 0x14501E4 Offset: 0x14501E4 VA: 0x14501E4
	private void OnEnable() { }

	// RVA: 0x1450E40 Offset: 0x1450E40 VA: 0x1450E40
	private void Start() { }

	// RVA: 0x1450E44 Offset: 0x1450E44 VA: 0x1450E44
	private void OnDisable() { }

	// RVA: 0x14511CC Offset: 0x14511CC VA: 0x14511CC
	private void HandleRendererReset(SkeletonRenderer r) { }

	// RVA: 0x14513D4 Offset: 0x14513D4 VA: 0x14513D4
	public void RegisterBone(SkeletonUtilityBone bone) { }

	// RVA: 0x14514D0 Offset: 0x14514D0 VA: 0x14514D0
	public void UnregisterBone(SkeletonUtilityBone bone) { }

	// RVA: 0x1451534 Offset: 0x1451534 VA: 0x1451534
	public void RegisterConstraint(SkeletonUtilityConstraint constraint) { }

	// RVA: 0x1451630 Offset: 0x1451630 VA: 0x1451630
	public void UnregisterConstraint(SkeletonUtilityConstraint constraint) { }

	// RVA: 0x14506B4 Offset: 0x14506B4 VA: 0x14506B4
	public void CollectBones() { }

	// RVA: 0x1451EB8 Offset: 0x1451EB8 VA: 0x1451EB8
	private void UpdateLocal(ISkeletonAnimation anim) { }

	// RVA: 0x14520BC Offset: 0x14520BC VA: 0x14520BC
	private void UpdateWorld(ISkeletonAnimation anim) { }

	// RVA: 0x1452188 Offset: 0x1452188 VA: 0x1452188
	private void UpdateComplete(ISkeletonAnimation anim) { }

	// RVA: 0x1451F9C Offset: 0x1451F9C VA: 0x1451F9C
	private void UpdateAllBones(SkeletonUtilityBone.UpdatePhase phase) { }

	// RVA: 0x1452190 Offset: 0x1452190 VA: 0x1452190
	public Transform GetBoneRoot() { }

	// RVA: 0x14523AC Offset: 0x14523AC VA: 0x14523AC
	public GameObject SpawnRoot(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca) { }

	// RVA: 0x14526BC Offset: 0x14526BC VA: 0x14526BC
	public GameObject SpawnHierarchy(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca) { }

	// RVA: 0x14527EC Offset: 0x14527EC VA: 0x14527EC
	public GameObject SpawnBoneRecursively(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca) { }

	// RVA: 0x14524DC Offset: 0x14524DC VA: 0x14524DC
	public GameObject SpawnBone(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca) { }

	// RVA: 0x1452CD8 Offset: 0x1452CD8 VA: 0x1452CD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class SkeletonUtilityDelegate : MulticastDelegate // TypeDefIndex: 41979
{

	// Methods

	// RVA: 0x1452E18 Offset: 0x1452E18 VA: 0x1452E18
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1452EB8 Offset: 0x1452EB8 VA: 0x1452EB8 Slot: 13
	public virtual void Invoke();

	// RVA: 0x1452ECC Offset: 0x1452ECC VA: 0x1452ECC Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x1452F24 Offset: 0x1452F24 VA: 0x1452F24 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
