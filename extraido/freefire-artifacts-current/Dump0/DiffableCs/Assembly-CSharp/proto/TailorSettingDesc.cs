// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TailorSettingDesc : IComparable<TailorSettingDesc> // TypeDefIndex: 10822
{

	// Fields
	[ProtoMember(1)]
	public uint tailor_id; // 0x10
	[ProtoMember(2)]
	public uint token_item_id; // 0x14
	[ProtoMember(3)]
	public uint token_box_item_id; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string token_box_bg_url; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string banner_url; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string bg_url; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string title; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string series_icon; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string entrance_anim; // 0x48
	[ProtoMember(10)]
	public uint legend_cloth_id; // 0x50
	[ProtoMember(11)]
	public long start_time; // 0x58
	[ProtoMember(12)]
	public long end_time; // 0x60
	[ProtoMember(13)]
	public uint sort_id; // 0x68
	[ProtoMember(14)]
	public uint universal_token_item_id; // 0x6C

	// Methods

	// RVA: 0x40A636C Offset: 0x40A636C VA: 0x40A636C
	public void .ctor() { }

	// RVA: 0x40A6420 Offset: 0x40A6420 VA: 0x40A6420 Slot: 4
	public int CompareTo(TailorSettingDesc other) { }
}
