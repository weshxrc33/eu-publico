// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_ScrollViewCulling : MonoBehaviour // TypeDefIndex: 19664
{

	// Fields
	private const float DefaultPreloadDistance = 50;
	private const int MaxChunksPerItem = 64;
	private readonly Dictionary<UIHUDUGC_BaseController, UIHUDUGC_ScrollViewCulling.CullingItem> m_Items; // 0x20
	private readonly Dictionary<int, List<UIHUDUGC_ScrollViewCulling.CullingItem>> m_ChunkItems; // 0x28
	private readonly HashSet<UIHUDUGC_BaseController> m_DirtyItems; // 0x30
	private readonly HashSet<UIHUDUGC_ScrollViewCulling.CullingItem> m_VisibleChunkChangedItems; // 0x38
	private readonly HashSet<UIHUDUGC_BaseController> m_ObservedControllers; // 0x40
	private UGCHudScrollView m_ScrollView; // 0x48
	private UIHUDUGC_ScrollViewController m_Controller; // 0x50
	private Transform m_ContentTransform; // 0x58
	private bool m_Initialized; // 0x60
	private bool m_CullingActive; // 0x61
	private bool m_HasVisibleRange; // 0x62
	private bool m_VisibleRangeDirty; // 0x63
	private int m_FirstVisibleChunk; // 0x64
	private int m_LastVisibleChunk; // 0x68
	[SerializeField]
	private bool m_EnableCulling; // 0x6C
	[SerializeField]
	private float m_PreloadDistance; // 0x70

	// Methods

	// RVA: 0x2CABF88 Offset: 0x2CABF88 VA: 0x2CABF88
	public void Initialize(UGCHudScrollView scrollView, UIHUDUGC_ScrollViewController controller) { }

	// RVA: 0x2CA95D0 Offset: 0x2CA95D0 VA: 0x2CA95D0
	public void Shutdown() { }

	// RVA: 0x2CAC2E8 Offset: 0x2CAC2E8 VA: 0x2CAC2E8
	public void RegisterSubtree(UIHUDUGC_BaseController root) { }

	// RVA: 0x2CAC374 Offset: 0x2CAC374 VA: 0x2CAC374
	public void RebuildForScrollAxisChange() { }

	// RVA: 0x2CACEB8 Offset: 0x2CACEB8 VA: 0x2CACEB8
	public void RegisterItem(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAD21C Offset: 0x2CAD21C VA: 0x2CAD21C
	public void UnregisterItem(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAD894 Offset: 0x2CAD894 VA: 0x2CAD894
	private void LateUpdate() { }

	// RVA: 0x2CADDF4 Offset: 0x2CADDF4 VA: 0x2CADDF4
	private void OnObservedChildAdded(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CADE80 Offset: 0x2CADE80 VA: 0x2CADE80
	private void OnObservedChildRemoved(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAE0B8 Offset: 0x2CAE0B8 VA: 0x2CAE0B8
	private void OnObservedControllerDestroyed(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAE144 Offset: 0x2CAE144 VA: 0x2CAE144
	private void OnItemChanged(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAE23C Offset: 0x2CAE23C VA: 0x2CAE23C
	private void OnItemDestroyed(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAD438 Offset: 0x2CAD438 VA: 0x2CAD438
	private void RegisterItemEvents(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CAC6F0 Offset: 0x2CAC6F0 VA: 0x2CAC6F0
	private void UnregisterItemEvents(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CACB78 Offset: 0x2CACB78 VA: 0x2CACB78
	private void SyncSubtree(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CADF0C Offset: 0x2CADF0C VA: 0x2CADF0C
	private void DetachSubtree(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAE2A8 Offset: 0x2CAE2A8 VA: 0x2CAE2A8
	private void ObserveController(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAE43C Offset: 0x2CAE43C VA: 0x2CAE43C
	private void UnobserveController(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CAC8E8 Offset: 0x2CAC8E8 VA: 0x2CAC8E8
	private void ClearObservedControllers() { }

	// RVA: 0x2CAD084 Offset: 0x2CAD084 VA: 0x2CAD084
	private bool ShouldManageController(UIHUDUGC_BaseController controller) { }

	// RVA: 0x2CACD5C Offset: 0x2CACD5C VA: 0x2CACD5C
	private void UpdateCullingActive() { }

	// RVA: 0x2CAD94C Offset: 0x2CAD94C VA: 0x2CAD94C
	private void ProcessDirtyItems() { }

	// RVA: 0x2CAEF58 Offset: 0x2CAEF58 VA: 0x2CAEF58
	private void OnClipMove(UIPanel panel) { }

	// RVA: 0x2CADB4C Offset: 0x2CADB4C VA: 0x2CADB4C
	private bool HasVisibleRangeSourceChanged() { }

	// RVA: 0x2CADD48 Offset: 0x2CADD48 VA: 0x2CADD48
	private void UpdateVisibleChunks() { }

	// RVA: 0x2CAEFC4 Offset: 0x2CAEFC4 VA: 0x2CAEFC4
	private bool GetVisibleChunkRange(out int first, out int last) { }

	// RVA: 0x2CAE99C Offset: 0x2CAE99C VA: 0x2CAE99C
	private void RebuildItemChunks(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CAFAE4 Offset: 0x2CAFAE4 VA: 0x2CAFAE4
	private bool TryGetItemBounds(UIHUDUGC_ScrollViewCulling.CullingItem item, out Bounds bounds) { }

	// RVA: 0x2CAD580 Offset: 0x2CAD580 VA: 0x2CAD580
	private void EnsureItemWidgets(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CAFA78 Offset: 0x2CAFA78 VA: 0x2CAFA78
	private void ClearItemBounds(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CAF4EC Offset: 0x2CAF4EC VA: 0x2CAF4EC
	private bool TryGetVisibleBounds(out Bounds bounds) { }

	// RVA: 0x2CAD720 Offset: 0x2CAD720 VA: 0x2CAD720
	private void RemoveItemFromChunks(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CAF1F0 Offset: 0x2CAF1F0 VA: 0x2CAF1F0
	private void RebuildVisibleChunkRefs(int oldFirst, int oldLast, bool hadVisibleRange) { }

	// RVA: 0x2CAFFA0 Offset: 0x2CAFFA0 VA: 0x2CAFFA0
	private void UpdateVisibleChunkRangeDelta(int rangeFirst, int rangeLast, int excludeFirst, int excludeLast, int delta) { }

	// RVA: 0x2CB00B4 Offset: 0x2CB00B4 VA: 0x2CB00B4
	private void UpdateVisibleChunkRef(int chunk, int delta) { }

	// RVA: 0x2CAE610 Offset: 0x2CAE610 VA: 0x2CAE610
	private void SetAllItemsVisible() { }

	// RVA: 0x2CAE80C Offset: 0x2CAE80C VA: 0x2CAE80C
	private void ApplyAllItemVisibility() { }

	// RVA: 0x2CAFDC0 Offset: 0x2CAFDC0 VA: 0x2CAFDC0
	private void ApplyItemVisibility(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CB028C Offset: 0x2CB028C VA: 0x2CB028C
	private bool ShouldItemBeVisibleInCurrentRange(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CACE08 Offset: 0x2CACE08 VA: 0x2CACE08
	private void SetItemVisible(UIHUDUGC_ScrollViewCulling.CullingItem item, bool visible, bool forceApply = false) { }

	// RVA: 0x2CAD678 Offset: 0x2CAD678 VA: 0x2CAD678
	private void ApplyItemPresentation(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CAC838 Offset: 0x2CAC838 VA: 0x2CAC838
	private void RestoreItemPresentation(UIHUDUGC_ScrollViewCulling.CullingItem item) { }

	// RVA: 0x2CB0324 Offset: 0x2CB0324 VA: 0x2CB0324
	private void ApplyItemSkipUpdate(UIHUDUGC_ScrollViewCulling.CullingItem item, bool skipUpdate) { }

	// RVA: 0x2CAF81C Offset: 0x2CAF81C VA: 0x2CAF81C
	private void GetAxisMinMax(Bounds bounds, out float min, out float max) { }

	// RVA: 0x2CAF904 Offset: 0x2CAF904 VA: 0x2CAF904
	private float GetChunkSize() { }

	// RVA: 0x2CB04A4 Offset: 0x2CB04A4 VA: 0x2CB04A4
	private bool UseHorizontalAxis() { }

	// RVA: 0x2CB0638 Offset: 0x2CB0638 VA: 0x2CB0638
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CullingItem // TypeDefIndex: 19663
{

	// Fields
	public UIHUDUGC_BaseController Controller; // 0x10
	public int MinChunk; // 0x18
	public int MaxChunk; // 0x1C
	public int VisibleChunkRefCount; // 0x20
	public bool Mapped; // 0x24
	public Bounds Bounds; // 0x28
	public bool HasBounds; // 0x40
	public bool Visible; // 0x41
	public bool WidgetsDirty; // 0x42
	public bool SkipUpdateApplied; // 0x43
	public readonly List<UIWidget> Widgets; // 0x48

	// Methods

	// RVA: 0x2CAD3A4 Offset: 0x2CAD3A4 VA: 0x2CAD3A4
	public void .ctor() { }
}
