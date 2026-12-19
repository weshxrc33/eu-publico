// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPrimeDescsRes : IMessage // TypeDefIndex: 8988
{

	// Fields
	[ProtoMember(1)]
	public List<PrimeLevelDesc> prime_level; // 0x10
	[ProtoMember(2)]
	public List<PrimePrivilegeDesc> prime_privilege; // 0x18
	[ProtoMember(3)]
	public List<PrimeCDNDesc> prime_cdn; // 0x20
	[ProtoMember(4)]
	public List<PrimeLeaderboardDesc> prime_leaderboard; // 0x28
	[ProtoMember(5)]
	public ClientPrimeSettingDesc prime_setting; // 0x30
	[ProtoMember(6)]
	public List<PrimeFestivalDesc> prime_festival; // 0x38
	[ProtoMember(7)]
	public List<PrimeFestivalAwardDesc> prime_festival_award; // 0x40
	[ProtoMember(9)]
	public List<PrimeEventDesc> prime_event_descs; // 0x48
	[ProtoMember(10)]
	public List<PrimePiggyBankDesc> prime_piggy_bank_descs; // 0x50

	// Methods

	// RVA: 0x3CA6EF8 Offset: 0x3CA6EF8 VA: 0x3CA6EF8
	public void .ctor() { }

	// RVA: 0x3CA71B0 Offset: 0x3CA71B0 VA: 0x3CA71B0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
