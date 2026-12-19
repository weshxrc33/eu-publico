// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountBPBriefInfo // TypeDefIndex: 8271
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint current_pass_status; // 0x18
	[ProtoMember(3)]
	public uint exp; // 0x1C
	[ProtoMember(4)]
	public bool can_share_exp; // 0x20

	// Methods

	// RVA: 0x3BB07C0 Offset: 0x3BB07C0 VA: 0x3BB07C0
	public void .ctor() { }
}
