// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FriendInfo : IEventContext, IComparable<FriendInfo>, IEqualityComparer<FriendInfo> // TypeDefIndex: 17701
{

	// Fields
	public ulong m_AccountId; // 0x10
	public uint m_Level; // 0x18
	public string m_Name; // 0x20
	public string m_PortraitUrl; // 0x28
	public uint m_Banner; // 0x30
	public uint m_HeadPic; // 0x34
	public EPresence.AccountPresence m_OnlineStatus; // 0x38
	public bool m_IsSelected; // 0x3C
	public bool m_IsMeetCondition; // 0x3D
	public bool m_IsFavor; // 0x3E
	public bool m_IsConfidant; // 0x3F
	public UIToggleButton m_UIToggleBtn; // 0x40
	public string m_Reason; // 0x48
	public EGiftStore_BuddyType m_BuddyType; // 0x50
	public string m_Region; // 0x58
	public string m_ExternalIcon; // 0x60
	public EAccount.ExternalIconStatus m_ExternalIconStatus; // 0x68
	public EAccount.ExternalIconShowType m_ExternalIconShowType; // 0x6C
	public uint m_FriendIntimacyValue; // 0x70
	public bool m_PrimeGiftSend; // 0x74
	public List<uint> m_ShowPrimePri; // 0x78

	// Methods

	[IDTag(0)]
	// RVA: 0x23E0E10 Offset: 0x23E0E10 VA: 0x23E0E10
	public static FriendInfo op_Implicit(FriendAccountInfo accountInfo) { }

	[IDTag(1)]
	// RVA: 0x23E11A8 Offset: 0x23E11A8 VA: 0x23E11A8
	public static FriendInfo op_Implicit(ClanMember memberInfo) { }

	[IDTag(2)]
	// RVA: 0x23E158C Offset: 0x23E158C VA: 0x23E158C
	public static FriendInfo op_Implicit(GroupMemberInfo memberInfo) { }

	[IDTag(3)]
	// RVA: 0x23E1824 Offset: 0x23E1824 VA: 0x23E1824
	public static FriendInfo op_Implicit(TeammateStats memberInfo) { }

	// RVA: 0x23E1B50 Offset: 0x23E1B50 VA: 0x23E1B50 Slot: 4
	public int CompareTo(FriendInfo other) { }

	// RVA: 0x23E1CC0 Offset: 0x23E1CC0 VA: 0x23E1CC0 Slot: 5
	public bool Equals(FriendInfo x, FriendInfo y) { }

	// RVA: 0x23E1D50 Offset: 0x23E1D50 VA: 0x23E1D50 Slot: 6
	public int GetHashCode(FriendInfo obj) { }

	// RVA: 0x23E1160 Offset: 0x23E1160 VA: 0x23E1160
	public void .ctor() { }
}
