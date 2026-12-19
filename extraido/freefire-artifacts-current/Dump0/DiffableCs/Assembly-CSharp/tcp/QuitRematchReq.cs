// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class QuitRematchReq // TypeDefIndex: 2088
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong match_id; // 0x18
	[ProtoMember(3)]
	public ulong team_id; // 0x20
	[ProtoMember(4)]
	public ERematch.QuitReason quit_reason; // 0x28

	// Methods

	// RVA: 0x220C048 Offset: 0x220C048 VA: 0x220C048
	public void .ctor() { }
}
