// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFriendNearbySearchWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20499
{

	// Fields
	private UIFriendNearbySearchWindowView m_View; // 0xF0
	private UIFriendNearbySearchWindowController.EWindowState m_CurrentState; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private UIModelLocation m_ModelLocalization; // 0x108
	private List<UIModelFriends.NearbyPlayerInfo> m_NearbyPlayerList; // 0x110
	private uint m_SearchDelayCallId; // 0x118
	private float m_SearchStartTime; // 0x11C
	private const float MIN_SEARCH_DISPLAY_DURATION = 1;
	private List<UIFriendNearbyProfileController> m_ProfileControllers; // 0x120
	private List<GameObject> m_ProfileContainers; // 0x128
	private int m_SearchSoundTicket; // 0x130

	// Methods

	// RVA: 0x30D3CAC Offset: 0x30D3CAC VA: 0x30D3CAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x30D3D60 Offset: 0x30D3D60 VA: 0x30D3D60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30D4CB8 Offset: 0x30D4CB8 VA: 0x30D4CB8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30D426C Offset: 0x30D426C VA: 0x30D426C
	private void InitProfileContainers() { }

	// RVA: 0x30D486C Offset: 0x30D486C VA: 0x30D486C
	private void RegisterEvents() { }

	// RVA: 0x30D4D7C Offset: 0x30D4D7C VA: 0x30D4D7C
	private void UnregisterEvents() { }

	// RVA: 0x30D4B28 Offset: 0x30D4B28 VA: 0x30D4B28
	private void SwitchToState(UIFriendNearbySearchWindowController.EWindowState newState) { }

	// RVA: 0x30D50E0 Offset: 0x30D50E0 VA: 0x30D50E0
	private void RefreshStateUI() { }

	// RVA: 0x30D5A70 Offset: 0x30D5A70 VA: 0x30D5A70
	private void ShowNoneState() { }

	// RVA: 0x30D5ACC Offset: 0x30D5ACC VA: 0x30D5ACC
	private void ShowSearchingState() { }

	// RVA: 0x30D5B28 Offset: 0x30D5B28 VA: 0x30D5B28
	private void ShowResultState() { }

	// RVA: 0x30D5B88 Offset: 0x30D5B88 VA: 0x30D5B88
	private void ShowNoResultState() { }

	// RVA: 0x30D4010 Offset: 0x30D4010 VA: 0x30D4010
	private void UpdatePersistentUI() { }

	// RVA: 0x30D5FBC Offset: 0x30D5FBC VA: 0x30D5FBC
	private void UpdateOwnAvatar() { }

	// RVA: 0x30D579C Offset: 0x30D579C VA: 0x30D579C
	private void UpdateSearchLabel(UIFriendNearbySearchWindowController.EWindowState state) { }

	// RVA: 0x30D5BE4 Offset: 0x30D5BE4 VA: 0x30D5BE4
	private void RefreshPlayerList() { }

	// RVA: 0x30D4B94 Offset: 0x30D4B94 VA: 0x30D4B94
	private void StartSearch() { }

	// RVA: 0x30D60F4 Offset: 0x30D60F4 VA: 0x30D60F4
	private void DelayShowSearchResult(bool hasResult) { }

	// RVA: 0x30D62BC Offset: 0x30D62BC VA: 0x30D62BC
	private void ShowSearchResult(bool hasResult) { }

	// RVA: 0x30D5024 Offset: 0x30D5024 VA: 0x30D5024
	private void CancelSearchDelay() { }

	// RVA: 0x30D63D4 Offset: 0x30D63D4 VA: 0x30D63D4
	private void OnNearbyPlayersRequestSuccess() { }

	// RVA: 0x30D6608 Offset: 0x30D6608 VA: 0x30D6608
	private void OnNearbyPlayersRequestFailed() { }

	// RVA: 0x30D6724 Offset: 0x30D6724 VA: 0x30D6724
	private void OnCloseBtnClick() { }

	// RVA: 0x30D6798 Offset: 0x30D6798 VA: 0x30D6798
	private void OnSettingBtnClick() { }

	// RVA: 0x30D6A34 Offset: 0x30D6A34 VA: 0x30D6A34
	private void OnQuestionBtnClick() { }

	// RVA: 0x30D6AF8 Offset: 0x30D6AF8 VA: 0x30D6AF8
	private void OnNearbySearchBtnClick() { }

	// RVA: 0x30D6B6C Offset: 0x30D6B6C VA: 0x30D6B6C
	private void OnRefreshBtnClick() { }

	// RVA: 0x30D6CB0 Offset: 0x30D6CB0 VA: 0x30D6CB0
	private void OnAddAllBtnClick() { }

	// RVA: 0x30D6FC8 Offset: 0x30D6FC8 VA: 0x30D6FC8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30D740C Offset: 0x30D740C VA: 0x30D740C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30D7474 Offset: 0x30D7474 VA: 0x30D7474
	public void .ctor() { }

	// RVA: 0x30D75B8 Offset: 0x30D75B8 VA: 0x30D75B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30D75C0 Offset: 0x30D75C0 VA: 0x30D75C0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EWindowState // TypeDefIndex: 20497
{

	// Fields
	public int value__; // 0x0
	public const UIFriendNearbySearchWindowController.EWindowState None = 0;
	public const UIFriendNearbySearchWindowController.EWindowState Searching = 1;
	public const UIFriendNearbySearchWindowController.EWindowState Result = 2;
	public const UIFriendNearbySearchWindowController.EWindowState NoResult = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 20498
{

	// Fields
	public UIFriendNearbySearchWindowController <>4__this; // 0x10
	public bool hasResult; // 0x18

	// Methods

	// RVA: 0x30D62B4 Offset: 0x30D62B4 VA: 0x30D62B4
	public void .ctor() { }

	// RVA: 0x30D75C8 Offset: 0x30D75C8 VA: 0x30D75C8
	internal void <DelayShowSearchResult>b__0() { }
}
