// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class Flame25BLoadingCardInfo : IMessage // TypeDefIndex: 2428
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

	// Methods

	// RVA: 0x2316A94 Offset: 0x2316A94 VA: 0x2316A94
	public void .ctor() { }

	// RVA: 0x2316AF8 Offset: 0x2316AF8 VA: 0x2316AF8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
