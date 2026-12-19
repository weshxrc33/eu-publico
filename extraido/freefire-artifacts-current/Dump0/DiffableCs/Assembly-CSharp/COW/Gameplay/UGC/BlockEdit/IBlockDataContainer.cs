// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public interface IBlockDataContainer // TypeDefIndex: 33697
{

	// Methods

	//  Slot: 0
	public abstract BlockData GetOwner();

	//  Slot: 1
	public abstract int GetChildIndex(BlockData blockData);

	//  Slot: 2
	public abstract bool AddBlockData(BlockData blockData, int index, bool doRegistering);

	//  Slot: 3
	public abstract bool RemoveBlockData(BlockData blockData, bool doUnregistering);

	//  Slot: 4
	public abstract bool AddBlockData(BlockRecord record);

	//  Slot: 5
	public abstract bool RemoveBlockData(BlockRecord record);
}
