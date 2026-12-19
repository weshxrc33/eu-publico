// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRole : UIBaseModel // TypeDefIndex: 26968
{

	// Fields
	private CSVAsyncDataMap<uint, PrivilegeIconConfig> m_PrivilegeConfigData; // 0x20
	private CSVAsyncDataMap<uint, PrivilegeIconTypeConfig> m_PrivilegeIconTypeConfigData; // 0x28
	private Dictionary<uint, PrivilegeIconConfig> m_CombinePairingToData; // 0x30
	public const uint PropID_SetBadgeInfo = 2;
	public const uint PropID_BadgeChoices = 4;
	[CompilerGenerated]
	private uint <BadgeInfoRevision>k__BackingField; // 0x38
	private long m_AppliedBadgeInfoSendOrder; // 0x40
	private BadgeInfo m_SetBadgeInfo; // 0x48
	private static bool m_AutoSetBadge; // 0x0

	// Properties
	public Dictionary<uint, PrivilegeIconConfig> CombinePairingToData { get; }
	public uint BadgeInfoRevision { get; set; }
	private Dictionary<uint, PrivilegeIconConfig> CombinePairingToDataInner { get; }

	// Methods

	// RVA: 0x4CC3B64 Offset: 0x4CC3B64 VA: 0x4CC3B64
	public Dictionary<uint, PrivilegeIconConfig> get_CombinePairingToData() { }

	[CompilerGenerated]
	// RVA: 0x4CC3C68 Offset: 0x4CC3C68 VA: 0x4CC3C68
	public uint get_BadgeInfoRevision() { }

	[CompilerGenerated]
	// RVA: 0x4CC3C70 Offset: 0x4CC3C70 VA: 0x4CC3C70
	private void set_BadgeInfoRevision(uint value) { }

	// RVA: 0x4CC3BBC Offset: 0x4CC3BBC VA: 0x4CC3BBC
	private Dictionary<uint, PrivilegeIconConfig> get_CombinePairingToDataInner() { }

	// RVA: 0x4CC3EEC Offset: 0x4CC3EEC VA: 0x4CC3EEC Slot: 4
	public override void Init() { }

	// RVA: 0x4CC4214 Offset: 0x4CC4214 VA: 0x4CC4214 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CC42E4 Offset: 0x4CC42E4 VA: 0x4CC42E4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4CC4344 Offset: 0x4CC4344 VA: 0x4CC4344
	public void RequestSetBadgeInfo(CSSetAccountBadgeReq req) { }

	// RVA: 0x4CC4D40 Offset: 0x4CC4D40 VA: 0x4CC4D40
	public void UpdateBadgeInfo(BadgeInfo badgeInfo) { }

	// RVA: 0x4CC4F44 Offset: 0x4CC4F44 VA: 0x4CC4F44
	internal void KeepLatestBadgeInfo(AccountInfoBasic basicInfo, uint badgeInfoRevision, long sendOrder, BadgeInfo currentBadgeInfo) { }

	// RVA: 0x4CC50F4 Offset: 0x4CC50F4 VA: 0x4CC50F4
	internal void OnRoleChanged(uint previousRoles, uint ownedRoles, bool badgeChanged = false, bool canAutoSetKOLBadge = true) { }

	// RVA: 0x4CC5428 Offset: 0x4CC5428 VA: 0x4CC5428
	public void CheckAndSetBadge() { }

	// RVA: 0x4CC5240 Offset: 0x4CC5240 VA: 0x4CC5240
	private void CheckAndSetKOLBadge() { }

	// RVA: 0x4CC58B0 Offset: 0x4CC58B0 VA: 0x4CC58B0
	private void SetBadge(BadgeType type, uint subType) { }

	// RVA: 0x4CC5B0C Offset: 0x4CC5B0C VA: 0x4CC5B0C
	public bool ShowPrivilegeIconInGame(uint type, uint level = 0) { }

	// RVA: 0x4CC5CBC Offset: 0x4CC5CBC VA: 0x4CC5CBC
	public PrivilegeIconConfig GetPrivilegeIconData(uint type, uint level = 0) { }

	// RVA: 0x4CC5DD0 Offset: 0x4CC5DD0 VA: 0x4CC5DD0
	public ResourceID GetPrivilegeIconRes(uint type, uint level) { }

	// RVA: 0x4CC604C Offset: 0x4CC604C VA: 0x4CC604C
	public ResourceID GetPrivilegeIconResInGame(uint type, uint level) { }

	// RVA: 0x4CC62C8 Offset: 0x4CC62C8 VA: 0x4CC62C8
	public ResourceID GetPrivilegeVFXRes(uint type, uint level) { }

	// RVA: 0x4CC6544 Offset: 0x4CC6544 VA: 0x4CC6544
	public void SetCelebrityPrivilegeForDebug(ref uint mainType, ref uint subType) { }

	[IDTag(1)]
	// RVA: 0x4CC65B4 Offset: 0x4CC65B4 VA: 0x4CC65B4
	public bool CheckIsBadge(BadgeInfo badgeInfo, uint role, uint primeLevel, bool BadgePrivilegeOpen = true) { }

	[IDTag(3)]
	// RVA: 0x4CC6930 Offset: 0x4CC6930 VA: 0x4CC6930
	public bool CheckIsBadge(BadgeInfo badgeInfo, uint role, uint primeLevel, bool BadgePrivilegeOpen = true) { }

	[IDTag(4)]
	// RVA: 0x4CC6AA8 Offset: 0x4CC6AA8 VA: 0x4CC6AA8
	public bool CheckIsBadge(BadgeInfoLobby badgeInfo, uint role, uint primeLevel, bool BadgePrivilegeOpen = true) { }

	[IDTag(0)]
	// RVA: 0x4CC6790 Offset: 0x4CC6790 VA: 0x4CC6790
	private bool CheckIsBadge(BadgeType mainType, uint subType, uint role, uint primeLevel, bool BadgePrivilegeOpen = true) { }

	[IDTag(2)]
	// RVA: 0x4CC6D58 Offset: 0x4CC6D58 VA: 0x4CC6D58
	public bool CheckIsBadge(BadgeInfoInGame badgeInfoInGame) { }

	[IDTag(2)]
	// RVA: 0x4CC6FBC Offset: 0x4CC6FBC VA: 0x4CC6FBC
	public BadgeInfoLobby GetBadgeInfoForDisplay(BadgeInfo badgeInfo, uint role, uint primeLevel) { }

	[IDTag(1)]
	// RVA: 0x4CC7380 Offset: 0x4CC7380 VA: 0x4CC7380
	public BadgeInfoLobby GetBadgeInfoForDisplay(BadgeInfo badgeInfo, uint role, uint primeLevel) { }

	[IDTag(3)]
	// RVA: 0x4CC7420 Offset: 0x4CC7420 VA: 0x4CC7420
	public BadgeInfoLobby GetBadgeInfoForDisplay(BadgeInfoLobby badgeInfo, uint role, uint primeLevel) { }

	[IDTag(0)]
	// RVA: 0x4CC705C Offset: 0x4CC705C VA: 0x4CC705C
	private BadgeInfoLobby GetBadgeInfoForDisplay(BadgeType badgeType, uint subType, uint role, uint primeLevel, bool isBadgeInfoNull) { }

	// RVA: 0x4CC5634 Offset: 0x4CC5634 VA: 0x4CC5634
	public uint GetSubTypeByCelebrityRole(uint role) { }

	// RVA: 0x4CC74C0 Offset: 0x4CC74C0 VA: 0x4CC74C0
	public static bool TryGetKOLExpireTime(long serverExpireTime, out ulong expireTime) { }

	// RVA: 0x4CC7660 Offset: 0x4CC7660 VA: 0x4CC7660
	public static bool IsAnnualKOLRole(uint role) { }

	// RVA: 0x4CC47DC Offset: 0x4CC47DC VA: 0x4CC47DC
	public static uint GetKOLBadgePriority(uint role) { }

	// RVA: 0x4CC48D4 Offset: 0x4CC48D4 VA: 0x4CC48D4
	internal static bool TryGetPriorityBadgeRole(uint role, IEnumerable<PrivilegeIconConfig> configs, out uint selectedRole) { }

	// RVA: 0x4CC6C20 Offset: 0x4CC6C20 VA: 0x4CC6C20
	public bool HasBadgePrivilege(uint level) { }

	[IDTag(1)]
	// RVA: 0x4CC5A70 Offset: 0x4CC5A70 VA: 0x4CC5A70
	public bool IsCelebrity(uint role) { }

	[IDTag(0)]
	// RVA: 0x4CC76D8 Offset: 0x4CC76D8 VA: 0x4CC76D8
	public bool IsCelebrity(EAccount.Role role) { }

	[IDTag(1)]
	// RVA: 0x4CC7908 Offset: 0x4CC7908 VA: 0x4CC7908
	public string GetNameAfterCelebrityCheck(uint role, string name) { }

	[IDTag(0)]
	// RVA: 0x4CC7984 Offset: 0x4CC7984 VA: 0x4CC7984
	public string GetNameAfterCelebrityCheck(EAccount.Role role, string name) { }

	// RVA: 0x4CC7A40 Offset: 0x4CC7A40 VA: 0x4CC7A40
	public static void SetAutoSetBadgeAfterVerUpdate(bool update) { }

	// RVA: 0x4CC5C44 Offset: 0x4CC5C44 VA: 0x4CC5C44
	private uint GetCombinedPairing(uint type, uint level) { }

	// RVA: 0x4CC3C78 Offset: 0x4CC3C78 VA: 0x4CC3C78
	private void ProcessCombineDic() { }

	// RVA: 0x4CC7B10 Offset: 0x4CC7B10 VA: 0x4CC7B10
	private void AddAnnualBadgeConfig(EAccount.Role annualRole, EAccount.Role legacyRole) { }

	// RVA: 0x4CC773C Offset: 0x4CC773C VA: 0x4CC773C
	private bool IsCelebrityByConfig(uint role) { }

	// RVA: 0x4CC672C Offset: 0x4CC672C VA: 0x4CC672C
	private bool CheckHasBadgeWithPrimeClose(uint role) { }

	// RVA: 0x4CC7E00 Offset: 0x4CC7E00 VA: 0x4CC7E00
	public void .ctor() { }

	// RVA: 0x4CC7E8C Offset: 0x4CC7E8C VA: 0x4CC7E8C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4CC7E94 Offset: 0x4CC7E94 VA: 0x4CC7E94
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26966
{

	// Fields
	public static readonly UIModelRole.<>c <>9; // 0x0
	public static Func<PrivilegeIconConfig, uint> <>9__16_0; // 0x8
	public static Func<PrivilegeIconTypeConfig, uint> <>9__16_1; // 0x10

	// Methods

	// RVA: 0x4CC7E9C Offset: 0x4CC7E9C VA: 0x4CC7E9C
	private static void .cctor() { }

	// RVA: 0x4CC7F00 Offset: 0x4CC7F00 VA: 0x4CC7F00
	public void .ctor() { }

	// RVA: 0x4CC7F08 Offset: 0x4CC7F08 VA: 0x4CC7F08
	internal uint <Init>b__16_0(PrivilegeIconConfig value) { }

	// RVA: 0x4CC7F24 Offset: 0x4CC7F24 VA: 0x4CC7F24
	internal uint <Init>b__16_1(PrivilegeIconTypeConfig value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 26967
{

	// Fields
	public UIModelRole <>4__this; // 0x10
	public BadgeInfo badgeInfo; // 0x18
	public ulong accountID; // 0x20
	public uint badgeInfoRevision; // 0x28

	// Methods

	// RVA: 0x4CC47D4 Offset: 0x4CC47D4 VA: 0x4CC47D4
	public void .ctor() { }

	// RVA: 0x4CC7F40 Offset: 0x4CC7F40 VA: 0x4CC7F40
	internal void <RequestSetBadgeInfo>b__0(HttpErrorCode errorCode, object obj) { }
}
