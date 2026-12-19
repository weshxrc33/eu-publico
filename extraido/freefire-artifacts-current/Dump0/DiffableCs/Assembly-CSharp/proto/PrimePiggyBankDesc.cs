// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimePiggyBankDesc : IMessage // TypeDefIndex: 10739
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint begin_month; // 0x14
	[ProtoMember(3)]
	public uint end_month; // 0x18
	[ProtoMember(4)]
	public uint spend_threshold; // 0x1C
	[ProtoMember(5)]
	public uint reward_prime_diamond; // 0x20
	[ProtoMember(6)]
	public uint unlock_prime_level; // 0x24

	// Methods

	// RVA: 0x3FBFFC4 Offset: 0x3FBFFC4 VA: 0x3FBFFC4
	public void .ctor() { }

	// RVA: 0x3FBFFCC Offset: 0x3FBFFCC VA: 0x3FBFFCC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
