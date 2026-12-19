// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomEventOpenInfoRes : IMessage // TypeDefIndex: 8547
{

	// Fields
	[ProtoMember(1)]
	public List<CustomEventOpenInfoDesc> open_infos; // 0x10
	[ProtoMember(2)]
	public List<CustomEventEntranceDesc> entrances; // 0x18
	[ProtoMember(3)]
	public List<CustomEventTemplateDesc> templates; // 0x20
	[ProtoMember(4)]
	public List<CustomEventLocDesc> locs; // 0x28
	[ProtoMember(5)]
	public List<CustomEventCDNDesc> cdns; // 0x30
	[ProtoMember(6)]
	public List<CustomEventEntryDesc> entries; // 0x38
	[ProtoMember(7)]
	public List<CustomEventMatchResultTaskDesc> match_result_tasks; // 0x40
	[ProtoMember(8)]
	public List<CustomEventLobbyIconDesc> lobby_icons; // 0x48
	[ProtoMember(9)]
	public List<string> preLoad_cdn_urls; // 0x50
	[ProtoMember(10)]
	public List<CustomEventEntryDesc> preload_entries; // 0x58
	[ProtoMember(11)]
	public List<BigEventLocalMailDesc> local_mails; // 0x60

	// Methods

	// RVA: 0x3C9B074 Offset: 0x3C9B074 VA: 0x3C9B074
	public void .ctor() { }

	// RVA: 0x3C9B3E8 Offset: 0x3C9B3E8 VA: 0x3C9B3E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
