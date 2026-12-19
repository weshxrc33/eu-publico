// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakTournamentTaskRewardController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17255
{

	// Fields
	private UICSPeakTournamentTaskRewardView m_View; // 0xB0
	private List<UICSPeakTournamentTaskRewardItemController> m_RewardItemControllers; // 0xB8
	private UICSPeakTournamentTaskRewardItemController m_LastRewardItemCtrl; // 0xC0
	private UIModelCollection m_ModelCollection; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private UIModelPrime m_ModelPrime; // 0xD8
	private uint m_CurrentShowAwardID; // 0xE0
	private bool m_AvatarFrameSelectWndOpen; // 0xE4
	private UICSRankStarIconController m_CSRankStarIconCtrl; // 0xE8
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xF0

	// Methods

	// RVA: 0x2187A00 Offset: 0x2187A00 VA: 0x2187A00
	public static ResourceID GetResourceID() { }

	// RVA: 0x2187AB4 Offset: 0x2187AB4 VA: 0x2187AB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2188B84 Offset: 0x2188B84 VA: 0x2188B84 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2188BE8 Offset: 0x2188BE8 VA: 0x2188BE8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x2188C98 Offset: 0x2188C98 VA: 0x2188C98
	private void RefreshUIData() { }

	// RVA: 0x2189570 Offset: 0x2189570 VA: 0x2189570
	private void OnGotoRankSystemBtnClick() { }

	// RVA: 0x2189724 Offset: 0x2189724 VA: 0x2189724
	private void OnDisplayBtnClick() { }

	// RVA: 0x21899F4 Offset: 0x21899F4 VA: 0x21899F4
	private void OnGoMatchBtnClick() { }

	// RVA: 0x2188D0C Offset: 0x2188D0C VA: 0x2188D0C
	public void SetRewardUIData(bool defaultSelect = false) { }

	// RVA: 0x218A99C Offset: 0x218A99C VA: 0x218A99C
	private void OnAvatarFrameSelectWndClose() { }

	// RVA: 0x2187F30 Offset: 0x2187F30 VA: 0x2187F30
	private void RefreshAvatarFrameDisplayBtn() { }

	// RVA: 0x2188214 Offset: 0x2188214 VA: 0x2188214
	private void InitBottomGoMatchBtn() { }

	// RVA: 0x218AC1C Offset: 0x218AC1C VA: 0x218AC1C
	private void ResetWinPassSelectedState(BaseItemInfo info) { }

	// RVA: 0x218AED0 Offset: 0x218AED0 VA: 0x218AED0
	public void ShowPrevSelectedItemPreview() { }

	// RVA: 0x218B1B0 Offset: 0x218B1B0 VA: 0x218B1B0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x218B2D8 Offset: 0x218B2D8 VA: 0x218B2D8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x218B394 Offset: 0x218B394 VA: 0x218B394
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x218B44C Offset: 0x218B44C VA: 0x218B44C
	private void <InitBottomGoMatchBtn>b__21_2() { }

	[CompilerGenerated]
	// RVA: 0x218B494 Offset: 0x218B494 VA: 0x218B494
	private void <InitBottomGoMatchBtn>b__21_3() { }

	[CompilerGenerated]
	// RVA: 0x218B4DC Offset: 0x218B4DC VA: 0x218B4DC
	private void <InitBottomGoMatchBtn>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x218B4E0 Offset: 0x218B4E0 VA: 0x218B4E0
	private void <InitBottomGoMatchBtn>b__21_1() { }

	// RVA: 0x218B4E4 Offset: 0x218B4E4 VA: 0x218B4E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x218B4EC Offset: 0x218B4EC VA: 0x218B4EC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x218B4F4 Offset: 0x218B4F4 VA: 0x218B4F4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
