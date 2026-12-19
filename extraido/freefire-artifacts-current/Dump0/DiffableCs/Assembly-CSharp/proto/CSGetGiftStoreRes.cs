// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGiftStoreRes : IMessage // TypeDefIndex: 8316
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint open_time; // 0x14
	[ProtoMember(3)]
	public uint close_time; // 0x18
	[ProtoMember(4)]
	public bool is_time_show; // 0x1C
	[ProtoMember(5)]
	public uint giver_level; // 0x20
	[ProtoMember(6)]
	public uint receiver_level; // 0x24
	[ProtoMember(7)]
	public uint gift_time_limited; // 0x28
	[ProtoMember(8)]
	public uint gift_num_limited; // 0x2C
	[ProtoMember(9)]
	public uint stranger_message; // 0x30

	// Methods

	// RVA: 0x3C94094 Offset: 0x3C94094 VA: 0x3C94094
	public void .ctor() { }

	// RVA: 0x3C9409C Offset: 0x3C9409C VA: 0x3C9409C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
