// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public static class BlockDefineUtil // TypeDefIndex: 33704
{

	// Fields
	public static int CurrentBuildBodyIndex; // 0x0

	// Methods

	// RVA: 0x5A2A01C Offset: 0x5A2A01C VA: 0x5A2A01C
	public static BlockDefine GetBlockDefine(BlockEditContext context, string typeName) { }

	// RVA: 0x5A2E2E4 Offset: 0x5A2E2E4 VA: 0x5A2E2E4
	public static bool BuildBlockDefines(BlockEditContext context, List<string> sourceTexts) { }

	// RVA: 0x5A1FCC4 Offset: 0x5A1FCC4 VA: 0x5A1FCC4
	public static BlockDefine BuildBlockDefine(BlockEditContext context, JsonData jsonData, string key, string defaultBlockType, bool allowEmpty = true) { }

	// RVA: 0x5A1EA74 Offset: 0x5A1EA74 VA: 0x5A1EA74
	public static BlockFieldDefine BuildField(BlockDefine owner, JsonData jsonData, ref int serializedFieldIndex, string key, string blockName, bool allowEmpty = true) { }

	// RVA: 0x5A2E84C Offset: 0x5A2E84C VA: 0x5A2E84C
	public static bool CheckNeedShowByPlatform(BlockDefine.UGCAPITarget apiTarget, int declare) { }

	// RVA: 0x5A2E8F8 Offset: 0x5A2E8F8 VA: 0x5A2E8F8
	public static bool IsDynamicBlock(string typeName) { }

	// RVA: 0x5A2E950 Offset: 0x5A2E950 VA: 0x5A2E950
	public static bool IsExpandableBlock(string typeName) { }

	// RVA: 0x5A2EA60 Offset: 0x5A2EA60 VA: 0x5A2EA60
	public static bool AddDynamicBlockDefineHelper(BlockEditContext context, string typeName, JsonData jsonData) { }

	// RVA: -1 Offset: -1
	public static BlockDefine GetDynamicBlockDefine<T>(BlockEditContext context, string typeName, IBlockDeserializer<T> blockDeserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DA044 Offset: 0x78DA044 VA: 0x78DA044
	|-BlockDefineUtil.GetDynamicBlockDefine<object>
	*/

	// RVA: 0x5A2ED14 Offset: 0x5A2ED14 VA: 0x5A2ED14
	public static BlockDefine CreateDynamicBlockDefine(BlockData blockData) { }

	// RVA: 0x5A2A8C8 Offset: 0x5A2A8C8 VA: 0x5A2A8C8
	public static SerializeBlockFieldDefine CreateDynamicFieldDefine(BlockDefine blockDefine, int serializedFieldIndex) { }

	// RVA: 0x5A20CF8 Offset: 0x5A20CF8 VA: 0x5A20CF8
	public static bool GetFieldIndexFromSerializedFieldIndex(BlockDefine blockDefine, int serializedFieldIndex, out int fieldIndex) { }

	// RVA: 0x5A2F060 Offset: 0x5A2F060 VA: 0x5A2F060
	public static uint GetExpandableMaxCount() { }

	// RVA: 0x5A2F104 Offset: 0x5A2F104 VA: 0x5A2F104
	public static bool HasFilter(BlockFieldDefine fieldDefine, string filter) { }
}
