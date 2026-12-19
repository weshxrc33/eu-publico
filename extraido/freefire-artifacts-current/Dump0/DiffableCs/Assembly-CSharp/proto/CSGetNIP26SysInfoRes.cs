// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNIP26SysInfoRes // TypeDefIndex: 10192
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public uint free_count; // 0x20
	[ProtoMember(4)]
	public NIP26SysMaxScoreInfo max_score_info; // 0x28

	// Methods

	// RVA: 0x3DBBCE4 Offset: 0x3DBBCE4 VA: 0x3DBBCE4
	public void .ctor() { }
}
