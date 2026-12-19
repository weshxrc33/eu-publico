// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBPExpShareListRes // TypeDefIndex: 8275
{

	// Fields
	[ProtoMember(1)]
	public List<BPExpShareInfo> exp_share_list; // 0x10
	[ProtoMember(2)]
	public uint gained_exp; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public ulong[] today_share_account; // 0x20
	[ProtoMember(4)]
	public uint today_claim_cnt; // 0x28
	[ProtoMember(5)]
	public List<BPExpReceivedHistory> exp_received_history; // 0x30

	// Methods

	// RVA: 0x3BB08C0 Offset: 0x3BB08C0 VA: 0x3BB08C0
	public void .ctor() { }
}
