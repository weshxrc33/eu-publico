// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SASysLoadingCardInfo : IMessage // TypeDefIndex: 2429
{

	// Fields
	[ProtoMember(1)]
	public uint flame_level; // 0x10
	[ProtoMember(2)]
	public uint choose_clan_id; // 0x14
	[ProtoMember(3)]
	public uint cur_progress; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string role_cdn_url; // 0x20
	[ProtoMember(5)]
	public bool is_use_loading; // 0x28

	// Methods

	// RVA: 0x2316BC0 Offset: 0x2316BC0 VA: 0x2316BC0
	public void .ctor() { }

	// RVA: 0x2316C24 Offset: 0x2316C24 VA: 0x2316C24 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
