// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChestLuckyRemindConfigDesc : IMessage // TypeDefIndex: 10414
{

	// Fields
	[ProtoMember(1)]
	public uint lucky_id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	public uint number; // 0x18
	[ProtoMember(4)]
	public float min_lucky; // 0x1C
	[ProtoMember(5)]
	public float max_lucky; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string title; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string describe; // 0x30
	[ProtoMember(8)]
	public uint emoji_icon; // 0x38
	[ProtoMember(9)]
	public uint chest_type; // 0x3C
	[ProtoMember(10)]
	public uint max_spins_number; // 0x40
	[ProtoMember(11)]
	public uint parameter_a; // 0x44
	[ProtoMember(12)]
	public uint parameter_b; // 0x48
	[ProtoMember(13)]
	public uint parameter_c; // 0x4C

	// Methods

	// RVA: 0x3EC3254 Offset: 0x3EC3254 VA: 0x3EC3254
	public void .ctor() { }

	// RVA: 0x3EC32C8 Offset: 0x3EC32C8 VA: 0x3EC32C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
