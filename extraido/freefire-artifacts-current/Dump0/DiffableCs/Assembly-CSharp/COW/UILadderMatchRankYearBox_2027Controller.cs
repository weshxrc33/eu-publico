// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchRankYearBox_2027Controller : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17314
{

	// Fields
	private const uint RequiredMinutesUpdateTip = 1;
	private const uint WeightUpdateTip = 2;
	private const uint RewardOverviewUpdateTip = 3;
	private const uint RewardPoolUpdateTip = 4;
	private const int GuideDepth = 100;
	private const int RefreshHour = 4;
	private const string EntranceAnimClipName = "UIFX_UILadderMatchRankYearBox_2027_Ani";
	private const string RequiredMinutesChangedAnimClipName = "UIFX_UILadderMatchRankYearBox_2027_Ani_02";
	private const string BubbleAndRequiredMinutesChangedAnimClipName = "UIFX_UILadderMatchRankYearBox_2027_Ani_03";
	private const string RequiredMinutesSeenKeyFmt = "RankYearRequiredMinutes_{0}";
	private const string UpdateTipShownKeyFmt = "RankYearUpdateTipShown_{0}_{1}_{2}_{3}_{4}";
	private bool m_ShowBeforeScreenshot; // 0xAA
	private UILadderMatchRankYearBox_2027View m_View; // 0xB0
	private UIModelRankYearReward m_ModelRankYearReward; // 0xB8
	private uint m_UpdateTipDelayCall; // 0xC0
	private UICountDownLabel m_WeeklyCountDownLabel; // 0xC8
	private UICountDownLabel m_MonthlyCountDownLabel; // 0xD0
	private ulong m_WeeklyRefreshTimeStamp; // 0xD8
	private bool m_WaitingForEntranceData; // 0xE0
	private GameObject m_RequiredMinutesChangedVfx01; // 0xE8
	private GameObject m_RequiredMinutesChangedVfx02; // 0xF0

	// Methods

	// RVA: 0x21CBAEC Offset: 0x21CBAEC VA: 0x21CBAEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x21CBBA0 Offset: 0x21CBBA0 VA: 0x21CBBA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21CC338 Offset: 0x21CC338 VA: 0x21CC338 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x21CC558 Offset: 0x21CC558 VA: 0x21CC558 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21CC82C Offset: 0x21CC82C VA: 0x21CC82C
	private void OnEnable() { }

	// RVA: 0x21CC96C Offset: 0x21CC96C VA: 0x21CC96C
	private void OnDisable() { }

	// RVA: 0x21CC8D8 Offset: 0x21CC8D8 VA: 0x21CC8D8
	private void PlayEntranceAnimation(string clipName) { }

	// RVA: 0x21CC3A4 Offset: 0x21CC3A4 VA: 0x21CC3A4
	private bool TryPlayEntranceAnimationWithData() { }

	// RVA: 0x21CCD60 Offset: 0x21CCD60 VA: 0x21CCD60
	private bool PrepareRequiredMinutesChangedEffect(RankYearChestConfigDesc chestConfig) { }

	// RVA: 0x21CD564 Offset: 0x21CD564 VA: 0x21CD564
	private static void StripCloneSuffix(GameObject go) { }

	// RVA: 0x21CD68C Offset: 0x21CD68C VA: 0x21CD68C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x21CD728 Offset: 0x21CD728 VA: 0x21CD728 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x21CD7A8 Offset: 0x21CD7A8 VA: 0x21CD7A8
	public void RefreshViewData() { }

	// RVA: 0x21CB2F8 Offset: 0x21CB2F8 VA: 0x21CB2F8
	public bool TryShowGuide() { }

	// RVA: 0x21CE51C Offset: 0x21CE51C VA: 0x21CE51C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21CE634 Offset: 0x21CE634 VA: 0x21CE634 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21CC080 Offset: 0x21CC080 VA: 0x21CC080
	private UICountDownLabel GetOrAddCountDownLabel(UILabel label) { }

	// RVA: 0x21CE6C0 Offset: 0x21CE6C0 VA: 0x21CE6C0
	private void RefreshWeeklyProgress() { }

	// RVA: 0x21CE7C4 Offset: 0x21CE7C4 VA: 0x21CE7C4
	private void OnRefreshCountDownFinished() { }

	// RVA: 0x21CC1C4 Offset: 0x21CC1C4 VA: 0x21CC1C4
	private void RefreshChestRewardCdn() { }

	// RVA: 0x21CCA68 Offset: 0x21CCA68 VA: 0x21CCA68
	private bool TryShowUpdateTip(RankYearChestConfigDesc chestConfig) { }

	// RVA: 0x21CD198 Offset: 0x21CD198 VA: 0x21CD198
	private static bool IsUpdateTipActive(RankYearChestConfigDesc chestConfig) { }

	// RVA: 0x21CD270 Offset: 0x21CD270 VA: 0x21CD270
	private string GetUpdateTipShownKey(RankYearChestConfigDesc chestConfig, uint tip) { }

	// RVA: 0x21CC74C Offset: 0x21CC74C VA: 0x21CC74C
	private void HideUpdateTip() { }

	// RVA: 0x21CE834 Offset: 0x21CE834 VA: 0x21CE834
	private void OnBtnHelpClick() { }

	// RVA: 0x21CEC38 Offset: 0x21CEC38 VA: 0x21CEC38
	private void OnBtnOpenClick() { }

	// RVA: 0x21CECA0 Offset: 0x21CECA0 VA: 0x21CECA0
	private void OnBtnPreviewClick() { }

	// RVA: 0x21CED60 Offset: 0x21CED60 VA: 0x21CED60
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21CEDE8 Offset: 0x21CEDE8 VA: 0x21CEDE8
	private void <TryShowUpdateTip>b__41_0() { }

	// RVA: 0x21CEE34 Offset: 0x21CEE34 VA: 0x21CEE34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21CEE3C Offset: 0x21CEE3C VA: 0x21CEE3C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x21CEE44 Offset: 0x21CEE44 VA: 0x21CEE44
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x21CEE4C Offset: 0x21CEE4C VA: 0x21CEE4C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x21CEE54 Offset: 0x21CEE54 VA: 0x21CEE54
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
