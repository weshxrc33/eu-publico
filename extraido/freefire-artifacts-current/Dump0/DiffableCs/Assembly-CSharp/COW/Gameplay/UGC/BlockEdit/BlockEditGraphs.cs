// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockEditGraphs // TypeDefIndex: 33631
{

	// Fields
	[CompilerGenerated]
	private BlockEditContext <Context>k__BackingField; // 0x10
	public List<GraphData> Graphs; // 0x18
	public Dictionary<string, GraphData> GraphDictionary; // 0x20

	// Properties
	public BlockEditContext Context { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5A0580C Offset: 0x5A0580C VA: 0x5A0580C
	public BlockEditContext get_Context() { }

	[CompilerGenerated]
	// RVA: 0x5A05814 Offset: 0x5A05814 VA: 0x5A05814
	private void set_Context(BlockEditContext value) { }

	// RVA: 0x5A0581C Offset: 0x5A0581C VA: 0x5A0581C
	public void .ctor(BlockEditContext context) { }

	// RVA: 0x5A05918 Offset: 0x5A05918 VA: 0x5A05918
	public void Clear() { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, Action<GraphData> mockingFunc) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DADE8 Offset: 0x78DADE8 VA: 0x78DADE8
	|-BlockEditGraphs.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData, List<GraphData> graphs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DB3C0 Offset: 0x78DB3C0 VA: 0x78DB3C0
	|-BlockEditGraphs.Serialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool CheckAndSerializeGraph<T>(IBlockSerializer<T> serializer, T serializedData, GraphData graph) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DAA94 Offset: 0x78DAA94 VA: 0x78DAA94
	|-BlockEditGraphs.CheckAndSerializeGraph<object>
	*/

	// RVA: 0x5A059D8 Offset: 0x5A059D8 VA: 0x5A059D8
	public void ToExportProtoData(List<BKLCNOOFKHN> protoSource) { }

	// RVA: 0x5A06468 Offset: 0x5A06468 VA: 0x5A06468
	public bool IsGraphIdExist(string id) { }

	// RVA: 0x5A06508 Offset: 0x5A06508 VA: 0x5A06508
	public void AddGraph(GraphData graph) { }

	// RVA: 0x5A0679C Offset: 0x5A0679C VA: 0x5A0679C
	public void RemoveGraph(string graphId) { }

	// RVA: -1 Offset: -1
	public void UpdateRecursively<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DBB8C Offset: 0x78DBB8C VA: 0x78DBB8C
	|-BlockEditGraphs.UpdateRecursively<object>
	|
	|-RVA: 0x78DBC74 Offset: 0x78DBC74 VA: 0x78DBC74
	|-BlockEditGraphs.UpdateRecursively<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UpdateExportableRecursively<T>(UpdateType updateType, T param, List<GraphData> graphs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DB6F0 Offset: 0x78DB6F0 VA: 0x78DB6F0
	|-BlockEditGraphs.UpdateExportableRecursively<object>
	|
	|-RVA: 0x78DB8A4 Offset: 0x78DB8A4 VA: 0x78DB8A4
	|-BlockEditGraphs.UpdateExportableRecursively<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5A06974 Offset: 0x5A06974 VA: 0x5A06974
	public void CollectCustomString(EditorMiscData miscData) { }

	// RVA: 0x5A06BF8 Offset: 0x5A06BF8 VA: 0x5A06BF8
	public bool CheckLegality() { }

	// RVA: 0x5A073CC Offset: 0x5A073CC VA: 0x5A073CC
	public void CollectAllRefSceneEntity(EditorMiscData miscData, List<GraphData> graphs) { }

	// RVA: 0x5A0790C Offset: 0x5A0790C VA: 0x5A0790C
	public int GetTotalBlockCount(List<GraphData> graphs) { }

	// RVA: 0x5A07B40 Offset: 0x5A07B40 VA: 0x5A07B40
	public int GetClientGraphCount() { }

	// RVA: 0x5A07C90 Offset: 0x5A07C90 VA: 0x5A07C90
	public int GetGSGraphCount() { }

	// RVA: 0x5A07DE4 Offset: 0x5A07DE4 VA: 0x5A07DE4
	public int GetClientBlockCount() { }

	// RVA: 0x5A07F68 Offset: 0x5A07F68 VA: 0x5A07F68
	public void UpdateAfterBuilt() { }

	// RVA: 0x5A082AC Offset: 0x5A082AC VA: 0x5A082AC
	public GraphData FindGlobalGraph(int declare = 0) { }

	[IDTag(1)]
	// RVA: 0x5A08790 Offset: 0x5A08790 VA: 0x5A08790
	public GraphVarDefineData FindGraphVar(string id) { }

	[IDTag(0)]
	// RVA: 0x5A08938 Offset: 0x5A08938 VA: 0x5A08938
	public GraphVarDefineData FindGraphVar(string graphId, string varId) { }

	// RVA: 0x5A08A74 Offset: 0x5A08A74 VA: 0x5A08A74
	public GraphVarDefineData FindAvailableGraphVar(string currentGraphId, string varId) { }

	// RVA: 0x5A08BA0 Offset: 0x5A08BA0 VA: 0x5A08BA0
	public FuncDefineData FindFunc(string graphId, string funcId) { }

	// RVA: 0x5A08CD4 Offset: 0x5A08CD4 VA: 0x5A08CD4
	public FuncDefineData FindAvailableFunc(string currentGraphId, string funcId) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33628
{

	// Fields
	public static readonly BlockEditGraphs.<>c <>9; // 0x0
	public static Predicate<GraphData> <>9__25_0; // 0x8
	public static Predicate<GraphData> <>9__25_1; // 0x10
	public static Predicate<GraphData> <>9__25_2; // 0x18
	public static Predicate<GraphData> <>9__25_3; // 0x20
	public static Predicate<GraphData> <>9__25_4; // 0x28
	public static Predicate<GraphData> <>9__25_5; // 0x30

	// Methods

	// RVA: 0x5A08E00 Offset: 0x5A08E00 VA: 0x5A08E00
	private static void .cctor() { }

	// RVA: 0x5A08E64 Offset: 0x5A08E64 VA: 0x5A08E64
	public void .ctor() { }

	// RVA: 0x5A08E6C Offset: 0x5A08E6C VA: 0x5A08E6C
	internal bool <FindGlobalGraph>b__25_0(GraphData e) { }

	// RVA: 0x5A08FA8 Offset: 0x5A08FA8 VA: 0x5A08FA8
	internal bool <FindGlobalGraph>b__25_1(GraphData e) { }

	// RVA: 0x5A08FC8 Offset: 0x5A08FC8 VA: 0x5A08FC8
	internal bool <FindGlobalGraph>b__25_2(GraphData e) { }

	// RVA: 0x5A08FEC Offset: 0x5A08FEC VA: 0x5A08FEC
	internal bool <FindGlobalGraph>b__25_3(GraphData e) { }

	// RVA: 0x5A09010 Offset: 0x5A09010 VA: 0x5A09010
	internal bool <FindGlobalGraph>b__25_4(GraphData e) { }

	// RVA: 0x5A09034 Offset: 0x5A09034 VA: 0x5A09034
	internal bool <FindGlobalGraph>b__25_5(GraphData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 33629
{

	// Fields
	public string graphId; // 0x10

	// Methods

	// RVA: 0x5A0696C Offset: 0x5A0696C VA: 0x5A0696C
	public void .ctor() { }

	// RVA: 0x5A09054 Offset: 0x5A09054 VA: 0x5A09054
	internal bool <RemoveGraph>b__0(GraphData graphData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 33630
{

	// Fields
	public string id; // 0x10

	// Methods

	// RVA: 0x5A08930 Offset: 0x5A08930 VA: 0x5A08930
	public void .ctor() { }

	// RVA: 0x5A09074 Offset: 0x5A09074 VA: 0x5A09074
	internal bool <FindGraphVar>b__0(GraphData item) { }
}
