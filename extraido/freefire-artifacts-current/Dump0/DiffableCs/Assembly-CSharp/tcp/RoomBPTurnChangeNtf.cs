// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPTurnChangeNtf // TypeDefIndex: 2200
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public RoomBPPhaseInfo phase_info; // 0x18

	// Methods

	// RVA: 0x220DC10 Offset: 0x220DC10 VA: 0x220DC10
	public void .ctor() { }
}
