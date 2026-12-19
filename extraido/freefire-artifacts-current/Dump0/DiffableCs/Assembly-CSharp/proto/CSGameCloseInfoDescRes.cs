// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGameCloseInfoDescRes : IMessage // TypeDefIndex: 8291
{

	// Fields
	[ProtoMember(1)]
	public List<GameCloseInfoDesc> game_close_info; // 0x10

	// Methods

	// RVA: 0x3BB2678 Offset: 0x3BB2678 VA: 0x3BB2678
	public void .ctor() { }

	// RVA: 0x3BB2704 Offset: 0x3BB2704 VA: 0x3BB2704 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
