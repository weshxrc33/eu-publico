// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditInspectorController : UIBaseController // TypeDefIndex: 18514
{

	// Fields
	private UIHudSceneEditInspectorView m_View; // 0xB0
	public SceneEditObjectBase TargetObj; // 0xB8
	private bool m_IsGraphEnabled; // 0xC0
	private Dictionary<long, UIHudSceneEditInspectorCompController> m_InspectorCompCtrls; // 0xC8
	private Dictionary<long, UIHudSceneEditInspectorAddableCompItemController> m_AddableCompItemCtrls; // 0xD0
	private Action m_CloseBtnCallback; // 0xD8
	private bool m_IsBasic; // 0xE0
	private bool m_BasicResetPositionNeeded; // 0xE1
	private bool m_AdvancedResetPositionNeeded; // 0xE2
	private SceneEditAgent m_Agent; // 0xE8

	// Properties
	protected SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x27CF884 Offset: 0x27CF884 VA: 0x27CF884
	protected SceneEditAgent get_Agent() { }

	// RVA: 0x27CF994 Offset: 0x27CF994 VA: 0x27CF994
	public static ResourceID GetResourceID() { }

	// RVA: 0x27CFA48 Offset: 0x27CFA48 VA: 0x27CFA48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27D01C0 Offset: 0x27D01C0 VA: 0x27D01C0 Slot: 39
	public override void Show() { }

	// RVA: 0x27D0290 Offset: 0x27D0290 VA: 0x27D0290 Slot: 40
	public override void Hide() { }

	// RVA: 0x27D0390 Offset: 0x27D0390 VA: 0x27D0390
	private void OnInspectorReposition() { }

	// RVA: 0x27D0420 Offset: 0x27D0420 VA: 0x27D0420
	private void OnBasicReposition() { }

	// RVA: 0x27D0514 Offset: 0x27D0514 VA: 0x27D0514
	private void OnAdvancedReposition() { }

	// RVA: 0x27D0608 Offset: 0x27D0608 VA: 0x27D0608
	private void OnAddableCompRefresh() { }

	// RVA: 0x27D36D0 Offset: 0x27D36D0 VA: 0x27D36D0
	private void BuildAddableCompUI() { }

	// RVA: 0x27D3A1C Offset: 0x27D3A1C VA: 0x27D3A1C
	private void OnAdjustTypeChange() { }

	// RVA: 0x27D4A94 Offset: 0x27D4A94 VA: 0x27D4A94
	private void OnSelectedObjChanged() { }

	// RVA: 0x27D3C48 Offset: 0x27D3C48 VA: 0x27D3C48
	public void RefreshItemInfo() { }

	// RVA: 0x27D1684 Offset: 0x27D1684 VA: 0x27D1684
	public long[] GetComponentIDs() { }

	// RVA: 0x27D1ECC Offset: 0x27D1ECC VA: 0x27D1ECC
	private void BuildComponentUI(long id, bool isRemovable = false) { }

	// RVA: 0x27D4F58 Offset: 0x27D4F58 VA: 0x27D4F58
	private UIHudSceneEditInspectorCompController BuildDefaultComponentUI(long id, bool isRemovable, InspectorCraftlandConfig_Default data, Transform root, UGCTypeMap typeMap) { }

	// RVA: 0x27D4D58 Offset: 0x27D4D58 VA: 0x27D4D58
	private void SetComponentExpandState(UIHudSceneEditInspectorCompController ctrl, bool expand) { }

	// RVA: 0x27D5188 Offset: 0x27D5188 VA: 0x27D5188
	public void OnOpenGraphButtonClick() { }

	// RVA: 0x27D53D4 Offset: 0x27D53D4 VA: 0x27D53D4
	public void SetCloseBtnCallback(Action closeBtnCallback) { }

	// RVA: 0x27D5444 Offset: 0x27D5444 VA: 0x27D5444
	private void OnCloseButtonClick() { }

	// RVA: 0x27D5510 Offset: 0x27D5510 VA: 0x27D5510
	public UIWidget GetTutorialCloseButtonWidget() { }

	// RVA: 0x27D5610 Offset: 0x27D5610 VA: 0x27D5610
	private void OnToggleSetUp(UIToggleButton selectBtn) { }

	// RVA: 0x27D57DC Offset: 0x27D57DC VA: 0x27D57DC
	private void PlayToggleAudio() { }

	// RVA: 0x27D58EC Offset: 0x27D58EC VA: 0x27D58EC
	private void OnEditNameClick() { }

	// RVA: 0x27D5960 Offset: 0x27D5960 VA: 0x27D5960
	private void OnAddableCompItemClick() { }

	// RVA: 0x27D59FC Offset: 0x27D59FC VA: 0x27D59FC
	private void OnAddableCompItemClose() { }

	// RVA: 0x27D5A70 Offset: 0x27D5A70 VA: 0x27D5A70
	private void OnAddableComponentsDetailsClick() { }

	// RVA: 0x27D5B68 Offset: 0x27D5B68 VA: 0x27D5B68
	private void OnNameReset() { }

	// RVA: 0x27D5C98 Offset: 0x27D5C98 VA: 0x27D5C98
	private void OnNameSubmit() { }

	// RVA: 0x27D6074 Offset: 0x27D6074 VA: 0x27D6074
	public void RefreshSingleUIByConfig(ItemEditAttributeUIData_V2 uiData) { }

	// RVA: 0x27D6254 Offset: 0x27D6254 VA: 0x27D6254
	public void ReplaceUIByConfig(string entityType, int startIndex, List<ItemEditAttributeUIData_V2> uidataList, List<HOCIJMPEOIB.BMEFCIDPBFG> secondLevelUIDataList) { }

	// RVA: 0x27D186C Offset: 0x27D186C VA: 0x27D186C
	private List<long> SortComponentIDsByGroupOrder(IEnumerable<long> componentIDs) { }

	// RVA: 0x27D24D0 Offset: 0x27D24D0 VA: 0x27D24D0
	private void ReorderUIControllersByGroupOrder(IEnumerable<long> componentIDs, bool isBasicTab = true) { }

	// RVA: 0x27D26A0 Offset: 0x27D26A0 VA: 0x27D26A0
	private void CheckAndSetComponentConflicts() { }

	// RVA: 0x27D3558 Offset: 0x27D3558 VA: 0x27D3558
	private void RefreshEmptyTips() { }

	// RVA: 0x27D66B4 Offset: 0x27D66B4 VA: 0x27D66B4
	private void SetComponentConflictTip(UIHudSceneEditInspectorCompController ctrl, bool hasConflict, string conflictInfo) { }

	// RVA: 0x27D646C Offset: 0x27D646C VA: 0x27D646C
	private HashSet<long> GetAllCurrentComponentIDs() { }

	// RVA: 0x27D6910 Offset: 0x27D6910 VA: 0x27D6910
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x27D6A28 Offset: 0x27D6A28 VA: 0x27D6A28
	private bool <OnAddableCompRefresh>b__19_0(long id) { }

	[CompilerGenerated]
	// RVA: 0x27D6A94 Offset: 0x27D6A94 VA: 0x27D6A94
	private bool <OnAddableCompRefresh>b__19_1(long id) { }

	[CompilerGenerated]
	// RVA: 0x27D6AF8 Offset: 0x27D6AF8 VA: 0x27D6AF8
	private bool <RefreshEmptyTips>b__46_0(KeyValuePair<long, UIHudSceneEditInspectorCompController> kvp) { }

	// RVA: 0x27D6BB0 Offset: 0x27D6BB0 VA: 0x27D6BB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27D6BB8 Offset: 0x27D6BB8 VA: 0x27D6BB8
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x27D6BC0 Offset: 0x27D6BC0 VA: 0x27D6BC0
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ComponentSortInfo // TypeDefIndex: 18512
{

	// Fields
	[CompilerGenerated]
	private long <ID>k__BackingField; // 0x10
	[CompilerGenerated]
	private int <GroupOrder>k__BackingField; // 0x18

	// Properties
	public long ID { get; set; }
	public int GroupOrder { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x27D6BC8 Offset: 0x27D6BC8 VA: 0x27D6BC8
	public long get_ID() { }

	[CompilerGenerated]
	// RVA: 0x27D6BD0 Offset: 0x27D6BD0 VA: 0x27D6BD0
	public void set_ID(long value) { }

	[CompilerGenerated]
	// RVA: 0x27D6BD8 Offset: 0x27D6BD8 VA: 0x27D6BD8
	public int get_GroupOrder() { }

	[CompilerGenerated]
	// RVA: 0x27D6BE0 Offset: 0x27D6BE0 VA: 0x27D6BE0
	public void set_GroupOrder(int value) { }

	// RVA: 0x27D6430 Offset: 0x27D6430 VA: 0x27D6430
	public void .ctor(long id, int groupOrder) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18513
{

	// Fields
	public static readonly UIHudSceneEditInspectorController.<>c <>9; // 0x0
	public static Comparison<UIHudSceneEditInspectorController.ComponentSortInfo> <>9__43_0; // 0x8
	public static Func<UIHudSceneEditInspectorController.ComponentSortInfo, long> <>9__43_1; // 0x10
	public static Func<long, ECAVarTypeDefine> <>9__45_0; // 0x18
	public static Func<ECAVarTypeDefine, bool> <>9__45_1; // 0x20
	public static Func<ECAVarTypeDefine, string> <>9__45_2; // 0x28

	// Methods

	// RVA: 0x27D6BE8 Offset: 0x27D6BE8 VA: 0x27D6BE8
	private static void .cctor() { }

	// RVA: 0x27D6C4C Offset: 0x27D6C4C VA: 0x27D6C4C
	public void .ctor() { }

	// RVA: 0x27D6C54 Offset: 0x27D6C54 VA: 0x27D6C54
	internal int <SortComponentIDsByGroupOrder>b__43_0(UIHudSceneEditInspectorController.ComponentSortInfo a, UIHudSceneEditInspectorController.ComponentSortInfo b) { }

	// RVA: 0x27D6C90 Offset: 0x27D6C90 VA: 0x27D6C90
	internal long <SortComponentIDsByGroupOrder>b__43_1(UIHudSceneEditInspectorController.ComponentSortInfo item) { }

	// RVA: 0x27D6CA8 Offset: 0x27D6CA8 VA: 0x27D6CA8
	internal ECAVarTypeDefine <CheckAndSetComponentConflicts>b__45_0(long id) { }

	// RVA: 0x27D6D18 Offset: 0x27D6D18 VA: 0x27D6D18
	internal bool <CheckAndSetComponentConflicts>b__45_1(ECAVarTypeDefine typeDefine) { }

	// RVA: 0x27D6D24 Offset: 0x27D6D24 VA: 0x27D6D24
	internal string <CheckAndSetComponentConflicts>b__45_2(ECAVarTypeDefine typeDefine) { }
}
