// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeStoreDesc : IMessage // TypeDefIndex: 10427
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public long start_timestamp; // 0x18
	[ProtoMember(3)]
	public long end_timestamp; // 0x20
	[ProtoMember(4)]
	public uint giver_level; // 0x28
	[ProtoMember(5)]
	public uint receiver_level; // 0x2C
	[ProtoMember(6)]
	public uint gift_time_limited; // 0x30
	[ProtoMember(7)]
	public uint gift_num_limited; // 0x34
	[ProtoMember(8)]
	public uint stranger_message; // 0x38

	// Methods

	// RVA: 0x3EC4410 Offset: 0x3EC4410 VA: 0x3EC4410
	public void .ctor() { }

	// RVA: 0x3EC4418 Offset: 0x3EC4418 VA: 0x3EC4418 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
