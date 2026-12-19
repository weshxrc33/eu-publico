// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudReservationItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 21918
{

	// Fields
	private UIHudReservationItemView m_View; // 0xB0
	private UIModelTeamReserve m_Model; // 0xB8
	private FriendAccountInfo m_Friend; // 0xC0
	private UIModelLadderMatch m_ModelLadderMatch; // 0xC8
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xD0
	private UIModelGroup m_ModelGroup; // 0xD8
	private UIModelMapOpeningInfo m_ModelMapOpeningInfo; // 0xE0
	private string m_ReservationStr; // 0xE8
	private uint m_DelayCallExpired; // 0xF0
	private Vector3 m_DefaultRankScale; // 0xF4
	private bool m_IsMixGroup; // 0x100
	private bool m_IsMixGroupInvite; // 0x101
	private ulong m_MixGroupAccountId; // 0x108
	private float m_MixGroupTotalTime; // 0x110
	private float m_MixGroupStartTime; // 0x114

	// Methods

	// RVA: 0x385B3AC Offset: 0x385B3AC VA: 0x385B3AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x385B9E4 Offset: 0x385B9E4 VA: 0x385B9E4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x385B818 Offset: 0x385B818 VA: 0x385B818
	private void InitView() { }

	// RVA: 0x385BAAC Offset: 0x385BAAC VA: 0x385BAAC
	public void SetData(ulong id, ReserveReplyStatus status) { }

	// RVA: 0x385C12C Offset: 0x385C12C VA: 0x385C12C
	public void SetMixGroupInviteData(ulong inviterId, MixGroupInviteStatus status) { }

	// RVA: 0x385CB5C Offset: 0x385CB5C VA: 0x385CB5C
	public void SetMixGroupJoinData(ulong requesterId, MixGroupJoinStatus status) { }

	// RVA: 0x385C6F0 Offset: 0x385C6F0 VA: 0x385C6F0
	private void SetMixGroupData(ulong accountId, bool isInvite, FriendAccountInfo friendInfo, string titleKey, string contentText, UIModelTeamReserve.EReserveReplyStatus replyStatus, float expireTimeStamp) { }

	// RVA: 0x385CD20 Offset: 0x385CD20 VA: 0x385CD20
	private void OnAgreeBtnClick() { }

	// RVA: 0x385CDE8 Offset: 0x385CDE8 VA: 0x385CDE8
	private void OnRejectBtnClick() { }

	// RVA: 0x385BF48 Offset: 0x385BF48 VA: 0x385BF48
	private void SetPlayerInfo(FriendAccountInfo friendInfo, bool showGroupNum = true) { }

	// RVA: 0x385CEB4 Offset: 0x385CEB4 VA: 0x385CEB4
	private void SetRankIcon(FriendAccountInfo friendInfo) { }

	// RVA: 0x385D0E8 Offset: 0x385D0E8 VA: 0x385D0E8
	private void SetGroupNum(FriendAccountInfo friendInfo) { }

	// RVA: 0x385D30C Offset: 0x385D30C VA: 0x385D30C
	private void SetPlayerTag(FriendAccountInfo friendInfo) { }

	// RVA: 0x385C2D4 Offset: 0x385C2D4 VA: 0x385C2D4
	private string GetMixGroupInviteModeLabel(GroupInviteNtf inviteNtfData) { }

	// RVA: 0x385D45C Offset: 0x385D45C VA: 0x385D45C
	public static ResourceID GetResourceID() { }

	// RVA: 0x385D508 Offset: 0x385D508 VA: 0x385D508 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x385D714 Offset: 0x385D714 VA: 0x385D714 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x385D7AC Offset: 0x385D7AC VA: 0x385D7AC Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x385D844 Offset: 0x385D844 VA: 0x385D844
	public void .ctor() { }

	// RVA: 0x385D900 Offset: 0x385D900 VA: 0x385D900
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x385D908 Offset: 0x385D908 VA: 0x385D908
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 21916
{

	// Fields
	public ReserveReplyStatus status; // 0x10
	public UIHudReservationItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x385BF40 Offset: 0x385BF40 VA: 0x385BF40
	public void .ctor() { }

	// RVA: 0x385D910 Offset: 0x385D910 VA: 0x385D910
	internal void <SetData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 21917
{

	// Fields
	public float expireTimeStamp; // 0x10
	public UIHudReservationItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x385CD18 Offset: 0x385CD18 VA: 0x385CD18
	public void .ctor() { }

	// RVA: 0x385DB30 Offset: 0x385DB30 VA: 0x385DB30
	internal void <SetMixGroupData>b__0() { }
}
