// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseHistoryController : UIHudAdminAbuseSubPanelBase, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 15786
{

	// Fields
	private UIHudAdminAbuseHistoryView m_View; // 0xB0
	private UIModelAdminAbuse m_Model; // 0xB8
	private UIHudAdminAbuseSecondConfirmController m_SecondConfirmPopup; // 0xC0

	// Methods

	// RVA: 0x1AD8AD8 Offset: 0x1AD8AD8 VA: 0x1AD8AD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AD8B84 Offset: 0x1AD8B84 VA: 0x1AD8B84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AD8E40 Offset: 0x1AD8E40 VA: 0x1AD8E40 Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1AD9094 Offset: 0x1AD9094 VA: 0x1AD9094 Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1AD91EC Offset: 0x1AD91EC VA: 0x1AD91EC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1AD9250 Offset: 0x1AD9250 VA: 0x1AD9250 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1AD9328 Offset: 0x1AD9328 VA: 0x1AD9328 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1AD940C Offset: 0x1AD940C VA: 0x1AD940C Slot: 60
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1AD94C0 Offset: 0x1AD94C0 VA: 0x1AD94C0 Slot: 61
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1AD8FB0 Offset: 0x1AD8FB0 VA: 0x1AD8FB0
	private void RefreshHistory() { }

	// RVA: 0x1AD8EAC Offset: 0x1AD8EAC VA: 0x1AD8EAC
	private void RefreshStopChangeShapeBtn() { }

	// RVA: 0x1AD9520 Offset: 0x1AD9520 VA: 0x1AD9520
	private void OnStopChangeShapeBtnClick() { }

	// RVA: 0x1AD90F8 Offset: 0x1AD90F8 VA: 0x1AD90F8
	private void CloseSecondConfirmPopup() { }

	// RVA: 0x1AD9A24 Offset: 0x1AD9A24 VA: 0x1AD9A24
	public void .ctor() { }

	// RVA: 0x1AD9A2C Offset: 0x1AD9A2C VA: 0x1AD9A2C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AD9A34 Offset: 0x1AD9A34 VA: 0x1AD9A34
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1AD9A3C Offset: 0x1AD9A3C VA: 0x1AD9A3C
	public void <>iFixBaseProxy_OnPanelHide() { }

	// RVA: 0x1AD9A44 Offset: 0x1AD9A44 VA: 0x1AD9A44
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15784
{

	// Fields
	public static readonly UIHudAdminAbuseHistoryController.<>c <>9; // 0x0
	public static Func<GDCEBPEOFIK> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x1AD9A4C Offset: 0x1AD9A4C VA: 0x1AD9A4C
	private static void .cctor() { }

	// RVA: 0x1AD9AB0 Offset: 0x1AD9AB0 VA: 0x1AD9AB0
	public void .ctor() { }

	// RVA: 0x1AD9AB8 Offset: 0x1AD9AB8 VA: 0x1AD9AB8
	internal GDCEBPEOFIK <OnStopChangeShapeBtnClick>b__14_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 15785
{

	// Fields
	public AdminAbuseSecondConfirmRequest request; // 0x10
	public UIHudAdminAbuseHistoryController <>4__this; // 0x18

	// Methods

	// RVA: 0x1AD9A1C Offset: 0x1AD9A1C VA: 0x1AD9A1C
	public void .ctor() { }

	// RVA: 0x1AD9B48 Offset: 0x1AD9B48 VA: 0x1AD9B48
	internal void <OnStopChangeShapeBtnClick>b__1(bool dontShowToday) { }

	// RVA: 0x1AD9BB4 Offset: 0x1AD9BB4 VA: 0x1AD9BB4
	internal void <OnStopChangeShapeBtnClick>b__2() { }
}
