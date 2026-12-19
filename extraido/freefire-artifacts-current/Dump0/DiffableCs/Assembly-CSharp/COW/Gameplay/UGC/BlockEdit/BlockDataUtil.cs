// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public static class BlockDataUtil // TypeDefIndex: 33698
{

	// Fields
	public static readonly Dictionary<string, string> RefIdMapping; // 0x0
	public static GraphData GraphRedirectTarget; // 0x8
	public static readonly Dictionary<string, string> CheckLocalVarDefineRangeCache; // 0x10
	public static bool CheckLocalVarDefineRangeLogEnabled; // 0x18
	public static bool CheckLocalVarDefineRangeRepeated; // 0x19
	public static readonly HashSet<string> CheckedBlocks; // 0x20
	public static readonly List<string> TypeMismatchInfoCache; // 0x28
	public static readonly Dictionary<BlockData, int> LibraryValueCompletionRequest; // 0x30

	// Methods

	// RVA: -1 Offset: -1
	public static BlockData BuildBlockData<T>(BlockEditContext context, IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D99A8 Offset: 0x78D99A8 VA: 0x78D99A8
	|-BlockDataUtil.BuildBlockData<object>
	*/

	// RVA: -1 Offset: -1
	public static LocalVarDefineData BuildLocalVarDefineData<T>(BlockEditContext context, IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D9A5C Offset: 0x78D9A5C VA: 0x78D9A5C
	|-BlockDataUtil.BuildLocalVarDefineData<object>
	*/

	// RVA: 0x5A294F8 Offset: 0x5A294F8 VA: 0x5A294F8
	public static bool BuildBlockLibraries(BlockEditContext context, List<string> sourceTexts) { }

	// RVA: 0x5A29B44 Offset: 0x5A29B44 VA: 0x5A29B44
	public static void ComplementValuesFromLibraryBlock(BlockEditLibraries libraries, BlockData source, int savedValueCount) { }

	// RVA: 0x5A29EE8 Offset: 0x5A29EE8 VA: 0x5A29EE8
	public static BlockData CreateBlockData(BlockEditContext context, string typeName) { }

	[IDTag(0)]
	// RVA: 0x5A2A15C Offset: 0x5A2A15C VA: 0x5A2A15C
	public static ValueData CreateSlotValueData(TypeInfo valueType, BlockData owner) { }

	[IDTag(1)]
	// RVA: 0x5A2A23C Offset: 0x5A2A23C VA: 0x5A2A23C
	public static ValueData CreateSlotValueData(TypeInfo valueType, BlockEditContext context) { }

	// RVA: 0x5A2A304 Offset: 0x5A2A304 VA: 0x5A2A304
	public static GraphVarDefineData CreateGraphVarDefineData(GraphData owner, TypeInfo varType, string varName) { }

	[IDTag(1)]
	// RVA: 0x5A2A460 Offset: 0x5A2A460 VA: 0x5A2A460
	public static LocalVarDefineData CreateLocalVarDefineData(GraphData graph, BlockData owner, string varName, TypeInfo typeInfo) { }

	[IDTag(0)]
	// RVA: 0x5A2A558 Offset: 0x5A2A558 VA: 0x5A2A558
	public static LocalVarDefineData CreateLocalVarDefineData(BlockEditContext context, BlockData owner, string varName, TypeInfo typeInfo) { }

	// RVA: 0x5A2A71C Offset: 0x5A2A71C VA: 0x5A2A71C
	public static ValueData CreateDynamicValueData(BlockData owner, int fieldIndex) { }

	[IDTag(0)]
	// RVA: 0x5A2AB50 Offset: 0x5A2AB50 VA: 0x5A2AB50
	public static GraphData CreateGraph(BlockEditContext context, string entityId, string entityType, int declare = 0, bool forUserBlock = false) { }

	[IDTag(1)]
	// RVA: 0x5A2AF10 Offset: 0x5A2AF10 VA: 0x5A2AF10
	public static GraphData CreateGraph(BlockEditContext context, string entityType, int declare = 0) { }

	// RVA: -1 Offset: -1
	public static bool SerializeBlockData<T>(IBlockSerializer<T> serializer, T serializedData, BlockData item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D9B4C Offset: 0x78D9B4C VA: 0x78D9B4C
	|-BlockDataUtil.SerializeBlockData<object>
	*/

	// RVA: -1 Offset: -1
	public static bool SerializeBodyData<T>(IBlockSerializer<T> serializer, T serializedData, BodyData item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D9BD0 Offset: 0x78D9BD0 VA: 0x78D9BD0
	|-BlockDataUtil.SerializeBodyData<object>
	*/

	// RVA: -1 Offset: -1
	public static bool SerializeValueData<T>(IBlockSerializer<T> serializer, T serializedData, ValueData item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D9F10 Offset: 0x78D9F10 VA: 0x78D9F10
	|-BlockDataUtil.SerializeValueData<object>
	*/

	// RVA: -1 Offset: -1
	public static bool SerializeVarDefineData<T>(IBlockSerializer<T> serializer, T serializedData, VarDefineData item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D9FB0 Offset: 0x78D9FB0 VA: 0x78D9FB0
	|-BlockDataUtil.SerializeVarDefineData<object>
	*/

	// RVA: -1 Offset: -1
	public static bool SerializeRootBlockData<T>(IBlockSerializer<T> serializer, T serializedData, BlockData item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D9C7C Offset: 0x78D9C7C VA: 0x78D9C7C
	|-BlockDataUtil.SerializeRootBlockData<object>
	*/

	// RVA: 0x5A2B060 Offset: 0x5A2B060 VA: 0x5A2B060
	public static ValueData CreateConstDefaultValueByType(BlockEditContext context, TypeInfo valueType) { }

	// RVA: 0x5A2B280 Offset: 0x5A2B280 VA: 0x5A2B280
	public static string ToPropertyValue(string entityType, string propertyName) { }

	// RVA: 0x5A2B320 Offset: 0x5A2B320 VA: 0x5A2B320
	private static void .cctor() { }
}
