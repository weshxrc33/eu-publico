// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[ExecuteAlways]
[HelpURL("")]
[AddComponentMenu("Spine/Point Follower")]
public class PointFollower : MonoBehaviour, IHasSkeletonRenderer, IHasSkeletonComponent // TypeDefIndex: 41953
{

	// Fields
	public SkeletonRenderer skeletonRenderer; // 0x20
	[SpineSlot("", "skeletonRenderer", false, true, false)]
	public string slotName; // 0x28
	[SpineAttachment(true, false, false, "slotName", "skeletonRenderer", "", true, true)]
	public string pointAttachmentName; // 0x30
	public bool followRotation; // 0x38
	public bool followSkeletonFlip; // 0x39
	public bool followSkeletonZPosition; // 0x3A
	private Transform skeletonTransform; // 0x40
	private bool skeletonTransformIsParent; // 0x48
	private PointAttachment point; // 0x50
	private Bone bone; // 0x58
	private bool valid; // 0x60

	// Properties
	public SkeletonRenderer SkeletonRenderer { get; }
	public ISkeletonComponent SkeletonComponent { get; }
	public bool IsValid { get; }

	// Methods

	// RVA: 0x1441BD8 Offset: 0x1441BD8 VA: 0x1441BD8 Slot: 4
	public SkeletonRenderer get_SkeletonRenderer() { }

	// RVA: 0x1441BE0 Offset: 0x1441BE0 VA: 0x1441BE0 Slot: 5
	public ISkeletonComponent get_SkeletonComponent() { }

	// RVA: 0x1441BE8 Offset: 0x1441BE8 VA: 0x1441BE8
	public bool get_IsValid() { }

	// RVA: 0x1441BF0 Offset: 0x1441BF0 VA: 0x1441BF0
	public void Initialize() { }

	// RVA: 0x1442038 Offset: 0x1442038 VA: 0x1442038
	private void HandleRebuildRenderer(SkeletonRenderer skeletonRenderer) { }

	// RVA: 0x1441CB8 Offset: 0x1441CB8 VA: 0x1441CB8
	private void UpdateReferences() { }

	// RVA: 0x1442140 Offset: 0x1442140 VA: 0x1442140
	private void OnDestroy() { }

	// RVA: 0x14422A4 Offset: 0x14422A4 VA: 0x14422A4
	public void LateUpdate() { }

	// RVA: 0x144261C Offset: 0x144261C VA: 0x144261C
	public void .ctor() { }
}
