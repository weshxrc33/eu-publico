// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudEasyList : UGCHudScrollView, IEasyList // TypeDefIndex: 33565
{

	// Fields
	private const int FILL_DIRECTION_HORIZONTAL = 0;
	private const int CONSTRAINT_FLEXIBLE = 0;
	private const int CONSTRAINT_FIXED_ROW = 1;
	private const int CONSTRAINT_FIXED_COLUMN = 2;
	private int m_FillDirection; // 0x168
	private Vector2 m_CellSize; // 0x16C
	private Vector2 m_Space; // 0x174
	private int m_Constraint; // 0x17C
	private int m_ConstraintCount; // 0x180
	private Vector2 m_OffsetUpDown; // 0x184
	private Vector2 m_OffsetLeftRight; // 0x18C
	private string m_CellPrefab; // 0x198
	private int m_ExtraCacheLineCount; // 0x1A0
	private bool m_AllowMultipleSelections; // 0x1A4
	private readonly List<object> m_DataList; // 0x1A8
	private readonly HashSet<int> m_SelectedDataIndices; // 0x1B0
	private UIEasyList m_EasyList; // 0x1B8
	private GameObject m_ListContainer; // 0x1C0
	private bool m_LayoutDirty; // 0x1C8
	private int m_VisibleFirst; // 0x1CC
	private int m_VisibleLast; // 0x1D0
	public Func<Transform, UGCHudEasyListItemController> CellFactory; // 0x1D8
	public Action<UGCHudEasyListItemController> CellDestroyed; // 0x1E0
	public Action<UGCHudEasyListItemController, int, object> CellBindData; // 0x1E8
	public Action<UGCHudEasyListItemController, int, int> CellClicked; // 0x1F0
	public Action<UGCHudEasyListItemController, int, int> CellSelected; // 0x1F8
	public Action<UGCHudEasyListItemController, int, int> CellUnselected; // 0x200
	public Action<UGCHudEasyListItemController, int, int> CellCancelSelect; // 0x208
	public Action<int, int> VisibleRangeChanged; // 0x210

	// Properties
	public Transform CellContainer { get; }
	public int FillDirection { get; set; }
	public Vector2 CellSize { get; set; }
	public Vector2 Space { get; set; }
	public int Constraint { get; set; }
	public int ConstraintCount { get; set; }
	public Vector2 OffsetUpDown { get; set; }
	public Vector2 OffsetLeftRight { get; set; }
	public string CellPrefab { get; set; }
	public int ExtraCacheLineCount { get; set; }
	public bool AllowMultipleSelections { get; set; }
	public List<object> DataList { get; }
	public int DataCount { get; }

	// Methods

	// RVA: 0x59CDD0C Offset: 0x59CDD0C VA: 0x59CDD0C
	public Transform get_CellContainer() { }

	// RVA: 0x59CDDE8 Offset: 0x59CDDE8 VA: 0x59CDDE8
	public int get_FillDirection() { }

	// RVA: 0x59CDE48 Offset: 0x59CDE48 VA: 0x59CDE48
	public void set_FillDirection(int value) { }

	// RVA: 0x59CDF74 Offset: 0x59CDF74 VA: 0x59CDF74
	public Vector2 get_CellSize() { }

	// RVA: 0x59CDFDC Offset: 0x59CDFDC VA: 0x59CDFDC
	public void set_CellSize(Vector2 value) { }

	// RVA: 0x59CE0D4 Offset: 0x59CE0D4 VA: 0x59CE0D4
	public Vector2 get_Space() { }

	// RVA: 0x59CE13C Offset: 0x59CE13C VA: 0x59CE13C
	public void set_Space(Vector2 value) { }

	// RVA: 0x59CE234 Offset: 0x59CE234 VA: 0x59CE234
	public int get_Constraint() { }

	// RVA: 0x59CE294 Offset: 0x59CE294 VA: 0x59CE294
	public void set_Constraint(int value) { }

	// RVA: 0x59CE35C Offset: 0x59CE35C VA: 0x59CE35C
	public int get_ConstraintCount() { }

	// RVA: 0x59CE3BC Offset: 0x59CE3BC VA: 0x59CE3BC
	public void set_ConstraintCount(int value) { }

	// RVA: 0x59CE484 Offset: 0x59CE484 VA: 0x59CE484
	public Vector2 get_OffsetUpDown() { }

	// RVA: 0x59CE4EC Offset: 0x59CE4EC VA: 0x59CE4EC
	public void set_OffsetUpDown(Vector2 value) { }

	// RVA: 0x59CE5E4 Offset: 0x59CE5E4 VA: 0x59CE5E4
	public Vector2 get_OffsetLeftRight() { }

	// RVA: 0x59CE64C Offset: 0x59CE64C VA: 0x59CE64C
	public void set_OffsetLeftRight(Vector2 value) { }

	// RVA: 0x59CE744 Offset: 0x59CE744 VA: 0x59CE744
	public string get_CellPrefab() { }

	// RVA: 0x59CE7A4 Offset: 0x59CE7A4 VA: 0x59CE7A4
	public void set_CellPrefab(string value) { }

	// RVA: 0x59CE964 Offset: 0x59CE964 VA: 0x59CE964
	public int get_ExtraCacheLineCount() { }

	// RVA: 0x59CE9C4 Offset: 0x59CE9C4 VA: 0x59CE9C4
	public void set_ExtraCacheLineCount(int value) { }

	// RVA: 0x59CEB18 Offset: 0x59CEB18 VA: 0x59CEB18
	public bool get_AllowMultipleSelections() { }

	// RVA: 0x59CEB78 Offset: 0x59CEB78 VA: 0x59CEB78
	public void set_AllowMultipleSelections(bool value) { }

	// RVA: 0x59CEEE0 Offset: 0x59CEEE0 VA: 0x59CEEE0
	public List<object> get_DataList() { }

	// RVA: 0x59CEF40 Offset: 0x59CEF40 VA: 0x59CEF40
	public int get_DataCount() { }

	// RVA: 0x59CEFC8 Offset: 0x59CEFC8 VA: 0x59CEFC8 Slot: 25
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59CF028 Offset: 0x59CF028 VA: 0x59CF028
	public void SetDataList(List<object> dataList) { }

	// RVA: 0x59CF17C Offset: 0x59CF17C VA: 0x59CF17C
	public object GetData(int dataIndex) { }

	// RVA: 0x59CDF10 Offset: 0x59CDF10 VA: 0x59CDF10
	private void MarkLayoutDirty() { }

	// RVA: 0x59CF254 Offset: 0x59CF254 VA: 0x59CF254
	private void OnViewSizeChanged() { }

	// RVA: 0x59CF2E0 Offset: 0x59CF2E0 VA: 0x59CF2E0 Slot: 33
	protected override void OnContentOriginChanged() { }

	// RVA: 0x59CF378 Offset: 0x59CF378 VA: 0x59CF378
	public void RefreshGrid(bool resetScroll) { }

	// RVA: 0x59CF828 Offset: 0x59CF828 VA: 0x59CF828
	private void EnsureEasyList() { }

	// RVA: 0x59CFDF4 Offset: 0x59CFDF4 VA: 0x59CFDF4
	private void ApplyContainerOffset(int contentOrigin) { }

	// RVA: 0x59CFBEC Offset: 0x59CFBEC VA: 0x59CFBEC
	private int CalculateColumns(float itemWidth, float itemHeight, bool verticalScroll) { }

	// RVA: 0x59D0114 Offset: 0x59D0114 VA: 0x59D0114 Slot: 35
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x59D03B0 Offset: 0x59D03B0 VA: 0x59D03B0 Slot: 36
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x59D0324 Offset: 0x59D0324 VA: 0x59D0324
	internal void SetupCellInteraction(UGCHudEasyListItemController cell) { }

	// RVA: 0x59D05C4 Offset: 0x59D05C4 VA: 0x59D05C4
	private bool TrySetupEasyCellTriggerButton(UGCHudEasyListItemController cell) { }

	// RVA: 0x59CE888 Offset: 0x59CE888 VA: 0x59CE888
	public void DestroyAllCells() { }

	// RVA: 0x59D0DB0 Offset: 0x59D0DB0 VA: 0x59D0DB0
	internal void NotifyCellBindData(UGCHudEasyListItemController cell, int dataIndex, object data) { }

	// RVA: 0x59D0E60 Offset: 0x59D0E60 VA: 0x59D0E60
	internal void HandleCellClick(UGCHudEasyListItemController cell) { }

	// RVA: 0x59D1448 Offset: 0x59D1448 VA: 0x59D1448
	public bool IsDataSelected(int dataIndex) { }

	// RVA: 0x59D14F0 Offset: 0x59D14F0 VA: 0x59D14F0
	public void SelectData(int dataIndex, bool scrollToCell) { }

	// RVA: 0x59D10A8 Offset: 0x59D10A8 VA: 0x59D10A8
	private void SelectDataInternal(int dataIndex, UGCHudEasyListItemController cell) { }

	// RVA: 0x59D18EC Offset: 0x59D18EC VA: 0x59D18EC
	public void UnselectData(int dataIndex) { }

	// RVA: 0x59CEC44 Offset: 0x59CEC44 VA: 0x59CEC44
	public void ClearSelection() { }

	// RVA: 0x59D1A70 Offset: 0x59D1A70 VA: 0x59D1A70
	public List<int> GetSelectedDataIndices() { }

	[IDTag(0)]
	// RVA: 0x59D17D8 Offset: 0x59D17D8 VA: 0x59D17D8
	public UGCHudEasyListItemController GetCellController(int dataIndex) { }

	[IDTag(1)]
	// RVA: 0x59D1B58 Offset: 0x59D1B58 VA: 0x59D1B58
	public UGCHudEasyListItemController GetCellController(int dataIndex, bool needScroll) { }

	// RVA: 0x59D1690 Offset: 0x59D1690 VA: 0x59D1690
	public bool ScrollToData(int dataIndex, float offset, bool restrict) { }

	// RVA: 0x59D1C74 Offset: 0x59D1C74 VA: 0x59D1C74
	public void GetVisibleRange(out int first, out int last) { }

	// RVA: 0x59D1E10 Offset: 0x59D1E10 VA: 0x59D1E10
	public bool IsDataIndexVisible(int dataIndex) { }

	// RVA: 0x59CF770 Offset: 0x59CF770 VA: 0x59CF770
	private void UpdateVisibleRange() { }

	// RVA: 0x59D1EB4 Offset: 0x59D1EB4 VA: 0x59D1EB4 Slot: 34
	protected override void LateUpdate() { }

	// RVA: 0x59D1F38 Offset: 0x59D1F38 VA: 0x59D1F38 Slot: 7
	public override void OnInternalInit() { }

	// RVA: 0x59D2104 Offset: 0x59D2104 VA: 0x59D2104 Slot: 8
	protected override void OnInternalDestroy() { }

	// RVA: 0x59D22B8 Offset: 0x59D22B8 VA: 0x59D22B8
	public void .ctor() { }

	// RVA: 0x59D248C Offset: 0x59D248C VA: 0x59D248C
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59D2494 Offset: 0x59D2494 VA: 0x59D2494
	public void <>iFixBaseProxy_OnContentOriginChanged() { }

	// RVA: 0x59D249C Offset: 0x59D249C VA: 0x59D249C
	public void <>iFixBaseProxy_LateUpdate() { }

	// RVA: 0x59D24A4 Offset: 0x59D24A4 VA: 0x59D24A4
	public void <>iFixBaseProxy_OnInternalInit() { }

	// RVA: 0x59D24AC Offset: 0x59D24AC VA: 0x59D24AC
	public void <>iFixBaseProxy_OnInternalDestroy() { }
}
