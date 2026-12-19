// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditResMgrPanelController : UIBaseController, IEasyList // TypeDefIndex: 18804
{

	// Fields
	private UIHudSceneEditResMgrPanelView m_View; // 0xB0
	private UIHudSceneEditResMgrPanelController.EViewState m_CurrentViewState; // 0xB8
	private UIUGCFliterSelectPanelController m_FliterPanelCtrl; // 0xC0
	private UIHudSceneDropdownListWithIconController m_SceneObjSortCtrl; // 0xC8
	private List<UGCFliterSelectTypeData> m_TypeFliterDataList; // 0xD0
	private List<UIHudSceneDropDownItemWithIconData> m_SceneObjSortFliterDataList; // 0xD8
	private List<SceneEditObjectBase> m_ObjList; // 0xE0
	private List<UIHudSceneEditResRowData> m_RowList; // 0xE8
	private HashSet<int> m_CollapsedSet; // 0xF0
	private const float EASYLIST_ITEM_WIDTH = 464;
	private const float EASYLIST_ITEM_HEIGHT = 54;
	private float m_ListScrollViewInitX; // 0xF8
	private float m_ListClipOffsetInitX; // 0xFC
	private UIModelSceneEdit m_Model; // 0x100
	private ulong m_OpenTime; // 0x108
	private const string m_AllTypeKey = "T_32_XH_REPLAY_ALL";
	private const string m_ScriptEditedKey = "T_34_M_WS_CARRYSCRIPT";
	private const string DEFAULT_TYPE_KEY = "T_38_WZY_WS_SORTBY";
	private const string LETTER_TYPE_KEY = "T_38_WZY_WS_FLETTER";
	private const string CREATE_TIME_TYPE_KEY = "T_38_WZY_WS_CREATTIME";
	private const string CREATE_OBJECT_TYPE_KEY = "T_38_WZY_WS_OBJECTTYPE";
	private const string GROUP_INDEX_TYPE_KEY = "T_38_WZY_WS_GROUPSORT";
	private uint m_CurrentSelctedTypeFliter; // 0x110
	private uint m_CurrentSelctedScriptedFliter; // 0x114
	private int m_CurrentSelectdSortFliter; // 0x118
	private string m_CurrentSearchText; // 0x120
	private bool m_IsFolded; // 0x128
	private EditorEntityData m_EntityData; // 0x130
	private bool m_RebuildDirty; // 0x138
	private bool m_IsRebuilding; // 0x139
	private Coroutine m_RebuildCoroutine; // 0x140
	private bool m_SelectAllToggle; // 0x148
	private bool m_OpenFliterPanel; // 0x149
	private BNOIPMIBMLF m_Game; // 0x150
	private SceneEditAgent m_Agent; // 0x158

	// Properties
	public SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x28E8E5C Offset: 0x28E8E5C VA: 0x28E8E5C
	public SceneEditAgent get_Agent() { }

	// RVA: 0x28E8F6C Offset: 0x28E8F6C VA: 0x28E8F6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x28E9018 Offset: 0x28E9018 VA: 0x28E9018 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x28E932C Offset: 0x28E932C VA: 0x28E932C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28EA21C Offset: 0x28EA21C VA: 0x28EA21C Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x28EA4F4 Offset: 0x28EA4F4 VA: 0x28EA4F4 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x28EA5E0 Offset: 0x28EA5E0 VA: 0x28EA5E0
	private void OnSceneEditNameChange(SceneEditObjectBase ctx) { }

	// RVA: 0x28EA9D8 Offset: 0x28EA9D8 VA: 0x28EA9D8
	private void OnOpenPaintModePanel() { }

	// RVA: 0x28EAAD4 Offset: 0x28EAAD4 VA: 0x28EAAD4
	private void OnItemPanelChanged(bool show, bool fold) { }

	// RVA: 0x28EABF4 Offset: 0x28EABF4 VA: 0x28EABF4
	private void OnHandleSceneEditChange() { }

	// RVA: 0x28EAC94 Offset: 0x28EAC94 VA: 0x28EAC94
	private void OnSceneEditRevoke() { }

	// RVA: 0x28EAD34 Offset: 0x28EAD34 VA: 0x28EAD34
	private void OnWorkShopSceneRefresh(UiHudSceneeditSceneRefreshContext ctx) { }

	// RVA: 0x28EADEC Offset: 0x28EADEC VA: 0x28EADEC
	private void SelectObject(int id) { }

	[IDTag(1)]
	// RVA: 0x28EB11C Offset: 0x28EB11C VA: 0x28EB11C
	private void ShowPanel() { }

	// RVA: 0x28EB2F0 Offset: 0x28EB2F0 VA: 0x28EB2F0
	private void HidePanel() { }

	// RVA: 0x28EB4C0 Offset: 0x28EB4C0 VA: 0x28EB4C0
	private void PanelToggleShow() { }

	// RVA: 0x28EB5C8 Offset: 0x28EB5C8 VA: 0x28EB5C8
	private void PanelToggleHide() { }

	[IDTag(0)]
	// RVA: 0x28EB740 Offset: 0x28EB740 VA: 0x28EB740
	private void ShowPanel(bool notifyshowActionListPanel) { }

	// RVA: 0x28EB9AC Offset: 0x28EB9AC VA: 0x28EB9AC
	private void OnBtnCloseClick() { }

	// RVA: 0x28EB3F4 Offset: 0x28EB3F4 VA: 0x28EB3F4
	private void OnToggleBtnClick() { }

	// RVA: 0x28EB224 Offset: 0x28EB224 VA: 0x28EB224
	private void OnToggleBtnReverseClick() { }

	// RVA: 0x28EBA20 Offset: 0x28EBA20 VA: 0x28EBA20
	private void OnTweenFinished() { }

	// RVA: 0x28EBA88 Offset: 0x28EBA88 VA: 0x28EBA88
	private void OnSortBtnClick() { }

	// RVA: 0x28EBC3C Offset: 0x28EBC3C VA: 0x28EBC3C
	private void RefreshObjGridList() { }

	// RVA: 0x28ECD10 Offset: 0x28ECD10 VA: 0x28ECD10
	private void BuildRowList() { }

	// RVA: 0x28ED06C Offset: 0x28ED06C VA: 0x28ED06C
	private void AppendRow(SceneEditObjectBase obj, int depth) { }

	// RVA: 0x28ECEBC Offset: 0x28ECEBC VA: 0x28ECEBC
	private void RefreshEasyList(bool resetScroll) { }

	// RVA: 0x28ED3F8 Offset: 0x28ED3F8 VA: 0x28ED3F8
	private void RestoreListHorizontalPos() { }

	// RVA: 0x28ED5B4 Offset: 0x28ED5B4 VA: 0x28ED5B4
	private int FindRowIndex(SceneEditObjectBase obj) { }

	// RVA: 0x28EC3D4 Offset: 0x28EC3D4 VA: 0x28EC3D4
	private bool CheckFilter(SceneEditObjectBase obj) { }

	// RVA: 0x28ED718 Offset: 0x28ED718 VA: 0x28ED718
	private void RefreshSortSprite() { }

	// RVA: 0x28ECA84 Offset: 0x28ECA84 VA: 0x28ECA84
	private void SortObjectList(List<SceneEditObjectBase> objectList) { }

	// RVA: 0x28ED958 Offset: 0x28ED958 VA: 0x28ED958
	private string GetEditObjectName(SceneEditObjectBase data) { }

	// RVA: 0x28EBF70 Offset: 0x28EBF70 VA: 0x28EBF70
	private List<SceneEditObjectBase> CollectAllSceneEditObjects(BNOIPMIBMLF game) { }

	// RVA: 0x28EA040 Offset: 0x28EA040 VA: 0x28EA040
	private void InitPopMenus() { }

	// RVA: 0x28EDE5C Offset: 0x28EDE5C VA: 0x28EDE5C
	private void GenerateSortFliterMenuData() { }

	// RVA: 0x28EDABC Offset: 0x28EDABC VA: 0x28EDABC
	private void InitFliterPanel() { }

	// RVA: 0x28EEE3C Offset: 0x28EEE3C VA: 0x28EEE3C
	private void OnFliterMaskClick() { }

	// RVA: 0x28EF060 Offset: 0x28EF060 VA: 0x28EF060
	private void OnFliterConfirmClick() { }

	// RVA: 0x28EF2A4 Offset: 0x28EF2A4 VA: 0x28EF2A4
	private void OnFliterToggleClick() { }

	// RVA: 0x28EF3A0 Offset: 0x28EF3A0 VA: 0x28EF3A0
	private void OnMultiSelectToggleClick() { }

	// RVA: 0x28EF798 Offset: 0x28EF798 VA: 0x28EF798
	private void SetMultiSelectToggle(bool selected) { }

	// RVA: 0x28EEB0C Offset: 0x28EEB0C VA: 0x28EEB0C
	private UGCFliterSelectTypeData GenerateScriptFliterTypeData() { }

	// RVA: 0x28EE694 Offset: 0x28EE694 VA: 0x28EE694
	private UGCFliterSelectTypeData GenerateTypeFliterTypeData() { }

	// RVA: 0x28EF82C Offset: 0x28EF82C VA: 0x28EF82C
	private void OnSortFliterSelected(object value) { }

	// RVA: 0x28EFAF4 Offset: 0x28EFAF4 VA: 0x28EFAF4
	private void OnBtnClearClick() { }

	// RVA: 0x28EFBE8 Offset: 0x28EFBE8 VA: 0x28EFBE8
	private void OnMultiSelectBtnClick() { }

	// RVA: 0x28EFCC8 Offset: 0x28EFCC8 VA: 0x28EFCC8
	private void OnBtnSearchClick() { }

	// RVA: 0x28EA0B0 Offset: 0x28EA0B0 VA: 0x28EA0B0
	private void RefreshClearSearchBtn() { }

	// RVA: 0x28EFE3C Offset: 0x28EFE3C VA: 0x28EFE3C
	private void OnResMgrModeChanged(bool active, bool flag1) { }

	// RVA: 0x28EFFA0 Offset: 0x28EFFA0 VA: 0x28EFFA0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x28F0078 Offset: 0x28F0078 VA: 0x28F0078
	private void OnClickItemCallback(UIHudSceneEditResNodeItemController item) { }

	// RVA: 0x28F0468 Offset: 0x28F0468 VA: 0x28F0468
	private void OnExpandItemCallback(UIHudSceneEditResNodeItemController item) { }

	// RVA: 0x28F0684 Offset: 0x28F0684 VA: 0x28F0684
	private void OnItemVisibleChanged() { }

	// RVA: 0x28EA158 Offset: 0x28EA158 VA: 0x28EA158
	private void SetViewState(UIHudSceneEditResMgrPanelController.EViewState state) { }

	// RVA: 0x28F0724 Offset: 0x28F0724 VA: 0x28F0724
	private void RefreshViewState() { }

	// RVA: 0x28F024C Offset: 0x28F024C VA: 0x28F024C
	private void RefreshMultiSelectBtnTxt() { }

	// RVA: 0x28E92B4 Offset: 0x28E92B4 VA: 0x28E92B4
	private void RefreshPanel(bool needRebuild) { }

	// RVA: 0x28F07DC Offset: 0x28F07DC VA: 0x28F07DC
	private void MarkRebuildDirty() { }

	[IteratorStateMachine]
	// RVA: 0x28F0C70 Offset: 0x28F0C70 VA: 0x28F0C70
	private IEnumerator DeferredRebuild() { }

	// RVA: 0x28E922C Offset: 0x28E922C VA: 0x28E922C
	private void StopRebuildCoroutine() { }

	// RVA: 0x28F0D4C Offset: 0x28F0D4C VA: 0x28F0D4C
	private void RebuildPanelImmediate() { }

	// RVA: 0x28F0890 Offset: 0x28F0890 VA: 0x28F0890
	private void RefreshSelectionState() { }

	// RVA: 0x28F0F48 Offset: 0x28F0F48 VA: 0x28F0F48
	private void OnSelectionChanged() { }

	// RVA: 0x28F0FE8 Offset: 0x28F0FE8 VA: 0x28F0FE8
	private void OnSelectionModeChanged() { }

	// RVA: 0x28F1090 Offset: 0x28F1090 VA: 0x28F1090
	private void OnHierarchyChanged(bool needRebuild) { }

	// RVA: 0x28F1144 Offset: 0x28F1144 VA: 0x28F1144
	private void OnGroupChanged() { }

	// RVA: 0x28F11E8 Offset: 0x28F11E8 VA: 0x28F11E8
	private void OnAddObject() { }

	// RVA: 0x28F1288 Offset: 0x28F1288 VA: 0x28F1288
	public void .ctor() { }

	// RVA: 0x28F14B0 Offset: 0x28F14B0 VA: 0x28F14B0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x28F14B8 Offset: 0x28F14B8 VA: 0x28F14B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28F14C0 Offset: 0x28F14C0 VA: 0x28F14C0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EViewState // TypeDefIndex: 18795
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditResMgrPanelController.EViewState Normal = 0;
	public const UIHudSceneEditResMgrPanelController.EViewState MultiSelect = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EScriptFliterType // TypeDefIndex: 18796
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditResMgrPanelController.EScriptFliterType All = 0;
	public const UIHudSceneEditResMgrPanelController.EScriptFliterType Scripted = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESortFliterType // TypeDefIndex: 18797
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditResMgrPanelController.ESortFliterType None = 0;
	public const UIHudSceneEditResMgrPanelController.ESortFliterType Letter = 1;
	public const UIHudSceneEditResMgrPanelController.ESortFliterType Date = 2;
	public const UIHudSceneEditResMgrPanelController.ESortFliterType ItemType = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18798
{

	// Fields
	public static readonly UIHudSceneEditResMgrPanelController.<>c <>9; // 0x0
	public static Comparison<SceneEditObjectBase> <>9__72_0; // 0x8

	// Methods

	// RVA: 0x28F14C8 Offset: 0x28F14C8 VA: 0x28F14C8
	private static void .cctor() { }

	// RVA: 0x28F152C Offset: 0x28F152C VA: 0x28F152C
	public void .ctor() { }

	// RVA: 0x28F1534 Offset: 0x28F1534 VA: 0x28F1534
	internal int <CollectAllSceneEditObjects>b__72_0(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 18799
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x28EB114 Offset: 0x28EB114 VA: 0x28EB114
	public void .ctor() { }

	// RVA: 0x28F15C8 Offset: 0x28F15C8 VA: 0x28F15C8
	internal bool <SelectObject>b__0(UIHudSceneEditResRowData r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 18800
{

	// Fields
	public UIHudSceneEditResMgrPanelController <>4__this; // 0x10
	public int direction; // 0x18

	// Methods

	// RVA: 0x28ED940 Offset: 0x28ED940 VA: 0x28ED940
	public void .ctor() { }

	// RVA: 0x28F1688 Offset: 0x28F1688 VA: 0x28F1688
	internal int <SortObjectList>b__0(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_1 // TypeDefIndex: 18801
{

	// Fields
	public int direction; // 0x10

	// Methods

	// RVA: 0x28ED948 Offset: 0x28ED948 VA: 0x28ED948
	public void .ctor() { }

	// RVA: 0x28F16F0 Offset: 0x28F16F0 VA: 0x28F16F0
	internal int <SortObjectList>b__1(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_2 // TypeDefIndex: 18802
{

	// Fields
	public int direction; // 0x10

	// Methods

	// RVA: 0x28ED950 Offset: 0x28ED950 VA: 0x28ED950
	public void .ctor() { }

	// RVA: 0x28F1754 Offset: 0x28F1754 VA: 0x28F1754
	internal int <SortObjectList>b__2(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DeferredRebuild>d__98 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18803
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSceneEditResMgrPanelController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x28F0D20 Offset: 0x28F0D20 VA: 0x28F0D20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x28F17B8 Offset: 0x28F17B8 VA: 0x28F17B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x28F17BC Offset: 0x28F17BC VA: 0x28F17BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x28F186C Offset: 0x28F186C VA: 0x28F186C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x28F1874 Offset: 0x28F1874 VA: 0x28F1874 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x28F18B4 Offset: 0x28F18B4 VA: 0x28F18B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
