// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public interface ISerializableValue // TypeDefIndex: 33642
{

	// Properties
	public abstract byte Type { get; }

	// Methods

	//  Slot: 0
	public abstract byte get_Type();

	//  Slot: 1
	public abstract void Serialize(BinaryWriter writer);

	//  Slot: 2
	public abstract void Deserialize(BinaryReader reader);
}
