// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26SYSPeakDayWndController : UIBigEventPeakDayWndBaseController // TypeDefIndex: 15135
{

	// Fields
	private UIModelBigEvent m_ModelBigEvent; // 0x118
	private UIModelNIP26SYS m_ModelNIP26SYS; // 0x120
	private UINIP26SYSPeakDayWndView m_PeakDayWndView; // 0x128
	private BaseItemInfo m_BigPrizeItemInfo; // 0x130
	private readonly List<UINIP26SYSPeakDayItemController> m_ItemList; // 0x138
	private int m_CheckDays; // 0x140
	private uint m_GrandAwardDay; // 0x144

	// Methods

	// RVA: 0x1891954 Offset: 0x1891954 VA: 0x1891954
	public static ResourceID GetResourceID() { }

	// RVA: 0x1891A00 Offset: 0x1891A00 VA: 0x1891A00 Slot: 80
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x1891A58 Offset: 0x1891A58 VA: 0x1891A58 Slot: 81
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x1891AB0 Offset: 0x1891AB0 VA: 0x1891AB0 Slot: 86
	public override UICommonRewardWndController.WndStyleEnum GetRewandWndStyle() { }

	// RVA: 0x1891B08 Offset: 0x1891B08 VA: 0x1891B08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x189255C Offset: 0x189255C VA: 0x189255C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18926E8 Offset: 0x18926E8 VA: 0x18926E8
	private void OnClickCloseBtn() { }

	// RVA: 0x1892744 Offset: 0x1892744 VA: 0x1892744
	private void OnClickRuleBtn() { }

	// RVA: 0x1892F18 Offset: 0x1892F18 VA: 0x1892F18
	private void OnClickClaimBtn() { }

	// RVA: 0x1892F84 Offset: 0x1892F84 VA: 0x1892F84
	private void OnClickBigPrizeLookBtn() { }

	// RVA: 0x1892FFC Offset: 0x1892FFC VA: 0x1892FFC
	private void OpenItemTips(BaseItemInfo itemInfo, UIButton lookBtn) { }

	// RVA: 0x1893278 Offset: 0x1893278 VA: 0x1893278
	private void InitRewardItems() { }

	// RVA: 0x18925C0 Offset: 0x18925C0 VA: 0x18925C0
	private void ReleaseItems() { }

	// RVA: 0x1892124 Offset: 0x1892124 VA: 0x1892124
	private void InitView() { }

	// RVA: 0x1893768 Offset: 0x1893768 VA: 0x1893768
	private AwardDesc GetAwardDesc(int index) { }

	// RVA: 0x1893888 Offset: 0x1893888 VA: 0x1893888
	private void SetClaimBtnVisible(bool claimable) { }

	// RVA: 0x1893990 Offset: 0x1893990 VA: 0x1893990
	private void SetProgressText(int finishedCount) { }

	// RVA: 0x1893C10 Offset: 0x1893C10 VA: 0x1893C10
	private void RefershView() { }

	// RVA: 0x1893DE8 Offset: 0x1893DE8 VA: 0x1893DE8 Slot: 89
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1893EAC Offset: 0x1893EAC VA: 0x1893EAC Slot: 90
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1893F30 Offset: 0x1893F30 VA: 0x1893F30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1893FBC Offset: 0x1893FBC VA: 0x1893FBC
	private void <InitView>b__20_0() { }

	// RVA: 0x1894108 Offset: 0x1894108 VA: 0x1894108
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x1894110 Offset: 0x1894110 VA: 0x1894110
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x1894118 Offset: 0x1894118 VA: 0x1894118
	public UICommonRewardWndController.WndStyleEnum <>iFixBaseProxy_GetRewandWndStyle() { }

	// RVA: 0x1894120 Offset: 0x1894120 VA: 0x1894120
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1894128 Offset: 0x1894128 VA: 0x1894128
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1894130 Offset: 0x1894130 VA: 0x1894130
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1894138 Offset: 0x1894138 VA: 0x1894138
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}
