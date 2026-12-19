// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLimitedEventOpenInfoRes : IMessage // TypeDefIndex: 8565
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventOpenInfoDesc> open_infos; // 0x10
	[ProtoMember(2)]
	public List<BigEventCDNDesc> cdns; // 0x18
	[ProtoMember(3)]
	public List<BigEventEntryDesc> entries; // 0x20
	[ProtoMember(4)]
	public List<BigEventEntranceSettingDesc> entrances; // 0x28
	[ProtoMember(5)]
	public List<BigEventMovieDesc> movies; // 0x30
	[ProtoMember(6)]
	public List<BigEventMatchResultTaskDesc> match_result_tasks; // 0x38
	[ProtoMember(7)]
	public List<BigEventLocalMailDesc> local_mails; // 0x40
	[ProtoMember(8)]
	public List<BigEventEntryPreLoad> preload_entries; // 0x48
	[ProtoMember(9)]
	public List<BigEventCDNDesc> preload_cdns; // 0x50
	[ProtoMember(10)]
	public List<BigEventGameplayTipsSettingDesc> gameplay_tips; // 0x58
	[ProtoMember(11)]
	public List<BigEventActivityTipsDesc> activity_tips; // 0x60
	[ProtoMember(12)]
	public List<BigEventTokenTipsDesc> token_tips; // 0x68
	[ProtoMember(13)]
	public List<BigEventTokenCompensationDesc> token_compensations; // 0x70

	// Methods

	// RVA: 0x3C9C4EC Offset: 0x3C9C4EC VA: 0x3C9C4EC
	public void .ctor() { }

	// RVA: 0x3C9C8F8 Offset: 0x3C9C8F8 VA: 0x3C9C8F8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
