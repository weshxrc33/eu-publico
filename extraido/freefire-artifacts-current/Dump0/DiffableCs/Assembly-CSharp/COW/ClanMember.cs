// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClanMember : IComparable<ClanMember> // TypeDefIndex: 25618
{

	// Fields
	public BaseProfileInfo m_AccountInfo; // 0x10
	public EClanRole m_Role; // 0x18
	public EPresence.AccountPresence m_Status; // 0x1C
	public ulong m_JoinAt; // 0x20
	public uint m_WeekActiveness; // 0x28
	public uint m_PersonalWeekActiveness; // 0x2C
	public uint m_TotalActiveness; // 0x30
	public uint m_WeekClanWar; // 0x34
	public uint m_TotalClanWarPoint; // 0x38
	public uint m_InvitePriority; // 0x3C
	public List<TimeRange> m_PrivilegeTimeRangeList; // 0x40

	// Methods

	// RVA: 0x4745320 Offset: 0x4745320 VA: 0x4745320
	public static ClanMember op_Implicit(ClanMemberWithAccountInfo data) { }

	// RVA: 0x474AD50 Offset: 0x474AD50 VA: 0x474AD50
	private static void ProcessSocialHighlight(ClanMember member, List<SocialHighLight> socialhighlights) { }

	// RVA: 0x47454BC Offset: 0x47454BC VA: 0x47454BC
	public void SetPresenceStatus(uint presence, ulong groupId, JAOINJHFCPM matchMode = 0, NDBAPALGBFN gameMode = 0, uint mapID = 0, uint groupMemberCnt = 0, uint groupMode = 285212671, uint socialstatus = 0) { }

	// RVA: 0x474B138 Offset: 0x474B138 VA: 0x474B138 Slot: 4
	public int CompareTo(ClanMember other) { }

	// RVA: 0x474AD40 Offset: 0x474AD40 VA: 0x474AD40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 25617
{

	// Fields
	public ClanMember <>4__this; // 0x10
	public ClanMember other; // 0x18

	// Methods

	// RVA: 0x474B5AC Offset: 0x474B5AC VA: 0x474B5AC
	public void .ctor() { }

	// RVA: 0x474B5B4 Offset: 0x474B5B4 VA: 0x474B5B4
	internal bool <CompareTo>b__0(TeamMemberWithAccountInfo e) { }

	// RVA: 0x474B5F4 Offset: 0x474B5F4 VA: 0x474B5F4
	internal bool <CompareTo>b__1(TeamMemberWithAccountInfo e) { }
}
