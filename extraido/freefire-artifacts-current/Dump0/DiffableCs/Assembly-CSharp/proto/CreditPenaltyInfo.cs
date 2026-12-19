// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditPenaltyInfo // TypeDefIndex: 9055
{

	// Fields
	[ProtoMember(1)]
	public uint punish_type; // 0x10
	[ProtoMember(4)]
	public long punish_ts; // 0x18
	[ProtoMember(5)]
	public long duration; // 0x20
	[ProtoMember(6)]
	[DefaultValue("")]
	public string ban_type; // 0x28
	[ProtoMember(7)]
	public ulong hacker_account_id; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string hacker_nickname; // 0x38
	[ProtoMember(9)]
	public bool is_punishing; // 0x40

	// Methods

	// RVA: 0x3CAADB0 Offset: 0x3CAADB0 VA: 0x3CAADB0
	public void .ctor() { }
}
