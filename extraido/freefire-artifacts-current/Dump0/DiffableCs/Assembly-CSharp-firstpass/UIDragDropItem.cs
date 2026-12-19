// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Drag and Drop Item")]
public class UIDragDropItem : MonoBehaviour // TypeDefIndex: 41537
{

	// Fields
	public UIDragDropItem.Restriction restriction; // 0x20
	public bool cloneOnDrag; // 0x24
	public GameObject clonedObjectTemplate; // 0x28
	protected GameObject clonedObject; // 0x30
	private bool m_HasDragBounds; // 0x38
	private Nullable<Vector3> m_RealDragLocalPos; // 0x3C
	protected Bounds m_DragBoundsInWorld; // 0x4C
	private Nullable<Bounds> m_SelfBoundsInWorld; // 0x64
	public bool IsStrictPressed; // 0x80
	private bool IsStrictPressed_OverThreshold; // 0x81
	private Vector2 StrictPressedStartPos; // 0x84
	public float StrictPressedThreshold; // 0x8C
	public bool resetWhenDrop; // 0x90
	[HideInInspector]
	public float pressAndHoldDelay; // 0x94
	public bool interactable; // 0x98
	public bool enableCollider; // 0x99
	public bool MoveToDragDropContainerWhenRelease; // 0x9A
	public Action ResetAction; // 0xA0
	protected float RestrictionAngel; // 0xA8
	protected Transform mTrans; // 0xB0
	protected Transform mParent; // 0xB8
	protected Collider mCollider; // 0xC0
	protected Collider2D mCollider2D; // 0xC8
	protected UIButton mButton; // 0xD0
	protected UIRoot mRoot; // 0xD8
	protected UIGrid mGrid; // 0xE0
	protected UITable mTable; // 0xE8
	protected float mDragStartTime; // 0xF0
	protected UIDragScrollView mDragScrollView; // 0xF8
	protected bool mPressed; // 0x100
	protected bool mDragging; // 0x101
	protected UICamera.MouseOrTouch mTouch; // 0x108
	protected Vector3 mOrigLocalPosition; // 0x110
	protected Vector3 mOrigLocalScale; // 0x11C
	public static List<UIDragDropItem> draggedItems; // 0x0
	public bool AllowMultiDrag; // 0x128
	private GameObject m_PreHitObj; // 0x130

	// Methods

	// RVA: 0x13E0688 Offset: 0x13E0688 VA: 0x13E0688 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x13E074C Offset: 0x13E074C VA: 0x13E074C Slot: 5
	protected virtual void OnEnable() { }

	// RVA: 0x13E0750 Offset: 0x13E0750 VA: 0x13E0750 Slot: 6
	protected virtual void OnDisable() { }

	// RVA: 0x13E0894 Offset: 0x13E0894 VA: 0x13E0894 Slot: 7
	protected virtual void Start() { }

	// RVA: 0x13E0928 Offset: 0x13E0928 VA: 0x13E0928 Slot: 8
	protected virtual void OnPress(bool isPressed) { }

	// RVA: 0x13E0B28 Offset: 0x13E0B28 VA: 0x13E0B28 Slot: 9
	protected virtual void Update() { }

	// RVA: 0x13E0D14 Offset: 0x13E0D14 VA: 0x13E0D14 Slot: 10
	protected virtual void OnDragStart() { }

	// RVA: 0x13E1054 Offset: 0x13E1054 VA: 0x13E1054 Slot: 11
	public virtual bool StartDragging() { }

	// RVA: 0x13E13FC Offset: 0x13E13FC VA: 0x13E13FC Slot: 12
	protected virtual void OnClone(GameObject original) { }

	// RVA: 0x13E1400 Offset: 0x13E1400 VA: 0x13E1400 Slot: 13
	protected virtual void OnDrag(Vector2 delta) { }

	// RVA: 0x13E1538 Offset: 0x13E1538 VA: 0x13E1538 Slot: 14
	protected virtual void OnDragEnd() { }

	// RVA: 0x13E1670 Offset: 0x13E1670 VA: 0x13E1670 Slot: 15
	protected virtual void OnDragOver() { }

	// RVA: 0x13E0830 Offset: 0x13E0830 VA: 0x13E0830
	public void StopDragging(GameObject go) { }

	// RVA: 0x13E1718 Offset: 0x13E1718 VA: 0x13E1718 Slot: 16
	protected virtual void ForceStopDragging(GameObject go) { }

	// RVA: 0x13E171C Offset: 0x13E171C VA: 0x13E171C
	public void ForceStopDrag() { }

	// RVA: 0x13E1730 Offset: 0x13E1730 VA: 0x13E1730 Slot: 17
	public virtual void OnDragOverObject(GameObject go) { }

	// RVA: 0x13E1734 Offset: 0x13E1734 VA: 0x13E1734 Slot: 18
	protected virtual void OnDragDropStart() { }

	// RVA: 0x13E1E40 Offset: 0x13E1E40 VA: 0x13E1E40 Slot: 19
	protected virtual void OnDragDropMove(Vector2 delta) { }

	// RVA: 0x13E22F0 Offset: 0x13E22F0 VA: 0x13E22F0 Slot: 20
	protected virtual void OnDragDropRelease(GameObject surface) { }

	// RVA: 0x13E294C Offset: 0x13E294C VA: 0x13E294C Slot: 21
	protected virtual void OnDragDropEnd() { }

	// RVA: 0x13E2A00 Offset: 0x13E2A00 VA: 0x13E2A00
	protected void EnableDragScrollView() { }

	// RVA: 0x13E2ABC Offset: 0x13E2ABC VA: 0x13E2ABC
	public void RevertParent() { }

	// RVA: 0x13E2BB0 Offset: 0x13E2BB0 VA: 0x13E2BB0
	public void ChangeDragTrans(Transform trans) { }

	// RVA: 0x13E2BB8 Offset: 0x13E2BB8 VA: 0x13E2BB8
	public void ChangeDragCollider(Collider collider) { }

	// RVA: 0x13E2BC0 Offset: 0x13E2BC0 VA: 0x13E2BC0
	public void SetDragBounds(UIWidget widgetAsBounds) { }

	// RVA: 0x13E2D50 Offset: 0x13E2D50 VA: 0x13E2D50
	public void SetDragBounds(Bounds bounds) { }

	// RVA: 0x13E21E4 Offset: 0x13E21E4 VA: 0x13E21E4
	private void ProcessDragDropItemOver(Transform trans) { }

	// RVA: 0x13E2D6C Offset: 0x13E2D6C VA: 0x13E2D6C
	public void .ctor() { }

	// RVA: 0x13E2DA4 Offset: 0x13E2DA4 VA: 0x13E2DA4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Restriction // TypeDefIndex: 41536
{

	// Fields
	public int value__; // 0x0
	public const UIDragDropItem.Restriction None = 0;
	public const UIDragDropItem.Restriction Horizontal = 1;
	public const UIDragDropItem.Restriction Vertical = 2;
	public const UIDragDropItem.Restriction PressAndHold = 3;
	public const UIDragDropItem.Restriction PressAndHoldOrHorizontal = 4;
	public const UIDragDropItem.Restriction Angel = 5;
}
