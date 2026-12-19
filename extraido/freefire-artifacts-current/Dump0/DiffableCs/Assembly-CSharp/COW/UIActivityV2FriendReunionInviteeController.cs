// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviteeController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 16719
{

	// Fields
	private UIActivityV2FriendReunionInviteeView m_View; // 0xB0
	private UIModelFriendReunion m_ModelFriendReunion; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private List<UIActivityV2FriendReunionInviteeMissionController> m_V2FriendReunionInviteeMissionControllers; // 0xC8
	private UIActivityV2FriendReunionTitleController m_RecallTitle; // 0xD0
	private UIActivityV2FriendReunionTitleController m_RewardTitle; // 0xD8
	private List<UIActivityV2FriendReunionInviteeRecallItemController> m_V2FriendReunionInviteeRecallItemControllers; // 0xE0
	private UIActivityV2FriendReunionInviteeRecallItemController m_SuccessBindCtrl; // 0xE8
	private List<FriendReunionInviterData> m_FriendReunionInviterDatas; // 0xF0

	// Methods

	// RVA: 0x1F05D0C Offset: 0x1F05D0C VA: 0x1F05D0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F05DB8 Offset: 0x1F05DB8 VA: 0x1F05DB8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F06188 Offset: 0x1F06188 VA: 0x1F06188 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F061EC Offset: 0x1F061EC VA: 0x1F061EC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F06250 Offset: 0x1F06250 VA: 0x1F06250 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F060E0 Offset: 0x1F060E0 VA: 0x1F060E0
	private void RefreshView() { }

	// RVA: 0x1F062B4 Offset: 0x1F062B4 VA: 0x1F062B4
	private void SetRecallTitle() { }

	// RVA: 0x1F077F4 Offset: 0x1F077F4 VA: 0x1F077F4
	private void SetRewardTitle() { }

	// RVA: 0x1F068A8 Offset: 0x1F068A8 VA: 0x1F068A8
	private void SetReCallItems() { }

	// RVA: 0x1F07CC0 Offset: 0x1F07CC0 VA: 0x1F07CC0
	private void SetRewardMission() { }

	// RVA: 0x1F08A94 Offset: 0x1F08A94 VA: 0x1F08A94
	private void OnOpenCallBackWnd() { }

	// RVA: 0x1F08CB8 Offset: 0x1F08CB8 VA: 0x1F08CB8
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x1F08D30 Offset: 0x1F08D30 VA: 0x1F08D30 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F08DEC Offset: 0x1F08DEC VA: 0x1F08DEC Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F0903C Offset: 0x1F0903C VA: 0x1F0903C
	public void .ctor() { }

	// RVA: 0x1F09170 Offset: 0x1F09170 VA: 0x1F09170
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F09178 Offset: 0x1F09178 VA: 0x1F09178
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F09180 Offset: 0x1F09180 VA: 0x1F09180
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F09188 Offset: 0x1F09188 VA: 0x1F09188
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TableSortType // TypeDefIndex: 16717
{

	// Fields
	public int value__; // 0x0
	public const UIActivityV2FriendReunionInviteeController.TableSortType None = 0;
	public const UIActivityV2FriendReunionInviteeController.TableSortType RecallTitle = 1;
	public const UIActivityV2FriendReunionInviteeController.TableSortType RecallItem = 2;
	public const UIActivityV2FriendReunionInviteeController.TableSortType RewardTitle = 3;
	public const UIActivityV2FriendReunionInviteeController.TableSortType RewardItem = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16718
{

	// Fields
	public static readonly UIActivityV2FriendReunionInviteeController.<>c <>9; // 0x0
	public static Action <>9__17_0; // 0x8

	// Methods

	// RVA: 0x1F09190 Offset: 0x1F09190 VA: 0x1F09190
	private static void .cctor() { }

	// RVA: 0x1F091F4 Offset: 0x1F091F4 VA: 0x1F091F4
	public void .ctor() { }

	// RVA: 0x1F091FC Offset: 0x1F091FC VA: 0x1F091FC
	internal void <SetRewardTitle>b__17_0() { }
}
