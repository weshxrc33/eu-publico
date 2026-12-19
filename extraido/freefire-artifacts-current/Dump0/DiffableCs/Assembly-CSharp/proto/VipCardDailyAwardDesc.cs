// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VipCardDailyAwardDesc : IMessage // TypeDefIndex: 10725
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public EVipCard.VipCardType type; // 0x14
	[ProtoMember(3)]
	public uint day_time; // 0x18
	[ProtoMember(5)]
	public uint gems; // 0x1C

	// Methods

	// RVA: 0x3FBE8C0 Offset: 0x3FBE8C0 VA: 0x3FBE8C0
	public void .ctor() { }

	// RVA: 0x3FBE8C8 Offset: 0x3FBE8C8 VA: 0x3FBE8C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
