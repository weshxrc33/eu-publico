// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VipCardInitAwardDesc : IMessage // TypeDefIndex: 10726
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public EVipCard.VipCardType type; // 0x14
	[ProtoMember(4)]
	public uint init_award_gems; // 0x18

	// Methods

	// RVA: 0x3FBE984 Offset: 0x3FBE984 VA: 0x3FBE984
	public void .ctor() { }

	// RVA: 0x3FBE98C Offset: 0x3FBE98C VA: 0x3FBE98C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
