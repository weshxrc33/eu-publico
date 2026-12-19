// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Carni25BProgressDesc // TypeDefIndex: 11057
{

	// Fields
	[ProtoMember(1)]
	public uint progress_id; // 0x10
	[ProtoMember(2)]
	public uint need_progress; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string music_res_name; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string music_key; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string bg_res_name; // 0x28
	[ProtoMember(6)]
	public uint photo_thumb_cdn; // 0x30
	[ProtoMember(7)]
	public uint photo_bg_cdn; // 0x34

	// Methods

	// RVA: 0x40B1838 Offset: 0x40B1838 VA: 0x40B1838
	public void .ctor() { }
}
