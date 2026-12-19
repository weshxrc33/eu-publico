// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockEditContext // TypeDefIndex: 33604
{

	// Fields
	public readonly BlockDefineDictionary BlockDefine; // 0x10
	public readonly BlockEditLibraries BlockLibraries; // 0x18
	public readonly BlockEditGraphs BlockGraphs; // 0x20
	public GraphData CurrentBuildGraphData; // 0x28
	public GraphData CurrentExportGraphData; // 0x30
	public EditorMiscData CurrentExportMiscData; // 0x38
	public GraphData CurrentEditGraphData; // 0x40
	public List<string> CurrentEditOwnedEventNameList; // 0x48
	public string CopyBlockId; // 0x50
	public string CopyBlockOwnerGraphId; // 0x58
	public readonly List<EventLogger.EventTypeWorkshopSceneEdit.ExportBlockInfo> UserExportDataLogExportInfo; // 0x60
	public readonly List<EventLogger.EventTypeWorkshopSceneEdit.ImportBlockInfo> UserExportDataLogImportInfo; // 0x68
	public GraphData BlockTemplateGraphData; // 0x70
	public Dictionary<uint, UGCBlockConfigData> RawBlockConfigData; // 0x78
	private Dictionary<string, UGCBlockConfigData> m_OfflineBlockConfigData; // 0x80
	public readonly List<BKLCNOOFKHN> CurrentExportGraphProtoDatas; // 0x88
	public BKLCNOOFKHN CurrentExportGraphProtoData; // 0x90
	public Dictionary<string, string> TemplateGraphMapping; // 0x98
	private bool mCSVLoaded; // 0xA0

	// Properties
	private Dictionary<string, UGCBlockConfigData> OfflineBlockConfigData { get; }

	// Methods

	// RVA: 0x59F012C Offset: 0x59F012C VA: 0x59F012C
	private Dictionary<string, UGCBlockConfigData> get_OfflineBlockConfigData() { }

	// RVA: 0x59F0484 Offset: 0x59F0484 VA: 0x59F0484
	public void .ctor() { }

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData, List<GraphData> graphs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DA298 Offset: 0x78DA298 VA: 0x78DA298
	|-BlockEditContext.Serialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool SerializeBlockTemplate<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DA538 Offset: 0x78DA538 VA: 0x78DA538
	|-BlockEditContext.SerializeBlockTemplate<object>
	*/

	// RVA: 0x59F06C0 Offset: 0x59F06C0 VA: 0x59F06C0
	public bool ToJsonData(JsonWriter writer, List<GraphData> graphs) { }

	// RVA: 0x59F07C4 Offset: 0x59F07C4 VA: 0x59F07C4
	public bool ToBlockTemplateJsonData(JsonWriter writer) { }

	// RVA: 0x59F08B4 Offset: 0x59F08B4 VA: 0x59F08B4
	public void ClearUserExportBlockInfo() { }

	// RVA: 0x59F0994 Offset: 0x59F0994 VA: 0x59F0994
	public void GetUserExportBlockInfo(List<EventLogger.EventTypeWorkshopSceneEdit.ExportBlockInfo> exportBlockInfos, List<EventLogger.EventTypeWorkshopSceneEdit.ImportBlockInfo> importBlockInfos) { }

	// RVA: 0x59F0A74 Offset: 0x59F0A74 VA: 0x59F0A74
	public void AddUserExportBlockInfo() { }

	// RVA: 0x59F0C08 Offset: 0x59F0C08 VA: 0x59F0C08
	public EventLogger.EventTypeWorkshopSceneEdit.ImportBlockInfo AddUserImportBlockInfo() { }

	// RVA: 0x59F0DA4 Offset: 0x59F0DA4 VA: 0x59F0DA4
	public UGCBlockConfigData GetConfigData(string typeName) { }

	// RVA: 0x59F0F90 Offset: 0x59F0F90 VA: 0x59F0F90
	public List<string> UpdateCurrentEditGraphOwnedEventList() { }
}
