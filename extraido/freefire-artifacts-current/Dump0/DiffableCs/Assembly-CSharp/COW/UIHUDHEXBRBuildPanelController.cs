// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHEXBRBuildPanelController : UIBaseController // TypeDefIndex: 16907
{

	// Fields
	private UIHUDHEXBRBuildPanelView m_View; // 0xB0
	private List<UIHUDHEXBRBuildCardController> m_CardCtrls; // 0xB8
	private List<UIHUDHEXBRBuildIconController> m_SelectedIconCtrls; // 0xC0
	private Action m_OnHide; // 0xC8
	private bool m_IsChooseDelaying; // 0xD0
	private uint m_ChooseHideDelayId; // 0xD4
	private bool m_CardsContentShown; // 0xD8
	private byte m_LastShownSelectLv; // 0xD9
	private List<uint> m_LastShownCardIds; // 0xE0
	private bool m_WasHiddenByParentVisibility; // 0xE8
	private bool m_IsHexCS; // 0xE9
	private int m_LastCountdownSeconds; // 0xEC
	private MutableString m_CountdownTimeStr; // 0xF0
	private const int MaxSelectedSlotCount = 5;
	private const int CountdownRedSeconds = 10;
	private const string CountdownLocKey = "T_56_HJH_HEXCS_SELECT";
	private const string CountdownRedColorBegin = "[FF0000]";
	private const string CountdownColorEnd = "[-]";
	private const string CountdownTimeFormat = "{0:D2}:{1:D2}";
	private const string CountdownRedTimeFormat = "[FF0000]{0:D2}:{1:D2}[-]";
	private const float ChooseHideDelay = 0.4;
	private const string AnimInName = "UIFX_UIHUDHEXBRBuildPanel_In";
	private const string AnimOutName = "UIFX_UIHUDHEXBRBuildPanel_Out";

	// Methods

	// RVA: 0x1FA0EDC Offset: 0x1FA0EDC VA: 0x1FA0EDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FA0F90 Offset: 0x1FA0F90 VA: 0x1FA0F90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FA14F4 Offset: 0x1FA14F4 VA: 0x1FA14F4
	private void RegisterAutoCloseEvents() { }

	// RVA: 0x1FA1A64 Offset: 0x1FA1A64 VA: 0x1FA1A64
	private void TryAutoClose() { }

	// RVA: 0x1FA1B04 Offset: 0x1FA1B04 VA: 0x1FA1B04
	private void OnAutoClose() { }

	// RVA: 0x1FA1B64 Offset: 0x1FA1B64 VA: 0x1FA1B64
	private void OnAutoCloseByQuickChat(HudTrySendQuickChatContext ctx) { }

	// RVA: 0x1FA1BCC Offset: 0x1FA1BCC VA: 0x1FA1BCC
	private void OnAutoCloseByPlayerId(uint playerId) { }

	// RVA: 0x1FA1C34 Offset: 0x1FA1C34 VA: 0x1FA1C34
	private void OnAutoCloseByActiveSkillBtnDown(uint skillId) { }

	// RVA: 0x1FA1C9C Offset: 0x1FA1C9C VA: 0x1FA1C9C
	private void OnAutoCloseByGEvent(GEvent evt) { }

	// RVA: 0x1FA1D04 Offset: 0x1FA1D04 VA: 0x1FA1D04
	private void OnAutoCloseByPlayerFire(GEvent evt) { }

	// RVA: 0x1FA1F14 Offset: 0x1FA1F14 VA: 0x1FA1F14
	private void OnAutoCloseByBuildingGunFire(GEvent evt) { }

	// RVA: 0x1FA2124 Offset: 0x1FA2124 VA: 0x1FA2124
	private void OnAutoCloseByDragUseIceWall(bool dragUsed) { }

	// RVA: 0x1FA219C Offset: 0x1FA219C VA: 0x1FA219C
	private void OnAutoCloseBySighting(UiSightingStateChangedContext ctx) { }

	// RVA: 0x1FA223C Offset: 0x1FA223C VA: 0x1FA223C
	private void OnAutoCloseByGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x1FA2410 Offset: 0x1FA2410 VA: 0x1FA2410 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1FA2AD0 Offset: 0x1FA2AD0 VA: 0x1FA2AD0 Slot: 40
	public override void Hide() { }

	// RVA: 0x1FA30F4 Offset: 0x1FA30F4 VA: 0x1FA30F4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1FA3170 Offset: 0x1FA3170 VA: 0x1FA3170
	public void SetHideCallback(Action onHide) { }

	// RVA: 0x1FA31D8 Offset: 0x1FA31D8 VA: 0x1FA31D8
	public void OnParentVisibilityChanged(bool visible) { }

	// RVA: 0x1FA3384 Offset: 0x1FA3384 VA: 0x1FA3384
	public void SetViewData(bool forceEnterAnim = false) { }

	// RVA: 0x1FA33F4 Offset: 0x1FA33F4 VA: 0x1FA33F4
	private void HidePanelForInvalidData() { }

	// RVA: 0x1FA3548 Offset: 0x1FA3548 VA: 0x1FA3548
	private void HidePanelForHiddenState() { }

	// RVA: 0x1FA3078 Offset: 0x1FA3078 VA: 0x1FA3078
	private void NotifyHide() { }

	// RVA: 0x1FA36F4 Offset: 0x1FA36F4 VA: 0x1FA36F4
	private void OnCardChosen() { }

	// RVA: 0x1FA3C70 Offset: 0x1FA3C70 VA: 0x1FA3C70
	private void PlayInAnimation() { }

	// RVA: 0x1FA2E9C Offset: 0x1FA2E9C VA: 0x1FA2E9C
	private void ResetEnterPose() { }

	// RVA: 0x1FA3A0C Offset: 0x1FA3A0C VA: 0x1FA3A0C
	private void PlayOutAnimation() { }

	// RVA: 0x1FA3CF4 Offset: 0x1FA3CF4 VA: 0x1FA3CF4
	private void ReplayPanelAnimation(string clipName) { }

	// RVA: 0x1FA2CE0 Offset: 0x1FA2CE0 VA: 0x1FA2CE0
	private void StopAllAnimations() { }

	// RVA: 0x1FA3A90 Offset: 0x1FA3A90 VA: 0x1FA3A90
	private void PlayCardsOutAnimation() { }

	// RVA: 0x1FA3E88 Offset: 0x1FA3E88 VA: 0x1FA3E88
	private void OnChooseHideDelayEnd() { }

	// RVA: 0x1FA2BD0 Offset: 0x1FA2BD0 VA: 0x1FA2BD0
	private void CancelChooseHideDelay() { }

	// RVA: 0x1FA38B8 Offset: 0x1FA38B8 VA: 0x1FA38B8
	private void SetCardsInteractable(bool interactable) { }

	// RVA: 0x1FA2480 Offset: 0x1FA2480 VA: 0x1FA2480
	private void RefreshView(bool forceEnterAnim = false) { }

	// RVA: 0x1FA5038 Offset: 0x1FA5038 VA: 0x1FA5038
	private void Update() { }

	// RVA: 0x1FA4C48 Offset: 0x1FA4C48 VA: 0x1FA4C48
	private void RefreshCountdown() { }

	// RVA: 0x1FA3EEC Offset: 0x1FA3EEC VA: 0x1FA3EEC
	private bool IsReadOnlyDeathObserverState() { }

	// RVA: 0x1FA491C Offset: 0x1FA491C VA: 0x1FA491C
	private bool ShouldPlayCardEnterAnimation(int cardIndex, UIHUDHEXBRBuildPanelController.HexBRBuildCandidateData candidateCard, bool playPanelEnterAnim) { }

	// RVA: 0x1FA4A20 Offset: 0x1FA4A20 VA: 0x1FA4A20
	private void RememberShownCards(byte selectLv, List<UIHUDHEXBRBuildPanelController.HexBRBuildCandidateData> candidateCards) { }

	// RVA: 0x1FA2C88 Offset: 0x1FA2C88 VA: 0x1FA2C88
	private void ClearShownCardsState() { }

	// RVA: 0x1FA4010 Offset: 0x1FA4010 VA: 0x1FA4010
	private void RefreshSelectedIcons(Dictionary<byte, uint> selectedAttributes) { }

	// RVA: 0x1FA50F0 Offset: 0x1FA50F0 VA: 0x1FA50F0
	private List<IHexBuildCardInfo> BuildSelectedBuildDatas(Dictionary<byte, uint> selectedAttributes) { }

	// RVA: 0x1FA5520 Offset: 0x1FA5520 VA: 0x1FA5520
	private void EnsureSelectedIconControllers(int count) { }

	// RVA: 0x1FA4540 Offset: 0x1FA4540 VA: 0x1FA4540
	private void EnsureCardControllers(int count) { }

	// RVA: 0x1FA57C8 Offset: 0x1FA57C8 VA: 0x1FA57C8
	private IHexBuildCardInfo ResolveCardInfo(uint buildId) { }

	// RVA: 0x1FA42D8 Offset: 0x1FA42D8 VA: 0x1FA42D8
	private List<UIHUDHEXBRBuildPanelController.HexBRBuildCandidateData> BuildValidCandidateCards(List<uint> candidateIds) { }

	// RVA: 0x1FA5938 Offset: 0x1FA5938 VA: 0x1FA5938
	private void OnPendingAttributeUpdate() { }

	// RVA: 0x1FA599C Offset: 0x1FA599C VA: 0x1FA599C
	private void OnRerollResult() { }

	// RVA: 0x1FA5BB8 Offset: 0x1FA5BB8 VA: 0x1FA5BB8
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x1FA59FC Offset: 0x1FA59FC VA: 0x1FA59FC
	private void RefreshRerollTimes() { }

	// RVA: 0x1FA5C24 Offset: 0x1FA5C24 VA: 0x1FA5C24
	private void OnCloseButton() { }

	// RVA: 0x1FA5C98 Offset: 0x1FA5C98 VA: 0x1FA5C98
	public void .ctor() { }

	// RVA: 0x1FA5D30 Offset: 0x1FA5D30 VA: 0x1FA5D30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FA5D38 Offset: 0x1FA5D38 VA: 0x1FA5D38
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1FA5D40 Offset: 0x1FA5D40 VA: 0x1FA5D40
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x1FA5D48 Offset: 0x1FA5D48 VA: 0x1FA5D48
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class HexBRBuildCandidateData // TypeDefIndex: 16906
{

	// Fields
	public uint BuildId; // 0x10
	public byte SlotIndex; // 0x14

	// Methods

	// RVA: 0x1FA58FC Offset: 0x1FA58FC VA: 0x1FA58FC
	public void .ctor(uint buildId, byte slotIndex) { }
}
