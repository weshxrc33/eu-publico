// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAntiHackWhiteListAddController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19742
{

	// Fields
	private const uint FriendsPropID_KolAllowListSearchResult = 268435456;
	private UIAntiHackWhiteListAddView m_View; // 0xF0
	private UIModelKolLiveSetting m_Model; // 0xF8
	private UIModelFriends m_FriendsModel; // 0x100
	private readonly List<FriendAccountInfo> m_RecommendedPlayersOnOpen; // 0x108
	private ulong m_PendingSearchAccountId; // 0x110
	private bool m_HasSubmittedSearch; // 0x118

	// Methods

	// RVA: 0x2D1DDA4 Offset: 0x2D1DDA4 VA: 0x2D1DDA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D1DE50 Offset: 0x2D1DE50 VA: 0x2D1DE50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D1E324 Offset: 0x2D1E324 VA: 0x2D1E324 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2D1E4E8 Offset: 0x2D1E4E8 VA: 0x2D1E4E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2D1E7B8 Offset: 0x2D1E7B8 VA: 0x2D1E7B8
	private void OnSearchSubmit() { }

	// RVA: 0x2D1ED2C Offset: 0x2D1ED2C VA: 0x2D1ED2C
	private void OnSearchInputGetFocus() { }

	// RVA: 0x2D1ED90 Offset: 0x2D1ED90 VA: 0x2D1ED90
	private void OnSearchInputChange() { }

	// RVA: 0x2D1EE44 Offset: 0x2D1EE44 VA: 0x2D1EE44
	private void OnClearSearchClick() { }

	// RVA: 0x2D1E418 Offset: 0x2D1E418 VA: 0x2D1E418
	private void ClearSearch() { }

	// RVA: 0x2D1E978 Offset: 0x2D1E978 VA: 0x2D1E978
	private void RefreshSearchInputState() { }

	// RVA: 0x2D1EA78 Offset: 0x2D1EA78 VA: 0x2D1EA78
	private void RefreshPlayers(bool refreshOnlyData = false) { }

	// RVA: 0x2D1EEA4 Offset: 0x2D1EEA4 VA: 0x2D1EEA4
	public void NotifySearchResultPlayerClicked(ulong accountId) { }

	// RVA: 0x2D1EFF0 Offset: 0x2D1EFF0 VA: 0x2D1EFF0
	public void RequestAddWhiteListPlayer(ulong accountId) { }

	// RVA: 0x2D1F254 Offset: 0x2D1F254 VA: 0x2D1F254 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D1F334 Offset: 0x2D1F334 VA: 0x2D1F334 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D1F420 Offset: 0x2D1F420 VA: 0x2D1F420 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D1F754 Offset: 0x2D1F754 VA: 0x2D1F754 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D1F12C Offset: 0x2D1F12C VA: 0x2D1F12C
	private static void ShowTweenTip(string text) { }

	// RVA: 0x2D1F7E8 Offset: 0x2D1F7E8 VA: 0x2D1F7E8
	public void .ctor() { }

	// RVA: 0x2D1F874 Offset: 0x2D1F874 VA: 0x2D1F874
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D1F87C Offset: 0x2D1F87C VA: 0x2D1F87C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2D1F884 Offset: 0x2D1F884 VA: 0x2D1F884
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
