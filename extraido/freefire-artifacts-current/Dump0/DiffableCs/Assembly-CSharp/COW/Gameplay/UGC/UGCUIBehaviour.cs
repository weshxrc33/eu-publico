// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCUIBehaviour : MonoBehaviour // TypeDefIndex: 33547
{

	// Fields
	[SerializeField]
	protected uint m_FileID; // 0x20
	[SerializeField]
	protected uint m_Hierarchy; // 0x24
	public UnityAction onHierarchyChanged; // 0x28
	public UnityAction<Transform> onParentChanged; // 0x30
	public Action onAnchorChanged; // 0x38
	public Action onActiveChanged; // 0x40
	public Action onNameChanged; // 0x48
	public Action onSizeChanged; // 0x50
	public Action onPositionChanged; // 0x58
	public Action onRotationChanged; // 0x60
	protected UGCUIType m_Type; // 0x68
	private string m_EntityID; // 0x70
	private int m_Index; // 0x78
	private bool m_IsClientEntity; // 0x7C
	private int m_Priority; // 0x80
	protected int m_Layer; // 0x84

	// Properties
	public int Priority { get; set; }
	public uint UniqueFileID { get; set; }
	public uint Hierarchy { get; set; }
	public UGCUIType UGCUIType { get; }
	public string EntityID { get; set; }
	public int Index { get; set; }
	public bool IsClientEntity { get; set; }

	// Methods

	// RVA: 0x59BB180 Offset: 0x59BB180 VA: 0x59BB180
	public int get_Priority() { }

	// RVA: 0x59BB1E0 Offset: 0x59BB1E0 VA: 0x59BB1E0
	public void set_Priority(int value) { }

	// RVA: 0x59BB248 Offset: 0x59BB248 VA: 0x59BB248
	public uint get_UniqueFileID() { }

	// RVA: 0x59BB2A8 Offset: 0x59BB2A8 VA: 0x59BB2A8
	public void set_UniqueFileID(uint value) { }

	// RVA: 0x59BB31C Offset: 0x59BB31C VA: 0x59BB31C
	public uint get_Hierarchy() { }

	// RVA: 0x59BB37C Offset: 0x59BB37C VA: 0x59BB37C
	protected void set_Hierarchy(uint value) { }

	// RVA: 0x59BB428 Offset: 0x59BB428 VA: 0x59BB428
	public UGCUIType get_UGCUIType() { }

	// RVA: 0x59BB488 Offset: 0x59BB488 VA: 0x59BB488
	public string get_EntityID() { }

	// RVA: 0x59BB4E8 Offset: 0x59BB4E8 VA: 0x59BB4E8
	public void set_EntityID(string value) { }

	// RVA: 0x59BB558 Offset: 0x59BB558 VA: 0x59BB558
	public int get_Index() { }

	// RVA: 0x59BB5B8 Offset: 0x59BB5B8 VA: 0x59BB5B8
	public void set_Index(int value) { }

	// RVA: 0x59BB620 Offset: 0x59BB620 VA: 0x59BB620
	public bool get_IsClientEntity() { }

	// RVA: 0x59BB680 Offset: 0x59BB680 VA: 0x59BB680
	public void set_IsClientEntity(bool value) { }

	// RVA: 0x59BB6E8 Offset: 0x59BB6E8 VA: 0x59BB6E8
	private void OnDestroy() { }

	// RVA: 0x59BB758 Offset: 0x59BB758 VA: 0x59BB758
	private void OnEnable() { }

	// RVA: 0x59BB7EC Offset: 0x59BB7EC VA: 0x59BB7EC
	private void OnDisable() { }

	// RVA: 0x59BB880 Offset: 0x59BB880 VA: 0x59BB880 Slot: 4
	public virtual void DestroyUI() { }

	// RVA: 0x59BB940 Offset: 0x59BB940 VA: 0x59BB940 Slot: 5
	public virtual void SetParent(Transform parent, bool worldPositionStays = true) { }

	// RVA: 0x59BBE04 Offset: 0x59BBE04 VA: 0x59BBE04 Slot: 6
	protected virtual void OnHierarchyDirty() { }

	// RVA: 0x59BBFBC Offset: 0x59BBFBC VA: 0x59BBFBC Slot: 7
	public virtual void OnInternalInit() { }

	// RVA: 0x59BC034 Offset: 0x59BC034 VA: 0x59BC034 Slot: 8
	protected virtual void OnInternalDestroy() { }

	// RVA: 0x59BC0AC Offset: 0x59BC0AC VA: 0x59BC0AC Slot: 9
	protected virtual void OnInternalEnable() { }

	// RVA: 0x59BC108 Offset: 0x59BC108 VA: 0x59BC108 Slot: 10
	protected virtual void OnInternalDisable() { }

	// RVA: 0x59BC164 Offset: 0x59BC164 VA: 0x59BC164 Slot: 11
	protected virtual void OnParentChanged(Transform parent) { }

	// RVA: 0x59BC334 Offset: 0x59BC334 VA: 0x59BC334 Slot: 12
	public virtual void UpdateUGCUISizeByAnchorBox() { }

	// RVA: 0x59BC388 Offset: 0x59BC388 VA: 0x59BC388 Slot: 13
	public virtual void UpdateUGCUIAnchors() { }

	// RVA: 0x59BC3DC Offset: 0x59BC3DC VA: 0x59BC3DC Slot: 14
	public virtual void CalculateSizeDelta() { }

	// RVA: 0x59BC438 Offset: 0x59BC438 VA: 0x59BC438 Slot: 15
	public virtual void RemoveDragScrollView() { }

	// RVA: 0x59BC55C Offset: 0x59BC55C VA: 0x59BC55C Slot: 16
	public virtual void AddDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x59BC5C0 Offset: 0x59BC5C0 VA: 0x59BC5C0 Slot: 17
	public virtual Vector2 GetParentSize() { }

	// RVA: 0x59BC650 Offset: 0x59BC650 VA: 0x59BC650 Slot: 18
	public virtual void SetParentHasChanged() { }

	// RVA: 0x59BC6AC Offset: 0x59BC6AC VA: 0x59BC6AC Slot: 19
	public virtual void SetLayer(int layer) { }

	// RVA: 0x59BC744 Offset: 0x59BC744 VA: 0x59BC744 Slot: 20
	public virtual Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59BC8AC Offset: 0x59BC8AC VA: 0x59BC8AC Slot: 21
	public virtual Vector3 GetActualPosition(UIHUDUGC_CustomHudController hud) { }

	// RVA: 0x59BC940 Offset: 0x59BC940 VA: 0x59BC940 Slot: 22
	public virtual bool SetActualPosition(UIHUDUGC_CustomHudController hud, Vector3 ap) { }

	// RVA: 0x59BC9D0 Offset: 0x59BC9D0 VA: 0x59BC9D0 Slot: 23
	public virtual void GetAnchorPositionByActualPosition(UIHUDUGC_CustomHudController hud, Vector3 s, Vector3 d, ref Vector3 src, ref Vector3 dst) { }

	// RVA: 0x59BCAA4 Offset: 0x59BCAA4 VA: 0x59BCAA4 Slot: 24
	public virtual Vector2 GetSizeDeltaBySize(Vector2 size) { }

	// RVA: 0x59BCB48 Offset: 0x59BCB48 VA: 0x59BCB48
	public void .ctor() { }
}
