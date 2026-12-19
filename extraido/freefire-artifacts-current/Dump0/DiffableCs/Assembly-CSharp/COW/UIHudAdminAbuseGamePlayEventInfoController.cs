// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayEventInfoController : UIBaseController // TypeDefIndex: 15733
{

	// Fields
	private const string PersistentIconTargetOrTeammate = "FF_UI_AdminAbuse_Icon02";
	private const string PersistentIconOthers = "FF_UI_AdminAbuse_Icon03";
	private const string PersistentIconAdmin = "FF_UI_AdminAbuse_Icon01";
	private const string BannerBountyLine1 = "T_55_L_ADMINABUSE_BANNER_BOUNTY1";
	private const string BannerBountyLine2 = "T_55_L_ADMINABUSE_BANNER_BOUNTY2";
	private const string BannerBountyTargetLine1 = "T_55_L_ADMINABUSE_BANNER_BOUNTY1";
	private const string BannerBountyTargetLine2 = "T_55_L_ADMINABUSE_BANNER_BOUNTY13";
	private const string BannerBountyTeammateLine1 = "T_55_L_ADMINABUSE_BANNER_BOUNTY1";
	private const string BannerBountyTeammateLine2 = "T_55_L_ADMINABUSE_BANNER_BOUNTY14";
	private const string BannerBountyKillSuccessLine2 = "T_55_L_ADMINABUSE_BANNER_BOUNTY6";
	private const string BannerBountyKillSuccessLine1 = "T_55_L_ADMINABUSE_BANNER_BOUNTY7";
	private const string BannerCommonEnemySuccessLine2 = "T_55_L_ADMINABUSE_BANNER_HUNTBOUNTY2";
	private const string BannerCommonEnemySuccessLine1 = "T_55_L_ADMINABUSE_BANNER_BOUNTY7";
	private const string BannerCommonEnemyLine1 = "T_55_L_ADMINABUSE_BANNER_HUNTBOUNTY1";
	private const string BannerCommonEnemyLine2Admin = "T_55_L_ADMINABUSE_BANNER_BOUNTY16";
	private const string BannerCommonEnemyLine2 = "T_55_L_ADMINABUSE_BANNER_BOUNTY2";
	private const string BannerSelfKillLine = "T_56_D_ADMINABUSE_TIP40";
	private UIHudAdminAbuseGamePlayEventInfoView m_View; // 0xB0
	private Animation m_EnterAnimation; // 0xB8
	private UIHudVFXAdminAbuseTrackController m_TrackCtrl; // 0xC0
	private uint m_TrackFinishDelay; // 0xC8
	private int m_EntryVersion; // 0xCC
	private bool m_PlayEntryAnimation; // 0xD0
	private COGOBFBPKKN m_EventData; // 0xD8
	private bool m_IsCountDownActive; // 0xE0
	private float m_CountDownRefreshTimer; // 0xE4

	// Methods

	// RVA: 0x1A8DA38 Offset: 0x1A8DA38 VA: 0x1A8DA38
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A8DAE4 Offset: 0x1A8DAE4 VA: 0x1A8DAE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A8DE8C Offset: 0x1A8DE8C VA: 0x1A8DE8C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1A8E034 Offset: 0x1A8E034 VA: 0x1A8E034
	private void Update() { }

	// RVA: 0x1A8E490 Offset: 0x1A8E490 VA: 0x1A8E490
	private void OnEventStart(UiHudAdminabuseEventStartContext data) { }

	// RVA: 0x1A8EBBC Offset: 0x1A8EBBC VA: 0x1A8EBBC
	private void OnEventEnd(UiHudAdminabuseEventEndContext data) { }

	// RVA: 0x1A8E880 Offset: 0x1A8E880 VA: 0x1A8E880
	private void TriggerEventStartBanner() { }

	// RVA: 0x1A8EE30 Offset: 0x1A8EE30 VA: 0x1A8EE30
	private void OnEventStartBannerFinished(COGOBFBPKKN eventData, int entryVersion, Vector3 startPos) { }

	// RVA: 0x1A8F1F0 Offset: 0x1A8F1F0 VA: 0x1A8F1F0
	private void OnTrackTimeout(int entryVersion) { }

	// RVA: 0x1A8F31C Offset: 0x1A8F31C VA: 0x1A8F31C
	private void OnTrackFinished(int entryVersion) { }

	// RVA: 0x1A8DF04 Offset: 0x1A8DF04 VA: 0x1A8DF04
	private void CancelEntry() { }

	// RVA: 0x1A8E6B4 Offset: 0x1A8E6B4 VA: 0x1A8E6B4
	private void ResetAnim() { }

	// RVA: 0x1A8DDCC Offset: 0x1A8DDCC VA: 0x1A8DDCC
	private void HideEventInfo() { }

	// RVA: 0x1A8E1A0 Offset: 0x1A8E1A0 VA: 0x1A8E1A0
	private void RefreshCountDownText() { }

	// RVA: 0x1A8E798 Offset: 0x1A8E798 VA: 0x1A8E798
	public static string GetEventIconName(COGOBFBPKKN data) { }

	// RVA: 0x1A8EC68 Offset: 0x1A8EC68 VA: 0x1A8EC68
	public static void BuildEventStartBannerInfo(COGOBFBPKKN data, out string smallTextKey, out string bigTextKey, out string iconName) { }

	// RVA: 0x1A8F3F8 Offset: 0x1A8F3F8 VA: 0x1A8F3F8
	public static bool TryBuildEventSuccessBannerInfo(UiHudAdminabuseEventEndContext data, out string smallText, out string bigText, out string iconName) { }

	// RVA: 0x1A8F6E8 Offset: 0x1A8F6E8 VA: 0x1A8F6E8
	public void .ctor() { }

	// RVA: 0x1A8F770 Offset: 0x1A8F770 VA: 0x1A8F770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A8F778 Offset: 0x1A8F778 VA: 0x1A8F778
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 15731
{

	// Fields
	public UIHudAdminAbuseGamePlayEventInfoController <>4__this; // 0x10
	public COGOBFBPKKN eventData; // 0x18
	public int entryVersion; // 0x20

	// Methods

	// RVA: 0x1A8EC60 Offset: 0x1A8EC60 VA: 0x1A8EC60
	public void .ctor() { }

	// RVA: 0x1A8F780 Offset: 0x1A8F780 VA: 0x1A8F780
	internal void <TriggerEventStartBanner>b__0(Vector3 startPos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 15732
{

	// Fields
	public UIHudAdminAbuseGamePlayEventInfoController <>4__this; // 0x10
	public int entryVersion; // 0x18

	// Methods

	// RVA: 0x1A8F1E8 Offset: 0x1A8F1E8 VA: 0x1A8F1E8
	public void .ctor() { }

	// RVA: 0x1A8F7A4 Offset: 0x1A8F7A4 VA: 0x1A8F7A4
	internal void <OnEventStartBannerFinished>b__0() { }

	// RVA: 0x1A8F7C4 Offset: 0x1A8F7C4 VA: 0x1A8F7C4
	internal void <OnEventStartBannerFinished>b__1() { }
}
