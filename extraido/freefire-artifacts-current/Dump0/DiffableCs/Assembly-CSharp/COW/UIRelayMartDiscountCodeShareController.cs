// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRelayMartDiscountCodeShareController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 18407
{

	// Fields
	private UIRelayMartDiscountCodeShareView m_View; // 0xB0
	private UIModelFriends m_ModelFriends; // 0xB8
	private UIModelShare m_ModelShare; // 0xC0
	private UIModelQRCode m_ModelQRCode; // 0xC8
	private List<FriendAccountInfoData> m_CachedFriends; // 0xD0
	private bool m_IsShowClanIcon; // 0xD8
	private ulong m_LastBtnRefreshTime; // 0xE0
	private ulong m_LastOpenRefreshTime; // 0xE8
	private bool m_HasSearch; // 0xF0
	private uint m_WinkCall; // 0xF4
	private string m_CurrentDiscountCode; // 0xF8
	private bool m_IsShrinkScrollViewRegion; // 0x100
	private List<ulong> m_SharedFriendAccountIds; // 0x108
	private bool m_HasSharedToClan; // 0x110
	private bool m_HasSharedOutSide; // 0x111

	// Properties
	public string CurrentDiscountCode { get; }

	// Methods

	// RVA: 0x275B7AC Offset: 0x275B7AC VA: 0x275B7AC
	public string get_CurrentDiscountCode() { }

	// RVA: 0x275B80C Offset: 0x275B80C VA: 0x275B80C
	public static ResourceID GetResourceID() { }

	// RVA: 0x275B8C0 Offset: 0x275B8C0 VA: 0x275B8C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x275C288 Offset: 0x275C288 VA: 0x275C288 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x275C314 Offset: 0x275C314 VA: 0x275C314 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x275C8D0 Offset: 0x275C8D0 VA: 0x275C8D0 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x275C9B0 Offset: 0x275C9B0 VA: 0x275C9B0 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x275CA20 Offset: 0x275CA20 VA: 0x275CA20
	private void OnEnable() { }

	// RVA: 0x275CC04 Offset: 0x275CC04 VA: 0x275CC04
	public void SetCurrentDiscountCode(string discountCode) { }

	// RVA: 0x275CA80 Offset: 0x275CA80 VA: 0x275CA80
	public void OpenShareList() { }

	// RVA: 0x275CC74 Offset: 0x275CC74 VA: 0x275CC74
	private void OnRefreshBtnClick() { }

	// RVA: 0x275CFD4 Offset: 0x275CFD4 VA: 0x275CFD4
	private void UpdateRefreshState(bool inCD = false) { }

	// RVA: 0x275C3E0 Offset: 0x275C3E0 VA: 0x275C3E0
	private void SetFriendUIData() { }

	// RVA: 0x275D3D4 Offset: 0x275D3D4 VA: 0x275D3D4
	private int CompareFriendListInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x275D084 Offset: 0x275D084 VA: 0x275D084
	private List<FriendAccountInfoData> GetFriendAccountInfoData(List<FriendAccountInfo> list) { }

	// RVA: 0x275D5A8 Offset: 0x275D5A8 VA: 0x275D5A8
	private void OnMaskClick() { }

	// RVA: 0x275D61C Offset: 0x275D61C VA: 0x275D61C Slot: 40
	public override void Hide() { }

	// RVA: 0x275D8F4 Offset: 0x275D8F4 VA: 0x275D8F4
	private void OnSearchInputChange() { }

	// RVA: 0x275D9A8 Offset: 0x275D9A8 VA: 0x275D9A8
	private void ResetSearchInput() { }

	// RVA: 0x275DA9C Offset: 0x275DA9C VA: 0x275DA9C
	private void RefreshScrollView() { }

	// RVA: 0x275DBAC Offset: 0x275DBAC VA: 0x275DBAC
	private void OnSearchBtnClick() { }

	// RVA: 0x275E138 Offset: 0x275E138 VA: 0x275E138
	private void OnSearchInputGetFocus() { }

	// RVA: 0x275E1F0 Offset: 0x275E1F0 VA: 0x275E1F0
	public void RecordShareEventLog(ERelayMartDiscountCodeShareChannelType shareScene, ulong accountId) { }

	// RVA: 0x275E358 Offset: 0x275E358 VA: 0x275E358 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x275D688 Offset: 0x275D688 VA: 0x275D688
	private void SendRelayMartShareCouponLogs() { }

	// RVA: 0x275BF18 Offset: 0x275BF18 VA: 0x275BF18
	private void RefreshShareButtonVisibility() { }

	// RVA: 0x275C16C Offset: 0x275C16C VA: 0x275C16C
	private void RefreshScrollViewRegion() { }

	// RVA: 0x275E3C4 Offset: 0x275E3C4 VA: 0x275E3C4
	private string GetEncodedShareCode() { }

	// RVA: 0x275E424 Offset: 0x275E424 VA: 0x275E424
	private void OnLineShareClick() { }

	// RVA: 0x275E7C4 Offset: 0x275E7C4 VA: 0x275E7C4
	private void OnFBShareClick() { }

	// RVA: 0x275E93C Offset: 0x275E93C VA: 0x275E93C
	private void OnWhatsAppShareClick() { }

	// RVA: 0x275EAB4 Offset: 0x275EAB4 VA: 0x275EAB4
	private void OnInstagramShareClick() { }

	// RVA: 0x275E59C Offset: 0x275E59C VA: 0x275E59C
	private void DoneExternalShare(EventLogger.SharePlatform sharePlatform) { }

	// RVA: 0x275EC2C Offset: 0x275EC2C VA: 0x275EC2C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x275ED60 Offset: 0x275ED60 VA: 0x275ED60
	private void <OnRefreshBtnClick>b__26_0() { }

	[CompilerGenerated]
	// RVA: 0x275ED68 Offset: 0x275ED68 VA: 0x275ED68
	private void <OnSearchBtnClick>b__36_0() { }

	// RVA: 0x275ED94 Offset: 0x275ED94 VA: 0x275ED94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x275ED9C Offset: 0x275ED9C VA: 0x275ED9C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x275EDA4 Offset: 0x275EDA4 VA: 0x275EDA4
	public void <>iFixBaseProxy_OnUIClose() { }
}
