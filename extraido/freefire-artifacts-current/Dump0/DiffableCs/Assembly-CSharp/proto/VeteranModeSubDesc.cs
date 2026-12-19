// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranModeSubDesc // TypeDefIndex: 10317
{

	// Fields
	[ProtoMember(1)]
	public uint sub_group_id; // 0x10
	[ProtoMember(2)]
	public uint sub_type; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string sub_cdn; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string sub_text; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string go_pos; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string sub_go_pos; // 0x30
	[ProtoMember(7)]
	public long start_time; // 0x38
	[ProtoMember(8)]
	public long end_time; // 0x40

	// Methods

	// RVA: 0x3DC1D64 Offset: 0x3DC1D64 VA: 0x3DC1D64
	public void .ctor() { }
}
