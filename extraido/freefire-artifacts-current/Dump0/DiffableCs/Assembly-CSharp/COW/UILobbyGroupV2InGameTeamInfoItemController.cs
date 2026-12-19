// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyGroupV2InGameTeamInfoItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17477
{

	// Fields
	private UILobbyGroupV2InGameTeamInfoItemView m_View; // 0xB0
	private UIModelFriends m_ModelFriend; // 0xB8
	private UIModelGroup m_ModelGroup; // 0xC0
	private UIModelUser m_ModelUser; // 0xC8
	private UIModelCollection m_ModelCollection; // 0xD0
	private UIModelPrime m_ModelPrime; // 0xD8
	private UIModelRole m_ModelRole; // 0xE0
	private UIModelMatch m_ModelMatch; // 0xE8
	private UIBRRankIconController m_BRRankIconController; // 0xF0
	private UICSRankIconController m_CSRankIconController; // 0xF8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x100
	private GroupMemberInfo m_MemInfo; // 0x108
	private UIHudSocialLobbyPrimeGroupMemberInfoShareClothesController m_ShareClothesController; // 0x110
	private const string COUNTDOWN_TIME_FORMAT = "({0}s)";
	private bool m_BubbleVisible; // 0x118
	private float m_BubbleHideTime; // 0x11C
	private uint m_BubbleSetShareID; // 0x120
	private bool m_AcceptRequestVisible; // 0x124
	private EPrimeShareClothesBubbleState m_PendingNtfState; // 0x125
	private ulong m_PendingSharerAccountID; // 0x128
	private ulong m_PendingShareeAccountID; // 0x130
	private uint m_PendingSetShareID; // 0x138

	// Methods

	// RVA: 0x22C2698 Offset: 0x22C2698 VA: 0x22C2698
	public static ResourceID GetResourceID() { }

	// RVA: 0x22C274C Offset: 0x22C274C VA: 0x22C274C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22C2F44 Offset: 0x22C2F44 VA: 0x22C2F44
	private void Update() { }

	// RVA: 0x22C2FD4 Offset: 0x22C2FD4 VA: 0x22C2FD4
	public GroupMemberInfo GetMemberInfo() { }

	// RVA: 0x22C3034 Offset: 0x22C3034 VA: 0x22C3034
	private void OnSelectBtnClick() { }

	// RVA: 0x22C1934 Offset: 0x22C1934 VA: 0x22C1934
	public void SetVacant() { }

	// RVA: 0x22C1624 Offset: 0x22C1624 VA: 0x22C1624
	public void SetMember(GroupMemberInfo member) { }

	// RVA: 0x22C43C4 Offset: 0x22C43C4 VA: 0x22C43C4
	private void RefreshRankLimitContainer(GroupMemberInfo member) { }

	// RVA: 0x22C380C Offset: 0x22C380C VA: 0x22C380C
	private void HideRankLimitContainer() { }

	// RVA: 0x22C389C Offset: 0x22C389C VA: 0x22C389C
	private bool RefreshPrivilegeIcon(GroupMemberInfo member) { }

	// RVA: 0x22C4570 Offset: 0x22C4570 VA: 0x22C4570
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x22C3B20 Offset: 0x22C3B20 VA: 0x22C3B20
	private void ApplyMemberNameLabel(GroupMemberInfo member, string display, bool hasPrivilege) { }

	// RVA: 0x22C4988 Offset: 0x22C4988 VA: 0x22C4988
	private void RefreshMemberName() { }

	// RVA: 0x22C48C4 Offset: 0x22C48C4 VA: 0x22C48C4
	private void ApplyPrimeNameStyle(GroupMemberInfo member) { }

	// RVA: 0x22C4B24 Offset: 0x22C4B24 VA: 0x22C4B24
	private void RefreshLocalPrimeDisplay() { }

	// RVA: 0x22C4BB0 Offset: 0x22C4BB0 VA: 0x22C4BB0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x22C505C Offset: 0x22C505C VA: 0x22C505C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22C4E30 Offset: 0x22C4E30 VA: 0x22C4E30
	private void RefreshLocalMemberInfo() { }

	// RVA: 0x22C3D0C Offset: 0x22C3D0C VA: 0x22C3D0C
	private void RefreshRankContainer(GroupMemberInfo member) { }

	// RVA: 0x22C51A8 Offset: 0x22C51A8 VA: 0x22C51A8
	public void SetReadyState(bool ready, bool leader, bool isNeedShowNoInLobbyTip = false) { }

	// RVA: 0x22C4484 Offset: 0x22C4484 VA: 0x22C4484
	public void RefreshReadyState() { }

	// RVA: 0x22C2150 Offset: 0x22C2150 VA: 0x22C2150
	public void RefreshPrimeSetShareView() { }

	// RVA: 0x22C2D28 Offset: 0x22C2D28 VA: 0x22C2D28
	private void HidePrimeShareContainer() { }

	// RVA: 0x22C5290 Offset: 0x22C5290 VA: 0x22C5290
	private void OnPrimeSetShareNtf(GEvent evt) { }

	// RVA: 0x22C54D0 Offset: 0x22C54D0 VA: 0x22C54D0
	private string BuildBubbleText(GEventSetShareNtf data) { }

	// RVA: 0x22C5938 Offset: 0x22C5938 VA: 0x22C5938
	private static string StripCountdownPlaceholder(string text) { }

	// RVA: 0x22C55EC Offset: 0x22C55EC VA: 0x22C55EC
	private void ShowPrimeBubble(string text, float duration, uint setShareID) { }

	// RVA: 0x22C2E50 Offset: 0x22C2E50 VA: 0x22C2E50
	private void HidePrimeBubble(bool refreshPrimeShareContainer = false) { }

	// RVA: 0x22C56E4 Offset: 0x22C56E4 VA: 0x22C56E4
	private void ShowAcceptRequestButton(GEventSetShareNtf data) { }

	// RVA: 0x22C5B44 Offset: 0x22C5B44 VA: 0x22C5B44
	private void OnPrimeBubbleCountDownFinished() { }

	// RVA: 0x22C5A78 Offset: 0x22C5A78 VA: 0x22C5A78
	private void HideAcceptRequestButton() { }

	// RVA: 0x22C5BA8 Offset: 0x22C5BA8 VA: 0x22C5BA8
	private bool CheckInMatchMaking() { }

	// RVA: 0x22C5CAC Offset: 0x22C5CAC VA: 0x22C5CAC
	private void OnOfferSetShareBtnClick() { }

	// RVA: 0x22C5D58 Offset: 0x22C5D58 VA: 0x22C5D58
	private void OnApplySetShareBtnClick() { }

	// RVA: 0x22C5E04 Offset: 0x22C5E04 VA: 0x22C5E04
	private void OnPrimeSetShareBubbleHide(uint setShareID) { }

	// RVA: 0x22C5E94 Offset: 0x22C5E94 VA: 0x22C5E94
	public void .ctor() { }

	// RVA: 0x22C5F1C Offset: 0x22C5F1C VA: 0x22C5F1C
	public void <>iFixBaseProxy_OnUIInit() { }
}
