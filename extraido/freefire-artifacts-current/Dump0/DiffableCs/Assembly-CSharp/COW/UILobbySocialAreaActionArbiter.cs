// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbySocialAreaActionArbiter // TypeDefIndex: 27702
{

	// Fields
	private readonly UIHudLobbySocialAreaEventActionController m_UseBtnCtrl; // 0x10
	private readonly UIHudLobbySocialAreaEventActionController m_SubUse1Ctrl; // 0x18
	private readonly UIHudLobbySocialAreaTargetPlayerController m_TargetPlayerCtrl; // 0x20
	private UIHudLobbySocialAreaEventActionController.EEventActionType m_TriggerType; // 0x28
	private uint m_TriggerTargetId; // 0x2C
	private EventLogger.ESocialHubPersonalInfoTriggerSource m_TriggerSource; // 0x30
	private UIHudLobbySocialAreaEventActionController.EEventActionType m_RewardType; // 0x34
	private UIHudLobbySocialAreaEventActionController.EEventActionType m_RegionType; // 0x38
	private readonly List<uint> m_FollowMoveOwners; // 0x40
	private EventLogger.ESocialHubPersonalInfoTriggerSource m_FollowMoveSource; // 0x48
	private uint m_FollowMoveLoggedOwnerId; // 0x4C
	[CompilerGenerated]
	private bool <IsAnyActionVisible>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <HasPendingActionButton>k__BackingField; // 0x51
	[CompilerGenerated]
	private bool <IsFollowMoveVisible>k__BackingField; // 0x52
	private bool m_PlayerInfoActive; // 0x53
	private uint m_PlayerInfoTargetId; // 0x54
	private EventLogger.ESocialHubPersonalInfoTriggerSource m_PlayerInfoSource; // 0x58
	private bool m_IsCameraMode; // 0x5C

	// Properties
	public bool IsAnyActionVisible { get; set; }
	public bool HasPendingActionButton { get; set; }
	public bool IsFollowMoveVisible { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4EFA838 Offset: 0x4EFA838 VA: 0x4EFA838
	public bool get_IsAnyActionVisible() { }

	[CompilerGenerated]
	// RVA: 0x4EFA840 Offset: 0x4EFA840 VA: 0x4EFA840
	private void set_IsAnyActionVisible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4EFA848 Offset: 0x4EFA848 VA: 0x4EFA848
	public bool get_HasPendingActionButton() { }

	[CompilerGenerated]
	// RVA: 0x4EFA850 Offset: 0x4EFA850 VA: 0x4EFA850
	private void set_HasPendingActionButton(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4EFA858 Offset: 0x4EFA858 VA: 0x4EFA858
	public bool get_IsFollowMoveVisible() { }

	[CompilerGenerated]
	// RVA: 0x4EFA860 Offset: 0x4EFA860 VA: 0x4EFA860
	private void set_IsFollowMoveVisible(bool value) { }

	// RVA: 0x4EFA868 Offset: 0x4EFA868 VA: 0x4EFA868
	public void .ctor(UIHudLobbySocialAreaEventActionController useBtnCtrl, UIHudLobbySocialAreaEventActionController subUse1Ctrl, UIHudLobbySocialAreaTargetPlayerController targetPlayerCtrl) { }

	// RVA: 0x4EFA940 Offset: 0x4EFA940 VA: 0x4EFA940
	public void SetCameraMode(bool isCameraMode) { }

	// RVA: 0x4EFB3A8 Offset: 0x4EFB3A8 VA: 0x4EFB3A8
	private bool ShouldHideInCameraMode(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x4EFB41C Offset: 0x4EFB41C VA: 0x4EFB41C
	private bool ShouldBlockUseAndSubUse1ByPlayerState() { }

	// RVA: 0x4EFB5B4 Offset: 0x4EFB5B4 VA: 0x4EFB5B4
	private bool CanShowFollowMoveFallback(uint targetId) { }

	// RVA: 0x4EFB6E4 Offset: 0x4EFB6E4 VA: 0x4EFB6E4
	public void RefreshAction() { }

	// RVA: 0x4EFB744 Offset: 0x4EFB744 VA: 0x4EFB744
	public void SetTriggerAction(UIHudLobbySocialAreaEventActionController.EEventActionType rawType, uint targetId, EventLogger.ESocialHubPersonalInfoTriggerSource source) { }

	// RVA: 0x4EFB7D0 Offset: 0x4EFB7D0 VA: 0x4EFB7D0
	public void ClearTriggerAction() { }

	// RVA: 0x4EFB838 Offset: 0x4EFB838 VA: 0x4EFB838
	public void SetReward(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x4EFB8A4 Offset: 0x4EFB8A4 VA: 0x4EFB8A4
	public void SetRegion(UIHudLobbySocialAreaEventActionController.EEventActionType type) { }

	// RVA: 0x4EFB908 Offset: 0x4EFB908 VA: 0x4EFB908
	public void AddFollowMove(uint ownerId, EventLogger.ESocialHubPersonalInfoTriggerSource source) { }

	// RVA: 0x4EFBAA4 Offset: 0x4EFBAA4 VA: 0x4EFBAA4
	public void RemoveFollowMove(uint ownerId) { }

	// RVA: 0x4EFBB94 Offset: 0x4EFBB94 VA: 0x4EFBB94
	private void TryLogFollowMoveShown(uint targetId) { }

	// RVA: 0x4EFBD74 Offset: 0x4EFBD74 VA: 0x4EFBD74
	public void ShowPlayerInfo(uint targetId, EventLogger.ESocialHubPersonalInfoTriggerSource source) { }

	// RVA: 0x4EFBDF4 Offset: 0x4EFBDF4 VA: 0x4EFBDF4
	public void HidePlayerInfo() { }

	// RVA: 0x4EFBE54 Offset: 0x4EFBE54 VA: 0x4EFBE54
	public void HideAll() { }

	// RVA: 0x4EFBEFC Offset: 0x4EFBEFC VA: 0x4EFBEFC
	private INCBBPBGFOE GetPlayerTriggerSeatPhase(Player localPlayer) { }

	// RVA: 0x4EFC11C Offset: 0x4EFC11C VA: 0x4EFC11C
	private HMGPJFPFGNN GetPlayerTriggerSeatPlayerID(Player localPlayer) { }

	// RVA: 0x4EFA9BC Offset: 0x4EFA9BC VA: 0x4EFA9BC
	private void Refresh() { }
}
