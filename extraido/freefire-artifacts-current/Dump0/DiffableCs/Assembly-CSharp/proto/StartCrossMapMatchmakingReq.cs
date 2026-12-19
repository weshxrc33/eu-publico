// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class StartCrossMapMatchmakingReq // TypeDefIndex: 7393
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] account_ids; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string target_workshop_code; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string cross_map_matchmaking_id; // 0x20

	// Methods

	// RVA: 0x3A91F2C Offset: 0x3A91F2C VA: 0x3A91F2C
	public void .ctor() { }
}
