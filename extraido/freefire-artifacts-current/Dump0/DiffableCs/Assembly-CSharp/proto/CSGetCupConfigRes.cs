// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCupConfigRes : IMessage // TypeDefIndex: 7707
{

	// Fields
	[ProtoMember(1)]
	public CupOpenInfoDesc open_info; // 0x10
	[ProtoMember(2)]
	public CupSettingDesc cup_setting; // 0x18
	[ProtoMember(3)]
	public List<CupTierDesc> tiers; // 0x20
	[ProtoMember(4)]
	public CupCDNSettingDesc cdn_setting; // 0x28
	[ProtoMember(5)]
	public List<CupNameOverwriteDesc> name_overwrite; // 0x30
	[ProtoMember(6)]
	public List<CupChestDesc> chests; // 0x38
	[ProtoMember(7)]
	public bool is_in_blocklist; // 0x40

	// Methods

	// RVA: 0x3A998DC Offset: 0x3A998DC VA: 0x3A998DC
	public void .ctor() { }

	// RVA: 0x3A99A10 Offset: 0x3A99A10 VA: 0x3A99A10 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
