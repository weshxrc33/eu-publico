// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public abstract class FieldExtendableBlockDefineHelper : DynamicBlockDefineHelper // TypeDefIndex: 33677
{

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public override bool InitAdditionalFromSerializedData<T>(BlockDefine blockDefine, IBlockDeserializer<T> blockDeserializer, T serializedData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794D6DC Offset: 0x794D6DC VA: 0x794D6DC
	|-FieldExtendableBlockDefineHelper.InitAdditionalFromSerializedData<object>
	*/

	// RVA: 0x5A20188 Offset: 0x5A20188 VA: 0x5A20188 Slot: 5
	public override bool InitAdditionalFromBlockData(BlockDefine blockDefine, BlockData blockData) { }

	// RVA: 0x5A20310 Offset: 0x5A20310 VA: 0x5A20310 Slot: 8
	protected virtual bool BuildFieldDefines(BlockDefine blockDefine, int valueCount) { }

	//  Slot: 9
	public abstract SerializeBlockFieldDefine CreateDynamicFieldDefine(BlockDefine blockDefine, int serializedFieldIndex);

	//  Slot: 10
	public abstract bool GetFieldIndexFromSerializedFieldIndex(int serializedFieldIndex, out int fieldIndex);

	// RVA: 0x5A205C8 Offset: 0x5A205C8 VA: 0x5A205C8 Slot: 6
	public override void AddField(BlockDefine blockDefine, int bodyIndex, int index, SerializeBlockFieldDefine targetFieldDefine) { }

	// RVA: 0x5A20FE4 Offset: 0x5A20FE4 VA: 0x5A20FE4 Slot: 7
	public override SerializeBlockFieldDefine RemoveField(BlockDefine blockDefine, int bodyIndex, int index) { }

	// RVA: 0x5A215C8 Offset: 0x5A215C8 VA: 0x5A215C8
	protected void .ctor() { }
}
