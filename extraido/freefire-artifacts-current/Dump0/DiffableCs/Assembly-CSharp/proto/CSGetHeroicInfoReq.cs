// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHeroicInfoReq // TypeDefIndex: 7641
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public bool need_max_rank; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] season_ids; // 0x20
	[ProtoMember(4)]
	public bool need_master_seasons; // 0x28
	[ProtoMember(5)]
	public bool need_career_max_rank; // 0x29
	[ProtoMember(6)]
	public bool need_mark_showcase; // 0x2A

	// Methods

	// RVA: 0x3A974D4 Offset: 0x3A974D4 VA: 0x3A974D4
	public void .ctor() { }
}
