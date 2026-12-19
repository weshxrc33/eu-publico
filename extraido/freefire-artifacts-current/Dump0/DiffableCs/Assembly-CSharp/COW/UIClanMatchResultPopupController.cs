// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanMatchResultPopupController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16190
{

	// Fields
	private UIClanMatchResultPopupView m_View; // 0xF0
	private UIModelChampionship m_ModelChampionship; // 0xF8

	// Methods

	// RVA: 0x1C7AC58 Offset: 0x1C7AC58 VA: 0x1C7AC58
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C7ACFC Offset: 0x1C7ACFC VA: 0x1C7ACFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C7AF90 Offset: 0x1C7AF90 VA: 0x1C7AF90 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C7B000 Offset: 0x1C7B000 VA: 0x1C7B000
	public void SetResultAttachData(FakeSubmitRes clanMatchResult) { }

	// RVA: 0x1C7B3B4 Offset: 0x1C7B3B4 VA: 0x1C7B3B4
	private void SetClanInfo() { }

	// RVA: 0x1C7B680 Offset: 0x1C7B680 VA: 0x1C7B680
	private void RefreshCupIcon(FakeSubmitRes clanMatchResult) { }

	// RVA: 0x1C7B91C Offset: 0x1C7B91C VA: 0x1C7B91C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C7BA14 Offset: 0x1C7BA14 VA: 0x1C7BA14 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C7BB60 Offset: 0x1C7BB60 VA: 0x1C7BB60 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C7BBE4 Offset: 0x1C7BBE4 VA: 0x1C7BBE4
	public void .ctor() { }

	// RVA: 0x1C7BBEC Offset: 0x1C7BBEC VA: 0x1C7BBEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C7BBF4 Offset: 0x1C7BBF4 VA: 0x1C7BBF4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1C7BBFC Offset: 0x1C7BBFC VA: 0x1C7BBFC
	public void <>iFixBaseProxy_OnUIClose() { }
}
