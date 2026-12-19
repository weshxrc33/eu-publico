// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DigitaluniverseBSettingDesc // TypeDefIndex: 10581
{

	// Fields
	[ProtoMember(1)]
	public bool ip_switch; // 0x10
	[ProtoMember(2)]
	public uint token_id; // 0x14
	[ProtoMember(3)]
	public uint disable_opening_show; // 0x18
	[ProtoMember(4)]
	public long concert_start_time; // 0x20
	[ProtoMember(5)]
	public long concert_end_time; // 0x28
	[ProtoMember(6)]
	public long unlock_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string cloth_hold_percent_1st; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string cloth_hold_percent_2nd; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string cloth_hold_percent_3rd; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string cloth_hold_percent_4th; // 0x50

	// Methods

	// RVA: 0x3FB9BC0 Offset: 0x3FB9BC0 VA: 0x3FB9BC0
	public void .ctor() { }
}
