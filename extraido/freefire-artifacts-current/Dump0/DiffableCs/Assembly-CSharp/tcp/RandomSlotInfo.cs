// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RandomSlotInfo // TypeDefIndex: 2291
{

	// Fields
	[ProtoMember(1)]
	public uint slot; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] skin_ids; // 0x18

	// Methods

	// RVA: 0x220EC08 Offset: 0x220EC08 VA: 0x220EC08
	public void .ctor() { }
}
