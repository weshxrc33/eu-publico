// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand25BApplyDreamURLRes // TypeDefIndex: 9784
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string dream_url; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string small_dream_url; // 0x18
	[ProtoMember(3)]
	public uint go_pos; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string night_bg_url; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string light_bg_url; // 0x38
	[ProtoMember(7)]
	public List<WinterLand25BAccountInfo.DreamInfo> dream_infos; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string apply_dream_file_name; // 0x48

	// Methods

	// RVA: 0x3DB3088 Offset: 0x3DB3088 VA: 0x3DB3088
	public void .ctor() { }
}
