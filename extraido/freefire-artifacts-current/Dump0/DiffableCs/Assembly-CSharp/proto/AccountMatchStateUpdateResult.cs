// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountMatchStateUpdateResult // TypeDefIndex: 7143
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public EWorkshop.AccountMatchStateUpdateResult result; // 0x18
	[ProtoMember(3)]
	public ulong current_match_id; // 0x20
	[ProtoMember(4)]
	public long current_update_time; // 0x28

	// Methods

	// RVA: 0x3A8D884 Offset: 0x3A8D884 VA: 0x3A8D884
	public void .ctor() { }
}
