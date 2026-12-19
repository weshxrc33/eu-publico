// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICSLadderMatchSeasonChangeController : UIPopupWindowController // TypeDefIndex: 17241
{

	// Fields
	private LadderMatchSeasonChangePopupView m_View; // 0xF0
	private UIModelCSLadderMatch m_LadderModel; // 0xF8
	private UICSLadderMatchSeasonChangeController.SeasonRewardEasyList m_SeasonRewardEasyList; // 0x100
	private UICSLadderMatchSeasonChangeController.ExchangeRewardEasyList m_ExchangeRewardEasyList; // 0x108
	private UIFrontEndPreviewItemDescBaseController m_UIFrontEndPreviewItemDescBaseController; // 0x110
	private int btn_click_count; // 0x118
	private bool m_WaitForEnd; // 0x11C
	private const float NEEDWAITTIME = 0.5;
	private float m_WaitForEndTime; // 0x120
	private float m_ClickWaitTime; // 0x124
	private bool m_CanClick; // 0x128
	private CSRankingInfo lastSeasonInfo; // 0x130
	private uint m_DelayCallTid; // 0x138
	private const float DELAYTIME = 0.25;

	// Methods

	// RVA: 0x215A20C Offset: 0x215A20C VA: 0x215A20C
	public static ResourceID GetResourceID() { }

	// RVA: 0x215A2B8 Offset: 0x215A2B8 VA: 0x215A2B8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x215A3B0 Offset: 0x215A3B0 VA: 0x215A3B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x215AC94 Offset: 0x215AC94 VA: 0x215AC94
	private void Update() { }

	// RVA: 0x215AE38 Offset: 0x215AE38 VA: 0x215AE38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x215AF04 Offset: 0x215AF04 VA: 0x215AF04 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x215AAAC Offset: 0x215AAAC VA: 0x215AAAC
	private void ShowNewSeasonInfo() { }

	// RVA: 0x215AF78 Offset: 0x215AF78 VA: 0x215AF78
	private void ShowSeasonRank(uint rank, uint peakRankPos, string label_show, bool currentSeason) { }

	// RVA: 0x215B718 Offset: 0x215B718 VA: 0x215B718
	private void ShowBigAward() { }

	// RVA: 0x215B9C0 Offset: 0x215B9C0 VA: 0x215B9C0
	private void ShowRankSeasonTime(int seasonID) { }

	// RVA: 0x215BB74 Offset: 0x215BB74 VA: 0x215BB74
	private void OnContinueBtnClick() { }

	// RVA: 0x215BDC8 Offset: 0x215BDC8 VA: 0x215BDC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x215BDE4 Offset: 0x215BDE4 VA: 0x215BDE4
	private void <OnContinueBtnClick>b__26_0() { }

	// RVA: 0x215BEEC Offset: 0x215BEEC VA: 0x215BEEC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x215BEF4 Offset: 0x215BEF4 VA: 0x215BEF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x215BEFC Offset: 0x215BEFC VA: 0x215BEFC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x215BF04 Offset: 0x215BF04 VA: 0x215BF04
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SeasonRewardEasyList : IEasyList // TypeDefIndex: 17239
{

	// Fields
	private UIBaseController seasonchangeCtrl; // 0x10

	// Methods

	// RVA: 0x215BF0C Offset: 0x215BF0C VA: 0x215BF0C
	public void .ctor(UIBaseController seasonchangeController) { }

	// RVA: 0x215BF40 Offset: 0x215BF40 VA: 0x215BF40 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x215BFB0 Offset: 0x215BFB0 VA: 0x215BFB0 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExchangeRewardEasyList : IEasyList // TypeDefIndex: 17240
{

	// Fields
	private UIBaseController seasonchangeCtrl; // 0x10

	// Methods

	// RVA: 0x215C118 Offset: 0x215C118 VA: 0x215C118
	public void .ctor(UIBaseController seasonchangeController) { }

	// RVA: 0x215C14C Offset: 0x215C14C VA: 0x215C14C Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x215C1BC Offset: 0x215C1BC VA: 0x215C1BC Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}
