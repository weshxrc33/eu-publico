// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRankingTipsBaseController : UIBaseController // TypeDefIndex: 23215
{

	// Fields
	private UIStandardItemMiniController m_RewardCtrl; // 0xB0
	private UIModelLadderMatch m_UIModelLadderMatch; // 0xB8
	private UIModelCSLadderMatch m_UIModelCSLadderMatch; // 0xC0
	public UIModelRankingTips m_UIModelRankingTips; // 0xC8
	private uint m_IntervalTime; // 0xD0
	private uint m_DurationTime; // 0xD4
	public uint m_IntervalTimeDelayCallId; // 0xD8
	public uint m_DurationTimeDelayCallId; // 0xDC
	public bool m_IsShow; // 0xE0
	public RankingTipsLobby TipsData; // 0xE8
	private bool m_CurrentShowGameMode; // 0xF0
	private bool m_IsCanAddFrequency; // 0xF1
	public GameObject CountDownContainer; // 0xF8
	public GameObject OneLineContainer; // 0x100
	public GameObject TwoLineContainer; // 0x108
	public GameObject TwoLineWithAwardContainer; // 0x110
	public GameObject SeasonCountDownContainer; // 0x118
	public UILabel LabelUp; // 0x120
	public UILabel LabelDown; // 0x128
	public UILabel LabelDownFriend; // 0x130
	public UILabel OneLineLabel; // 0x138
	public UILabel TargetLabel; // 0x140
	public UICountDownLabel SeasonCountDownLabel; // 0x148
	public UICountDownLabel CountDownLabel; // 0x150
	public Transform AwardItemTransForm; // 0x158
	public UISprite LeftKellySprite; // 0x160
	public UISprite RightKellySprite; // 0x168
	public GameObject MainGameObject; // 0x170
	public UILabel RankTitle; // 0x178
	public UISprite CountDownIcon; // 0x180
	public GameObject CountDownBG; // 0x188
	public UILabel CountDownBaseLabel; // 0x190
	public GameObject LeftKellyGameObject; // 0x198
	public GameObject RightKellyGameObject; // 0x1A0
	public UISprite TwoLineBg; // 0x1A8
	public UILabel TwoLineRankTitle; // 0x1B0
	public GameObject TwoLineMissionUpdatedContainer; // 0x1B8
	public UILabel LabelDownMissionUpdated; // 0x1C0
	public UILabel LabelUpMissionUpdated; // 0x1C8
	public UITable TwoLineTable; // 0x1D0
	public UIButton TwoLineGoToBtn; // 0x1D8
	public GameObject TwoLineGoToBtnContainer; // 0x1E0
	public GameObject ActivityNoticeContainer; // 0x1E8
	public Animation ActivityNoticeAnim; // 0x1F0
	public UILabel ActivityNoticeLabel; // 0x1F8
	public UISprite TwoLineWithAwardBG; // 0x200
	private const uint BLACK_COLOR = 437918463;
	private const uint WITHE_COLOR = 525353984;
	private const int LABEL_MARGIN = 40;
	private const int GOTO_BTN_HEIGHT = 34;
	protected Vector3 m_MainGameObjectLocalPosition; // 0x208

	// Methods

	// RVA: 0x3E9B2B4 Offset: 0x3E9B2B4 VA: 0x3E9B2B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E9B490 Offset: 0x3E9B490 VA: 0x3E9B490
	public void TriggerForceDisplayActivityTipsDebug() { }

	// RVA: 0x3E9B55C Offset: 0x3E9B55C VA: 0x3E9B55C Slot: 56
	protected virtual void OnForceDisplayActivityTipsDebug() { }

	// RVA: 0x3E9D3F0 Offset: 0x3E9D3F0 VA: 0x3E9D3F0
	private void HideStateAndClearForceDisplayDebug() { }

	// RVA: 0x3E9D534 Offset: 0x3E9D534 VA: 0x3E9D534 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3E9B7A0 Offset: 0x3E9B7A0 VA: 0x3E9B7A0
	public void SetUIData() { }

	// RVA: 0x3E9D69C Offset: 0x3E9D69C VA: 0x3E9D69C
	private void ChangeLabelSymBol(UILabel label, string SpriteName) { }

	// RVA: 0x3E9D7C8 Offset: 0x3E9D7C8 VA: 0x3E9D7C8
	private void ChangeLabelSymBolByResource(UILabel label, ResourceID resId) { }

	// RVA: 0x3E9DB34 Offset: 0x3E9DB34 VA: 0x3E9DB34
	private void CreatRewardItem(BaseItemInfo item) { }

	// RVA: 0x3E9E370 Offset: 0x3E9E370 VA: 0x3E9E370
	private void SetupActivityTaskUI() { }

	// RVA: 0x3E9E170 Offset: 0x3E9E170 VA: 0x3E9E170
	private void AdjustTwoLineWithAwardBG() { }

	// RVA: 0x3E9DDB8 Offset: 0x3E9DDB8 VA: 0x3E9DDB8
	private void RefreshTime(uint type) { }

	// RVA: 0x3E9D9EC Offset: 0x3E9D9EC VA: 0x3E9D9EC
	private void BGFit(bool isRank = true) { }

	// RVA: 0x3E9EAB0 Offset: 0x3E9EAB0 VA: 0x3E9EAB0
	private void OnTwoLineGotoBtnClick() { }

	// RVA: 0x3E9EE6C Offset: 0x3E9EE6C VA: 0x3E9EE6C
	private void ShowStateAndSetDelayCall() { }

	// RVA: 0x3E9F1B0 Offset: 0x3E9F1B0 VA: 0x3E9F1B0
	private void HideStateAndSetDelayCall() { }

	// RVA: 0x3E9F314 Offset: 0x3E9F314 VA: 0x3E9F314
	public void HideAndResetDisplayState(bool preserveIntervalDelayCall = false) { }

	// RVA: 0x3E9F4CC Offset: 0x3E9F4CC VA: 0x3E9F4CC Slot: 57
	protected virtual void RequestRestoreGameAssistantBubble() { }

	// RVA: 0x3E9F528 Offset: 0x3E9F528 VA: 0x3E9F528
	public void RefreshDelayCal() { }

	// RVA: 0x3E9F620 Offset: 0x3E9F620 VA: 0x3E9F620 Slot: 58
	protected virtual void PlayMainAnimation() { }

	// RVA: 0x3E9F67C Offset: 0x3E9F67C VA: 0x3E9F67C Slot: 59
	protected virtual void SkipActivityNoticeAnimation() { }

	// RVA: 0x3E9F6D8 Offset: 0x3E9F6D8 VA: 0x3E9F6D8
	public void OnMainGameobjectHidden() { }

	// RVA: 0x3E9F10C Offset: 0x3E9F10C VA: 0x3E9F10C
	public void CheckNeedAddFrequency() { }

	// RVA: 0x3E9E874 Offset: 0x3E9E874 VA: 0x3E9E874
	private void SetLog(bool isBr, uint TipsId) { }

	// RVA: 0x3E9F74C Offset: 0x3E9F74C VA: 0x3E9F74C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E9F848 Offset: 0x3E9F848 VA: 0x3E9F848
	private void OnSelectGameMode(MapModeData ctx) { }

	// RVA: 0x3E9F8E4 Offset: 0x3E9F8E4 VA: 0x3E9F8E4
	public void .ctor() { }

	// RVA: 0x3E9F9A0 Offset: 0x3E9F9A0 VA: 0x3E9F9A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E9F9A8 Offset: 0x3E9F9A8 VA: 0x3E9F9A8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3E9F9B0 Offset: 0x3E9F9B0 VA: 0x3E9F9B0
	public void <>iFixBaseProxy_OnUIOpen() { }
}
