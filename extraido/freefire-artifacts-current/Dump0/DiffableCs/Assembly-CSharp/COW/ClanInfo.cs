// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClanInfo : IEventContext // TypeDefIndex: 25616
{

	// Fields
	public ulong m_ClanID; // 0x10
	public string m_ClanName; // 0x18
	public uint m_ClanLevel; // 0x20
	public uint m_ClanMemberNum; // 0x24
	public uint m_ClanScale; // 0x28
	public uint m_ExtendTimes; // 0x2C
	public string m_ClanSlogan; // 0x30
	public string m_ClanRegion; // 0x38
	public uint m_LimitLevel; // 0x40
	public uint m_LimitRank; // 0x44
	public uint m_LimitCSRank; // 0x48
	public string m_CaptainName; // 0x50
	public string m_ClanAnnouncement; // 0x58
	public ulong m_CreateDate; // 0x60
	public ulong CaptainID; // 0x68
	public ulong[] ViceCaptainID; // 0x70
	public uint m_HonorPoint; // 0x78
	public uint m_HonorPointAreaID; // 0x7C
	public uint m_EntryType; // 0x80
	public uint m_RacePoint; // 0x84
	public ulong m_ClaimRPAwardAt; // 0x88
	public uint m_AreaID; // 0x90
	public uint m_PlayStyle; // 0x94
	public ulong m_DeputyCaptainID; // 0x98
	public uint m_ClanBadgeID; // 0xA0
	public List<UnlockedClanBadgeInfo> m_UnlockClanBadgeInfo; // 0xA8
	public uint m_FrameId; // 0xB0
	public bool m_UseCustomBadge; // 0xB4
	public string m_CustomBadge; // 0xB8
	public uint m_TotalActiveness; // 0xC0
	public uint m_WeeklyActiveness; // 0xC4
	public uint m_PreClanLevel; // 0xC8
	public uint m_ClanWeekId; // 0xCC
	public uint m_Priority; // 0xD0
	public ulong m_LastBuyPromoTime; // 0xD8
	public List<uint> m_Tags; // 0xE0
	public uint m_SerialInactiveNum; // 0xE8
	public bool m_IsCertification; // 0xEC
	public GuildWarTitleInfo m_BestTitle; // 0xF0
	public GuildWarTitleInfo m_EquipedTitle; // 0xF8
	public ulong m_NotcieRefreshTime; // 0x100
	public uint m_HidtoryBadgeId; // 0x108
	public uint m_LastWeekGainedActiveness; // 0x10C
	public long m_LastWeekStartTime; // 0x110
	public long m_LastWeekEndTime; // 0x118
	public long m_PrivilegeExpireAt; // 0x120
	public bool m_PrivilegeClaimed; // 0x128
	public GuildWarHackerPunishmentInfo m_ClanWarHackerPunishment; // 0x130

	// Methods

	// RVA: 0x47435B0 Offset: 0x47435B0 VA: 0x47435B0
	public static ClanInfo op_Implicit(ClanInfo data) { }

	// RVA: 0x474AA64 Offset: 0x474AA64 VA: 0x474AA64
	private static uint GetExtendTimeFromMiscellaneous(string misc) { }

	// RVA: 0x474AC90 Offset: 0x474AC90 VA: 0x474AC90
	public bool IsDuringPromotion() { }

	// RVA: 0x4743FF0 Offset: 0x4743FF0 VA: 0x4743FF0
	public void .ctor() { }
}
