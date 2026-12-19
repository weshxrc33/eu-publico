// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class ValueData : IBlockDataContainer // TypeDefIndex: 33661
{

	// Fields
	public EditorValueType EditorValueType; // 0x10
	public TypeInfo ActualType; // 0x18
	public TypeInfo FormalType; // 0x20
	private bool boolValue; // 0x28
	private long intValue; // 0x30
	private float floatValue; // 0x38
	private string stringValue; // 0x40
	private Vector3 vector3Value; // 0x48
	public BlockData value; // 0x58
	public LocalVarDefineData localVarDefineValue; // 0x60
	public FuncDefineData funcDefineValue; // 0x68
	public HudEventDefineData HudEventDefineData; // 0x70
	public UserCustomEventRefValue userCustomEventRefValue; // 0x78
	public DispatchUserCustomEventRefValue dispatchUserCustomEventRefValue; // 0x80
	public FuncRefValue funcRefValue; // 0x88
	public ArrayValue arrayValue; // 0x90
	public BlockEditContext Context; // 0x98
	public BlockData Owner; // 0xA0
	public SerializeBlockFieldDefine FieldDefine; // 0xA8
	public int FieldIndex; // 0xB0
	public GraphData Graph; // 0xB8
	public object UserRef; // 0xC0
	public bool IsAvailable; // 0xC8

	// Properties
	public bool BoolValue { get; set; }
	public long IntValue { get; set; }
	public float FloatValue { get; set; }
	public string StringValue { get; set; }
	public Vector3 Vector3Value { get; set; }

	// Methods

	// RVA: 0x5A18D38 Offset: 0x5A18D38 VA: 0x5A18D38
	private void UpdateOwnerForValueChange() { }

	// RVA: 0x5A18DE8 Offset: 0x5A18DE8 VA: 0x5A18DE8
	public bool get_BoolValue() { }

	// RVA: 0x5A18E40 Offset: 0x5A18E40 VA: 0x5A18E40
	public void set_BoolValue(bool value) { }

	// RVA: 0x5A18EC4 Offset: 0x5A18EC4 VA: 0x5A18EC4
	public long get_IntValue() { }

	// RVA: 0x5A18F1C Offset: 0x5A18F1C VA: 0x5A18F1C
	public void set_IntValue(long value) { }

	// RVA: 0x5A18F98 Offset: 0x5A18F98 VA: 0x5A18F98
	public float get_FloatValue() { }

	// RVA: 0x5A18FF0 Offset: 0x5A18FF0 VA: 0x5A18FF0
	public void set_FloatValue(float value) { }

	// RVA: 0x5A19084 Offset: 0x5A19084 VA: 0x5A19084
	public string get_StringValue() { }

	// RVA: 0x5A190DC Offset: 0x5A190DC VA: 0x5A190DC
	public void set_StringValue(string value) { }

	// RVA: 0x5A19180 Offset: 0x5A19180 VA: 0x5A19180
	public Vector3 get_Vector3Value() { }

	// RVA: 0x5A191E0 Offset: 0x5A191E0 VA: 0x5A191E0
	public void set_Vector3Value(Vector3 value) { }

	// RVA: 0x5A18440 Offset: 0x5A18440 VA: 0x5A18440
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData, BlockData owner) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F1A90 Offset: 0x79F1A90 VA: 0x79F1A90
	|-ValueData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F0318 Offset: 0x79F0318 VA: 0x79F0318
	|-ValueData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1
	public bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F1D40 Offset: 0x79F1D40 VA: 0x79F1D40
	|-ValueData.Serialize<object>
	*/

	// RVA: 0x5A17BF8 Offset: 0x5A17BF8 VA: 0x5A17BF8
	internal ValueData Clone(BlockData owner, SerializeBlockFieldDefine fieldDefine, GraphData graphData) { }

	[IDTag(1)]
	// RVA: 0x5A1813C Offset: 0x5A1813C VA: 0x5A1813C
	public UGCVarValueDataV2 ToExportProtoData() { }

	[IDTag(0)]
	// RVA: 0x5A195A8 Offset: 0x5A195A8 VA: 0x5A195A8
	public bool ToExportProtoData(UGCVarValueDataV2 result) { }

	// RVA: 0x5A19B94 Offset: 0x5A19B94 VA: 0x5A19B94 Slot: 4
	public BlockData GetOwner() { }

	// RVA: 0x5A19BF4 Offset: 0x5A19BF4 VA: 0x5A19BF4 Slot: 5
	public int GetChildIndex(BlockData blockData) { }

	[IDTag(0)]
	// RVA: 0x5A19C78 Offset: 0x5A19C78 VA: 0x5A19C78 Slot: 6
	public bool AddBlockData(BlockData blockData, int index, bool doRegistering = false) { }

	[IDTag(0)]
	// RVA: 0x5A19DD4 Offset: 0x5A19DD4 VA: 0x5A19DD4 Slot: 7
	public bool RemoveBlockData(BlockData blockData, bool doUnregistering = false) { }

	[IDTag(1)]
	// RVA: 0x5A19F14 Offset: 0x5A19F14 VA: 0x5A19F14 Slot: 8
	public bool AddBlockData(BlockRecord record) { }

	[IDTag(1)]
	// RVA: 0x5A1A0F0 Offset: 0x5A1A0F0 VA: 0x5A1A0F0 Slot: 9
	public bool RemoveBlockData(BlockRecord record) { }

	// RVA: -1 Offset: -1
	public void UpdateSelf<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F3BC4 Offset: 0x79F3BC4 VA: 0x79F3BC4
	|-ValueData.UpdateSelf<object>
	|
	|-RVA: 0x79F5350 Offset: 0x79F5350 VA: 0x79F5350
	|-ValueData.UpdateSelf<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UpdateSelfAndParent<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F723C Offset: 0x79F723C VA: 0x79F723C
	|-ValueData.UpdateSelfAndParent<object>
	|
	|-RVA: 0x79F72FC Offset: 0x79F72FC VA: 0x79F72FC
	|-ValueData.UpdateSelfAndParent<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void UpdateRecursively<T>(UpdateType updateType, T param) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F34D4 Offset: 0x79F34D4 VA: 0x79F34D4
	|-ValueData.UpdateRecursively<object>
	|
	|-RVA: 0x79F36A0 Offset: 0x79F36A0 VA: 0x79F36A0
	|-ValueData.UpdateRecursively<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x5A1A21C Offset: 0x5A1A21C VA: 0x5A1A21C
	public bool CheckSlotLegality() { }

	// RVA: 0x5A1A464 Offset: 0x5A1A464 VA: 0x5A1A464
	private void CheckLegality() { }
}
