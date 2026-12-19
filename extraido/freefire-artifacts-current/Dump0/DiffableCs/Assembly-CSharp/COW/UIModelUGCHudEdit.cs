// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCHudEdit : UIBaseModel, IUGCEditor<HNOBEMDMPPD>, IUGCRunner<HNOBEMDMPPD> // TypeDefIndex: 27383
{

	// Fields
	private CommandManager m_CommandManager; // 0x20
	private CommandFactory m_CommandFactory; // 0x28
	private UGCHudPrefabDataProcessor m_PrefabDataProcessor; // 0x30
	private UniqueIDGenerator m_IDGenerator; // 0x38
	private UniqueIDGenerator m_HudIdGenerator; // 0x40
	private GameObjectRecycleBin m_HudWidgetRecycleBin; // 0x48
	private HNOBEMDMPPD m_PrefabDatas; // 0x50
	private PHCKMMJGPEO m_PrefabDatasForEditor; // 0x58
	private EditorEntityData m_EntityData; // 0x60
	private UGCHudWidget m_CurrentHudWidget; // 0x68
	private DragWidgetSelectorCommand m_DragSelectorCommand; // 0x70
	private AdjustHudWidgetSelectorSizeCommand m_AdjustSelectorSizeCommand; // 0x78
	private AdjustHudWidgetSelectorAngleCommand m_AdjustSelectorAngleCommand; // 0x80
	public Action<UGCHudWidget> onCurrentHudWidgetChanged; // 0x88
	public Action<UGCHudWidget> onAddHudWidget; // 0x90
	public Action<UGCHudWidget> onRemoveHudWidget; // 0x98
	public Action<UGCHudWidget> onCloneHudWidget; // 0xA0
	private List<JAONEOIKAFH> m_HudIconResDataList; // 0xA8
	private bool m_IsEditor; // 0xB0
	private int UNDO_LIMIT; // 0xB4
	private uint m_CurrentEditHudID; // 0xB8
	private uint m_MaxCurrentHudWigetID; // 0xBC
	private int m_CurrentUGCMode; // 0xC0
	private List<CHEIBHNDLNB> m_PrefabData; // 0xC8

	// Properties
	public bool HudEditEnabled { get; }
	public CommandManager CommandManager { get; }
	public CommandFactory CommandFactory { get; }
	public UGCHudPrefabDataProcessor PrefabProcessor { get; }
	public GameObjectRecycleBin RecycleBin { get; }
	public UGCHudWidget CurrentHudWidget { get; set; }
	public uint CurrentEditHudID { get; set; }
	public uint MaxCurrentHudWidgetID { get; }

	// Methods

	// RVA: 0x4D98158 Offset: 0x4D98158 VA: 0x4D98158
	public bool get_HudEditEnabled() { }

	// RVA: 0x4D98398 Offset: 0x4D98398 VA: 0x4D98398
	public CommandManager get_CommandManager() { }

	// RVA: 0x4D983F8 Offset: 0x4D983F8 VA: 0x4D983F8
	public CommandFactory get_CommandFactory() { }

	// RVA: 0x4D98458 Offset: 0x4D98458 VA: 0x4D98458
	public UGCHudPrefabDataProcessor get_PrefabProcessor() { }

	// RVA: 0x4D984B8 Offset: 0x4D984B8 VA: 0x4D984B8
	public GameObjectRecycleBin get_RecycleBin() { }

	// RVA: 0x4D987BC Offset: 0x4D987BC VA: 0x4D987BC
	public UGCHudWidget get_CurrentHudWidget() { }

	// RVA: 0x4D9881C Offset: 0x4D9881C VA: 0x4D9881C
	public void set_CurrentHudWidget(UGCHudWidget value) { }

	// RVA: 0x4D989E0 Offset: 0x4D989E0 VA: 0x4D989E0
	public uint get_CurrentEditHudID() { }

	// RVA: 0x4D98A40 Offset: 0x4D98A40 VA: 0x4D98A40
	public void set_CurrentEditHudID(uint value) { }

	// RVA: 0x4D98B84 Offset: 0x4D98B84 VA: 0x4D98B84
	public uint get_MaxCurrentHudWidgetID() { }

	// RVA: 0x4D98BE4 Offset: 0x4D98BE4 VA: 0x4D98BE4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D98C44 Offset: 0x4D98C44 VA: 0x4D98C44 Slot: 4
	public override void Init() { }

	// RVA: 0x4D98DE0 Offset: 0x4D98DE0 VA: 0x4D98DE0 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4D98E60 Offset: 0x4D98E60 VA: 0x4D98E60 Slot: 13
	public override void ClearCache() { }

	// RVA: 0x4D98F80 Offset: 0x4D98F80 VA: 0x4D98F80
	public uint GetUniqueID() { }

	// RVA: 0x4D98FF0 Offset: 0x4D98FF0 VA: 0x4D98FF0
	public uint GetHudUniqueID() { }

	// RVA: 0x4D9859C Offset: 0x4D9859C VA: 0x4D9859C
	public void SetHudWidgetRecycleBin(Transform binRoot) { }

	// RVA: 0x4D99058 Offset: 0x4D99058 VA: 0x4D99058
	public List<UGCHudPrefabIndexInfo> GetUGCHudPrefabIndexInfoList() { }

	// RVA: 0x4D99530 Offset: 0x4D99530 VA: 0x4D99530
	public List<UGCHudWidgetIndexInfo> GetUGCHudWidgetIndexInfoList(uint hudID) { }

	// RVA: 0x4D99778 Offset: 0x4D99778 VA: 0x4D99778
	private void AddUGCHudWidgetIndexInfo(List<MNEEDGDHPLI> children, List<UGCHudWidgetIndexInfo> destList, bool recursive) { }

	[IDTag(1)]
	// RVA: 0x4D99AF8 Offset: 0x4D99AF8 VA: 0x4D99AF8
	public List<UGCHudEventBlockInfo> GetHudEventBlockInfos(string hudId) { }

	[IDTag(0)]
	// RVA: 0x4D99BD8 Offset: 0x4D99BD8 VA: 0x4D99BD8
	public List<UGCHudEventBlockInfo> GetHudEventBlockInfos(uint hudID) { }

	// RVA: 0x4D994C0 Offset: 0x4D994C0 VA: 0x4D994C0
	public List<LEJFMDDMNOH> GetCurrentHudPrefabDataListForEditor() { }

	// RVA: 0x4D99FC4 Offset: 0x4D99FC4 VA: 0x4D99FC4
	public void AddHudPrefabData(LEJFMDDMNOH prefabData) { }

	// RVA: 0x4D9A0EC Offset: 0x4D9A0EC VA: 0x4D9A0EC
	public void RemoveHudPrefabData(uint hudId) { }

	// RVA: 0x4D9A46C Offset: 0x4D9A46C VA: 0x4D9A46C
	private void RemoveLogicEntityDataForEditor(uint hudId) { }

	// RVA: 0x4D9A880 Offset: 0x4D9A880 VA: 0x4D9A880
	private void RemoveRecursively(MNEEDGDHPLI prefabData, uint hudId) { }

	// RVA: 0x4D9AAEC Offset: 0x4D9AAEC VA: 0x4D9AAEC
	public bool CanUndo() { }

	// RVA: 0x4D9AB54 Offset: 0x4D9AB54 VA: 0x4D9AB54
	public bool CanRedo() { }

	// RVA: 0x4D9ABBC Offset: 0x4D9ABBC VA: 0x4D9ABBC
	public void Undo() { }

	// RVA: 0x4D9AC24 Offset: 0x4D9AC24 VA: 0x4D9AC24
	public void Redo() { }

	// RVA: 0x4D9AC8C Offset: 0x4D9AC8C VA: 0x4D9AC8C
	public void CloneHudWidget(UGCHudWidget widget, Vector2 offset) { }

	// RVA: 0x4D9B0D4 Offset: 0x4D9B0D4 VA: 0x4D9B0D4
	private void SetDuplicateName(UGCHudWidget widget) { }

	// RVA: 0x4D9B5E0 Offset: 0x4D9B5E0 VA: 0x4D9B5E0
	public UGCHudWidget CreateHudWidget(UGCHudWidgetType hudType, Transform parent) { }

	// RVA: 0x4D9BF3C Offset: 0x4D9BF3C VA: 0x4D9BF3C
	public void DeleteHudWidget(UGCHudWidget widget) { }

	// RVA: 0x4D9C124 Offset: 0x4D9C124 VA: 0x4D9C124
	public void SetCurrentHudWidget(UGCHudWidget widget, bool force = false) { }

	// RVA: 0x4D9C2A8 Offset: 0x4D9C2A8 VA: 0x4D9C2A8
	public void DragSelectorStart(UIUGCHudWidgetSelectorController selector) { }

	// RVA: 0x4D9C420 Offset: 0x4D9C420 VA: 0x4D9C420
	public void DragSelectorEnd() { }

	// RVA: 0x4D9C4D4 Offset: 0x4D9C4D4 VA: 0x4D9C4D4
	public void StartAdjustSelectorSize(UIUGCHudWidgetSelectorController selector, UIWidget.Pivot pivotType) { }

	// RVA: 0x4D9C66C Offset: 0x4D9C66C VA: 0x4D9C66C
	public void EndAdjustSelectorSize(UIWidget.Pivot pivotType) { }

	// RVA: 0x4D9C72C Offset: 0x4D9C72C VA: 0x4D9C72C
	public void StartAdjustSelectorAngle(UIUGCHudWidgetSelectorController selector) { }

	// RVA: 0x4D9C82C Offset: 0x4D9C82C VA: 0x4D9C82C
	public void EndAdjustSelectorAngle() { }

	// RVA: 0x4D9C324 Offset: 0x4D9C324 VA: 0x4D9C324
	private DragWidgetSelectorCommand GetDragSelectorCommand(UIUGCHudWidgetSelectorController selector) { }

	// RVA: 0x4D9C568 Offset: 0x4D9C568 VA: 0x4D9C568
	private AdjustHudWidgetSelectorSizeCommand GetAdjustSelectorSizeCommand(UIUGCHudWidgetSelectorController selector, UIWidget.Pivot pivotType) { }

	// RVA: 0x4D9C8D0 Offset: 0x4D9C8D0 VA: 0x4D9C8D0
	public void SaveHudPrefab(UGCHudPrefabRoot prefabRoot) { }

	[IDTag(2)]
	// RVA: 0x4D9CC1C Offset: 0x4D9CC1C VA: 0x4D9CC1C
	public GameObject RebuildPrefab(uint Id, Transform root, bool isEditor = true) { }

	[IDTag(0)]
	// RVA: 0x4D9CD40 Offset: 0x4D9CD40 VA: 0x4D9CD40
	public GameObject RebuildPrefab(LEJFMDDMNOH prefabData, Transform root) { }

	[IDTag(1)]
	// RVA: 0x4D9CFE4 Offset: 0x4D9CFE4 VA: 0x4D9CFE4
	public GameObject RebuildPrefab(JPCMMPNDHIM prefabData, Transform root) { }

	// RVA: 0x4D9CEA8 Offset: 0x4D9CEA8 VA: 0x4D9CEA8
	public JPCMMPNDHIM FindPrefabData(uint Id) { }

	// RVA: 0x4D9BB8C Offset: 0x4D9BB8C VA: 0x4D9BB8C
	public JAONEOIKAFH GetIconResData(string spriteName) { }

	// RVA: 0x4D99644 Offset: 0x4D99644 VA: 0x4D99644
	public LEJFMDDMNOH FindPrefabDataForEditor(uint Id) { }

	// RVA: 0x4D9CAE0 Offset: 0x4D9CAE0 VA: 0x4D9CAE0
	private int FindPrefabDataForEditorIndex(uint Id) { }

	// RVA: 0x4D9A7AC Offset: 0x4D9A7AC VA: 0x4D9A7AC
	private bool RemovePrefabDataForEditor(uint Id) { }

	// RVA: 0x4D99D84 Offset: 0x4D99D84 VA: 0x4D99D84
	private void ForeachWidget(List<MNEEDGDHPLI> children, Func<MNEEDGDHPLI, bool> process, bool recursive = true) { }

	// RVA: 0x4D98958 Offset: 0x4D98958 VA: 0x4D98958
	private void OnCurrentHudWidgetChanged(UGCHudWidget cur) { }

	// RVA: 0x4D98B1C Offset: 0x4D98B1C VA: 0x4D98B1C
	private void OnCurrentEditHudChanged() { }

	// RVA: 0x4D9D0B0 Offset: 0x4D9D0B0 VA: 0x4D9D0B0
	public bool ExtractEventTypeUGCCustomModeMapContent(byte[] projectDataBytes, EditorEntityData editorEntityData, EventLogger.EventTypeUGCCustomModeMapContent output) { }

	// RVA: 0x4D9D5F8 Offset: 0x4D9D5F8 VA: 0x4D9D5F8
	private void UGCHudGameObjectDataForEditorAdapter(List<MNEEDGDHPLI> children) { }

	// RVA: 0x4D9D9E8 Offset: 0x4D9D9E8 VA: 0x4D9D9E8
	private bool LoadProjectOB36ToOB37(byte[] projectDataBytes, EditorEntityData editorEntityData) { }

	// RVA: 0x4D9DE0C Offset: 0x4D9DE0C VA: 0x4D9DE0C Slot: 14
	public bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x4D9E25C Offset: 0x4D9E25C VA: 0x4D9E25C Slot: 15
	public bool UnloadProject() { }

	// RVA: 0x4D9E2BC Offset: 0x4D9E2BC VA: 0x4D9E2BC
	private void UpdateRecursively(MNEEDGDHPLI data, ref EditorMiscData miscData, int hudID, List<GHGCMNEPIFN> uiHierarchy) { }

	// RVA: 0x4D9E97C Offset: 0x4D9E97C VA: 0x4D9E97C Slot: 16
	public bool Export(out byte[] projectDataBytes, out HNOBEMDMPPD runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x4D9F320 Offset: 0x4D9F320 VA: 0x4D9F320
	private void GenerateHudLogicEntityData(LEJFMDDMNOH prefabData) { }

	// RVA: 0x4D9E7F8 Offset: 0x4D9E7F8 VA: 0x4D9E7F8
	private void GenerateWidgetLogicEntityData(int hudID, MNEEDGDHPLI prefabData) { }

	// RVA: 0x4DA145C Offset: 0x4DA145C VA: 0x4DA145C
	private void GenerateWidgetData(HEPFIGKKCLA prefabData, List<ODCPFJOCICM> data, OOMIOGOCCEA widgetData) { }

	// RVA: 0x4D9FA60 Offset: 0x4D9FA60 VA: 0x4D9FA60
	private void GenerateEmptyWidgetData(int hudID, HEPFIGKKCLA prefabData) { }

	// RVA: 0x4D9FD70 Offset: 0x4D9FD70 VA: 0x4D9FD70
	private void GenerateLabelData(int hudID, HEPFIGKKCLA prefabData) { }

	// RVA: 0x4DA074C Offset: 0x4DA074C VA: 0x4DA074C
	private void GenerateImageData(int hudID, HEPFIGKKCLA prefabData) { }

	// RVA: 0x4DA0DD8 Offset: 0x4DA0DD8 VA: 0x4DA0DD8
	private void GenerateButtonData(int hudID, HEPFIGKKCLA prefabData) { }

	// RVA: 0x4D9F718 Offset: 0x4D9F718 VA: 0x4D9F718 Slot: 17
	public bool CheckLegality(ref EditorMiscData miscData) { }

	// RVA: 0x4DA1934 Offset: 0x4DA1934 VA: 0x4DA1934
	private int CalPrefabAllChildrenCnt(LEJFMDDMNOH prefab) { }

	// RVA: 0x4DA1C60 Offset: 0x4DA1C60 VA: 0x4DA1C60
	public int GetTotalHudCount() { }

	// RVA: 0x4DA1D3C Offset: 0x4DA1D3C VA: 0x4DA1D3C
	public int GetTotalWidgetsCount() { }

	// RVA: 0x4DA1F1C Offset: 0x4DA1F1C VA: 0x4DA1F1C Slot: 18
	public bool LoadRuntimeData(HNOBEMDMPPD runtimeData) { }

	// RVA: 0x4DA1F98 Offset: 0x4DA1F98 VA: 0x4DA1F98 Slot: 19
	public bool UnloadRuntimeData() { }

	// RVA: 0x4D9A268 Offset: 0x4D9A268 VA: 0x4D9A268
	public List<string> GetAllGraphId(string entityId, bool createIfMissing = true) { }

	// RVA: 0x4DA2008 Offset: 0x4DA2008 VA: 0x4DA2008
	public string GetGraphId(string entityId, bool createIfMissing = true) { }

	// RVA: 0x4DA2230 Offset: 0x4DA2230 VA: 0x4DA2230
	public bool BindGraph(string entityId, string graphId, out GraphData graphData) { }

	// RVA: 0x4DA2338 Offset: 0x4DA2338 VA: 0x4DA2338
	public OJHNAENLBIO GetEntityData(string entityId, bool createIfMissing = true) { }

	// RVA: 0x4DA24C4 Offset: 0x4DA24C4 VA: 0x4DA24C4
	public BlockData FindHudEventBlock(uint hudId, uint widgetId) { }

	// RVA: 0x4DA296C Offset: 0x4DA296C VA: 0x4DA296C
	public bool IsHudPrefabsForEditorReady() { }

	// RVA: 0x4DA29CC Offset: 0x4DA29CC VA: 0x4DA29CC
	public bool HasHudPrefabForEditor(uint hudID) { }

	// RVA: 0x4DA2A44 Offset: 0x4DA2A44 VA: 0x4DA2A44
	public bool HasWidgetForEditor(uint hudID, uint widgetID) { }

	// RVA: 0x4DA2B88 Offset: 0x4DA2B88 VA: 0x4DA2B88
	public List<CHEIBHNDLNB> GetPrefabData() { }

	// RVA: 0x4DA2BE8 Offset: 0x4DA2BE8 VA: 0x4DA2BE8
	public bool SaveHudTemplate(LEJFMDDMNOH hudPrefabData, byte[] cover, string templateName, string templateId) { }

	// RVA: 0x4DA34C0 Offset: 0x4DA34C0 VA: 0x4DA34C0
	public bool LoadHudTemplate(IGADFDKGMEI templateData, out LEJFMDDMNOH hudPrefabData) { }

	// RVA: 0x4DA3928 Offset: 0x4DA3928 VA: 0x4DA3928
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4DA3A44 Offset: 0x4DA3A44 VA: 0x4DA3A44
	private void <SetHudWidgetRecycleBin>b__48_0(GameObject go) { }

	[CompilerGenerated]
	// RVA: 0x4DA3B1C Offset: 0x4DA3B1C VA: 0x4DA3B1C
	private void <SetHudWidgetRecycleBin>b__48_1(GameObject go) { }

	// RVA: 0x4DA3BF4 Offset: 0x4DA3BF4 VA: 0x4DA3BF4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4DA3BFC Offset: 0x4DA3BFC VA: 0x4DA3BFC
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x4DA3C04 Offset: 0x4DA3C04 VA: 0x4DA3C04
	public void <>iFixBaseProxy_ClearCache() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27373
{

	// Fields
	public static readonly UIModelUGCHudEdit.<>c <>9; // 0x0
	public static Comparison<LEJFMDDMNOH> <>9__49_0; // 0x8

	// Methods

	// RVA: 0x4DA3C0C Offset: 0x4DA3C0C VA: 0x4DA3C0C
	private static void .cctor() { }

	// RVA: 0x4DA3C70 Offset: 0x4DA3C70 VA: 0x4DA3C70
	public void .ctor() { }

	// RVA: 0x4DA3C78 Offset: 0x4DA3C78 VA: 0x4DA3C78
	internal int <GetUGCHudPrefabIndexInfoList>b__49_0(LEJFMDDMNOH a, LEJFMDDMNOH b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass115_0 // TypeDefIndex: 27374
{

	// Fields
	public uint widgetID; // 0x10
	public bool has; // 0x14

	// Methods

	// RVA: 0x4DA3CA4 Offset: 0x4DA3CA4 VA: 0x4DA3CA4
	public void .ctor() { }

	// RVA: 0x4DA3CAC Offset: 0x4DA3CAC VA: 0x4DA3CAC
	internal bool <HasWidgetForEditor>b__0(MNEEDGDHPLI child) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 27375
{

	// Fields
	public List<UGCHudEventBlockInfo> list; // 0x10

	// Methods

	// RVA: 0x4DA3CEC Offset: 0x4DA3CEC VA: 0x4DA3CEC
	public void .ctor() { }

	// RVA: 0x4DA3CF4 Offset: 0x4DA3CF4 VA: 0x4DA3CF4
	internal bool <GetHudEventBlockInfos>b__0(MNEEDGDHPLI child) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass80_0 // TypeDefIndex: 27376
{

	// Fields
	public uint Id; // 0x10

	// Methods

	// RVA: 0x4DA3E40 Offset: 0x4DA3E40 VA: 0x4DA3E40
	public void .ctor() { }

	// RVA: 0x4DA3E48 Offset: 0x4DA3E48 VA: 0x4DA3E48
	internal bool <FindPrefabData>b__0(JPCMMPNDHIM x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass81_0 // TypeDefIndex: 27377
{

	// Fields
	public string spriteName; // 0x10

	// Methods

	// RVA: 0x4DA3E78 Offset: 0x4DA3E78 VA: 0x4DA3E78
	public void .ctor() { }

	// RVA: 0x4DA3E80 Offset: 0x4DA3E80 VA: 0x4DA3E80
	internal bool <GetIconResData>b__0(JAONEOIKAFH x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass82_0 // TypeDefIndex: 27378
{

	// Fields
	public uint Id; // 0x10

	// Methods

	// RVA: 0x4DA3EA4 Offset: 0x4DA3EA4 VA: 0x4DA3EA4
	public void .ctor() { }

	// RVA: 0x4DA3EAC Offset: 0x4DA3EAC VA: 0x4DA3EAC
	internal bool <FindPrefabDataForEditor>b__0(LEJFMDDMNOH x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass83_0 // TypeDefIndex: 27379
{

	// Fields
	public uint Id; // 0x10

	// Methods

	// RVA: 0x4DA3EDC Offset: 0x4DA3EDC VA: 0x4DA3EDC
	public void .ctor() { }

	// RVA: 0x4DA3EE4 Offset: 0x4DA3EE4 VA: 0x4DA3EE4
	internal bool <FindPrefabDataForEditorIndex>b__0(LEJFMDDMNOH x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass88_0 // TypeDefIndex: 27380
{

	// Fields
	public EventLogger.EventTypeUGCCustomModeMapContent.HudInfo hudInfo; // 0x10

	// Methods

	// RVA: 0x4DA3F14 Offset: 0x4DA3F14 VA: 0x4DA3F14
	public void .ctor() { }

	// RVA: 0x4DA3F1C Offset: 0x4DA3F1C VA: 0x4DA3F1C
	internal bool <ExtractEventTypeUGCCustomModeMapContent>b__0(MNEEDGDHPLI child) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 27381
{

	// Fields
	public string id; // 0x10

	// Methods

	// RVA: 0x4DA3FB0 Offset: 0x4DA3FB0 VA: 0x4DA3FB0
	public void .ctor() { }

	// RVA: 0x4DA3FB8 Offset: 0x4DA3FB8 VA: 0x4DA3FB8
	internal bool <UpdateRecursively>b__0(GHGCMNEPIFN e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 27382
{

	// Fields
	public string id; // 0x10

	// Methods

	// RVA: 0x4DA3FDC Offset: 0x4DA3FDC VA: 0x4DA3FDC
	public void .ctor() { }

	// RVA: 0x4DA3FE4 Offset: 0x4DA3FE4 VA: 0x4DA3FE4
	internal bool <Export>b__0(GHGCMNEPIFN e) { }
}
