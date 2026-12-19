// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureFriendListBoxController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 16795
{

	// Fields
	private UIPaymentSquadTreasureFriendListBoxView m_View; // 0xB0
	private UIModelFriends m_ModelFriends; // 0xB8
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xC0
	private bool m_IsShowClanIcon; // 0xC8
	private List<FriendAccountInfoData> m_CachedFriends; // 0xD0
	private uint m_WinkCall; // 0xD8
	private bool m_HasSearch; // 0xDC
	private ulong m_LastRefreshTime; // 0xE0
	private ulong m_CurrentGroupId; // 0xE8

	// Properties
	public ulong CurrentGroupId { get; set; }

	// Methods

	// RVA: 0x1F40AA4 Offset: 0x1F40AA4 VA: 0x1F40AA4
	public ulong get_CurrentGroupId() { }

	// RVA: 0x1F40B04 Offset: 0x1F40B04 VA: 0x1F40B04
	public void set_CurrentGroupId(ulong value) { }

	// RVA: 0x1F40B6C Offset: 0x1F40B6C VA: 0x1F40B6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F40C20 Offset: 0x1F40C20 VA: 0x1F40C20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F410F4 Offset: 0x1F410F4 VA: 0x1F410F4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F411B0 Offset: 0x1F411B0 VA: 0x1F411B0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F41890 Offset: 0x1F41890 VA: 0x1F41890 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1F41980 Offset: 0x1F41980 VA: 0x1F41980 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1F419F0 Offset: 0x1F419F0 VA: 0x1F419F0
	public void RefreshContent() { }

	// RVA: 0x1F41B80 Offset: 0x1F41B80 VA: 0x1F41B80
	private void OnTweenFinished() { }

	// RVA: 0x1F41A50 Offset: 0x1F41A50 VA: 0x1F41A50
	private void RefreshFriendsList() { }

	// RVA: 0x1F4150C Offset: 0x1F4150C VA: 0x1F4150C
	private void CheckAndRequestInTeamAccountIds() { }

	// RVA: 0x1F4130C Offset: 0x1F4130C VA: 0x1F4130C
	private void SetFriendUIData() { }

	// RVA: 0x1F41FC0 Offset: 0x1F41FC0 VA: 0x1F41FC0
	private int CompareFriendListInfo(FriendAccountInfo curInfo, FriendAccountInfo nextInfo) { }

	// RVA: 0x1F41C70 Offset: 0x1F41C70 VA: 0x1F41C70
	private List<FriendAccountInfoData> GetFriendAccountInfoData(List<FriendAccountInfo> list) { }

	// RVA: 0x1F42194 Offset: 0x1F42194 VA: 0x1F42194
	private void OnSearchBtnClick() { }

	// RVA: 0x1F427F8 Offset: 0x1F427F8 VA: 0x1F427F8
	private void OnSearchInputChange() { }

	// RVA: 0x1F429C8 Offset: 0x1F429C8 VA: 0x1F429C8
	private void OnSearchInputGetFocus() { }

	// RVA: 0x1F42A80 Offset: 0x1F42A80 VA: 0x1F42A80
	private void OnMaskClick() { }

	// RVA: 0x1F428D4 Offset: 0x1F428D4 VA: 0x1F428D4
	private void ResetSearchInput() { }

	// RVA: 0x1F42720 Offset: 0x1F42720 VA: 0x1F42720
	private void RefreshScrollView() { }

	// RVA: 0x1F42AF4 Offset: 0x1F42AF4 VA: 0x1F42AF4
	private void OnRefreshBtnClick() { }

	// RVA: 0x1F42E54 Offset: 0x1F42E54 VA: 0x1F42E54
	private void UpdateRefreshState(bool inCD = false) { }

	// RVA: 0x1F42F04 Offset: 0x1F42F04 VA: 0x1F42F04
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1F42FC4 Offset: 0x1F42FC4 VA: 0x1F42FC4
	private void <OnSearchBtnClick>b__25_0() { }

	[CompilerGenerated]
	// RVA: 0x1F42FF0 Offset: 0x1F42FF0 VA: 0x1F42FF0
	private void <OnRefreshBtnClick>b__31_0() { }

	// RVA: 0x1F42FF8 Offset: 0x1F42FF8 VA: 0x1F42FF8
	public void <>iFixBaseProxy_OnUIInit() { }
}
