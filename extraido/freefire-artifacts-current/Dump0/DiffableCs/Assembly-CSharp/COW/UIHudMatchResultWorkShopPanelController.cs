// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMatchResultWorkShopPanelController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21678
{

	// Fields
	private UIHudMatchResultWorkShopPanelView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private UIModelSceneEdit m_ModelSceneEdit; // 0xC0
	private Action<bool> m_ReqCallback; // 0xC8
	private bool m_CanBeSubscribed; // 0xD0
	private SceneEditSlotInfo m_SlotInfo; // 0xD8
	private UIHudMatchResultWorkShopPanelController.EClickedBtn m_ClickedBtn; // 0xE0

	// Methods

	// RVA: 0x36FE4FC Offset: 0x36FE4FC VA: 0x36FE4FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x36FE5A8 Offset: 0x36FE5A8 VA: 0x36FE5A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36FEC84 Offset: 0x36FEC84 VA: 0x36FEC84
	public void RegistReqCallback(Action<bool> action) { }

	// RVA: 0x36FECF4 Offset: 0x36FECF4 VA: 0x36FECF4
	private void RefreshSubState() { }

	// RVA: 0x36FEDB0 Offset: 0x36FEDB0 VA: 0x36FEDB0
	public void ShowInfo(bool show) { }

	// RVA: 0x36FEE2C Offset: 0x36FEE2C VA: 0x36FEE2C
	private void OnWLikeBtnClick() { }

	// RVA: 0x36FF0B0 Offset: 0x36FF0B0 VA: 0x36FF0B0
	private void OnWDisLikeBtnClick() { }

	// RVA: 0x36FF260 Offset: 0x36FF260 VA: 0x36FF260
	private void OnWSubBtnClick() { }

	// RVA: 0x36FF5BC Offset: 0x36FF5BC VA: 0x36FF5BC
	private void ShowConfirmWindow() { }

	// RVA: 0x36FF878 Offset: 0x36FF878 VA: 0x36FF878
	private void OnOkBtnClick() { }

	// RVA: 0x36FFA24 Offset: 0x36FFA24 VA: 0x36FFA24
	private void OnCancelBtnClick() { }

	// RVA: 0x36FFC40 Offset: 0x36FFC40 VA: 0x36FFC40 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3700080 Offset: 0x3700080 VA: 0x3700080 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x370010C Offset: 0x370010C VA: 0x370010C
	public void OnMapDetailButtonClick() { }

	// RVA: 0x3700258 Offset: 0x3700258 VA: 0x3700258
	public void OnCommentBtnClick() { }

	// RVA: 0x3700428 Offset: 0x3700428 VA: 0x3700428
	public void OnGoToBtnClick() { }

	// RVA: 0x3700B38 Offset: 0x3700B38 VA: 0x3700B38
	private void HandleLeaveNtf(int value) { }

	// RVA: 0x3700DB4 Offset: 0x3700DB4 VA: 0x3700DB4
	private void OnSecondConfirmBtnClick() { }

	// RVA: 0x3701034 Offset: 0x3701034 VA: 0x3701034
	private void OnReturn() { }

	// RVA: 0x36FFE60 Offset: 0x36FFE60 VA: 0x36FFE60
	public void ShowCommentInfo() { }

	// RVA: 0x36FFD58 Offset: 0x36FFD58 VA: 0x36FFD58
	public void ShowDetailInfo() { }

	// RVA: 0x37010F4 Offset: 0x37010F4 VA: 0x37010F4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x370117C Offset: 0x370117C VA: 0x370117C
	private void <OnWSubBtnClick>b__15_0() { }

	// RVA: 0x37011A4 Offset: 0x37011A4 VA: 0x37011A4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EClickedBtn // TypeDefIndex: 21676
{

	// Fields
	public int value__; // 0x0
	public const UIHudMatchResultWorkShopPanelController.EClickedBtn EDetail = 0;
	public const UIHudMatchResultWorkShopPanelController.EClickedBtn EComment = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 21677
{

	// Fields
	public UIHudMatchResultWorkShopPanelController <>4__this; // 0x10
	public UIPopupMessageBoxController quitDialog; // 0x18

	// Methods

	// RVA: 0x3700B30 Offset: 0x3700B30 VA: 0x3700B30
	public void .ctor() { }

	// RVA: 0x37011AC Offset: 0x37011AC VA: 0x37011AC
	internal void <OnGoToBtnClick>b__0() { }

	// RVA: 0x37011C4 Offset: 0x37011C4 VA: 0x37011C4
	internal void <OnGoToBtnClick>b__1() { }
}
