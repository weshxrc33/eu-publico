// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTrendAgentBInfoRes // TypeDefIndex: 9271
{

	// Fields
	[ProtoMember(1)]
	public List<TrendAgentBInfo> account_infos; // 0x10
	[ProtoMember(2)]
	public uint left_vote_num; // 0x18
	[ProtoMember(3)]
	public long current_server_time; // 0x20
	[ProtoMember(4)]
	public uint current_theme_id; // 0x28

	// Methods

	// RVA: 0x3CB0C00 Offset: 0x3CB0C00 VA: 0x3CB0C00
	public void .ctor() { }
}
