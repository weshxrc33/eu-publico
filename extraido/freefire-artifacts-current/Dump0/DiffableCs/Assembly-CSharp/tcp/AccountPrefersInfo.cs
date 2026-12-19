// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountPrefersInfo // TypeDefIndex: 2345
{

	// Fields
	[ProtoMember(3, IsPacked = true)]
	public uint[] pregame_show_choices; // 0x10
	[ProtoMember(4)]
	public bool hide_captain_lobby; // 0x18
	[ProtoMember(5, IsPacked = true)]
	public uint[] br_pregame_show_choices; // 0x20
	[ProtoMember(6)]
	public bool disable_friend_spectate; // 0x28
	[ProtoMember(7, IsPacked = true)]
	public uint[] cs_peak_pregame_show_choices; // 0x30

	// Methods

	// RVA: 0x2210F00 Offset: 0x2210F00 VA: 0x2210F00
	public void .ctor() { }
}
