// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_EasyListController : UIHUDUGC_ScrollViewController // TypeDefIndex: 19586
{

	// Fields
	private UGCHudEasyListRepItem m_EasyListCmpt; // 0xC8
	private UGCHudEasyList m_EasyList; // 0xD0
	private string m_CellPrefabAssetID; // 0xD8
	private readonly object[] m_CellBindEventArgs; // 0xE0
	private readonly object[] m_CellEventArgs; // 0xE8
	private readonly object[] m_VisibleRangeEventArgs; // 0xF0

	// Properties
	public UGCHudEasyList EasyList { get; }

	// Methods

	// RVA: 0x2C51118 Offset: 0x2C51118 VA: 0x2C51118 Slot: 27
	public override bool IsChildPositionManaged(UIHUDUGC_BaseController child) { }

	// RVA: 0x2C511F4 Offset: 0x2C511F4 VA: 0x2C511F4 Slot: 6
	protected override void InitEntityData() { }

	// RVA: 0x2C51644 Offset: 0x2C51644 VA: 0x2C51644 Slot: 8
	protected override void OnDestroy() { }

	// RVA: 0x2C517C8 Offset: 0x2C517C8 VA: 0x2C517C8 Slot: 9
	public override void DestroyEntity() { }

	// RVA: 0x2C5183C Offset: 0x2C5183C VA: 0x2C5183C Slot: 16
	protected override void InitWidget() { }

	// RVA: 0x2C51CA0 Offset: 0x2C51CA0 VA: 0x2C51CA0 Slot: 17
	protected override void RefreshWidgetInfo() { }

	// RVA: 0x2C52940 Offset: 0x2C52940 VA: 0x2C52940
	public UGCHudEasyList get_EasyList() { }

	// RVA: 0x2C51E64 Offset: 0x2C51E64 VA: 0x2C51E64
	private void OnFillDirectionChanged(int cur) { }

	// RVA: 0x2C51F58 Offset: 0x2C51F58 VA: 0x2C51F58
	private void OnCellSizeChanged(Vector2 cur) { }

	// RVA: 0x2C52058 Offset: 0x2C52058 VA: 0x2C52058
	private void OnSpaceChanged(Vector2 cur) { }

	// RVA: 0x2C52158 Offset: 0x2C52158 VA: 0x2C52158
	private void OnConstraintChanged(int cur) { }

	// RVA: 0x2C5224C Offset: 0x2C5224C VA: 0x2C5224C
	private void OnConstraintCountChanged(int cur) { }

	// RVA: 0x2C52340 Offset: 0x2C52340 VA: 0x2C52340
	private void OnOffsetUpDownChanged(Vector2 cur) { }

	// RVA: 0x2C52440 Offset: 0x2C52440 VA: 0x2C52440
	private void OnOffsetLeftRightChanged(Vector2 cur) { }

	// RVA: 0x2C52728 Offset: 0x2C52728 VA: 0x2C52728
	private void OnCellPrefabChanged(string cur) { }

	// RVA: 0x2C52540 Offset: 0x2C52540 VA: 0x2C52540
	private void OnExtraCacheLineCountChanged(int cur) { }

	// RVA: 0x2C52634 Offset: 0x2C52634 VA: 0x2C52634
	private void OnAllowMultipleSelectionsChanged(bool cur) { }

	// RVA: 0x2C52838 Offset: 0x2C52838 VA: 0x2C52838
	private void OnDataListChanged(List<object> cur) { }

	// RVA: 0x2C529A0 Offset: 0x2C529A0 VA: 0x2C529A0
	private bool IsValidDataIndex(int dataIndex) { }

	// RVA: 0x2C52A84 Offset: 0x2C52A84 VA: 0x2C52A84
	private bool TryGetEasyListEntity(out UGCLogicEntity entity) { }

	// RVA: 0x2C52B7C Offset: 0x2C52B7C VA: 0x2C52B7C
	private bool TryGetCellEntity(UGCHudEasyListItemController cell, out UGCLogicEntity cellEntity) { }

	// RVA: 0x2C52D14 Offset: 0x2C52D14 VA: 0x2C52D14
	private void DispatchEasyListEvent(int eventType, object[] args) { }

	// RVA: 0x2C52DD0 Offset: 0x2C52DD0 VA: 0x2C52DD0
	private void OnCellBindData(UGCHudEasyListItemController cell, int dataIndex, object data) { }

	// RVA: 0x2C52F88 Offset: 0x2C52F88 VA: 0x2C52F88
	private void OnCellClicked(UGCHudEasyListItemController cell, int cellIndex, int dataIndex) { }

	// RVA: 0x2C53208 Offset: 0x2C53208 VA: 0x2C53208
	private void OnCellSelected(UGCHudEasyListItemController cell, int cellIndex, int dataIndex) { }

	// RVA: 0x2C5329C Offset: 0x2C5329C VA: 0x2C5329C
	private void OnCellUnselected(UGCHudEasyListItemController cell, int cellIndex, int dataIndex) { }

	// RVA: 0x2C53330 Offset: 0x2C53330 VA: 0x2C53330
	private void OnCellCancelSelect(UGCHudEasyListItemController cell, int cellIndex, int dataIndex) { }

	// RVA: 0x2C5301C Offset: 0x2C5301C VA: 0x2C5301C
	private void DispatchCellEvent(int eventType, UGCHudEasyListItemController cell, int cellIndex, int dataIndex) { }

	// RVA: 0x2C533C4 Offset: 0x2C533C4 VA: 0x2C533C4
	private void OnVisibleRangeChanged(int firstDataIndex, int lastDataIndex) { }

	// RVA: 0x2C53538 Offset: 0x2C53538 VA: 0x2C53538
	private UGCHudEasyListItemController CreateCellInstance(Transform parent) { }

	// RVA: 0x2C53A2C Offset: 0x2C53A2C VA: 0x2C53A2C
	private void OnCellInstanceDestroyed(UGCHudEasyListItemController cell) { }

	// RVA: 0x2C516D4 Offset: 0x2C516D4 VA: 0x2C516D4
	private void DestroyAllCells() { }

	// RVA: 0x2C53C68 Offset: 0x2C53C68 VA: 0x2C53C68
	public void .ctor() { }

	// RVA: 0x2C53D10 Offset: 0x2C53D10 VA: 0x2C53D10
	public bool <>iFixBaseProxy_IsChildPositionManaged(UIHUDUGC_BaseController P0) { }

	// RVA: 0x2C53D18 Offset: 0x2C53D18 VA: 0x2C53D18
	public void <>iFixBaseProxy_InitEntityData() { }

	// RVA: 0x2C53D20 Offset: 0x2C53D20 VA: 0x2C53D20
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x2C53D28 Offset: 0x2C53D28 VA: 0x2C53D28
	public void <>iFixBaseProxy_DestroyEntity() { }

	// RVA: 0x2C53D30 Offset: 0x2C53D30 VA: 0x2C53D30
	public void <>iFixBaseProxy_InitWidget() { }

	// RVA: 0x2C53D38 Offset: 0x2C53D38 VA: 0x2C53D38
	public void <>iFixBaseProxy_RefreshWidgetInfo() { }
}
