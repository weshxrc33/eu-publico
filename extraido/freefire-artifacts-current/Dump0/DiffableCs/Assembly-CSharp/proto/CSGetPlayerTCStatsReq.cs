// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayerTCStatsReq // TypeDefIndex: 7560
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint season_id; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x1C
	[ProtoMember(4)]
	public uint match_mode; // 0x20

	// Methods

	// RVA: 0x3A94AD8 Offset: 0x3A94AD8 VA: 0x3A94AD8
	public void .ctor() { }
}
