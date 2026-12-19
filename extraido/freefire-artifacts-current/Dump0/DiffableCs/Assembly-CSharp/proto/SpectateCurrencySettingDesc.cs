// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpectateCurrencySettingDesc : IMessage // TypeDefIndex: 10348
{

	// Fields
	[ProtoMember(1)]
	public uint limit_per_match_per_player; // 0x10
	[ProtoMember(2)]
	public uint limit_per_day; // 0x14
	[ProtoMember(3)]
	public uint limit_recv_per_day; // 0x18

	// Methods

	// RVA: 0x3EBBCB0 Offset: 0x3EBBCB0 VA: 0x3EBBCB0
	public void .ctor() { }

	// RVA: 0x3EBBCB8 Offset: 0x3EBBCB8 VA: 0x3EBBCB8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
