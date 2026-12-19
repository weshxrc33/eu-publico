// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSocialBasicInfoRes // TypeDefIndex: 8736
{

	// Fields
	[ProtoMember(1)]
	public SocialBasicInfo info; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] weapon_power_select_titles; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] guild_war_select_titles; // 0x20

	// Methods

	// RVA: 0x3CA0BA4 Offset: 0x3CA0BA4 VA: 0x3CA0BA4
	public void .ctor() { }
}
