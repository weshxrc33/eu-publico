// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranModeMainDesc // TypeDefIndex: 10316
{

	// Fields
	[ProtoMember(1)]
	public uint main_group_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string main_title; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string main_cdn; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string main_text; // 0x28
	[ProtoMember(5)]
	public uint game_mode; // 0x30
	[ProtoMember(6)]
	public uint match_mode; // 0x34
	[DefaultValue("")]
	[ProtoMember(7)]
	public string param; // 0x38
	[ProtoMember(8)]
	public long start_time; // 0x40
	[ProtoMember(9)]
	public long end_time; // 0x48

	// Methods

	// RVA: 0x3DC1CD0 Offset: 0x3DC1CD0 VA: 0x3DC1CD0
	public void .ctor() { }
}
