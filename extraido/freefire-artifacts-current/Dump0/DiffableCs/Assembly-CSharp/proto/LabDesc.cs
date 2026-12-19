// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LabDesc // TypeDefIndex: 10790
{

	// Fields
	[ProtoMember(1)]
	public uint system_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public long time_pre_start; // 0x18
	[ProtoMember(4)]
	public long time_pre_end; // 0x20
	[ProtoMember(5)]
	public long time_open_start; // 0x28
	[ProtoMember(6)]
	public bool is_open; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string system_name; // 0x38
	[ProtoMember(8)]
	public uint special_type; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string resource; // 0x48
	[ProtoMember(10)]
	public long time_end_start; // 0x50
	[DefaultValue("")]
	[ProtoMember(11)]
	public string icon_effect; // 0x58
	[DefaultValue("")]
	[ProtoMember(12)]
	public string cdn_effect; // 0x60

	// Methods

	// RVA: 0x3FC1E34 Offset: 0x3FC1E34 VA: 0x3FC1E34
	public void .ctor() { }
}
