// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CreditPunishManager : SingletonModule<CreditPunishManager> // TypeDefIndex: 11390
{

	// Fields
	private List<ForbidMode> m_ListForbidMode; // 0x18
	private List<CreditPunishDesc> m_CreditPunishDesc; // 0x20
	private uint m_CurCreditScore; // 0x28
	private uint m_PunishScoreBase; // 0x2C
	private bool m_IsBanRoom; // 0x30
	private bool m_IsBanCupMatch; // 0x31
	private bool m_IsBanChampionship; // 0x32
	private UISecondConfirmSmallContoller m_PunishWindowCacheSelf; // 0x38
	private UISecondConfirmSmallContoller m_PunishWindowCacheOther; // 0x40
	private bool m_PendingShowReturnPunishSolo; // 0x48
	private bool m_PendingShowReturnPunishGroup; // 0x49

	// Methods

	// RVA: 0x4753D00 Offset: 0x4753D00 VA: 0x4753D00
	public void MarkPendingShowReturnPunish() { }

	// RVA: 0x4753D5C Offset: 0x4753D5C VA: 0x4753D5C
	public bool ConsumePendingShowReturnPunishSolo() { }

	// RVA: 0x4753DD4 Offset: 0x4753DD4 VA: 0x4753DD4
	public bool ConsumePendingShowReturnPunishGroup() { }

	// RVA: 0x4753E4C Offset: 0x4753E4C VA: 0x4753E4C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4753F28 Offset: 0x4753F28 VA: 0x4753F28 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4753F7C Offset: 0x4753F7C VA: 0x4753F7C
	public void LoginInit() { }

	// RVA: 0x4754010 Offset: 0x4754010 VA: 0x4754010
	private void InitCreditPunishDesc() { }

	// RVA: 0x47541CC Offset: 0x47541CC VA: 0x47541CC
	private void InitCurCreditScore() { }

	// RVA: 0x4754288 Offset: 0x4754288 VA: 0x4754288
	private void InitCurCreditScorePunish() { }

	// RVA: 0x47542EC Offset: 0x47542EC VA: 0x47542EC
	private bool UpdateCurPunishMent(uint creditScore, int credit_score_delta = 0, bool is_init = false) { }

	// RVA: 0x4754744 Offset: 0x4754744 VA: 0x4754744
	public bool UpdateCurScoreAndPunishMent(uint creditScore, int credit_score_delta) { }

	// RVA: 0x475480C Offset: 0x475480C VA: 0x475480C
	private string GetGroupModeNameByGroupMode(uint groupMode) { }

	// RVA: 0x4754988 Offset: 0x4754988 VA: 0x4754988
	private void ShowPunishWindow(string gameModeName, List<string> groupMemeberNames, uint punishBaseScore = 0, string groupModeName = "") { }

	// RVA: 0x475516C Offset: 0x475516C VA: 0x475516C
	public void ShowDefaultPunishWindow() { }

	// RVA: 0x4755454 Offset: 0x4755454 VA: 0x4755454
	public void ShowBanRoomWindow(List<string> groupMemeberNames) { }

	// RVA: 0x47559B0 Offset: 0x47559B0 VA: 0x47559B0
	public void ShowBanCupAndChampionshipWindow(UINavigationUtil.UINavigationFrom navigationFrom, bool isSelf = true) { }

	// RVA: 0x4755CA8 Offset: 0x4755CA8 VA: 0x4755CA8
	public void ShowMatchMakingIsLowCredit() { }

	// RVA: 0x4756128 Offset: 0x4756128 VA: 0x4756128
	public void CheckForbidGamePunishChanged(out object[] param) { }

	// RVA: 0x47562E4 Offset: 0x47562E4 VA: 0x47562E4
	public bool IsMemeberCreditForbidGamePunish(List<CreditPunishInfo> punishInfo) { }

	// RVA: 0x4756534 Offset: 0x4756534 VA: 0x4756534
	private bool IsSelectedModeCreditForbidGamePunish(ForbidMode selectMode) { }

	// RVA: 0x4756818 Offset: 0x4756818 VA: 0x4756818
	private uint CheckSelectedModeCreditForbidGamePunishScore(uint matchMode, uint groupModel, uint gameMode) { }

	[IDTag(1)]
	// RVA: 0x47569F0 Offset: 0x47569F0 VA: 0x47569F0
	public bool CheckSelectedModeCreditForbidGamePunish(List<MapModeData> selectMapModes, uint groupMode = 0) { }

	[IDTag(0)]
	// RVA: 0x4756BB8 Offset: 0x4756BB8 VA: 0x4756BB8
	public bool CheckSelectedModeCreditForbidGamePunish(MapModeData selectMapMode, uint groupMode = 0, bool needShowPunishWindow = true) { }

	// RVA: 0x4756D48 Offset: 0x4756D48 VA: 0x4756D48
	public bool CheckCreditBanRoom() { }

	// RVA: 0x4756E18 Offset: 0x4756E18 VA: 0x4756E18
	public bool CheckCreditBanCupMatch() { }

	// RVA: 0x4756EE8 Offset: 0x4756EE8 VA: 0x4756EE8
	public bool CheckCreditBanChampionship() { }

	// RVA: 0x4756FB8 Offset: 0x4756FB8 VA: 0x4756FB8
	public bool CheckRecruitModeCreditForbidGamePunish(ForbidMode selectMode, GroupInfo groupInfo) { }

	// RVA: 0x47573C8 Offset: 0x47573C8 VA: 0x47573C8
	public bool CheckRoomRecruitModeCreditForbidGamePunish(ForbidMode selectMode) { }

	[IDTag(2)]
	// RVA: 0x475742C Offset: 0x475742C VA: 0x475742C
	private bool CheckSelectedModeCreditForbidGamePunish(ForbidMode selectMode) { }

	[IDTag(3)]
	// RVA: 0x4757500 Offset: 0x4757500 VA: 0x4757500
	public bool CheckSelectedModeCreditForbidGamePunish(GroupInfo groupInfo) { }

	// RVA: 0x47576D0 Offset: 0x47576D0 VA: 0x47576D0
	public bool CheckSelectedModeGroupCreditForbidGamePunish(GroupInfo groupInfo, MapModeData selectMapMode) { }

	// RVA: 0x47578D4 Offset: 0x47578D4 VA: 0x47578D4
	public bool CheckSelectedTeamModeCreditForbidGamePunish(MapModeData selectedMapData, MHDHIJFMCHE groupMode, GroupInfo groupInfo, bool needShowPunishWindow = true) { }

	// RVA: 0x47570C4 Offset: 0x47570C4 VA: 0x47570C4
	private List<string> GetSelectedModeCreditPunishTeamMembers(GroupInfo groupInfo, ForbidMode selectMode, out uint punishBaseScore) { }

	// RVA: 0x4757AE8 Offset: 0x4757AE8 VA: 0x4757AE8
	private bool CheckSelectedModeTeamMemberCreditForbidGamePunish(List<CreditPunishInfo> creditPunishInfo, ForbidMode selectMode, out uint punish_score) { }

	// RVA: 0x4757E60 Offset: 0x4757E60 VA: 0x4757E60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11388
{

	// Fields
	public static readonly CreditPunishManager.<>c <>9; // 0x0
	public static Comparison<CreditPunishDesc> <>9__17_0; // 0x8
	public static Action <>9__23_0; // 0x10
	public static Predicate<CreditPunishDesc> <>9__25_0; // 0x18
	public static Comparison<CreditPunishInfo> <>9__44_0; // 0x20

	// Methods

	// RVA: 0x4757F5C Offset: 0x4757F5C VA: 0x4757F5C
	private static void .cctor() { }

	// RVA: 0x4757FC0 Offset: 0x4757FC0 VA: 0x4757FC0
	public void .ctor() { }

	// RVA: 0x4757FC8 Offset: 0x4757FC8 VA: 0x4757FC8
	internal int <InitCreditPunishDesc>b__17_0(CreditPunishDesc l, CreditPunishDesc r) { }

	// RVA: 0x4757FF0 Offset: 0x4757FF0 VA: 0x4757FF0
	internal void <ShowPunishWindow>b__23_0() { }

	// RVA: 0x4758104 Offset: 0x4758104 VA: 0x4758104
	internal bool <ShowBanRoomWindow>b__25_0(CreditPunishDesc value) { }

	// RVA: 0x4758124 Offset: 0x4758124 VA: 0x4758124
	internal int <CheckSelectedModeTeamMemberCreditForbidGamePunish>b__44_0(CreditPunishInfo l, CreditPunishInfo r) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 11389
{

	// Fields
	public UINavigationUtil.UINavigationFrom navigationFrom; // 0x10

	// Methods

	// RVA: 0x4755CA0 Offset: 0x4755CA0 VA: 0x4755CA0
	public void .ctor() { }

	// RVA: 0x475814C Offset: 0x475814C VA: 0x475814C
	internal void <ShowBanCupAndChampionshipWindow>b__0() { }
}
