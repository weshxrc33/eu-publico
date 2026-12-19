// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAntiAddictionBRMinorBindWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19734
{

	// Fields
	private UIAntiAddictionBRMinorBindWndView m_View; // 0xF0
	private FriendAccountInfo m_SelectedFriendInfo; // 0xF8
	private UIModelAntiAddiction m_AntiAddictionModel; // 0x100

	// Methods

	// RVA: 0x2D18074 Offset: 0x2D18074 VA: 0x2D18074
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D18128 Offset: 0x2D18128 VA: 0x2D18128 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D18580 Offset: 0x2D18580 VA: 0x2D18580 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D185E4 Offset: 0x2D185E4 VA: 0x2D185E4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D18670 Offset: 0x2D18670 VA: 0x2D18670 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D189BC Offset: 0x2D189BC VA: 0x2D189BC
	private void OnSearchBtnClick() { }

	// RVA: 0x2D18A9C Offset: 0x2D18A9C VA: 0x2D18A9C
	private void SearchFriend(ulong accountId) { }

	// RVA: 0x2D187C4 Offset: 0x2D187C4 VA: 0x2D187C4
	private void CheckAndShowSearchResult() { }

	// RVA: 0x2D18EC4 Offset: 0x2D18EC4 VA: 0x2D18EC4
	private void ShowSearchResult(FriendAccountInfo friend) { }

	// RVA: 0x2D18440 Offset: 0x2D18440 VA: 0x2D18440
	private void ShowNormalResult() { }

	// RVA: 0x2D18CC0 Offset: 0x2D18CC0 VA: 0x2D18CC0
	private void ShowNotFoundResult() { }

	// RVA: 0x2D19108 Offset: 0x2D19108 VA: 0x2D19108
	private void ShowSearchingResult() { }

	// RVA: 0x2D1920C Offset: 0x2D1920C VA: 0x2D1920C
	private void OnConfirmBtnClick() { }

	// RVA: 0x2D19394 Offset: 0x2D19394 VA: 0x2D19394
	public void .ctor() { }

	// RVA: 0x2D1939C Offset: 0x2D1939C VA: 0x2D1939C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D193A4 Offset: 0x2D193A4 VA: 0x2D193A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
