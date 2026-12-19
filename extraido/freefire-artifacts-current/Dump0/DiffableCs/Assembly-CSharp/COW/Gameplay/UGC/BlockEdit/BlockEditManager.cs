// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockEditManager : SingletonModule<BlockEditManager>, IUGCEditor<List<BKLCNOOFKHN>> // TypeDefIndex: 33608
{

	// Fields
	public static BlockEditContext BlockDefineContext; // 0x0
	public EditorEntityData EntityData; // 0x18
	private EBlockEditProjectType CurrentSaveProjectType; // 0x20
	private const int m_ScreenshotWidth = 264;
	private const int m_ScreenshotHeight = 172;
	private List<BlockTemplateData> m_CustomTemplateDataList; // 0x28
	private List<BlockTemplateData> m_LibraryTemplateDataList; // 0x30
	private bool m_IsCustomTemplateSortDirty; // 0x38
	private static readonly Regex JsonFixer; // 0x8

	// Properties
	public List<BlockTemplateData> CustomTemplateDataList { get; }
	public List<BlockTemplateData> LibraryTemplateDataList { get; }

	// Methods

	// RVA: 0x59F108C Offset: 0x59F108C VA: 0x59F108C
	public List<BlockTemplateData> get_CustomTemplateDataList() { }

	// RVA: 0x59F1380 Offset: 0x59F1380 VA: 0x59F1380
	public List<BlockTemplateData> get_LibraryTemplateDataList() { }

	// RVA: 0x59F1C48 Offset: 0x59F1C48 VA: 0x59F1C48 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x59F1CA4 Offset: 0x59F1CA4 VA: 0x59F1CA4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x59F1D88 Offset: 0x59F1D88 VA: 0x59F1D88
	public GraphData GetGraphData(string gId) { }

	// RVA: 0x59F1E80 Offset: 0x59F1E80 VA: 0x59F1E80
	private bool LoadBlockDefine() { }

	// RVA: 0x59F2340 Offset: 0x59F2340 VA: 0x59F2340
	private bool LoadBlockLibrary() { }

	// RVA: 0x59F2760 Offset: 0x59F2760 VA: 0x59F2760
	public bool LoadBlockDefineAndLib() { }

	// RVA: 0x59F281C Offset: 0x59F281C VA: 0x59F281C
	public bool ImportUserBlockData() { }

	// RVA: 0x59F3480 Offset: 0x59F3480 VA: 0x59F3480
	public GraphData AddGraph(string entityID, int declare = 0) { }

	// RVA: 0x59F35FC Offset: 0x59F35FC VA: 0x59F35FC
	public GraphData AddGraphForType(string logicEntityType, int declare = 0) { }

	// RVA: 0x59F3770 Offset: 0x59F3770 VA: 0x59F3770
	public bool CloneAndTryAddGraph(string newEntityID, string graphID, out GraphData newGraph) { }

	// RVA: 0x59F3ADC Offset: 0x59F3ADC VA: 0x59F3ADC
	public void SetGraphDeleteState(string bindEntityId, bool b) { }

	// RVA: 0x59F3D94 Offset: 0x59F3D94 VA: 0x59F3D94
	public bool HasBinding(GraphData graphData) { }

	// RVA: 0x59F3EFC Offset: 0x59F3EFC VA: 0x59F3EFC
	public bool IsCopyContentExist() { }

	// RVA: 0x59F4068 Offset: 0x59F4068 VA: 0x59F4068
	public bool IsPopContentExist() { }

	// RVA: 0x59F4320 Offset: 0x59F4320 VA: 0x59F4320
	public bool ExportBlockData(BlockData blockData) { }

	// RVA: 0x59F4BAC Offset: 0x59F4BAC VA: 0x59F4BAC
	public bool ExportAllBlockData() { }

	// RVA: 0x59F4828 Offset: 0x59F4828 VA: 0x59F4828
	public bool SaveUserBlockData() { }

	// RVA: 0x59F52C0 Offset: 0x59F52C0 VA: 0x59F52C0
	public GraphData CreateBlockTemplateGraphData(BlockData blockData) { }

	// RVA: 0x59F5428 Offset: 0x59F5428 VA: 0x59F5428
	public bool ExportBlockTemplateData(string templateId, string name, string desc, byte[] cover, GraphData graphData, out IGADFDKGMEI templateData) { }

	// RVA: 0x59F590C Offset: 0x59F590C VA: 0x59F590C
	public void RemoveGraph(string graphID) { }

	// RVA: 0x59F5B8C Offset: 0x59F5B8C VA: 0x59F5B8C
	public void ClearEmptyGraphs() { }

	// RVA: 0x59F5CEC Offset: 0x59F5CEC VA: 0x59F5CEC
	public string GetEntityIDFromGraphID(string graphID, bool bTemplate = false) { }

	// RVA: 0x59F5E38 Offset: 0x59F5E38 VA: 0x59F5E38
	public OJHNAENLBIO GetEntityDataFromGraphID(string graphID) { }

	// RVA: 0x59F5EBC Offset: 0x59F5EBC VA: 0x59F5EBC
	public GraphData GetLastEditGraph(OJHNAENLBIO entity) { }

	// RVA: 0x59F6034 Offset: 0x59F6034 VA: 0x59F6034
	public TypeInfo GetEntityTypeFromGraphID(string graphID, bool bTemplate = false) { }

	// RVA: 0x59F60F8 Offset: 0x59F60F8 VA: 0x59F60F8
	public bool ExtractEventTypeUGCCustomModeMapContent(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData, EventLogger.EventTypeUGCCustomModeMapContent output) { }

	// RVA: 0x59F64D8 Offset: 0x59F64D8 VA: 0x59F64D8
	public bool LoadTemplate(byte[] graphDataBytes, List<OJHNAENLBIO> entityData, Dictionary<string, string> entityMapping) { }

	// RVA: 0x59F621C Offset: 0x59F621C VA: 0x59F621C Slot: 12
	public bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x59F4C80 Offset: 0x59F4C80 VA: 0x59F4C80
	public bool ZipProjectData(byte[] rawData, out byte[] result) { }

	// RVA: 0x59F2A38 Offset: 0x59F2A38 VA: 0x59F2A38
	public bool UnzipProjectData(byte[] zippedData, out byte[] result) { }

	// RVA: 0x59F6C4C Offset: 0x59F6C4C VA: 0x59F6C4C Slot: 13
	private bool COW.Gameplay.UGC.IUGCEditor<System.Collections.Generic.List<message.UGCGraphDataV2>>.UnloadProject() { }

	// RVA: 0x59F6CAC Offset: 0x59F6CAC VA: 0x59F6CAC
	public bool ExportPartial(List<GraphData> graphs, out byte[] templateDataBytes) { }

	// RVA: 0x59F7284 Offset: 0x59F7284 VA: 0x59F7284 Slot: 14
	private bool COW.Gameplay.UGC.IUGCEditor<System.Collections.Generic.List<message.UGCGraphDataV2>>.Export(out byte[] projectDataBytes, out List<BKLCNOOFKHN> runtimeData, ref EditorMiscData miscData) { }

	// RVA: 0x59F7A20 Offset: 0x59F7A20 VA: 0x59F7A20 Slot: 15
	private bool COW.Gameplay.UGC.IUGCEditor<System.Collections.Generic.List<message.UGCGraphDataV2>>.CheckLegality(ref EditorMiscData miscData) { }

	// RVA: -1 Offset: -1
	private byte[] ToBytes<T>(T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DCE2C Offset: 0x78DCE2C VA: 0x78DCE2C
	|-BlockEditManager.ToBytes<object>
	|
	|-RVA: 0x78DCFF0 Offset: 0x78DCFF0 VA: 0x78DCFF0
	|-BlockEditManager.ToBytes<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private T ToObject<T>(byte[] bytes) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DD2EC Offset: 0x78DD2EC VA: 0x78DD2EC
	|-BlockEditManager.ToObject<object>
	|
	|-RVA: 0x78DD4F0 Offset: 0x78DD4F0 VA: 0x78DD4F0
	|-BlockEditManager.ToObject<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x59F707C Offset: 0x59F707C VA: 0x59F707C
	private byte[] JsonDataToBytes(Func<JsonWriter, List<GraphData>, bool> serializeFunc, List<GraphData> graphs) { }

	// RVA: 0x59F50CC Offset: 0x59F50CC VA: 0x59F50CC
	private byte[] BlockTemplateJsonDataToBytes(Func<JsonWriter, bool> serializeFunc) { }

	// RVA: 0x59F7BBC Offset: 0x59F7BBC VA: 0x59F7BBC
	private JsonData BytesToJsonData(byte[] bytes) { }

	// RVA: 0x59F6A58 Offset: 0x59F6A58 VA: 0x59F6A58
	private bool BuildGraphs(byte[] bytes) { }

	// RVA: 0x59F683C Offset: 0x59F683C VA: 0x59F683C
	private bool BuildGraphsFromSerMap(byte[] bytes) { }

	// RVA: 0x59F310C Offset: 0x59F310C VA: 0x59F310C
	private bool BuildBlockTemplateDataFromSerMap(byte[] bytes, out GraphData graphData) { }

	// RVA: 0x59F2DC0 Offset: 0x59F2DC0 VA: 0x59F2DC0
	private bool BuildBlockTemplateData(byte[] bytes, out GraphData graphData) { }

	// RVA: 0x59F7F54 Offset: 0x59F7F54 VA: 0x59F7F54
	public void SaveGraphLocally(string filename) { }

	// RVA: 0x59F829C Offset: 0x59F829C VA: 0x59F829C
	public void LoadGraphLocally() { }

	// RVA: 0x59F87F0 Offset: 0x59F87F0 VA: 0x59F87F0
	public BlockData FindDefBlock(BlockData refBlock) { }

	// RVA: 0x59F1174 Offset: 0x59F1174 VA: 0x59F1174
	private void LoadCustomBlockTemplate() { }

	// RVA: 0x59F9070 Offset: 0x59F9070 VA: 0x59F9070
	public void RegisterCustomBlockTemplate(UGCAssetMetadata assetMeta) { }

	// RVA: 0x59F9580 Offset: 0x59F9580 VA: 0x59F9580
	public void RemoveCustomBlockTemplate(string assetId) { }

	// RVA: 0x59F943C Offset: 0x59F943C VA: 0x59F943C
	private bool TryGetCustomTemplateIndexById(string assetId, out int index) { }

	// RVA: 0x59F9664 Offset: 0x59F9664 VA: 0x59F9664
	public void SortCustomBlockTemplate() { }

	// RVA: 0x59F9258 Offset: 0x59F9258 VA: 0x59F9258
	private bool TryBuildBlockTemplateGraphAndImage(byte[] graphBytes, byte[] imageBytes, out GraphData graphData, out Texture2D templateImage) { }

	// RVA: 0x59F1468 Offset: 0x59F1468 VA: 0x59F1468
	private void LoadLibraryBlockTemplateData() { }

	// RVA: 0x59F97F4 Offset: 0x59F97F4 VA: 0x59F97F4
	public void .ctor() { }

	// RVA: 0x59F985C Offset: 0x59F985C VA: 0x59F985C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33606
{

	// Fields
	public static readonly BlockEditManager.<>c <>9; // 0x0
	public static Func<string, bool> <>9__44_0; // 0x8
	public static Action<GraphData> <>9__57_0; // 0x10
	public static Comparison<BlockTemplateData> <>9__63_0; // 0x18
	public static Comparison<BlockTemplateData> <>9__65_0; // 0x20

	// Methods

	// RVA: 0x59F9934 Offset: 0x59F9934 VA: 0x59F9934
	private static void .cctor() { }

	// RVA: 0x59F9998 Offset: 0x59F9998 VA: 0x59F9998
	public void .ctor() { }

	// RVA: 0x59F99A0 Offset: 0x59F99A0 VA: 0x59F99A0
	internal bool <COW.Gameplay.UGC.IUGCEditor<System.Collections.Generic.List<message.UGCGraphDataV2>>.Export>b__44_0(string key) { }

	// RVA: 0x59F9A58 Offset: 0x59F9A58 VA: 0x59F9A58
	internal void <LoadGraphLocally>b__57_0(GraphData graph) { }

	// RVA: 0x59F9B80 Offset: 0x59F9B80 VA: 0x59F9B80
	internal int <SortCustomBlockTemplate>b__63_0(BlockTemplateData a, BlockTemplateData b) { }

	// RVA: 0x59F9CB0 Offset: 0x59F9CB0 VA: 0x59F9CB0
	internal int <LoadLibraryBlockTemplateData>b__65_0(BlockTemplateData x, BlockTemplateData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 33607
{

	// Fields
	public string bindEntityId; // 0x10

	// Methods

	// RVA: 0x59F3D4C Offset: 0x59F3D4C VA: 0x59F3D4C
	public void .ctor() { }

	// RVA: 0x59F9CD8 Offset: 0x59F9CD8 VA: 0x59F9CD8
	internal bool <SetGraphDeleteState>b__0(GraphData e) { }
}
