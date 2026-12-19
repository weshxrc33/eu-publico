// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountMatchState // TypeDefIndex: 7142
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong match_id; // 0x18
	[ProtoMember(3)]
	public long update_time; // 0x20
	[ProtoMember(4)]
	public bool reset_match_state; // 0x28

	// Methods

	// RVA: 0x3A8D87C Offset: 0x3A8D87C VA: 0x3A8D87C
	public void .ctor() { }
}
