// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranModeDesc // TypeDefIndex: 10314
{

	// Fields
	[ProtoMember(1)]
	public uint player_tag; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string title; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string gp_title; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string gp_desc; // 0x28
	[ProtoMember(5)]
	public uint game_mode; // 0x30
	[ProtoMember(6)]
	public uint game_mode_backup; // 0x34
	[ProtoMember(7)]
	public long start_time; // 0x38
	[ProtoMember(8)]
	public long end_time; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string param; // 0x48

	// Methods

	// RVA: 0x3DC1C34 Offset: 0x3DC1C34 VA: 0x3DC1C34
	public void .ctor() { }
}
