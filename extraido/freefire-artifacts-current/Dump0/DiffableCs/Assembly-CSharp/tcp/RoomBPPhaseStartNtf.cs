// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPPhaseStartNtf // TypeDefIndex: 2199
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public RoomBPPhaseInfo phase_info; // 0x18

	// Methods

	// RVA: 0x220DC08 Offset: 0x220DC08 VA: 0x220DC08
	public void .ctor() { }
}
