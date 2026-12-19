// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public abstract class DynamicBlockDefineHelper // TypeDefIndex: 33676
{

	// Fields
	public JsonData OriginalBlockDefine; // 0x10

	// Methods

	//  Slot: 4
	public abstract bool InitAdditionalFromSerializedData<T>(BlockDefine blockDefine, IBlockDeserializer<T> blockDeserializer, T serializedData);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-DynamicBlockDefineHelper.InitAdditionalFromSerializedData<object>
	*/

	//  Slot: 5
	public abstract bool InitAdditionalFromBlockData(BlockDefine blockDefine, BlockData blockData);

	//  Slot: 6
	public abstract void AddField(BlockDefine blockDefine, int bodyIndex, int index, SerializeBlockFieldDefine targetFieldDefine);

	//  Slot: 7
	public abstract SerializeBlockFieldDefine RemoveField(BlockDefine blockDefine, int bodyIndex, int index);

	// RVA: 0x5A1FB60 Offset: 0x5A1FB60 VA: 0x5A1FB60
	public BlockDefine GenerateBlockDefineInstance(BlockEditContext context, string typeName) { }

	// RVA: 0x5A20180 Offset: 0x5A20180 VA: 0x5A20180
	protected void .ctor() { }
}
