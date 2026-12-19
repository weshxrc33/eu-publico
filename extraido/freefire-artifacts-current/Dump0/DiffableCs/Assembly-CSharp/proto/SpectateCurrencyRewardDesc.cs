// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpectateCurrencyRewardDesc : IMessage // TypeDefIndex: 10347
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public EStats.SpectateRewardType reward_type; // 0x14
	[ProtoMember(3)]
	public uint value; // 0x18
	[ProtoMember(4)]
	public uint discount; // 0x1C
	[ProtoMember(5)]
	public uint recv_value; // 0x20
	[ProtoMember(6)]
	public uint show_left_coin; // 0x24

	// Methods

	// RVA: 0x3EBBBB0 Offset: 0x3EBBBB0 VA: 0x3EBBBB0
	public void .ctor() { }

	// RVA: 0x3EBBBB8 Offset: 0x3EBBBB8 VA: 0x3EBBBB8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
