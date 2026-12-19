// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BLoadingCardInfo // TypeDefIndex: 7396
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

	// RVA: 0x3A92068 Offset: 0x3A92068 VA: 0x3A92068
	public void .ctor() { }
}
