// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ActivityFeaturesDesc // TypeDefIndex: 10273
{

	// Fields
	[ProtoMember(1)]
	public uint feature_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string act_title; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string cdn_url; // 0x28
	[ProtoMember(5)]
	public uint gos_pos; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string sub_gos_pos; // 0x38
	[ProtoMember(7)]
	public long update_time; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string language; // 0x48

	// Methods

	// RVA: 0x3DBFD44 Offset: 0x3DBFD44 VA: 0x3DBFD44
	public void .ctor() { }
}
