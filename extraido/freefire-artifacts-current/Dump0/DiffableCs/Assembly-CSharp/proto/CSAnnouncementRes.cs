// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAnnouncementRes : IMessage // TypeDefIndex: 8176
{

	// Fields
	[ProtoMember(1)]
	public List<AnnouncementDesc> announcements; // 0x10

	// Methods

	// RVA: 0x3BA88FC Offset: 0x3BA88FC VA: 0x3BA88FC
	public void .ctor() { }

	// RVA: 0x3BA8988 Offset: 0x3BA8988 VA: 0x3BA8988 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
