// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviterController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 16724
{

	// Fields
	private UIActivityV2FriendReunionInviterView m_View; // 0xB0
	private UIActivityV2FriendReunionInviterProgressController m_V2FriendReunionInviterProgressController; // 0xB8
	private UIActivityV2FriendReunionInviterRecallController m_V2FriendReunionInviterRecallController; // 0xC0
	private UIActivityV2FriendReunionInviterTeamController m_V2FriendReunionInviterTeamController; // 0xC8
	private UIActivityV2FriendReunionTitleController m_RecallTitle; // 0xD0
	private UIActivityV2FriendReunionTitleController m_TeamTitle; // 0xD8
	private UIModelFriendReunion m_ModelFriendReunion; // 0xE0
	private float m_NormalTeamTitlePosX; // 0xE8
	private float m_BigTypeTeamTitlePosX; // 0xEC
	private float m_RecallConPosX; // 0xF0
	private float m_TeamConPosX; // 0xF4

	// Methods

	// RVA: 0x1F0B384 Offset: 0x1F0B384 VA: 0x1F0B384
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F0B430 Offset: 0x1F0B430 VA: 0x1F0B430 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F0B9E8 Offset: 0x1F0B9E8 VA: 0x1F0B9E8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F0BA4C Offset: 0x1F0BA4C VA: 0x1F0BA4C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F0BAB0 Offset: 0x1F0BAB0 VA: 0x1F0BAB0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F0B6CC Offset: 0x1F0B6CC VA: 0x1F0B6CC
	private void InitView() { }

	// RVA: 0x1F0B944 Offset: 0x1F0B944 VA: 0x1F0B944
	private void RefreshView() { }

	// RVA: 0x1F0BB14 Offset: 0x1F0BB14 VA: 0x1F0BB14
	private void SetBottomUI(UIActivityV2FriendReunionInviterController.BottomUIType bottomUIType) { }

	// RVA: 0x1F0BBDC Offset: 0x1F0BBDC VA: 0x1F0BBDC
	private void SetBottomUIWithNone() { }

	// RVA: 0x1F0BE28 Offset: 0x1F0BE28 VA: 0x1F0BE28
	private void SetBottomUIWithBoth() { }

	// RVA: 0x1F0BEB0 Offset: 0x1F0BEB0 VA: 0x1F0BEB0
	private void SetBottomUIWithRecall() { }

	// RVA: 0x1F0C034 Offset: 0x1F0C034 VA: 0x1F0C034
	private void SetBottomUIWithTeam() { }

	// RVA: 0x1F0C578 Offset: 0x1F0C578 VA: 0x1F0C578
	private void RefreshRecallConWithBigType(bool flag) { }

	// RVA: 0x1F0CD8C Offset: 0x1F0CD8C VA: 0x1F0CD8C
	private void RefreshTeamConWithBigType(bool flag) { }

	// RVA: 0x1F0C1B8 Offset: 0x1F0C1B8 VA: 0x1F0C1B8
	private void RefreshRecallTitleWithBigTypee(bool flag) { }

	// RVA: 0x1F0C904 Offset: 0x1F0C904 VA: 0x1F0C904
	private void RefreshRecallTeamTitleWithBigType(bool flag) { }

	// RVA: 0x1F0DECC Offset: 0x1F0DECC VA: 0x1F0DECC Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F0DF58 Offset: 0x1F0DF58 VA: 0x1F0DF58 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F0E024 Offset: 0x1F0E024 VA: 0x1F0E024
	public void .ctor() { }

	// RVA: 0x1F0E02C Offset: 0x1F0E02C VA: 0x1F0E02C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F0E034 Offset: 0x1F0E034 VA: 0x1F0E034
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F0E03C Offset: 0x1F0E03C VA: 0x1F0E03C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F0E044 Offset: 0x1F0E044 VA: 0x1F0E044
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BottomUIType // TypeDefIndex: 16723
{

	// Fields
	public int value__; // 0x0
	public const UIActivityV2FriendReunionInviterController.BottomUIType None = 0;
	public const UIActivityV2FriendReunionInviterController.BottomUIType Both = 1;
	public const UIActivityV2FriendReunionInviterController.BottomUIType OnlyRecall = 2;
	public const UIActivityV2FriendReunionInviterController.BottomUIType OnlyTeam = 3;
}
