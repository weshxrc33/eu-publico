// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class FuncDefineData // TypeDefIndex: 33625
{

	// Fields
	public string id; // 0x10
	protected string funcName; // 0x18
	public bool ReturnTypeExisted; // 0x20
	protected TypeInfo returnType; // 0x28
	public List<LocalVarDefineData> paramDefines; // 0x30
	public string DefinerId; // 0x38
	public BlockData CallerData; // 0x40
	public Action OnChanged; // 0x48
	public Action OnRemoved; // 0x50
	public BlockEditContext Context; // 0x58
	public GraphData Graph; // 0x60

	// Properties
	public string FuncName { get; set; }
	public TypeInfo ReturnType { get; set; }
	public BlockData DefinerData { get; }

	// Methods

	// RVA: 0x5A0443C Offset: 0x5A0443C VA: 0x5A0443C
	public string get_FuncName() { }

	// RVA: 0x5A04494 Offset: 0x5A04494 VA: 0x5A04494
	public void set_FuncName(string value) { }

	// RVA: 0x59FFD38 Offset: 0x59FFD38 VA: 0x59FFD38
	public TypeInfo get_ReturnType() { }

	// RVA: 0x5A04548 Offset: 0x5A04548 VA: 0x5A04548
	public void set_ReturnType(TypeInfo value) { }

	// RVA: 0x59F8F94 Offset: 0x59F8F94 VA: 0x59F8F94
	public BlockData get_DefinerData() { }

	// RVA: 0x5A04758 Offset: 0x5A04758 VA: 0x5A04758
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794E4B4 Offset: 0x794E4B4 VA: 0x794E4B4
	|-FuncDefineData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794ED70 Offset: 0x794ED70 VA: 0x794ED70
	|-FuncDefineData.Serialize<object>
	*/

	// RVA: 0x5A04800 Offset: 0x5A04800 VA: 0x5A04800
	public HJOMBGEIKCP ToExportProtoData() { }

	// RVA: 0x5A04968 Offset: 0x5A04968 VA: 0x5A04968
	public bool CreateCaller(BlockData definerData) { }

	// RVA: 0x5A04C08 Offset: 0x5A04C08 VA: 0x5A04C08
	public FuncDefineData Clone(BlockData definer, GraphData graph) { }

	// RVA: 0x5A04F48 Offset: 0x5A04F48 VA: 0x5A04F48
	public void AddParamDefine(LocalVarDefineData paramDefine, int index) { }

	// RVA: 0x5A050B8 Offset: 0x5A050B8 VA: 0x5A050B8
	public bool RemoveParamDefine(int index) { }
}
