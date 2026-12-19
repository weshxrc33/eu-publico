// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NB2ReSysKeepsakeDesc // TypeDefIndex: 10965
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string keepsake_icon; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string keepsake_name; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string keepsake_desc; // 0x28
	[ProtoMember(5)]
	public uint keepsake_cdn_id; // 0x30
	[ProtoMember(6)]
	public long unlock_time; // 0x38
	[ProtoMember(7)]
	public uint keepsake_activity_id; // 0x40
	[ProtoMember(8)]
	public uint extra_in_cs; // 0x44

	// Methods

	// RVA: 0x40AD630 Offset: 0x40AD630 VA: 0x40AD630
	public void .ctor() { }
}
