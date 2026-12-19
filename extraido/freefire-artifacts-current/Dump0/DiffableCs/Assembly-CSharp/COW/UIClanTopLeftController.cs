// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanTopLeftController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20092
{

	// Fields
	private UIClanTopLeftView m_View; // 0xB0
	private UIModelClanTrend m_ModelClanTrend; // 0xB8
	private UIModelClan m_ModelClan; // 0xC0
	private UIModelChat m_ModelChat; // 0xC8
	private EClan.HighLightType m_HLMsgType; // 0xD0
	private uint m_NoticeContinueShowTime; // 0xD4
	private uint m_DelayCallMessageShow; // 0xD8
	private int m_MessageLabelOrigWidth; // 0xDC

	// Methods

	// RVA: 0x2F2A620 Offset: 0x2F2A620 VA: 0x2F2A620
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F2A6CC Offset: 0x2F2A6CC VA: 0x2F2A6CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F2AB90 Offset: 0x2F2AB90 VA: 0x2F2AB90 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F2ABF4 Offset: 0x2F2ABF4 VA: 0x2F2ABF4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2F2AC58 Offset: 0x2F2AC58 VA: 0x2F2AC58 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2F2AE04 Offset: 0x2F2AE04 VA: 0x2F2AE04
	public void RefreshTopBarShowState() { }

	// RVA: 0x2F2AE68 Offset: 0x2F2AE68 VA: 0x2F2AE68
	private void RefreshClanMainPageTopBarShowState(bool showNoticeVFX = false) { }

	// RVA: 0x2F2B4A8 Offset: 0x2F2B4A8 VA: 0x2F2B4A8
	private EClanTopLeftMainShowState CheckTopLeftShowState() { }

	// RVA: 0x2F2B1AC Offset: 0x2F2B1AC VA: 0x2F2B1AC
	private bool CheckShowClanNoticeInfo() { }

	// RVA: 0x2F2B348 Offset: 0x2F2B348 VA: 0x2F2B348
	private bool CheckShowHLMember() { }

	// RVA: 0x2F2C1CC Offset: 0x2F2C1CC VA: 0x2F2C1CC
	private bool CheckHasNewClanTrend() { }

	// RVA: 0x2F2C240 Offset: 0x2F2C240 VA: 0x2F2C240
	private bool CheckHasNewMessage() { }

	// RVA: 0x2F2B600 Offset: 0x2F2B600 VA: 0x2F2B600
	private void InitHLMemberState() { }

	// RVA: 0x2F2B92C Offset: 0x2F2B92C VA: 0x2F2B92C
	private void InitNewTrendState() { }

	// RVA: 0x2F2BF68 Offset: 0x2F2BF68 VA: 0x2F2BF68
	private void InitMessageState() { }

	// RVA: 0x2F2C2D0 Offset: 0x2F2C2D0 VA: 0x2F2C2D0
	private void OnScrollFinish() { }

	// RVA: 0x2F2B3BC Offset: 0x2F2B3BC VA: 0x2F2B3BC
	private void InitTrendBtnShowState() { }

	// RVA: 0x2F2C380 Offset: 0x2F2C380 VA: 0x2F2C380 Slot: 40
	public override void Hide() { }

	// RVA: 0x2F2C3E4 Offset: 0x2F2C3E4 VA: 0x2F2C3E4
	private void OnClanNoticeBtnClick() { }

	// RVA: 0x2F2C4A4 Offset: 0x2F2C4A4 VA: 0x2F2C4A4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F2C5DC Offset: 0x2F2C5DC VA: 0x2F2C5DC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F2C6C4 Offset: 0x2F2C6C4 VA: 0x2F2C6C4
	public void .ctor() { }

	// RVA: 0x2F2C74C Offset: 0x2F2C74C VA: 0x2F2C74C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F2C754 Offset: 0x2F2C754 VA: 0x2F2C754
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2F2C75C Offset: 0x2F2C75C VA: 0x2F2C75C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2F2C764 Offset: 0x2F2C764 VA: 0x2F2C764
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2F2C76C Offset: 0x2F2C76C VA: 0x2F2C76C
	public void <>iFixBaseProxy_Hide() { }
}
