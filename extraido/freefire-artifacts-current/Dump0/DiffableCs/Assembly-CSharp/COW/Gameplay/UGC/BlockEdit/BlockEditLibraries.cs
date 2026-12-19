// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class BlockEditLibraries // TypeDefIndex: 33691
{

	// Fields
	public BlockEditContext Context; // 0x10
	public readonly Dictionary<string, LibraryData> LibraryDict; // 0x18
	public readonly Dictionary<string, BlockData> BlockDataDictionary; // 0x20

	// Methods

	// RVA: 0x5A28F5C Offset: 0x5A28F5C VA: 0x5A28F5C
	public void .ctor(BlockEditContext context) { }

	// RVA: -1 Offset: -1
	public bool Deserialize<T>(IBlockDeserializer<T> deserializer, IList serializedDataList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78DBE90 Offset: 0x78DBE90 VA: 0x78DBE90
	|-BlockEditLibraries.Deserialize<object>
	*/
}
