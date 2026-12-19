// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18272
{

	// Fields
	private UIPrimeView m_View; // 0x128
	private UIPrimeStandardDrawerTabController m_DrawerTabCtrl; // 0x130
	private UIPrimeController.PrimeTab m_CurrentPrimeTab; // 0x138
	private List<StandardTabItemViewData> m_MainTabDataList; // 0x140
	private UIPrimeMainPageController m_PrimeMainPageController; // 0x148
	private UIPrimePrivilegeController m_PrimePrivilegeController; // 0x150
	private UIPrimeLeaderBoardController m_PrimeLeaderBoardController; // 0x158
	private UIPrimeFestivalController m_PrimeFestivalController; // 0x160
	private UIPrimeDoublePointsActivityController m_PrimeDoublePointsActivityController; // 0x168
	private UIPrimePiggyBankController m_PiggyBankController; // 0x170
	private UIPrimePiggyBankSavingsController m_PiggyBankSavingsController; // 0x178
	private UIPrimeSettingPopUpController m_PrimeSettingCtrl; // 0x180
	private UIModelPrime m_ModelPrime; // 0x188
	private bool m_HasAddSettingBtn; // 0x190
	private AutoPopup m_AutoPopup; // 0x198
	private int m_PiggyBankMainTabIndex; // 0x1A0
	private const int PIGGYBANK_SUB_LAST_INDEX = 0;
	private const int PIGGYBANK_SUB_CUR_INDEX = 1;
	private bool m_WaitingPiggyBankInfoForTab; // 0x1A4

	// Methods

	// RVA: 0x26DB1B8 Offset: 0x26DB1B8 VA: 0x26DB1B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x26DB264 Offset: 0x26DB264 VA: 0x26DB264 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26DB6FC Offset: 0x26DB6FC VA: 0x26DB6FC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26DB790 Offset: 0x26DB790 VA: 0x26DB790
	private void Update() { }

	// RVA: 0x26DB7F8 Offset: 0x26DB7F8 VA: 0x26DB7F8 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x26DB99C Offset: 0x26DB99C VA: 0x26DB99C
	private void AddSettingBtn() { }

	// RVA: 0x26DBC34 Offset: 0x26DBC34 VA: 0x26DBC34
	public void CreateTab(bool includePiggyBank = true) { }

	// RVA: 0x26DBB18 Offset: 0x26DBB18 VA: 0x26DBB18
	private void RecreateTabs(bool includePiggyBank) { }

	// RVA: 0x26DD2F0 Offset: 0x26DD2F0 VA: 0x26DD2F0
	private void OnPiggyBankInfoReady() { }

	// RVA: 0x26DCC04 Offset: 0x26DCC04 VA: 0x26DCC04
	private void AddMainTab(StandardTabItemViewData data) { }

	// RVA: 0x26DCD68 Offset: 0x26DCD68 VA: 0x26DCD68
	private void CreatePiggyBankTab() { }

	// RVA: 0x26DD494 Offset: 0x26DD494 VA: 0x26DD494
	private void OnClickPrimeMainPage() { }

	// RVA: 0x26DD6A4 Offset: 0x26DD6A4 VA: 0x26DD6A4
	private void OnClickPrimePrivilege() { }

	// RVA: 0x26DD95C Offset: 0x26DD95C VA: 0x26DD95C
	private void OnClickPrimeLeaderBoard() { }

	// RVA: 0x26DDB6C Offset: 0x26DDB6C VA: 0x26DDB6C
	private void OnClickPrimeFestival() { }

	// RVA: 0x26DDE30 Offset: 0x26DDE30 VA: 0x26DDE30
	private void OnClickPrimeDoubleActivity() { }

	// RVA: 0x26DE0F4 Offset: 0x26DE0F4 VA: 0x26DE0F4
	private void OnClickPiggyBankMainTab() { }

	// RVA: 0x26DE3EC Offset: 0x26DE3EC VA: 0x26DE3EC
	private void OnClickPiggyBank() { }

	// RVA: 0x26DE258 Offset: 0x26DE258 VA: 0x26DE258
	private void ShowPiggyBankCurMonth() { }

	// RVA: 0x26DE550 Offset: 0x26DE550 VA: 0x26DE550
	private void OnClickPiggyBankLast() { }

	// RVA: 0x26DC2E0 Offset: 0x26DC2E0 VA: 0x26DC2E0
	private void RefreshDisplayContent() { }

	// RVA: 0x26DE7A4 Offset: 0x26DE7A4 VA: 0x26DE7A4
	public void GotoSpecificTab(uint tab = 0, uint privilegeId = 0, uint level = 0, uint expand = 0) { }

	// RVA: 0x26DEABC Offset: 0x26DEABC VA: 0x26DEABC
	public void BeforeLeaderBoardScreenshot() { }

	// RVA: 0x26DEB44 Offset: 0x26DEB44 VA: 0x26DEB44
	public void AfterLeaderBoardScreenshot() { }

	// RVA: 0x26DB660 Offset: 0x26DB660 VA: 0x26DB660
	private void CheckAndUpdateCached() { }

	// RVA: 0x26DEBCC Offset: 0x26DEBCC VA: 0x26DEBCC Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x26DEDCC Offset: 0x26DEDCC VA: 0x26DEDCC Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26DEFCC Offset: 0x26DEFCC VA: 0x26DEFCC Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26DF058 Offset: 0x26DF058 VA: 0x26DF058
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x26DF114 Offset: 0x26DF114 VA: 0x26DF114
	private void <AddSettingBtn>b__25_0() { }

	// RVA: 0x26DF31C Offset: 0x26DF31C VA: 0x26DF31C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26DF324 Offset: 0x26DF324 VA: 0x26DF324
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x26DF32C Offset: 0x26DF32C VA: 0x26DF32C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x26DF334 Offset: 0x26DF334 VA: 0x26DF334
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PrimeTab // TypeDefIndex: 18270
{

	// Fields
	public int value__; // 0x0
	public const UIPrimeController.PrimeTab None = 0;
	public const UIPrimeController.PrimeTab MainPage = 1;
	public const UIPrimeController.PrimeTab Privilege = 2;
	public const UIPrimeController.PrimeTab LeaderBoard = 3;
	public const UIPrimeController.PrimeTab Festival = 4;
	public const UIPrimeController.PrimeTab DoublePointsActivity = 5;
	public const UIPrimeController.PrimeTab PiggyBank = 6;
	public const UIPrimeController.PrimeTab PiggyBankLast = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 18271
{

	// Fields
	public UIPrimeController.PrimeTab target; // 0x10

	// Methods

	// RVA: 0x26DEAB4 Offset: 0x26DEAB4 VA: 0x26DEAB4
	public void .ctor() { }

	// RVA: 0x26DF33C Offset: 0x26DF33C VA: 0x26DF33C
	internal bool <GotoSpecificTab>b__0(StandardTabItemViewData item) { }
}
