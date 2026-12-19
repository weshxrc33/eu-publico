// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class VarDefineData // TypeDefIndex: 33663
{

	// Fields
	public string id; // 0x10
	protected string varName; // 0x18
	protected TypeInfo m_VarTypeInfo; // 0x20
	internal bool isVarNameModified; // 0x28
	public ValueData defaultValue; // 0x30
	public BlockData GetterData; // 0x38
	public BlockData SetterData; // 0x40
	public Action OnChanged; // 0x48
	public Action OnRemoved; // 0x50
	public BlockEditContext Context; // 0x58
	public GraphData Graph; // 0x60
	public object UserRef; // 0x68

	// Properties
	public virtual string VarName { get; set; }
	public TypeInfo VarTypeInfo { get; set; }

	// Methods

	// RVA: 0x5A1B0A4 Offset: 0x5A1B0A4 VA: 0x5A1B0A4 Slot: 4
	public virtual string get_VarName() { }

	// RVA: 0x5A1B0FC Offset: 0x5A1B0FC VA: 0x5A1B0FC Slot: 5
	public virtual void set_VarName(string value) { }

	// RVA: 0x5A1B1C0 Offset: 0x5A1B1C0 VA: 0x5A1B1C0
	public TypeInfo get_VarTypeInfo() { }

	// RVA: 0x5A1B218 Offset: 0x5A1B218 VA: 0x5A1B218
	public void set_VarTypeInfo(TypeInfo value) { }

	// RVA: 0x5A1B3FC Offset: 0x5A1B3FC VA: 0x5A1B3FC
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1 Slot: 6
	public virtual bool Deserialize<T>(IBlockDeserializer<T> deserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F75A0 Offset: 0x79F75A0 VA: 0x79F75A0
	|-VarDefineData.Deserialize<object>
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public virtual bool Serialize<T>(IBlockSerializer<T> serializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F7CD0 Offset: 0x79F7CD0 VA: 0x79F7CD0
	|-VarDefineData.Serialize<object>
	*/

	// RVA: 0x5A1B430 Offset: 0x5A1B430 VA: 0x5A1B430
	public bool UpdateGetter(BlockData getterData) { }

	// RVA: 0x5A1B5E8 Offset: 0x5A1B5E8 VA: 0x5A1B5E8
	public bool UpdateSetter(BlockData setterData) { }
}
