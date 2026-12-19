// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BountySettingDesc // TypeDefIndex: 10542
{

	// Fields
	[ProtoMember(1)]
	public uint model_id1; // 0x10
	[ProtoMember(2)]
	public uint model_show_timestamp1; // 0x14
	[ProtoMember(3)]
	public uint model_start_timestamp1; // 0x18
	[ProtoMember(4)]
	public uint model_end_timestamp1; // 0x1C
	[ProtoMember(5)]
	public uint model_id2; // 0x20
	[ProtoMember(6)]
	public uint model_show_timestamp2; // 0x24
	[ProtoMember(7)]
	public uint model_start_timestamp2; // 0x28
	[ProtoMember(8)]
	public uint model_end_timestamp2; // 0x2C
	[ProtoMember(9)]
	public uint web_event_show_timestamp; // 0x30
	[ProtoMember(10)]
	public uint web_event_start_timestamp; // 0x34
	[ProtoMember(11)]
	public uint web_event_end_timestamp; // 0x38
	[ProtoMember(12)]
	[DefaultValue("")]
	public string web_event_url; // 0x40
	[ProtoMember(13)]
	public uint purchase_show_timestamp; // 0x48
	[ProtoMember(14)]
	public uint purchase_start_timestamp; // 0x4C
	[ProtoMember(15)]
	public uint purchase_end_timestamp; // 0x50
	[ProtoMember(16)]
	public uint calc_start_timestamp; // 0x54
	[ProtoMember(17)]
	public uint token_id; // 0x58
	[ProtoMember(18)]
	public uint process_id; // 0x5C
	[ProtoMember(19)]
	public uint warm_up_start_timestamp; // 0x60
	[ProtoMember(21)]
	public bool task_switch; // 0x64
	[ProtoMember(22)]
	public bool store_switch; // 0x65
	[ProtoMember(23)]
	public uint master_id; // 0x68
	[ProtoMember(24)]
	public uint nightmare_id; // 0x6C
	[DefaultValue("")]
	[ProtoMember(25)]
	public string before_key; // 0x70
	[ProtoMember(26)]
	public uint shop_gopos; // 0x78
	[ProtoMember(27)]
	public uint subshop_gopos; // 0x7C
	[ProtoMember(28)]
	public uint bounty_show_end_timestamp; // 0x80

	// Methods

	// RVA: 0x3FB8968 Offset: 0x3FB8968 VA: 0x3FB8968
	public void .ctor() { }
}
