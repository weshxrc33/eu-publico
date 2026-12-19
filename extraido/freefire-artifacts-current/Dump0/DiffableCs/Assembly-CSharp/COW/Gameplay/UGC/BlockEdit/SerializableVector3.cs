// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class SerializableVector3 : ISerializableValue // TypeDefIndex: 33651
{

	// Fields
	public Vector3 Value; // 0x10

	// Properties
	public byte Type { get; }

	// Methods

	// RVA: 0x5A10AF4 Offset: 0x5A10AF4 VA: 0x5A10AF4 Slot: 4
	public byte get_Type() { }

	// RVA: 0x5A10B54 Offset: 0x5A10B54 VA: 0x5A10B54
	public void .ctor() { }

	// RVA: 0x5A10B5C Offset: 0x5A10B5C VA: 0x5A10B5C
	public void .ctor(Vector3 value) { }

	// RVA: 0x5A10BA4 Offset: 0x5A10BA4 VA: 0x5A10BA4 Slot: 5
	public void Serialize(BinaryWriter writer) { }

	// RVA: 0x5A10C80 Offset: 0x5A10C80 VA: 0x5A10C80 Slot: 6
	public void Deserialize(BinaryReader reader) { }
}
