// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSReceiveLeaderboardTitleReq // TypeDefIndex: 9516
{

	// Fields
	[ProtoMember(1)]
	public List<CSReceiveLeaderboardTitleReq.ReceiveLeaderboardTypeTitle> receive_title; // 0x10

	// Methods

	// RVA: 0x3DADA58 Offset: 0x3DADA58 VA: 0x3DADA58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ReceiveLeaderboardTypeTitle // TypeDefIndex: 9515
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] title_id; // 0x10
	[ProtoMember(2)]
	public ELeaderboard.LeaderboardMainType main_type; // 0x18

	// Methods

	// RVA: 0x3DADAE4 Offset: 0x3DADAE4 VA: 0x3DADAE4
	public void .ctor() { }
}
