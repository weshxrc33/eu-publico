// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFriendRequestController : UIPopupWindowController, IUIModelDataChangeObserver, ITipsDelegate, IEasyList // TypeDefIndex: 20501
{

	// Fields
	private UIFriendRequestView m_View; // 0xF0

	// Methods

	// RVA: 0x30D75EC Offset: 0x30D75EC VA: 0x30D75EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x30D7698 Offset: 0x30D7698 VA: 0x30D7698 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30D794C Offset: 0x30D794C VA: 0x30D794C
	private void ShowFriendRequest() { }

	// RVA: 0x30D7D90 Offset: 0x30D7D90 VA: 0x30D7D90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x30D7E44 Offset: 0x30D7E44 VA: 0x30D7E44 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x30D7F08 Offset: 0x30D7F08 VA: 0x30D7F08 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30D83C4 Offset: 0x30D83C4 VA: 0x30D83C4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30D8450 Offset: 0x30D8450 VA: 0x30D8450 Slot: 80
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x30D84CC Offset: 0x30D84CC VA: 0x30D84CC Slot: 81
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30D85AC Offset: 0x30D85AC VA: 0x30D85AC Slot: 82
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x30D7BB8 Offset: 0x30D7BB8 VA: 0x30D7BB8
	private void UpdateShareUI() { }

	// RVA: 0x30D7A24 Offset: 0x30D7A24 VA: 0x30D7A24
	private void RefreshViewInfo() { }

	// RVA: 0x30D861C Offset: 0x30D861C VA: 0x30D861C
	private void OnBtnRefuseAllClick() { }

	// RVA: 0x30D818C Offset: 0x30D818C VA: 0x30D818C
	private void RefreshList(List<FriendAccountInfo> accountList, bool keep_page = false) { }

	// RVA: 0x30D8A00 Offset: 0x30D8A00 VA: 0x30D8A00
	public void .ctor() { }

	// RVA: 0x30D8A08 Offset: 0x30D8A08 VA: 0x30D8A08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30D8A10 Offset: 0x30D8A10 VA: 0x30D8A10
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x30D8A18 Offset: 0x30D8A18 VA: 0x30D8A18
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20500
{

	// Fields
	public static readonly UIFriendRequestController.<>c <>9; // 0x0
	public static Action <>9__13_0; // 0x8

	// Methods

	// RVA: 0x30D8A20 Offset: 0x30D8A20 VA: 0x30D8A20
	private static void .cctor() { }

	// RVA: 0x30D8A84 Offset: 0x30D8A84 VA: 0x30D8A84
	public void .ctor() { }

	// RVA: 0x30D8A8C Offset: 0x30D8A8C VA: 0x30D8A8C
	internal void <OnBtnRefuseAllClick>b__13_0() { }
}
