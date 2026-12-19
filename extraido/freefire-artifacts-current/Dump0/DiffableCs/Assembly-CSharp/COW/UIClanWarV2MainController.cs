// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarV2MainController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20132
{

	// Fields
	private const uint WEB_VIEW_CONFIG_SUBTYPE = 1;
	private const string WEBTUTORIAL_CLANWAR = "WEBTUTORIAL_CLANWAR_{0}";
	private const string BR_CURRENT_ROUND_LABEL = "BR {0}";
	private const string CS_CURRENT_ROUND_LABEL = "CS {0}";
	private const string LW_CURRENT_ROUND_LABEL = "LW {0}";
	private const string SEASON_LABEL = "S{0}";
	private UIClanWarV2MainView m_View; // 0xB0
	private UIClanWarV2InfoController m_InfoCtrl; // 0xB8
	private UIModelClanWarV2 m_ModelWar; // 0xC0
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0xC8
	private ClanWarV2Stage m_Stage; // 0xD0
	private uint m_NotifyID; // 0xD8
	private ELeaderBoardTitleRegionType m_SelectedRegion; // 0xDC
	private const string KEY_CLANWAR_FIRST_ENTER = "ClanWarV2_FirstEnter_";
	private const string KEY_CLANWAR_SCHEDULE = "ClanWarV2_Schedule_";

	// Methods

	// RVA: 0x2F54BCC Offset: 0x2F54BCC VA: 0x2F54BCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F54C78 Offset: 0x2F54C78 VA: 0x2F54C78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F55218 Offset: 0x2F55218 VA: 0x2F55218 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F5527C Offset: 0x2F5527C VA: 0x2F5527C
	public void RefreshView() { }

	// RVA: 0x2F55B98 Offset: 0x2F55B98 VA: 0x2F55B98
	private void RefreshCDBanner() { }

	// RVA: 0x2F55A5C Offset: 0x2F55A5C VA: 0x2F55A5C
	private void RefreshMatchStateBtn() { }

	// RVA: 0x2F562AC Offset: 0x2F562AC VA: 0x2F562AC
	private void CheckMatchStateReddot() { }

	// RVA: 0x2F55584 Offset: 0x2F55584 VA: 0x2F55584
	private void RefreshTitle() { }

	// RVA: 0x2F563AC Offset: 0x2F563AC VA: 0x2F563AC
	private void RefreshViewBySelectedRegion() { }

	// RVA: 0x2F523FC Offset: 0x2F523FC VA: 0x2F523FC
	public void OnMatchStatusBtn() { }

	// RVA: 0x2F565A0 Offset: 0x2F565A0 VA: 0x2F565A0
	private void OnShareBtnClick() { }

	// RVA: 0x2F566FC Offset: 0x2F566FC VA: 0x2F566FC
	private void ShowTipsWeb() { }

	// RVA: 0x2F55F78 Offset: 0x2F55F78 VA: 0x2F55F78
	private void RefreshScheduleToggle() { }

	// RVA: 0x2F56F48 Offset: 0x2F56F48 VA: 0x2F56F48
	public void OnScheduleToggleChange() { }

	// RVA: 0x2F56804 Offset: 0x2F56804 VA: 0x2F56804
	private void ScheduleClanWarNotifications() { }

	// RVA: 0x2F5754C Offset: 0x2F5754C VA: 0x2F5754C
	public LocalNotificationManager.NotifyInfo GetNotifyInfo() { }

	// RVA: 0x2F57924 Offset: 0x2F57924 VA: 0x2F57924 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F579E0 Offset: 0x2F579E0 VA: 0x2F579E0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F55EC0 Offset: 0x2F55EC0 VA: 0x2F55EC0
	public void RefreshLeaderBoard() { }

	// RVA: 0x2F57B48 Offset: 0x2F57B48 VA: 0x2F57B48
	private void CheckAreaInfo() { }

	// RVA: 0x2F57C14 Offset: 0x2F57C14 VA: 0x2F57C14
	private void OnRegionLeaderboardReady(int param) { }

	// RVA: 0x2F5809C Offset: 0x2F5809C VA: 0x2F5809C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2F58210 Offset: 0x2F58210 VA: 0x2F58210 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2F5511C Offset: 0x2F5511C VA: 0x2F5511C
	private void CheckAndPopWebTutorial() { }

	// RVA: 0x2F5842C Offset: 0x2F5842C VA: 0x2F5842C
	private bool GetHasShowedClanWarTutorialInPlayerPrefs() { }

	// RVA: 0x2F58374 Offset: 0x2F58374 VA: 0x2F58374
	private bool GetHasShowedClanWarTutorialInBackend() { }

	// RVA: 0x2F58574 Offset: 0x2F58574 VA: 0x2F58574
	private void SyncClanWarTutorialShownStateToBackendIfNeeded() { }

	// RVA: 0x2F58690 Offset: 0x2F58690 VA: 0x2F58690
	private void SetHasShowedClanWarTutorial() { }

	// RVA: 0x2F58874 Offset: 0x2F58874 VA: 0x2F58874
	public void .ctor() { }

	// RVA: 0x2F588FC Offset: 0x2F588FC VA: 0x2F588FC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F58904 Offset: 0x2F58904 VA: 0x2F58904
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2F5890C Offset: 0x2F5890C VA: 0x2F5890C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2F58914 Offset: 0x2F58914 VA: 0x2F58914
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20131
{

	// Fields
	public static readonly UIClanWarV2MainController.<>c <>9; // 0x0
	public static Func<string> <>9__30_0; // 0x8
	public static Func<string> <>9__30_1; // 0x10
	public static LocalNotificationManager.NotifyInfo.ReturnUrl <>9__30_2; // 0x18
	public static Func<int> <>9__30_3; // 0x20

	// Methods

	// RVA: 0x2F5891C Offset: 0x2F5891C VA: 0x2F5891C
	private static void .cctor() { }

	// RVA: 0x2F58980 Offset: 0x2F58980 VA: 0x2F58980
	public void .ctor() { }

	// RVA: 0x2F58988 Offset: 0x2F58988 VA: 0x2F58988
	internal string <GetNotifyInfo>b__30_0() { }

	// RVA: 0x2F58A24 Offset: 0x2F58A24 VA: 0x2F58A24
	internal string <GetNotifyInfo>b__30_1() { }

	// RVA: 0x2F58AC0 Offset: 0x2F58AC0 VA: 0x2F58AC0
	internal string <GetNotifyInfo>b__30_2(object[] parameters) { }

	// RVA: 0x2F58B40 Offset: 0x2F58B40 VA: 0x2F58B40
	internal int <GetNotifyInfo>b__30_3() { }
}
