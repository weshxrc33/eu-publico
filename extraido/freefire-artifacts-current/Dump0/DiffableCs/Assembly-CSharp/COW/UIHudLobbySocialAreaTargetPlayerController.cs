// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudLobbySocialAreaTargetPlayerController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17459
{

	// Fields
	private UIHudLobbySocialAreaTargetPlayerView m_View; // 0xB0
	private UIHudLobbySocialAreaTargetPlayerInfoController m_TargetPlayerInfoCtrl; // 0xB8
	private Player m_BindPlayer; // 0xC0
	private bool m_IsFriend; // 0xC8
	private bool m_HasRequestedAddFriend; // 0xC9
	private bool m_HasInvitedToTeam; // 0xCA
	private UINewDownloadInfoController m_DownloadCtrl; // 0xD0
	private List<ResourceID> m_needDownLoadTeammateResList; // 0xD8
	private List<ResourceID> m_workingResList; // 0xE0
	private UIModelOptionalDownload m_ModelOptionalDownload; // 0xE8
	private UIModelGroup m_ModelGroup; // 0xF0
	private EventLogger.ESocialHubPersonalInfoTriggerSource m_Source; // 0xF8
	private ulong m_LastAddFriendTriggerAccountId; // 0x100
	private ulong m_LastGroupInviteTriggerAccountId; // 0x108
	private uint m_LastBindPlayerId; // 0x110
	private EventLogger.ESocialHubPersonalInfoTriggerSource m_LastBindSource; // 0x114

	// Methods

	// RVA: 0x22697B0 Offset: 0x22697B0 VA: 0x22697B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2269864 Offset: 0x2269864 VA: 0x2269864 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2269C44 Offset: 0x2269C44 VA: 0x2269C44
	private void InitUI() { }

	// RVA: 0x2269E0C Offset: 0x2269E0C VA: 0x2269E0C
	public void BindPlayer(uint playerID, EventLogger.ESocialHubPersonalInfoTriggerSource source) { }

	// RVA: 0x226A1A0 Offset: 0x226A1A0 VA: 0x226A1A0
	public void UnbindPlayer() { }

	// RVA: 0x226A3A8 Offset: 0x226A3A8 VA: 0x226A3A8
	private void RefreshPriorityUI() { }

	// RVA: 0x226A768 Offset: 0x226A768 VA: 0x226A768
	private bool CanShowTeamBtn() { }

	// RVA: 0x226AF60 Offset: 0x226AF60 VA: 0x226AF60
	private bool IsLobbySocialAreaRoomMode() { }

	// RVA: 0x226B090 Offset: 0x226B090 VA: 0x226B090
	private void OnPlayerAddBtnClick() { }

	// RVA: 0x226B2A0 Offset: 0x226B2A0 VA: 0x226B2A0
	private void OnTeamBtnClick() { }

	// RVA: 0x226B4DC Offset: 0x226B4DC VA: 0x226B4DC
	private bool TryCreateGroupAndInvite() { }

	// RVA: 0x226B898 Offset: 0x226B898 VA: 0x226B898
	private bool TryUpgradeGroupAndInvite() { }

	// RVA: 0x226B6D4 Offset: 0x226B6D4 VA: 0x226B6D4
	private void SendGroupInvite() { }

	// RVA: 0x226BB24 Offset: 0x226BB24 VA: 0x226BB24 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x226BC10 Offset: 0x226BC10 VA: 0x226BC10 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x226BE64 Offset: 0x226BE64 VA: 0x226BE64
	private void OnGroupInviteSent(ulong invitedAccountId) { }

	// RVA: 0x226A988 Offset: 0x226A988 VA: 0x226A988
	private bool TryBuildDownloadResList() { }

	// RVA: 0x226AD64 Offset: 0x226AD64 VA: 0x226AD64
	private void ApplyDownloadContent() { }

	// RVA: 0x226C394 Offset: 0x226C394 VA: 0x226C394
	private void EnsureDownloadCtrl() { }

	// RVA: 0x226BF78 Offset: 0x226BF78 VA: 0x226BF78
	private static List<uint> GetItemIdsNeedDownLoadFromTeammate(BaseProfileInfo profile) { }

	// RVA: 0x226C784 Offset: 0x226C784 VA: 0x226C784
	public float GetNeedDownloadSize() { }

	// RVA: 0x226C92C Offset: 0x226C92C VA: 0x226C92C
	public void DownLoadOneTeamateEquipment() { }

	// RVA: 0x226CAFC Offset: 0x226CAFC VA: 0x226CAFC
	private void DownLoadOneTeamateEquipmentClick() { }

	// RVA: 0x226CBC4 Offset: 0x226CBC4 VA: 0x226CBC4
	private void DownLoadAllTeamateEquipmentClick() { }

	// RVA: 0x226CD18 Offset: 0x226CD18 VA: 0x226CD18
	private void OnClickDownloadBtn() { }

	// RVA: 0x226C600 Offset: 0x226C600 VA: 0x226C600
	private static bool IsSameResList(List<ResourceID> a, List<ResourceID> b) { }

	// RVA: 0x226A6C4 Offset: 0x226A6C4 VA: 0x226A6C4
	private void RefreshCameraModeVisibility() { }

	// RVA: 0x226D5C8 Offset: 0x226D5C8 VA: 0x226D5C8
	public void .ctor() { }

	// RVA: 0x226D680 Offset: 0x226D680 VA: 0x226D680
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17458
{

	// Fields
	public static readonly UIHudLobbySocialAreaTargetPlayerController.<>c <>9; // 0x0
	public static Comparison<ResourceID> <>9__32_0; // 0x8

	// Methods

	// RVA: 0x226D688 Offset: 0x226D688 VA: 0x226D688
	private static void .cctor() { }

	// RVA: 0x226D6EC Offset: 0x226D6EC VA: 0x226D6EC
	public void .ctor() { }

	// RVA: 0x226D6F4 Offset: 0x226D6F4 VA: 0x226D6F4
	internal int <TryBuildDownloadResList>b__32_0(ResourceID a, ResourceID b) { }
}
