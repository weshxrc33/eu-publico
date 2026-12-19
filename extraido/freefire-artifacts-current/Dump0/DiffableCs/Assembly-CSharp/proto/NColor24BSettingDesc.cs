// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor24BSettingDesc // TypeDefIndex: 10917
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint share_activity_id; // 0x14
	[ProtoMember(3)]
	public uint multiple_consume_count; // 0x18
	[ProtoMember(4)]
	public uint consume_num; // 0x1C
	[ProtoMember(5)]
	public uint go_pos; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string sub_go_pos; // 0x28

	// Methods

	// RVA: 0x40ABAA4 Offset: 0x40ABAA4 VA: 0x40ABAA4
	public void .ctor() { }
}
