// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class GraphData : IBlockDataContainer // TypeDefIndex: 33634
{

	// Fields
	public string id; // 0x10
	private bool mIsDeleted; // 0x18
	private string m_EntityID; // 0x20
	private TypeInfo m_EntityType; // 0x28
	public CanvasData Canvas; // 0x30
	public List<BlockData> RootBlockDataList; // 0x38
	public Dictionary<string, GraphVarDefineData> GraphVarDefines; // 0x40
	public List<GraphVarDefineData> GraphVarDefinesList; // 0x48
	[CompilerGenerated]
	private BlockEditContext <Context>k__BackingField; // 0x50
	private CommandFactory CommandFactory; // 0x58
	public BlockEditCommandManager CommandManager; // 0x60
	public Dictionary<string, LocalVarDefineData> LocalVarDefines; // 0x68
	public Dictionary<string, BlockData> AllBlockDatas; // 0x70
	public Dictionary<string, FuncDefineData> FuncDefines; // 0x78
	public bool CheckLegalityPassed; // 0x80
	public int Declare; // 0x84
	public string LastEditTime; // 0x88
	public string BlockTemplateName; // 0x90
	public string BlockTemplateDescription; // 0x98

	// Properties
	public bool IsDeleted { get; set; }
	public string EntityID { get; set; }
	public string EntityType { get; set; }
	public BlockEditContext Context { get; set; }

	// Methods

	// RVA: 0x5A05C4C Offset: 0x5A05C4C VA: 0x5A05C4C
	public bool get_IsDeleted() { }

	// RVA: 0x5A090DC Offset: 0x5A090DC VA: 0x5A090DC
	public void set_IsDeleted(bool value) { }

	// RVA: 0x5A07760 Offset: 0x5A07760 VA: 0x5A07760
	public string get_EntityID() { }

	// RVA: 0x5A0913C Offset: 0x5A0913C VA: 0x5A0913C
	public void set_EntityID(string value) { }

	// RVA: 0x5A08EC8 Offset: 0x5A08EC8 VA: 0x5A08EC8
	public string get_EntityType() { }

	// RVA: 0x5A092F8 Offset: 0x5A092F8 VA: 0x5A092F8
	public void set_EntityType(string value) { }

	[CompilerGenerated]
	// RVA: 0x5A09560 Offset: 0x5A09560 VA: 0x5A09560
	public BlockEditContext get_Context() { }

	[CompilerGenerated]
	// RVA: 0x5A09568 Offset: 0x5A09568 VA: 0x5A09568
	private void set_Context(BlockEditContext value) { }

	// RVA: 0x5A09570 Offset: 0x5A09570 VA: 0x5A09570
	internal void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, Action<GraphData> mockingFunc) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7953644 Offset: 0x7953644 VA: 0x7953644
	|-GraphData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool DeserializeBlockTemplate<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7953CDC Offset: 0x7953CDC VA: 0x7953CDC
	|-GraphData.DeserializeBlockTemplate<object>
	*/

	// RVA: -1 Offset: -1
	public bool DeserializeGraphCoreContent<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795424C Offset: 0x795424C VA: 0x795424C
	|-GraphData.DeserializeGraphCoreContent<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7954E54 Offset: 0x7954E54 VA: 0x7954E54
	|-GraphData.Serialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool SerializeGraphCoreContent<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7955188 Offset: 0x7955188 VA: 0x7955188
	|-GraphData.SerializeGraphCoreContent<object>
	*/

	// RVA: 0x5A05CC4 Offset: 0x5A05CC4 VA: 0x5A05CC4
	public BKLCNOOFKHN ToExportProtoData(BlockEditContext context) { }

	// RVA: 0x5A09B14 Offset: 0x5A09B14 VA: 0x5A09B14
	public GraphData Clone(string entityId, bool forUserBlock = false, bool forEntityClone = false) { }

	// RVA: 0x5A09D08 Offset: 0x5A09D08 VA: 0x5A09D08
	public void CloneCoreContent(GraphData result, bool forEntityClone = false) { }

	[IDTag(0)]
	// RVA: 0x5A0A52C Offset: 0x5A0A52C VA: 0x5A0A52C
	public bool RegisterLocalVar(LocalVarDefineData varDefineData) { }

	[IDTag(0)]
	// RVA: 0x5A0A608 Offset: 0x5A0A608 VA: 0x5A0A608
	public bool UnregisterLocalVar(string varId) { }

	[IDTag(1)]
	// RVA: 0x5A0A748 Offset: 0x5A0A748 VA: 0x5A0A748
	public void RegisterLocalVar(VarRecord varRecord) { }

	[IDTag(1)]
	// RVA: 0x5A0A888 Offset: 0x5A0A888 VA: 0x5A0A888
	public void UnregisterLocalVar(VarRecord varRecord) { }

	// RVA: 0x5A0A9A0 Offset: 0x5A0A9A0 VA: 0x5A0A9A0
	public bool AddGraphVar(GraphVarRecord record) { }

	// RVA: 0x5A0AC9C Offset: 0x5A0AC9C VA: 0x5A0AC9C
	public void RemoveGraphVar(GraphVarRecord record) { }

	// RVA: 0x5A0ADF4 Offset: 0x5A0ADF4 VA: 0x5A0ADF4
	public bool RegisterFunc(FuncDefineData funcDefineData) { }

	// RVA: 0x5A0AED0 Offset: 0x5A0AED0 VA: 0x5A0AED0
	public bool UnregisterFunc(string funcId) { }

	// RVA: 0x5A0B018 Offset: 0x5A0B018 VA: 0x5A0B018
	public FuncDefineData CreateFunc(string funcName, TypeInfo returnType, List<string> paramNames, List<string> paramTypes, out BlockData definerData) { }

	// RVA: -1 Offset: -1
	public T CreateCommand<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795354C Offset: 0x795354C VA: 0x795354C
	|-GraphData.CreateCommand<object>
	*/

	// RVA: -1 Offset: -1
	public void ReleaseCommand<T>(T command) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7954D44 Offset: 0x7954D44 VA: 0x7954D44
	|-GraphData.ReleaseCommand<object>
	*/

	// RVA: 0x5A0B7EC Offset: 0x5A0B7EC VA: 0x5A0B7EC Slot: 4
	public BlockData GetOwner() { }

	// RVA: 0x5A0B84C Offset: 0x5A0B84C VA: 0x5A0B84C Slot: 5
	public int GetChildIndex(BlockData blockData) { }

	[IDTag(0)]
	// RVA: 0x5A0A17C Offset: 0x5A0A17C VA: 0x5A0A17C Slot: 6
	public bool AddBlockData(BlockData blockData, int index, bool doRegistering = true) { }

	[IDTag(0)]
	// RVA: 0x5A0B8EC Offset: 0x5A0B8EC VA: 0x5A0B8EC Slot: 7
	public bool RemoveBlockData(BlockData blockData, bool doUnregistering = true) { }

	[IDTag(1)]
	// RVA: 0x5A0BA80 Offset: 0x5A0BA80 VA: 0x5A0BA80 Slot: 8
	public bool AddBlockData(BlockRecord record) { }

	[IDTag(1)]
	// RVA: 0x5A0BD20 Offset: 0x5A0BD20 VA: 0x5A0BD20 Slot: 9
	public bool RemoveBlockData(BlockRecord record) { }

	// RVA: 0x5A0AB1C Offset: 0x5A0AB1C VA: 0x5A0AB1C
	public void RefreshGraphVarDefinesIndex() { }

	// RVA: -1 Offset: -1
	public void UpdateRecursively<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7955D2C Offset: 0x7955D2C VA: 0x7955D2C
	|-GraphData.UpdateRecursively<object>
	|
	|-RVA: 0x7955E14 Offset: 0x7955E14 VA: 0x7955E14
	|-GraphData.UpdateRecursively<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UpdateExportableRecursively<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795585C Offset: 0x795585C VA: 0x795585C
	|-GraphData.UpdateExportableRecursively<object>
	|
	|-RVA: 0x7955A34 Offset: 0x7955A34 VA: 0x7955A34
	|-GraphData.UpdateExportableRecursively<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5A06B50 Offset: 0x5A06B50 VA: 0x5A06B50
	public void CollectCustomString(EditorMiscData miscData) { }

	// RVA: 0x5A07864 Offset: 0x5A07864 VA: 0x5A07864
	public void CollectAllRefSceneEntity(EditorMiscData miscData) { }

	// RVA: 0x5A06FB0 Offset: 0x5A06FB0 VA: 0x5A06FB0
	public bool CheckLegality() { }

	// RVA: 0x5A0C1C4 Offset: 0x5A0C1C4 VA: 0x5A0C1C4
	public bool IsLegalEvent(BlockData blockData, List<string> eventList) { }

	// RVA: 0x5A0BF0C Offset: 0x5A0BF0C VA: 0x5A0BF0C
	public void ClearBlockAvailable() { }

	// RVA: 0x5A0C5C0 Offset: 0x5A0C5C0 VA: 0x5A0C5C0
	public void UpdateAfterImportBlockTemplateBuilt() { }

	// RVA: 0x5A0C788 Offset: 0x5A0C788 VA: 0x5A0C788
	public void Clear() { }

	// RVA: 0x5A0C8AC Offset: 0x5A0C8AC VA: 0x5A0C8AC
	public bool IsEmpty() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33632
{

	// Fields
	public static readonly GraphData.<>c <>9; // 0x0
	public static Action<ValueData> <>9__64_0; // 0x8

	// Methods

	// RVA: 0x5A0C96C Offset: 0x5A0C96C VA: 0x5A0C96C
	private static void .cctor() { }

	// RVA: 0x5A0C9D0 Offset: 0x5A0C9D0 VA: 0x5A0C9D0
	public void .ctor() { }

	// RVA: 0x5A0C9D8 Offset: 0x5A0C9D8 VA: 0x5A0C9D8
	internal void <ClearBlockAvailable>b__64_0(ValueData v) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c__34<T> // TypeDefIndex: 33633
{

	// Fields
	public static readonly GraphData.<>c__34<T> <>9; // 0x0
	public static Comparison<GraphVarDefineData> <>9__34_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B31E88 Offset: 0x7B31E88 VA: 0x7B31E88
	|-GraphData.<>c__34<object>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32058 Offset: 0x7B32058 VA: 0x7B32058
	|-GraphData.<>c__34<object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal int <DeserializeGraphCoreContent>b__34_0(GraphVarDefineData x, GraphVarDefineData y) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32060 Offset: 0x7B32060 VA: 0x7B32060
	|-GraphData.<>c__34<object>.<DeserializeGraphCoreContent>b__34_0
	*/
}
