// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class InGameBonusDesc : IMessage // TypeDefIndex: 10987
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint bonus_num; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string res_id; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string virtual_res_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string preview_res_id; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string bonus_icon; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string change_time1; // 0x38
	[ProtoMember(8)]
	public uint change_item_id1; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string change_time2; // 0x48
	[ProtoMember(10)]
	public uint change_item_id2; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string change_time3; // 0x58
	[ProtoMember(12)]
	public uint change_item_id3; // 0x60
	[ProtoMember(13)]
	public uint type; // 0x64
	[ProtoMember(14)]
	[DefaultValue("")]
	public string sound_res_id; // 0x68

	// Methods

	// RVA: 0x40AE3FC Offset: 0x40AE3FC VA: 0x40AE3FC
	public void .ctor() { }

	// RVA: 0x40AE4D0 Offset: 0x40AE4D0 VA: 0x40AE4D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
