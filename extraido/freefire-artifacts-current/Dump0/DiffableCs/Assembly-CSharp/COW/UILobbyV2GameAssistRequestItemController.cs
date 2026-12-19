// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2GameAssistRequestItemController : UILobbyV2GameAssistNormalItemController // TypeDefIndex: 22588
{

	// Fields
	private UILobbyV2GameAssistRequestItemView m_View; // 0xD0
	private FriendAccountInfo m_FriendInfo; // 0xD8
	private ClanApplicationAndInvitationInfo m_ClanApplyInfo; // 0xE0
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0xE8
	private UIBaseProfileInfoController m_BaseProfile; // 0xF0
	private UISocialHighlightIconController m_SocialHighLightCtrl; // 0xF8
	private UILeaderBoardTitleIconController m_LeaderBoardTitleController; // 0x100
	private ELobbyAssistDataType m_DataType; // 0x108
	private bool m_IsRespondingSparkCollab; // 0x10C
	private Vector3 Big_Size; // 0x110
	private Vector3 Small_Size; // 0x11C

	// Methods

	// RVA: 0x3B7F4D8 Offset: 0x3B7F4D8 VA: 0x3B7F4D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B7F584 Offset: 0x3B7F584 VA: 0x3B7F584 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B7F918 Offset: 0x3B7F918 VA: 0x3B7F918 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B7F97C Offset: 0x3B7F97C VA: 0x3B7F97C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B7F9E0 Offset: 0x3B7F9E0 VA: 0x3B7F9E0 Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(0)]
	// RVA: 0x3B7FA44 Offset: 0x3B7FA44 VA: 0x3B7FA44
	public void SetViewData() { }

	// RVA: 0x3B7FAA0 Offset: 0x3B7FAA0 VA: 0x3B7FAA0 Slot: 60
	protected override void SetRead() { }

	// RVA: 0x3B7FD58 Offset: 0x3B7FD58 VA: 0x3B7FD58
	private void BtnProfileOnClick() { }

	// RVA: 0x3B7FF20 Offset: 0x3B7FF20 VA: 0x3B7FF20
	private void BtnAcceptOnClick() { }

	// RVA: 0x3B805CC Offset: 0x3B805CC VA: 0x3B805CC
	private void BtnRefuseOnClick() { }

	// RVA: 0x3B7FFF0 Offset: 0x3B7FFF0 VA: 0x3B7FFF0
	private void AcceptFriend() { }

	// RVA: 0x3B80698 Offset: 0x3B80698 VA: 0x3B80698
	private void RefuseFriend() { }

	// RVA: 0x3B80380 Offset: 0x3B80380 VA: 0x3B80380
	private void AcceptClanApply() { }

	// RVA: 0x3B80908 Offset: 0x3B80908 VA: 0x3B80908
	private void RefuseClanApply() { }

	// RVA: 0x3B7FCF8 Offset: 0x3B7FCF8 VA: 0x3B7FCF8
	private ELobbyAssistDataType GetDataType() { }

	// RVA: 0x3B80B54 Offset: 0x3B80B54 VA: 0x3B80B54
	private void RefreshFriendRequestView(string customAddFromTextKey) { }

	// RVA: 0x3B811BC Offset: 0x3B811BC VA: 0x3B811BC
	private void RefreshClanApplyView() { }

	[IDTag(1)]
	// RVA: 0x3B81908 Offset: 0x3B81908 VA: 0x3B81908 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x3B81D1C Offset: 0x3B81D1C VA: 0x3B81D1C
	private void OnCommonFriendsButtonClick() { }

	// RVA: 0x3B81D9C Offset: 0x3B81D9C VA: 0x3B81D9C
	public void .ctor() { }

	// RVA: 0x3B81E40 Offset: 0x3B81E40 VA: 0x3B81E40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B81E48 Offset: 0x3B81E48 VA: 0x3B81E48
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B81E50 Offset: 0x3B81E50 VA: 0x3B81E50
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B81E58 Offset: 0x3B81E58 VA: 0x3B81E58
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B81E60 Offset: 0x3B81E60 VA: 0x3B81E60
	public void <>iFixBaseProxy_SetRead() { }

	// RVA: 0x3B81EBC Offset: 0x3B81EBC VA: 0x3B81EBC
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
