// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBaseGroupMemberInfoController : UIBaseController // TypeDefIndex: 19837
{

	// Fields
	protected static readonly float[] m_FakeMemberScale; // 0x0
	protected static readonly float[] m_PentaFakeMemberScale; // 0x8
	protected GroupMemberInfo m_MemInfo; // 0xB0
	protected UINewDownloadInfoController m_DownloadCtrl; // 0xB8
	protected GameObject TakePhotoMain; // 0xC0
	protected bool m_IsMute; // 0xC8
	protected bool m_IsReserveCtrl; // 0xC9
	protected bool m_IsRematchCtrl; // 0xCA

	// Properties
	public UINewDownloadInfoController DownloadCtrl { get; }
	public bool IsReserveCtrl { get; set; }
	public bool IsRematchCtrl { get; set; }
	public bool IsMute { get; set; }

	// Methods

	// RVA: 0x2D94074 Offset: 0x2D94074 VA: 0x2D94074
	public UINewDownloadInfoController get_DownloadCtrl() { }

	// RVA: 0x2D940D4 Offset: 0x2D940D4 VA: 0x2D940D4
	public bool get_IsReserveCtrl() { }

	// RVA: 0x2D94134 Offset: 0x2D94134 VA: 0x2D94134
	public void set_IsReserveCtrl(bool value) { }

	// RVA: 0x2D9419C Offset: 0x2D9419C VA: 0x2D9419C
	public bool get_IsRematchCtrl() { }

	// RVA: 0x2D941FC Offset: 0x2D941FC VA: 0x2D941FC
	public void set_IsRematchCtrl(bool value) { }

	// RVA: 0x2D94264 Offset: 0x2D94264 VA: 0x2D94264
	public bool get_IsMute() { }

	// RVA: 0x2D942C4 Offset: 0x2D942C4 VA: 0x2D942C4
	public void set_IsMute(bool value) { }

	// RVA: 0x2D9432C Offset: 0x2D9432C VA: 0x2D9432C
	public bool InVoiceRoom() { }

	// RVA: 0x2D94418 Offset: 0x2D94418 VA: 0x2D94418 Slot: 56
	public virtual GroupMemberInfo GetMemberInfo() { }

	// RVA: 0x2D94478 Offset: 0x2D94478 VA: 0x2D94478 Slot: 57
	public virtual void SetCallSignData(GroupMemberInfo memInfo) { }

	// RVA: 0x2D944DC Offset: 0x2D944DC VA: 0x2D944DC Slot: 58
	public virtual void RefreshTransferNodeView() { }

	// RVA: 0x2D94538 Offset: 0x2D94538 VA: 0x2D94538 Slot: 59
	public virtual void SetUIData(GroupMemberInfo memInfo, bool leader, int idx = 0) { }

	// RVA: 0x2D945B8 Offset: 0x2D945B8 VA: 0x2D945B8 Slot: 60
	public virtual void SetReserveUIData(GroupReservationShowInfo info, int idx = 0) { }

	// RVA: 0x2D94630 Offset: 0x2D94630 VA: 0x2D94630 Slot: 61
	public virtual void SetRematchUIData(RematchPlayer player, int idx = 0) { }

	// RVA: 0x2D946A8 Offset: 0x2D946A8 VA: 0x2D946A8 Slot: 62
	public virtual void SetMute(bool isMute) { }

	// RVA: 0x2D9470C Offset: 0x2D9470C VA: 0x2D9470C Slot: 63
	public virtual void RefreshProfile() { }

	// RVA: 0x2D94768 Offset: 0x2D94768 VA: 0x2D94768 Slot: 64
	public virtual void SetRelationshipState() { }

	// RVA: 0x2D947C4 Offset: 0x2D947C4 VA: 0x2D947C4 Slot: 65
	public virtual void SetFastMessageIconActive(bool isActive) { }

	// RVA: 0x2D94828 Offset: 0x2D94828 VA: 0x2D94828 Slot: 66
	public virtual void SetReadyState(bool ready, bool leader, bool isMixedGroupMemberInGameOrResult) { }

	// RVA: 0x2D948A8 Offset: 0x2D948A8 VA: 0x2D948A8 Slot: 67
	public virtual void SetFriendState(bool friend, UIBaseGroupMemberInfoController.InviteClickCallBack cb) { }

	// RVA: 0x2D94920 Offset: 0x2D94920 VA: 0x2D94920 Slot: 68
	public virtual void SetOptionalMapResState(EGroup.PlayerPatchOptionalResStatus status) { }

	// RVA: 0x2D94984 Offset: 0x2D94984 VA: 0x2D94984 Slot: 69
	public virtual void EnableInivte(bool v) { }

	// RVA: 0x2D949E8 Offset: 0x2D949E8 VA: 0x2D949E8 Slot: 70
	public virtual bool NeedScroll() { }

	// RVA: 0x2D94A44 Offset: 0x2D94A44 VA: 0x2D94A44 Slot: 71
	public virtual uint GetScrollCount() { }

	// RVA: 0x2D94AA0 Offset: 0x2D94AA0 VA: 0x2D94AA0 Slot: 72
	public virtual bool HasStreakScrollItem() { }

	// RVA: 0x2D94AFC Offset: 0x2D94AFC VA: 0x2D94AFC Slot: 73
	public virtual void StreakScroll(uint streakScrollIndex) { }

	// RVA: 0x2D94B60 Offset: 0x2D94B60 VA: 0x2D94B60 Slot: 74
	public virtual void ResetScroll() { }

	// RVA: 0x2D94BBC Offset: 0x2D94BBC VA: 0x2D94BBC Slot: 75
	public virtual void ResetMute() { }

	// RVA: 0x2D94C18 Offset: 0x2D94C18 VA: 0x2D94C18 Slot: 76
	public virtual void SetChatBubbleWorldPosition(Vector3 position) { }

	// RVA: 0x2D94CA4 Offset: 0x2D94CA4 VA: 0x2D94CA4 Slot: 77
	public virtual void SetLaunchTagPosAndScale(Vector3 pos, float scale) { }

	// RVA: 0x2D94D38 Offset: 0x2D94D38 VA: 0x2D94D38 Slot: 78
	public virtual void HideLaunchTag() { }

	// RVA: 0x2D94D94 Offset: 0x2D94D94 VA: 0x2D94D94 Slot: 79
	public virtual void DownLoadOneTeamateEquipment() { }

	// RVA: 0x2D94DF0 Offset: 0x2D94DF0 VA: 0x2D94DF0 Slot: 80
	public virtual float GetNeedDownloadSize() { }

	// RVA: 0x2D94E50 Offset: 0x2D94E50 VA: 0x2D94E50
	public void ShowTakePhotoMain(bool isShow) { }

	// RVA: 0x2D94F6C Offset: 0x2D94F6C VA: 0x2D94F6C
	public void .ctor() { }

	// RVA: 0x2D94FF4 Offset: 0x2D94FF4 VA: 0x2D94FF4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class InviteClickCallBack : MulticastDelegate // TypeDefIndex: 19836
{

	// Methods

	// RVA: 0x2D951AC Offset: 0x2D951AC VA: 0x2D951AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2D95250 Offset: 0x2D95250 VA: 0x2D95250 Slot: 13
	public virtual void Invoke(int member_idx, ulong account_id, string lock_region);

	// RVA: 0x2D95264 Offset: 0x2D95264 VA: 0x2D95264 Slot: 14
	public virtual IAsyncResult BeginInvoke(int member_idx, ulong account_id, string lock_region, AsyncCallback callback, object object);

	// RVA: 0x2D95354 Offset: 0x2D95354 VA: 0x2D95354 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
