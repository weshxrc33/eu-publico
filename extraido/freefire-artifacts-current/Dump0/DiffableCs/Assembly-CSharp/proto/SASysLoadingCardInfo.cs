// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SASysLoadingCardInfo // TypeDefIndex: 7397
{

	// Fields
	[ProtoMember(1)]
	public uint flame_level; // 0x10
	[ProtoMember(2)]
	public uint choose_clan_id; // 0x14
	[ProtoMember(3)]
	public uint cur_progress; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string role_cdn_url; // 0x20
	[ProtoMember(5)]
	public bool is_use_loading; // 0x28

	// Methods

	// RVA: 0x3A920CC Offset: 0x3A920CC VA: 0x3A920CC
	public void .ctor() { }
}
