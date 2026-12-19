// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNB1ReSysInfoRes // TypeDefIndex: 10107
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public NB1ReSysAccountInfo info; // 0x20
	[ProtoMember(4)]
	public bool is_nb_old_player; // 0x28

	// Methods

	// RVA: 0x3DBAA04 Offset: 0x3DBAA04 VA: 0x3DBAA04
	public void .ctor() { }
}
