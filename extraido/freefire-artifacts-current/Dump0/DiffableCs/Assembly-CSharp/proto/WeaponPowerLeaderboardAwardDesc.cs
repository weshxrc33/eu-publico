// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeaponPowerLeaderboardAwardDesc : IMessage // TypeDefIndex: 10848
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint rank_begin; // 0x14
	[ProtoMember(3)]
	public uint rank_end; // 0x18
	[ProtoMember(4)]
	public uint title_id; // 0x1C

	// Methods

	// RVA: 0x40A765C Offset: 0x40A765C VA: 0x40A765C
	public void .ctor() { }

	// RVA: 0x40A7664 Offset: 0x40A7664 VA: 0x40A7664 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
