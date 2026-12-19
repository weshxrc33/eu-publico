// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityTipsDesc : IMessage // TypeDefIndex: 10275
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string language; // 0x10
	[ProtoMember(2)]
	public uint activity_id; // 0x18
	[ProtoMember(3)]
	public uint is_show_tips; // 0x1C
	[ProtoMember(4)]
	public uint tips_id; // 0x20
	[ProtoMember(5)]
	public uint show_award_id; // 0x24
	[ProtoMember(6)]
	public uint tips_order_id; // 0x28
	[ProtoMember(7)]
	public uint general_tips_start_show; // 0x2C
	[ProtoMember(8)]
	public uint general_tips_end_show; // 0x30
	[ProtoMember(9)]
	public uint show_lower_limit; // 0x34
	[DefaultValue("")]
	[ProtoMember(10)]
	public string lobby_tips_title; // 0x38
	[DefaultValue("")]
	[ProtoMember(11)]
	public string tips_text; // 0x40
	[ProtoMember(12)]
	public uint show_award_num; // 0x48

	// Methods

	// RVA: 0x3DBFE3C Offset: 0x3DBFE3C VA: 0x3DBFE3C
	public void .ctor() { }

	// RVA: 0x3DBFEC0 Offset: 0x3DBFEC0 VA: 0x3DBFEC0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
