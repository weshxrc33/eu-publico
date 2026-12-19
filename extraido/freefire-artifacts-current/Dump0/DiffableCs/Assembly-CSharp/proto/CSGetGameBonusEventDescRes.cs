// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetGameBonusEventDescRes : IMessage // TypeDefIndex: 7564
{

	// Fields
	[ProtoMember(1)]
	public List<GameBonusEventDesc> game_bonus_events; // 0x10

	// Methods

	// RVA: 0x3A94B7C Offset: 0x3A94B7C VA: 0x3A94B7C
	public void .ctor() { }

	// RVA: 0x3A94C08 Offset: 0x3A94C08 VA: 0x3A94C08 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
