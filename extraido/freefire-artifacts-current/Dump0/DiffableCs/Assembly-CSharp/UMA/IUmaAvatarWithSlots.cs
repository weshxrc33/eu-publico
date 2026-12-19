// Dll : Assembly-CSharp.dll
// Namespace: UMA
public interface IUmaAvatarWithSlots : IUmaAvatarBase // TypeDefIndex: 1068
{

	// Methods

	//  Slot: 0
	public abstract void SetSlot(int recipeHash);

	//  Slot: 1
	public abstract void SetSlot(int recipeHash, uint id);

	//  Slot: 2
	public abstract void ClearSlot(string slot);

	//  Slot: 3
	public abstract void ClearSlots();

	//  Slot: 4
	public abstract bool IsSlotVisible(string slot);

	//  Slot: 5
	public abstract bool HasSlot(string slot);

	//  Slot: 6
	public abstract List<uint> GetIds();
}
