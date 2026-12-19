// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class QuitRematchBySystemReq // TypeDefIndex: 2089
{

	// Fields
	[ProtoMember(1)]
	public ulong team_id; // 0x10
	[ProtoMember(2)]
	public ulong quit_player_id; // 0x18
	[ProtoMember(3)]
	public ERematch.QuitReason quit_reason; // 0x20

	// Methods

	// RVA: 0x220C050 Offset: 0x220C050 VA: 0x220C050
	public void .ctor() { }
}
