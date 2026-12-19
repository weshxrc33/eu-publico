// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[ExecuteAlways]
[HelpURL("")]
public class BoundingBoxFollower : MonoBehaviour // TypeDefIndex: 41952
{

	// Fields
	internal static bool DebugMessages; // 0x0
	public SkeletonRenderer skeletonRenderer; // 0x20
	[SpineSlot("", "skeletonRenderer", true, true, false)]
	public string slotName; // 0x28
	public bool isTrigger; // 0x30
	public bool clearStateOnDisable; // 0x31
	private Slot slot; // 0x38
	private BoundingBoxAttachment currentAttachment; // 0x40
	private string currentAttachmentName; // 0x48
	private PolygonCollider2D currentCollider; // 0x50
	public readonly Dictionary<BoundingBoxAttachment, PolygonCollider2D> colliderTable; // 0x58
	public readonly Dictionary<BoundingBoxAttachment, string> nameTable; // 0x60

	// Properties
	public Slot Slot { get; }
	public BoundingBoxAttachment CurrentAttachment { get; }
	public string CurrentAttachmentName { get; }
	public PolygonCollider2D CurrentCollider { get; }
	public bool IsTrigger { get; }

	// Methods

	// RVA: 0x1440400 Offset: 0x1440400 VA: 0x1440400
	public Slot get_Slot() { }

	// RVA: 0x1440408 Offset: 0x1440408 VA: 0x1440408
	public BoundingBoxAttachment get_CurrentAttachment() { }

	// RVA: 0x1440410 Offset: 0x1440410 VA: 0x1440410
	public string get_CurrentAttachmentName() { }

	// RVA: 0x1440418 Offset: 0x1440418 VA: 0x1440418
	public PolygonCollider2D get_CurrentCollider() { }

	// RVA: 0x1440420 Offset: 0x1440420 VA: 0x1440420
	public bool get_IsTrigger() { }

	// RVA: 0x1440428 Offset: 0x1440428 VA: 0x1440428
	private void Start() { }

	// RVA: 0x14409C4 Offset: 0x14409C4 VA: 0x14409C4
	private void OnEnable() { }

	// RVA: 0x1440BC0 Offset: 0x1440BC0 VA: 0x1440BC0
	private void HandleRebuild(SkeletonRenderer sr) { }

	// RVA: 0x1440430 Offset: 0x1440430 VA: 0x1440430
	public void Initialize(bool overwrite = false) { }

	// RVA: 0x1440BC8 Offset: 0x1440BC8 VA: 0x1440BC8
	private void AddCollidersForSkin(Skin skin, int slotIndex, PolygonCollider2D[] previousColliders, ref int collidersCount) { }

	// RVA: 0x144132C Offset: 0x144132C VA: 0x144132C
	private void OnDisable() { }

	// RVA: 0x14414B8 Offset: 0x14414B8 VA: 0x14414B8
	public void ClearState() { }

	// RVA: 0x1441074 Offset: 0x1441074 VA: 0x1441074
	private void DisposeExcessCollidersAfter(int requiredCount) { }

	// RVA: 0x144168C Offset: 0x144168C VA: 0x144168C
	private void LateUpdate() { }

	// RVA: 0x14416AC Offset: 0x14416AC VA: 0x14416AC
	private void MatchAttachment(Attachment attachment) { }

	// RVA: 0x1441AA0 Offset: 0x1441AA0 VA: 0x1441AA0
	public void .ctor() { }

	// RVA: 0x1441B88 Offset: 0x1441B88 VA: 0x1441B88
	private static void .cctor() { }
}
