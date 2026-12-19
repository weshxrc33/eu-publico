// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILadderMatchSeasonChangeController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17321
{

	// Fields
	private LadderMatchSeasonChangePopupView m_View; // 0xF0
	private UIModelLadderMatch m_LadderModel; // 0xF8
	private UILadderMatchSeasonChangeController.SeasonRewardEasyList m_SeasonRewardEasyList; // 0x100
	private UILadderMatchSeasonChangeController.ExchangeRewardEasyList m_ExchangeRewardEasyList; // 0x108
	private UIFrontEndPreviewItemDescBaseController m_UIFrontEndPreviewItemDescBaseController; // 0x110
	private int btn_click_count; // 0x118
	private bool m_WaitForEnd; // 0x11C
	private const float NEEDWAITTIME = 0.5;
	private float m_WaitForEndTime; // 0x120
	private float m_ClickWaitTime; // 0x124
	private bool m_CanClick; // 0x128
	private RankingInfo lastSeasonInfo; // 0x130
	private uint m_DelayCallTid; // 0x138
	private const float DELAYTIME = 0.25;

	// Methods

	// RVA: 0x21D20A0 Offset: 0x21D20A0 VA: 0x21D20A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x21D214C Offset: 0x21D214C VA: 0x21D214C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x21D2244 Offset: 0x21D2244 VA: 0x21D2244 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21D2BB8 Offset: 0x21D2BB8 VA: 0x21D2BB8
	private void Update() { }

	// RVA: 0x21D2D5C Offset: 0x21D2D5C VA: 0x21D2D5C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x21D2DE8 Offset: 0x21D2DE8 VA: 0x21D2DE8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x21D2EB4 Offset: 0x21D2EB4 VA: 0x21D2EB4
	private void ShowBigAward() { }

	// RVA: 0x21D29E4 Offset: 0x21D29E4 VA: 0x21D29E4
	private void ShowNewSeasonInfo() { }

	// RVA: 0x21D3158 Offset: 0x21D3158 VA: 0x21D3158
	private void ShowRankSeasonTime(RankingSeasonInfo info) { }

	// RVA: 0x21D328C Offset: 0x21D328C VA: 0x21D328C
	private void ShowSeasonRank(uint rank, uint peakRankPos, string label_show, bool currentSeason) { }

	// RVA: 0x21D3B10 Offset: 0x21D3B10 VA: 0x21D3B10
	private void OnContinueBtnClick() { }

	// RVA: 0x21D3D48 Offset: 0x21D3D48 VA: 0x21D3D48 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21D3DEC Offset: 0x21D3DEC VA: 0x21D3DEC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21D3E78 Offset: 0x21D3E78 VA: 0x21D3E78
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x21D3E94 Offset: 0x21D3E94 VA: 0x21D3E94
	private void <OnContinueBtnClick>b__26_0() { }

	// RVA: 0x21D3F60 Offset: 0x21D3F60 VA: 0x21D3F60
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x21D3F68 Offset: 0x21D3F68 VA: 0x21D3F68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x21D3F70 Offset: 0x21D3F70 VA: 0x21D3F70
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x21D3F78 Offset: 0x21D3F78 VA: 0x21D3F78
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SeasonRewardEasyList : IEasyList // TypeDefIndex: 17319
{

	// Fields
	private UIBaseController seasonchangeCtrl; // 0x10

	// Methods

	// RVA: 0x21D297C Offset: 0x21D297C VA: 0x21D297C
	public void .ctor(UIBaseController seasonchangeController) { }

	// RVA: 0x21D3F80 Offset: 0x21D3F80 VA: 0x21D3F80 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x21D3FF0 Offset: 0x21D3FF0 VA: 0x21D3FF0 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExchangeRewardEasyList : IEasyList // TypeDefIndex: 17320
{

	// Fields
	private UIBaseController seasonchangeCtrl; // 0x10

	// Methods

	// RVA: 0x21D29B0 Offset: 0x21D29B0 VA: 0x21D29B0
	public void .ctor(UIBaseController seasonchangeController) { }

	// RVA: 0x21D4158 Offset: 0x21D4158 VA: 0x21D4158 Slot: 5
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x21D41C8 Offset: 0x21D41C8 VA: 0x21D41C8 Slot: 4
	public UIEasyListItemController OpenItemController(Transform parent) { }
}
