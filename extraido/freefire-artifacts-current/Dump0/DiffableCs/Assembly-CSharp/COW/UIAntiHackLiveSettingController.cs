// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAntiHackLiveSettingController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19739
{

	// Fields
	private UIAntiHackLiveSettingView m_View; // 0xF0
	private UIModelKolLiveSetting m_Model; // 0xF8
	private UIAntiHackLiveSettingController.TabType m_CurrentTab; // 0x100
	private bool m_HasSubmittedSearch; // 0x104
	private bool m_HasInitialSettingSnapshot; // 0x105
	private UIAntiHackLiveSettingController.LiveProtectSettingSnapshot m_InitialSettingSnapshot; // 0x108
	private readonly List<UIAntiHackLiveSettingItemController> m_SettingItems; // 0x120

	// Methods

	// RVA: 0x2D1A120 Offset: 0x2D1A120 VA: 0x2D1A120
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D1A1CC Offset: 0x2D1A1CC VA: 0x2D1A1CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D1A9D0 Offset: 0x2D1A9D0 VA: 0x2D1A9D0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2D1AE78 Offset: 0x2D1AE78 VA: 0x2D1AE78 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D1B13C Offset: 0x2D1B13C VA: 0x2D1B13C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2D1A41C Offset: 0x2D1A41C VA: 0x2D1A41C
	private void RegisterEvents() { }

	// RVA: 0x2D1B1A8 Offset: 0x2D1B1A8 VA: 0x2D1B1A8
	private void UnregisterEvents() { }

	// RVA: 0x2D1ABFC Offset: 0x2D1ABFC VA: 0x2D1ABFC
	private void SelectTab(UIAntiHackLiveSettingController.TabType tab) { }

	// RVA: 0x2D1A7DC Offset: 0x2D1A7DC VA: 0x2D1A7DC
	private void CreateSettingItems() { }

	// RVA: 0x2D1B75C Offset: 0x2D1B75C VA: 0x2D1B75C
	private void AddSettingTitle(string titleLocKey, string detailLocKey) { }

	// RVA: 0x2D1B8FC Offset: 0x2D1B8FC VA: 0x2D1B8FC
	private void AddSettingItem(EKolLiveSettingOption option, string labelLocKey, string tipLocKey) { }

	// RVA: 0x2D1B2D4 Offset: 0x2D1B2D4 VA: 0x2D1B2D4
	private void RefreshSettings() { }

	// RVA: 0x2D1B3A8 Offset: 0x2D1B3A8 VA: 0x2D1B3A8
	private void RefreshWhiteList() { }

	// RVA: 0x2D1AD78 Offset: 0x2D1AD78 VA: 0x2D1AD78
	private void RefreshSearchInputState() { }

	// RVA: 0x2D1AEE4 Offset: 0x2D1AEE4 VA: 0x2D1AEE4
	private void LogSettingChangeIfNeeded() { }

	// RVA: 0x2D1BFB4 Offset: 0x2D1BFB4 VA: 0x2D1BFB4
	private void OnLiveTabClick() { }

	// RVA: 0x2D1C018 Offset: 0x2D1C018 VA: 0x2D1C018
	private void OnWhiteListTabClick() { }

	// RVA: 0x2D1C07C Offset: 0x2D1C07C VA: 0x2D1C07C
	private void OnSearchSubmit() { }

	// RVA: 0x2D1C1B4 Offset: 0x2D1C1B4 VA: 0x2D1C1B4
	private void OnSearchInputGetFocus() { }

	// RVA: 0x2D1C218 Offset: 0x2D1C218 VA: 0x2D1C218
	private void OnSearchInputChange() { }

	// RVA: 0x2D1C27C Offset: 0x2D1C27C VA: 0x2D1C27C
	private void OnClearSearchClick() { }

	// RVA: 0x2D1C350 Offset: 0x2D1C350 VA: 0x2D1C350
	private void OnAddWhiteListClick() { }

	// RVA: 0x2D1C468 Offset: 0x2D1C468 VA: 0x2D1C468
	public void NotifyWhiteListPlayerClicked(ulong accountId) { }

	// RVA: 0x2D1C5B4 Offset: 0x2D1C5B4 VA: 0x2D1C5B4
	public void RequestDeleteWhiteListPlayer(ulong accountId, string nickname) { }

	// RVA: 0x2D1CA10 Offset: 0x2D1CA10 VA: 0x2D1CA10 Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D1CAF0 Offset: 0x2D1CAF0 VA: 0x2D1CAF0 Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D1CBDC Offset: 0x2D1CBDC VA: 0x2D1CBDC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D1CCCC Offset: 0x2D1CCCC VA: 0x2D1CCCC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D1CD40 Offset: 0x2D1CD40 VA: 0x2D1CD40
	public void .ctor() { }

	// RVA: 0x2D1CDCC Offset: 0x2D1CDCC VA: 0x2D1CDCC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D1CDD4 Offset: 0x2D1CDD4 VA: 0x2D1CDD4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2D1CDDC Offset: 0x2D1CDDC VA: 0x2D1CDDC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2D1CDE4 Offset: 0x2D1CDE4 VA: 0x2D1CDE4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TabType // TypeDefIndex: 19736
{

	// Fields
	public int value__; // 0x0
	public const UIAntiHackLiveSettingController.TabType Live = 0;
	public const UIAntiHackLiveSettingController.TabType WhiteList = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct LiveProtectSettingSnapshot // TypeDefIndex: 19737
{

	// Fields
	public int BlockFriendRequest; // 0x0
	public int BlockPrivateChat; // 0x4
	public int BlockRoomInvite; // 0x8
	public int BlockTeamInvite; // 0xC
	public int MaskAccountInfo; // 0x10
	public int WhiteListCount; // 0x14

	// Methods

	// RVA: 0x2D1AAF4 Offset: 0x2D1AAF4 VA: 0x2D1AAF4
	public static UIAntiHackLiveSettingController.LiveProtectSettingSnapshot Create(UIModelKolLiveSetting model) { }

	// RVA: 0x2D1BEBC Offset: 0x2D1BEBC VA: 0x2D1BEBC
	public bool IsSameAs(UIAntiHackLiveSettingController.LiveProtectSettingSnapshot other) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 19738
{

	// Fields
	public UIAntiHackLiveSettingController <>4__this; // 0x10
	public ulong accountId; // 0x18

	// Methods

	// RVA: 0x2D1CA08 Offset: 0x2D1CA08 VA: 0x2D1CA08
	public void .ctor() { }

	// RVA: 0x2D1CED0 Offset: 0x2D1CED0 VA: 0x2D1CED0
	internal void <RequestDeleteWhiteListPlayer>b__0() { }
}
