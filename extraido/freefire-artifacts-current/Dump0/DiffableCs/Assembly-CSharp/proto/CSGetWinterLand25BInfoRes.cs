// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWinterLand25BInfoRes // TypeDefIndex: 9768
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint mini_game_cur_progress; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] mini_game_claimed_progress; // 0x28
	[ProtoMember(5)]
	public WinterLand25BAccountInfo account_info; // 0x30

	// Methods

	// RVA: 0x3DB2C88 Offset: 0x3DB2C88 VA: 0x3DB2C88
	public void .ctor() { }
}
