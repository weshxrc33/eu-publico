// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCEditorManager // TypeDefIndex: 32981
{

	// Fields
	private readonly BNOIPMIBMLF m_OwnerGame; // 0x10
	[CompilerGenerated]
	private byte[] <CachedProjectMetaDataBytes>k__BackingField; // 0x18
	[CompilerGenerated]
	private string <CachedProjectMetaDataJsonString>k__BackingField; // 0x20
	[CompilerGenerated]
	private byte[] <CachedProjectDataBytes>k__BackingField; // 0x28
	[CompilerGenerated]
	private byte[] <CachedRuntimeDataBytes>k__BackingField; // 0x30
	[CompilerGenerated]
	private byte[] <CachedClientRuntimeDataBytes>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <CachedRuntimeDebugDataJsonString>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <CachedRuntimeDebugResourceDataJsonString>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <CachedClientRuntimeDebugDataJsonString>k__BackingField; // 0x50
	[CompilerGenerated]
	private string <CachedClientRuntimeBuildReportJsonString>k__BackingField; // 0x58
	[CompilerGenerated]
	private List<byte[]> <CachedScreenShotDataBytes>k__BackingField; // 0x60
	public UGCVFSFile VFS; // 0x68
	public string LoadedPrjFileUUID; // 0x70
	public static string PrjFilePathInVFS; // 0x0
	[CompilerGenerated]
	private EditorMiscData <CachedMiscData>k__BackingField; // 0x78
	private readonly EditorEntityData m_EditorEntityData; // 0x80
	private readonly UGCLogicEntityBridgingMgr m_UGCLogicEntityBridgingMgr; // 0x88
	private IUGCEditor<List<BKLCNOOFKHN>> m_graphEditor; // 0x90
	private IUGCEditor<CODKNFLIBBP> m_workflowEditor; // 0x98
	private IUGCEditor<List<OGFHBHBBANE>> m_entityEditor; // 0xA0
	private IUGCEditor<HNOBEMDMPPD> m_hudEditor; // 0xA8
	private IUGCEditor<IHGAMHKEIJB> m_mapEditor; // 0xB0
	private IUGCEditor<GOMNMIEHAGH> m_modeSettingEditor; // 0xB8
	private IUGCEditor<ANOEMAOLMFH> m_plotEditor; // 0xC0
	private IUGCEditor<HDOLGJAKGAJ> m_ShopEditor; // 0xC8
	private IUGCEditor<KDMOCHADNFE> m_CustomEventEditor; // 0xD0
	private UIModelUGCTimelineEditData m_TimelineEditData; // 0xD8
	private bool m_HasLoadedCreatorTraceSource; // 0xE0
	private bool m_HasLoadedCreatorTrace; // 0xE1
	private UGCGameDataCreatorTrace m_LoadedCreatorTrace; // 0xE8
	[CompilerGenerated]
	private EFPAIPBFPCG <SceneBuilder>k__BackingField; // 0x100
	[CompilerGenerated]
	private UGCMiniMapMgr <MiniMapMgr>k__BackingField; // 0x108
	[CompilerGenerated]
	private UGCResourceEditor <ResourceEditor>k__BackingField; // 0x110
	private bool m_HasSomethingToSave; // 0x118
	[CompilerGenerated]
	private bool <HasCreatedAllEntityFromData>k__BackingField; // 0x119
	private int m_PublicVersion; // 0x11C
	private bool m_FromTemplate; // 0x120
	private Queue<UGCEditorManager.ExportPendingCallback> m_ExportAsyncCallbackQueue; // 0x128

	// Properties
	public byte[] CachedProjectMetaDataBytes { get; set; }
	private string CachedProjectMetaDataJsonString { get; set; }
	public byte[] CachedProjectDataBytes { get; set; }
	public byte[] CachedRuntimeDataBytes { get; set; }
	public byte[] CachedClientRuntimeDataBytes { get; set; }
	private string CachedRuntimeDebugDataJsonString { get; set; }
	private string CachedRuntimeDebugResourceDataJsonString { get; set; }
	private string CachedClientRuntimeDebugDataJsonString { get; set; }
	private string CachedClientRuntimeBuildReportJsonString { get; set; }
	public List<byte[]> CachedScreenShotDataBytes { get; set; }
	public EditorMiscData CachedMiscData { get; set; }
	public EditorEntityData EditorEntityData { get; }
	public UGCLogicEntityBridgingMgr UGCLogicEntityBridgingMgr { get; }
	public EFPAIPBFPCG SceneBuilder { get; set; }
	public UGCMiniMapMgr MiniMapMgr { get; set; }
	public BGNDAHADKLB ShopEditor { get; }
	public UGCResourceEditor ResourceEditor { get; set; }
	public bool HasSomethingToSave { get; set; }
	public bool HasCreatedAllEntityFromData { get; set; }
	public int PublicVersion { get; set; }
	public bool FromTemplate { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x57C264C Offset: 0x57C264C VA: 0x57C264C
	public byte[] get_CachedProjectMetaDataBytes() { }

	[CompilerGenerated]
	// RVA: 0x57C2654 Offset: 0x57C2654 VA: 0x57C2654
	private void set_CachedProjectMetaDataBytes(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x57C265C Offset: 0x57C265C VA: 0x57C265C
	private string get_CachedProjectMetaDataJsonString() { }

	[CompilerGenerated]
	// RVA: 0x57C2664 Offset: 0x57C2664 VA: 0x57C2664
	private void set_CachedProjectMetaDataJsonString(string value) { }

	[CompilerGenerated]
	// RVA: 0x57C266C Offset: 0x57C266C VA: 0x57C266C
	public byte[] get_CachedProjectDataBytes() { }

	[CompilerGenerated]
	// RVA: 0x57C2674 Offset: 0x57C2674 VA: 0x57C2674
	private void set_CachedProjectDataBytes(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x57C267C Offset: 0x57C267C VA: 0x57C267C
	public byte[] get_CachedRuntimeDataBytes() { }

	[CompilerGenerated]
	// RVA: 0x57C2684 Offset: 0x57C2684 VA: 0x57C2684
	private void set_CachedRuntimeDataBytes(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x57C268C Offset: 0x57C268C VA: 0x57C268C
	public byte[] get_CachedClientRuntimeDataBytes() { }

	[CompilerGenerated]
	// RVA: 0x57C2694 Offset: 0x57C2694 VA: 0x57C2694
	private void set_CachedClientRuntimeDataBytes(byte[] value) { }

	[CompilerGenerated]
	// RVA: 0x57C269C Offset: 0x57C269C VA: 0x57C269C
	private string get_CachedRuntimeDebugDataJsonString() { }

	[CompilerGenerated]
	// RVA: 0x57C26A4 Offset: 0x57C26A4 VA: 0x57C26A4
	private void set_CachedRuntimeDebugDataJsonString(string value) { }

	[CompilerGenerated]
	// RVA: 0x57C26AC Offset: 0x57C26AC VA: 0x57C26AC
	private string get_CachedRuntimeDebugResourceDataJsonString() { }

	[CompilerGenerated]
	// RVA: 0x57C26B4 Offset: 0x57C26B4 VA: 0x57C26B4
	private void set_CachedRuntimeDebugResourceDataJsonString(string value) { }

	[CompilerGenerated]
	// RVA: 0x57C26BC Offset: 0x57C26BC VA: 0x57C26BC
	private string get_CachedClientRuntimeDebugDataJsonString() { }

	[CompilerGenerated]
	// RVA: 0x57C26C4 Offset: 0x57C26C4 VA: 0x57C26C4
	private void set_CachedClientRuntimeDebugDataJsonString(string value) { }

	[CompilerGenerated]
	// RVA: 0x57C26CC Offset: 0x57C26CC VA: 0x57C26CC
	private string get_CachedClientRuntimeBuildReportJsonString() { }

	[CompilerGenerated]
	// RVA: 0x57C26D4 Offset: 0x57C26D4 VA: 0x57C26D4
	private void set_CachedClientRuntimeBuildReportJsonString(string value) { }

	[CompilerGenerated]
	// RVA: 0x57C26DC Offset: 0x57C26DC VA: 0x57C26DC
	public List<byte[]> get_CachedScreenShotDataBytes() { }

	[CompilerGenerated]
	// RVA: 0x57C26E4 Offset: 0x57C26E4 VA: 0x57C26E4
	private void set_CachedScreenShotDataBytes(List<byte[]> value) { }

	[CompilerGenerated]
	// RVA: 0x57C26EC Offset: 0x57C26EC VA: 0x57C26EC
	public EditorMiscData get_CachedMiscData() { }

	[CompilerGenerated]
	// RVA: 0x57C26F4 Offset: 0x57C26F4 VA: 0x57C26F4
	private void set_CachedMiscData(EditorMiscData value) { }

	// RVA: 0x57C26FC Offset: 0x57C26FC VA: 0x57C26FC
	public EditorEntityData get_EditorEntityData() { }

	// RVA: 0x57BB780 Offset: 0x57BB780 VA: 0x57BB780
	public UGCLogicEntityBridgingMgr get_UGCLogicEntityBridgingMgr() { }

	// RVA: 0x57C2754 Offset: 0x57C2754 VA: 0x57C2754
	private void CacheLoadedCreatorTrace(byte[] runtimeBytes) { }

	// RVA: 0x57C2828 Offset: 0x57C2828 VA: 0x57C2828
	private void ClearLoadedCreatorTrace() { }

	// RVA: 0x57C2888 Offset: 0x57C2888 VA: 0x57C2888
	private void ApplyCreatorTrace(KLKGABNDALD runtimeData, uint slotID) { }

	// RVA: 0x57C29B4 Offset: 0x57C29B4 VA: 0x57C29B4
	public UIModelUGCTimelineEditData GetTimelineEditData() { }

	[CompilerGenerated]
	// RVA: 0x57C2A0C Offset: 0x57C2A0C VA: 0x57C2A0C
	public EFPAIPBFPCG get_SceneBuilder() { }

	[CompilerGenerated]
	// RVA: 0x57C2A14 Offset: 0x57C2A14 VA: 0x57C2A14
	private void set_SceneBuilder(EFPAIPBFPCG value) { }

	[CompilerGenerated]
	// RVA: 0x57C2A20 Offset: 0x57C2A20 VA: 0x57C2A20
	public UGCMiniMapMgr get_MiniMapMgr() { }

	[CompilerGenerated]
	// RVA: 0x57C2A28 Offset: 0x57C2A28 VA: 0x57C2A28
	private void set_MiniMapMgr(UGCMiniMapMgr value) { }

	// RVA: 0x57C2A34 Offset: 0x57C2A34 VA: 0x57C2A34
	public BGNDAHADKLB get_ShopEditor() { }

	[CompilerGenerated]
	// RVA: 0x57C2AF4 Offset: 0x57C2AF4 VA: 0x57C2AF4
	public UGCResourceEditor get_ResourceEditor() { }

	[CompilerGenerated]
	// RVA: 0x57C2AFC Offset: 0x57C2AFC VA: 0x57C2AFC
	private void set_ResourceEditor(UGCResourceEditor value) { }

	// RVA: 0x57C2B08 Offset: 0x57C2B08 VA: 0x57C2B08
	public bool get_HasSomethingToSave() { }

	// RVA: 0x57C2B68 Offset: 0x57C2B68 VA: 0x57C2B68
	public void set_HasSomethingToSave(bool value) { }

	[CompilerGenerated]
	// RVA: 0x57C2CA8 Offset: 0x57C2CA8 VA: 0x57C2CA8
	public bool get_HasCreatedAllEntityFromData() { }

	[CompilerGenerated]
	// RVA: 0x57C2CB0 Offset: 0x57C2CB0 VA: 0x57C2CB0
	public void set_HasCreatedAllEntityFromData(bool value) { }

	// RVA: 0x57C2CB8 Offset: 0x57C2CB8 VA: 0x57C2CB8
	public int get_PublicVersion() { }

	// RVA: 0x57C2D18 Offset: 0x57C2D18 VA: 0x57C2D18
	public void set_PublicVersion(int value) { }

	// RVA: 0x57C2D78 Offset: 0x57C2D78 VA: 0x57C2D78
	public bool get_FromTemplate() { }

	// RVA: 0x57C2DD8 Offset: 0x57C2DD8 VA: 0x57C2DD8
	public void set_FromTemplate(bool value) { }

	// RVA: 0x57C2E38 Offset: 0x57C2E38 VA: 0x57C2E38
	public void .ctor(BNOIPMIBMLF ownerGame, IUGCEditor<List<BKLCNOOFKHN>> graphEditor, IUGCEditor<CODKNFLIBBP> workflowEditor, IUGCEditor<List<OGFHBHBBANE>> entityEditor, IUGCEditor<HNOBEMDMPPD> hudEditor, IUGCEditor<IHGAMHKEIJB> mapEditor, IUGCEditor<GOMNMIEHAGH> modeSettingEditor, IUGCEditor<ANOEMAOLMFH> plotEditor, IUGCEditor<HDOLGJAKGAJ> shopEditor, IUGCEditor<KDMOCHADNFE> customEventEditor) { }

	// RVA: 0x57C3110 Offset: 0x57C3110 VA: 0x57C3110
	public bool LoadEditors(byte[] projectDataBytes, bool fromTemplate = false, byte[] runtimeDataBytes, bool useRuntimeDataTrace = false) { }

	// RVA: 0x57C46DC Offset: 0x57C46DC VA: 0x57C46DC
	public bool ReloadEditors() { }

	// RVA: 0x57C4FC4 Offset: 0x57C4FC4 VA: 0x57C4FC4
	public bool LoadEditorsWithoutProjectData() { }

	// RVA: 0x57C3A70 Offset: 0x57C3A70 VA: 0x57C3A70
	public bool UnloadEditors() { }

	// RVA: 0x57C53D8 Offset: 0x57C53D8 VA: 0x57C53D8
	public bool LoadProjectDataFromLocal(uint slotID, EWorkshop.SlotType slotType) { }

	// RVA: 0x57C55B8 Offset: 0x57C55B8 VA: 0x57C55B8
	public bool LoadProjectDataFromTemplate(uint gameMode, uint template, uint mapId, uint areId) { }

	// RVA: 0x57C5710 Offset: 0x57C5710 VA: 0x57C5710
	public bool LoadProjectDataFromTemplateResource(ResourceID templateResourceId) { }

	// RVA: 0x57C58F4 Offset: 0x57C58F4 VA: 0x57C58F4
	public bool LoadProjectDataFromConfig() { }

	// RVA: 0x57C5F28 Offset: 0x57C5F28 VA: 0x57C5F28
	public void ClearWidgetLogicEntityData() { }

	[Obsolete]
	// RVA: 0x57C60E4 Offset: 0x57C60E4 VA: 0x57C60E4
	public bool ExportAllData() { }

	// RVA: 0x57C8450 Offset: 0x57C8450 VA: 0x57C8450
	private bool TryBuildClientOnlyRuntimeData(KLKGABNDALD runtimeData, KMNIGEHBLMD downloadDesc, out byte[] clientRuntimeDataBytes, out string clientRuntimeDebugDataJsonString, out string clientRuntimeBuildReportJsonString, out EExportFailReason failReason) { }

	[IDTag(0)]
	[Obsolete("Use EExportFailReason")]
	// RVA: 0x57C8FEC Offset: 0x57C8FEC VA: 0x57C8FEC
	public void ExportAllDataAsync(uint slotID, Action<bool> exportCallback) { }

	[IDTag(1)]
	// RVA: 0x57C92C4 Offset: 0x57C92C4 VA: 0x57C92C4
	public void ExportAllDataAsync(uint slotID, Action<EExportFailReason> exportCallback) { }

	// RVA: 0x57C9090 Offset: 0x57C9090 VA: 0x57C9090
	private void EnqueueAndStart(uint slotID, UGCEditorManager.ExportPendingCallback pending) { }

	// RVA: 0x57C9450 Offset: 0x57C9450 VA: 0x57C9450
	private void ExecuteAllAsyncCallbacksInQueue(EExportFailReason reason) { }

	[IteratorStateMachine]
	// RVA: 0x57C936C Offset: 0x57C936C VA: 0x57C936C
	private IEnumerator OnExportAllDataCoroutine(uint slotID, Action<EExportFailReason> exportCallback) { }

	// RVA: 0x57C8210 Offset: 0x57C8210 VA: 0x57C8210
	public bool ExportWorkflowEditor(out byte[] projectDataBytes, out CODKNFLIBBP runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x57C892C Offset: 0x57C892C VA: 0x57C892C
	private List<Transform> CollectAllSceneEditObjectsExcludeChildren() { }

	// RVA: 0x57C410C Offset: 0x57C410C VA: 0x57C410C
	public void CacheEditorErrors() { }

	// RVA: 0x57C9670 Offset: 0x57C9670 VA: 0x57C9670
	public bool SaveAllDataToLocal(uint slotID, bool saveScreenShot = false) { }

	// RVA: 0x57C9B24 Offset: 0x57C9B24 VA: 0x57C9B24
	public static bool IsEditorOnlyPropID(int propID) { }

	// RVA: 0x57C8C8C Offset: 0x57C8C8C VA: 0x57C8C8C
	private static bool CheckHasAutoSaveAttributes() { }

	// RVA: 0x57C9BA4 Offset: 0x57C9BA4 VA: 0x57C9BA4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x57C9C10 Offset: 0x57C9C10 VA: 0x57C9C10
	private void <EnqueueAndStart>b__117_0(EExportFailReason reason) { }

	[CompilerGenerated]
	// RVA: 0x57C9C14 Offset: 0x57C9C14 VA: 0x57C9C14
	internal static void <OnExportAllDataCoroutine>g__MarkFail|119_0(EExportFailReason reason, ref UGCEditorManager.<>c__DisplayClass119_0 ) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct ExportPendingCallback // TypeDefIndex: 32978
{

	// Fields
	public Action<bool> LegacyCb; // 0x0
	public Action<EExportFailReason> ReasonCb; // 0x8
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private struct <>c__DisplayClass119_0 // TypeDefIndex: 32979
{

	// Fields
	public EExportFailReason failReason; // 0x0
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnExportAllDataCoroutine>d__119 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32980
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public uint slotID; // 0x20
	public UGCEditorManager <>4__this; // 0x28
	public Action<EExportFailReason> exportCallback; // 0x30
	private UGCEditorManager.<>c__DisplayClass119_0 <>8__1; // 0x38
	private UIModelSceneEdit <uiModel>5__2; // 0x40
	private UIModelUGCModeEdit <modeEdit>5__3; // 0x48
	private ModeVariables <allvars>5__4; // 0x50
	private EditorMiscData <miscData>5__5; // 0x58
	private byte[] <hudProject>5__6; // 0x60
	private GOMNMIEHAGH <modeSettingRuntimeData>5__7; // 0x68
	private bool <succ>5__8; // 0x70
	private byte[] <projectDataBytes>5__9; // 0x78
	private HIDGKMMCLCM <projectData>5__10; // 0x80
	private byte[] <runtimeDataBytes>5__11; // 0x88
	private byte[] <clientRuntimeDataBytes>5__12; // 0x90
	private KLKGABNDALD <runtimeData>5__13; // 0x98
	private UIModelUGCHudEdit <hudEdit>5__14; // 0xA0
	private KDFKENAAPJP <resInfoForLocalTest>5__15; // 0xA8
	private KMNIGEHBLMD <downloadDescForLocalTest>5__16; // 0xB0
	private byte[] <projectMetaDataBytes>5__17; // 0xB8
	private LEFBKCKAHIG.HPDEDMJKFKC <editorError>5__18; // 0xC0
	private UGCMapScreenShot <screenShot>5__19; // 0xC8
	private List<Transform> <transforms>5__20; // 0xD0

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x57C9D1C Offset: 0x57C9D1C VA: 0x57C9D1C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x57C9D48 Offset: 0x57C9D48 VA: 0x57C9D48 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x57C9E40 Offset: 0x57C9E40 VA: 0x57C9E40 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x57CF1F0 Offset: 0x57CF1F0 VA: 0x57CF1F0
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x57CF404 Offset: 0x57CF404 VA: 0x57CF404 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x57CF40C Offset: 0x57CF40C VA: 0x57CF40C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x57CF44C Offset: 0x57CF44C VA: 0x57CF44C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
