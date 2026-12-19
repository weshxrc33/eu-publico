// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditTimelineResMgrPanelController : UIBaseController // TypeDefIndex: 18642
{

	// Fields
	private UIHudSceneEditTimelineResMgrPanelView m_View; // 0xB0
	private List<UIHudSceneEditTimelineResNodeItemController> m_NodeItemList; // 0xB8
	private UIUGCFliterSelectPanelController m_FliterPanelCtrl; // 0xC0
	private UIPopMenuSmallControler m_SceneObjSortFliterPopMenuSmallCtrl; // 0xC8
	private List<UGCFliterSelectTypeData> m_TypeFliterDataList; // 0xD0
	private List<PopMenuData> m_SceneObjSortFliterDataList; // 0xD8
	private List<SceneEditObjectBase> m_ObjList; // 0xE0
	private const string m_AllTypeKey = "T_32_XH_REPLAY_ALL";
	private const string m_ScriptEditedKey = "T_34_M_WS_CARRYSCRIPT";
	private const string DEFAULT_TYPE_KEY = "T_38_WZY_WS_SORTBY";
	private const string LETTER_TYPE_KEY = "T_38_WZY_WS_FLETTER";
	private const string CREATE_TIME_TYPE_KEY = "T_38_WZY_WS_CREATTIME";
	private const string CREATE_OBJECT_TYPE_KEY = "T_38_WZY_WS_OBJECTTYPE";
	private const string GROUP_INDEX_TYPE_KEY = "T_38_WZY_WS_GROUPSORT";
	private uint m_CurrentSelctedTypeFliter; // 0xE8
	private uint m_CurrentSelctedScriptedFliter; // 0xEC
	private int m_CurrentSelectdSortFliter; // 0xF0
	private string m_CurrentSearchText; // 0xF8
	private bool m_IsFolded; // 0x100
	private EditorEntityData m_EntityData; // 0x108
	private Coroutine m_ScrollToCoroutine; // 0x110
	private SceneEditObjectBase m_currSelectedObj; // 0x118
	private bool m_OpenFliterPanel; // 0x120
	private BNOIPMIBMLF m_SceneEditGame; // 0x128
	private SceneEditAgent agent; // 0x130
	private string[] m_typeNameFilter; // 0x138
	private bool m_unAgentSelect; // 0x140
	private ulong m_trackTypeMask; // 0x148
	private Action<SceneEditObjectBase> m_selectedCallback; // 0x150

	// Properties
	private SceneEditAgent mAgent { get; }

	// Methods

	// RVA: 0x28448D0 Offset: 0x28448D0 VA: 0x28448D0
	private SceneEditAgent get_mAgent() { }

	// RVA: 0x28449E4 Offset: 0x28449E4 VA: 0x28449E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2844A90 Offset: 0x2844A90 VA: 0x2844A90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x284538C Offset: 0x284538C VA: 0x284538C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x28453F0 Offset: 0x28453F0 VA: 0x28453F0
	public void InitShowData(string selectedEntityID, ulong trackTypeMask, string[] typeName, bool unSelected, Action<SceneEditObjectBase> selectedCallback) { }

	// RVA: 0x2845E88 Offset: 0x2845E88 VA: 0x2845E88 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2845EEC Offset: 0x2845EEC VA: 0x2845EEC
	public void SetDepth(int depth) { }

	// RVA: 0x28460B0 Offset: 0x28460B0 VA: 0x28460B0
	private void OnBtnCloseClick() { }

	// RVA: 0x2846114 Offset: 0x2846114 VA: 0x2846114
	private void OnTweenFinished() { }

	// RVA: 0x28455D8 Offset: 0x28455D8 VA: 0x28455D8
	private void RefreshObjGridList() { }

	// RVA: 0x28465E0 Offset: 0x28465E0 VA: 0x28465E0
	private bool CheckFilter(SceneEditObjectBase obj) { }

	// RVA: 0x2847018 Offset: 0x2847018 VA: 0x2847018
	private void SortObjectList(List<SceneEditObjectBase> objectList) { }

	// RVA: 0x2847604 Offset: 0x2847604 VA: 0x2847604
	private string GetEditObjectName(SceneEditObjectBase data) { }

	// RVA: 0x284617C Offset: 0x284617C VA: 0x284617C
	private List<SceneEditObjectBase> CollectAllSceneEditObjects(BNOIPMIBMLF game) { }

	// RVA: 0x28450F4 Offset: 0x28450F4 VA: 0x28450F4
	private void InitPopMenus() { }

	// RVA: 0x2847C0C Offset: 0x2847C0C VA: 0x2847C0C
	private void GenerateSortFliterMenuData() { }

	// RVA: 0x28477A8 Offset: 0x28477A8 VA: 0x28477A8
	private void InitFliterPanel() { }

	// RVA: 0x2847B34 Offset: 0x2847B34 VA: 0x2847B34
	private void RefreshFliterMenuState() { }

	// RVA: 0x2848978 Offset: 0x2848978 VA: 0x2848978
	private void OnFliterMaskClick() { }

	// RVA: 0x2848BA4 Offset: 0x2848BA4 VA: 0x2848BA4
	private void OnFliterConfirmClick() { }

	// RVA: 0x2848D80 Offset: 0x2848D80 VA: 0x2848D80
	private void OnFliterToggleClick() { }

	// RVA: 0x2848648 Offset: 0x2848648 VA: 0x2848648
	private UGCFliterSelectTypeData GenerateScriptFliterTypeData() { }

	// RVA: 0x28481D0 Offset: 0x28481D0 VA: 0x28481D0
	private UGCFliterSelectTypeData GenerateTypeFliterTypeData() { }

	// RVA: 0x2848E84 Offset: 0x2848E84 VA: 0x2848E84
	private void OnSortFliterSelected(object value) { }

	// RVA: 0x2849014 Offset: 0x2849014 VA: 0x2849014
	private void OnClickHintButton() { }

	// RVA: 0x2849240 Offset: 0x2849240 VA: 0x2849240
	private void OnBtnConfirmClick() { }

	// RVA: 0x28492CC Offset: 0x28492CC VA: 0x28492CC
	private void OnBtnClearClick() { }

	// RVA: 0x28493B0 Offset: 0x28493B0 VA: 0x28493B0
	private void OnBtnSearchClick() { }

	// RVA: 0x28452E4 Offset: 0x28452E4 VA: 0x28452E4
	private void RefreshClearSearchBtn() { }

	// RVA: 0x2845AE8 Offset: 0x2845AE8 VA: 0x2845AE8
	private void OnRefreshNodeSelectState(SceneEditObjectBase selected, bool lookAt, bool scrollto, bool refresh) { }

	[IteratorStateMachine]
	// RVA: 0x2849634 Offset: 0x2849634 VA: 0x2849634
	private IEnumerator ScrollTo(UIHudSceneEditTimelineResNodeItemController nodeItem) { }

	// RVA: 0x2849734 Offset: 0x2849734 VA: 0x2849734 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x284729C Offset: 0x284729C VA: 0x284729C
	private void CreateNodeItem(SceneEditObjectBase item, UIHudSceneEditTimelineResNodeItemController parent, bool syncNode) { }

	// RVA: 0x28497BC Offset: 0x28497BC VA: 0x28497BC
	private UIHudSceneEditTimelineResNodeItemController GetNodeItem() { }

	// RVA: 0x284A504 Offset: 0x284A504 VA: 0x284A504
	private void OnClickItemCallback(UIHudSceneEditTimelineResNodeItemController item) { }

	// RVA: 0x284A5C8 Offset: 0x284A5C8 VA: 0x284A5C8
	private void OnExpandItemCallback() { }

	// RVA: 0x2846E60 Offset: 0x2846E60 VA: 0x2846E60
	private void DeleteNode(UIHudSceneEditTimelineResNodeItemController node, bool includeChildren, bool syncNode) { }

	// RVA: 0x284A87C Offset: 0x284A87C VA: 0x284A87C
	public Vector3 GetItemRelativePositon(Vector3 position) { }

	// RVA: 0x284A934 Offset: 0x284A934 VA: 0x284A934
	public void AddNodeToRoot(UIHudSceneEditTimelineResNodeItemController node) { }

	// RVA: 0x284AA18 Offset: 0x284AA18 VA: 0x284AA18
	public void Reset() { }

	// RVA: 0x284AADC Offset: 0x284AADC VA: 0x284AADC
	public void .ctor() { }

	// RVA: 0x284AC60 Offset: 0x284AC60 VA: 0x284AC60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x284AC68 Offset: 0x284AC68 VA: 0x284AC68
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x284AC70 Offset: 0x284AC70 VA: 0x284AC70
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x284AC78 Offset: 0x284AC78 VA: 0x284AC78
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Operation // TypeDefIndex: 18634
{

	// Fields
	public string selectedEntityID; // 0x10
	public string[] TypeNameFilters; // 0x18
	public ulong ignoreTrackTypeMask; // 0x20
	public Action<SceneEditObjectBase> callBack; // 0x28
	public bool unSelectAgent; // 0x30

	// Methods

	// RVA: 0x28414D0 Offset: 0x28414D0 VA: 0x28414D0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EScriptFliterType // TypeDefIndex: 18635
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditTimelineResMgrPanelController.EScriptFliterType All = 0;
	public const UIHudSceneEditTimelineResMgrPanelController.EScriptFliterType Scripted = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESortFliterType // TypeDefIndex: 18636
{

	// Fields
	public int value__; // 0x0
	public const UIHudSceneEditTimelineResMgrPanelController.ESortFliterType None = 0;
	public const UIHudSceneEditTimelineResMgrPanelController.ESortFliterType Letter = 1;
	public const UIHudSceneEditTimelineResMgrPanelController.ESortFliterType Date = 2;
	public const UIHudSceneEditTimelineResMgrPanelController.ESortFliterType ItemType = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18637
{

	// Fields
	public static readonly UIHudSceneEditTimelineResMgrPanelController.<>c <>9; // 0x0
	public static Comparison<SceneEditObjectBase> <>9__46_0; // 0x8

	// Methods

	// RVA: 0x284AC80 Offset: 0x284AC80 VA: 0x284AC80
	private static void .cctor() { }

	// RVA: 0x284ACE4 Offset: 0x284ACE4 VA: 0x284ACE4
	public void .ctor() { }

	// RVA: 0x284ACEC Offset: 0x284ACEC VA: 0x284ACEC
	internal int <CollectAllSceneEditObjects>b__46_0(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 18638
{

	// Fields
	public UIHudSceneEditTimelineResMgrPanelController <>4__this; // 0x10
	public int direction; // 0x18

	// Methods

	// RVA: 0x28475EC Offset: 0x28475EC VA: 0x28475EC
	public void .ctor() { }

	// RVA: 0x284AD80 Offset: 0x284AD80 VA: 0x284AD80
	internal int <SortObjectList>b__0(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_1 // TypeDefIndex: 18639
{

	// Fields
	public int direction; // 0x10

	// Methods

	// RVA: 0x28475F4 Offset: 0x28475F4 VA: 0x28475F4
	public void .ctor() { }

	// RVA: 0x284ADE8 Offset: 0x284ADE8 VA: 0x284ADE8
	internal int <SortObjectList>b__1(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_2 // TypeDefIndex: 18640
{

	// Fields
	public int direction; // 0x10

	// Methods

	// RVA: 0x28475FC Offset: 0x28475FC VA: 0x28475FC
	public void .ctor() { }

	// RVA: 0x284AE4C Offset: 0x284AE4C VA: 0x284AE4C
	internal int <SortObjectList>b__2(SceneEditObjectBase a, SceneEditObjectBase b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollTo>d__63 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18641
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudSceneEditTimelineResNodeItemController nodeItem; // 0x20
	public UIHudSceneEditTimelineResMgrPanelController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2849708 Offset: 0x2849708 VA: 0x2849708
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x284AEB0 Offset: 0x284AEB0 VA: 0x284AEB0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x284AEB4 Offset: 0x284AEB4 VA: 0x284AEB4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x284B1C4 Offset: 0x284B1C4 VA: 0x284B1C4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x284B1CC Offset: 0x284B1CC VA: 0x284B1CC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x284B20C Offset: 0x284B20C VA: 0x284B20C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
