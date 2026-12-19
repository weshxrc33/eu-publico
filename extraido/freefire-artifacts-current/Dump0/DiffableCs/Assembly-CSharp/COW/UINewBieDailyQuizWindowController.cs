// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewBieDailyQuizWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22805
{

	// Fields
	private UINewBieDailyQuizWindowView m_View; // 0xF0
	private UIStandardItemMiniController m_ResultRewardItemController; // 0xF8
	private RookieAnswer m_CurrentQuizData; // 0x100
	private readonly List<NewBieDailyQuizChoiceData> m_ChoiceDataList; // 0x108
	private int m_CurrentAnswer; // 0x110
	private bool m_IsCorrect; // 0x114
	private UIModelChat m_ModelChat; // 0x118

	// Methods

	// RVA: 0x3C6B4D4 Offset: 0x3C6B4D4 VA: 0x3C6B4D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C6B588 Offset: 0x3C6B588 VA: 0x3C6B588 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C6BAB4 Offset: 0x3C6BAB4 VA: 0x3C6BAB4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3C6C000 Offset: 0x3C6C000 VA: 0x3C6C000 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C6BCD8 Offset: 0x3C6BCD8 VA: 0x3C6BCD8
	private void InitDailyQuiz() { }

	// RVA: 0x3C6CED8 Offset: 0x3C6CED8 VA: 0x3C6CED8 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C6CF64 Offset: 0x3C6CF64 VA: 0x3C6CF64 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C6D194 Offset: 0x3C6D194 VA: 0x3C6D194
	private void OnCloseBtnClick() { }

	// RVA: 0x3C6D1F8 Offset: 0x3C6D1F8 VA: 0x3C6D1F8
	private void OnAnswerBtnClick() { }

	// RVA: 0x3C6D57C Offset: 0x3C6D57C VA: 0x3C6D57C
	private void MarkDailyQuizAnswered() { }

	// RVA: 0x3C6D6A0 Offset: 0x3C6D6A0 VA: 0x3C6D6A0
	private void OnChoiceBtnClick(int index) { }

	// RVA: 0x3C6D0B4 Offset: 0x3C6D0B4 VA: 0x3C6D0B4
	private void ShowResult(bool isCorrect) { }

	// RVA: 0x3C6D900 Offset: 0x3C6D900 VA: 0x3C6D900
	private void SetResultBgCDN(UINetworkTexture networkTexture, AdType adType) { }

	// RVA: 0x3C6DB2C Offset: 0x3C6DB2C VA: 0x3C6DB2C
	private void OnOkBtnClick() { }

	// RVA: 0x3C6BB28 Offset: 0x3C6BB28 VA: 0x3C6BB28
	private void InitRewardItems() { }

	// RVA: 0x3C6C3B8 Offset: 0x3C6C3B8 VA: 0x3C6C3B8
	private void BuildChoiceData() { }

	// RVA: 0x3C6C814 Offset: 0x3C6C814 VA: 0x3C6C814
	private void RefreshChoiceView() { }

	// RVA: 0x3C6D724 Offset: 0x3C6D724 VA: 0x3C6D724
	private void RefreshChoiceSelectState() { }

	// RVA: 0x3C6DBD8 Offset: 0x3C6DBD8 VA: 0x3C6DBD8
	private void RefreshSingleChoiceState(GameObject gameObject, bool isSelected) { }

	// RVA: 0x3C6C9E4 Offset: 0x3C6C9E4 VA: 0x3C6C9E4
	private void RefreshResultView(bool isCorrect) { }

	// RVA: 0x3C6D7FC Offset: 0x3C6D7FC VA: 0x3C6D7FC
	private void SetResultFallbackBgVisible(bool isVisible) { }

	// RVA: 0x3C6C064 Offset: 0x3C6C064 VA: 0x3C6C064
	private void SetChoiceButtonActive(bool isActive) { }

	// RVA: 0x3C6C164 Offset: 0x3C6C164 VA: 0x3C6C164
	private void SetRewardData(UIStandardItemMiniController rewardController, BaseItemInfo rewardItem) { }

	// RVA: 0x3C6DCD0 Offset: 0x3C6DCD0 VA: 0x3C6DCD0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C6DD68 Offset: 0x3C6DD68 VA: 0x3C6DD68
	private void <OnUIInit>b__8_0() { }

	[CompilerGenerated]
	// RVA: 0x3C6DDD0 Offset: 0x3C6DDD0 VA: 0x3C6DDD0
	private void <OnUIInit>b__8_1() { }

	[CompilerGenerated]
	// RVA: 0x3C6DE3C Offset: 0x3C6DE3C VA: 0x3C6DE3C
	private void <OnUIInit>b__8_2() { }

	[CompilerGenerated]
	// RVA: 0x3C6DEA8 Offset: 0x3C6DEA8 VA: 0x3C6DEA8
	private void <OnUIInit>b__8_3() { }

	[CompilerGenerated]
	// RVA: 0x3C6DF14 Offset: 0x3C6DF14 VA: 0x3C6DF14
	private void <SetResultBgCDN>b__19_0() { }

	// RVA: 0x3C6DF1C Offset: 0x3C6DF1C VA: 0x3C6DF1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C6DF24 Offset: 0x3C6DF24 VA: 0x3C6DF24
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3C6DF2C Offset: 0x3C6DF2C VA: 0x3C6DF2C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
