// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudRescureController : UIBaseController // TypeDefIndex: 21915
{

	// Fields
	private UIHudRescureView m_View; // 0xB0
	private HMGPJFPFGNN m_TargetResureID; // 0xB8
	private HMGPJFPFGNN m_TargetAssistableID; // 0xD0
	private Vector3 diffPos; // 0xE8
	private Vector3 currentPos; // 0xF4
	private Transform tr; // 0x100
	private bool m_ShowRescure; // 0x108
	private bool m_LastShowRescure; // 0x109
	private float m_AbandomLifeTime; // 0x10C
	private bool m_IsInAbandomLifeProcess; // 0x110
	private bool m_AbandomLifeEnable; // 0x111
	private bool m_HasThivaSkill; // 0x112
	private bool m_IsLocalPlayerThivaSkillInCD; // 0x113
	private BitArrayBoolean m_AbandonLifeVisibility; // 0x118
	private const uint ABANDONLIFE_VISIBILITY_NORMAL = 1;
	private const uint ABANDONLIFE_VISIBILITY_INACTION = 2;
	private VisualInstanceHolder m_RescueOtherBtnCustomVfxHolder; // 0x120
	private VisualInstanceHolder m_ProcessingRescueCustomVfxHolder; // 0x128
	private List<Player> m_TmpPendingPlayers; // 0x130
	private VisualInstanceHolder m_FrozenEffectHolder; // 0x138

	// Methods

	// RVA: 0x3856308 Offset: 0x3856308 VA: 0x3856308
	public static ResourceID GetResourceID() { }

	// RVA: 0x38563B4 Offset: 0x38563B4 VA: 0x38563B4 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3856414 Offset: 0x3856414 VA: 0x3856414
	public static bool DontDestroy() { }

	// RVA: 0x3856460 Offset: 0x3856460 VA: 0x3856460 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38566C4 Offset: 0x38566C4 VA: 0x38566C4 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3856D8C Offset: 0x3856D8C VA: 0x3856D8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38572C8 Offset: 0x38572C8 VA: 0x38572C8
	private void InternalCollectPendingPlayers(Player localPlayer, List<Player> pendingPlayers) { }

	// RVA: 0x38579EC Offset: 0x38579EC VA: 0x38579EC
	private void Update() { }

	// RVA: 0x3859818 Offset: 0x3859818 VA: 0x3859818
	public void ModifyRescurePos(Vector3 pos) { }

	// RVA: 0x3859FA4 Offset: 0x3859FA4 VA: 0x3859FA4
	public void SetChangePos(Vector3 pos) { }

	// RVA: 0x385A030 Offset: 0x385A030 VA: 0x385A030
	private void OnSkillThivaRescureRateTriggered(bool inCD) { }

	// RVA: 0x385A0A0 Offset: 0x385A0A0 VA: 0x385A0A0
	private void OnRescureBtnClicked() { }

	// RVA: 0x385A3B8 Offset: 0x385A3B8 VA: 0x385A3B8
	private void OnAssistBtnClicked() { }

	// RVA: 0x3859AD4 Offset: 0x3859AD4 VA: 0x3859AD4
	public void ShowFrozenEffect() { }

	// RVA: 0x385A658 Offset: 0x385A658 VA: 0x385A658
	private void OnAbandonLifeClicked() { }

	// RVA: 0x385AA70 Offset: 0x385AA70 VA: 0x385AA70
	private void OnPreparationCancel(GEvent param) { }

	// RVA: 0x385ACC8 Offset: 0x385ACC8 VA: 0x385ACC8
	private void OnHudSettingChanged() { }

	// RVA: 0x385AD88 Offset: 0x385AD88 VA: 0x385AD88
	private void OnDecreaseInPreparation(GEvent evt) { }

	// RVA: 0x385AFBC Offset: 0x385AFBC VA: 0x385AFBC
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x38598F4 Offset: 0x38598F4 VA: 0x38598F4
	private void CancelAbandomLife() { }

	// RVA: 0x385B1C0 Offset: 0x385B1C0 VA: 0x385B1C0
	private void OnCancelAbandon() { }

	// RVA: 0x3859C34 Offset: 0x3859C34 VA: 0x3859C34
	private void TryDisplayBuffCustomVfxWithContext(FOKNKIFOKJA context) { }

	// RVA: 0x3859EF0 Offset: 0x3859EF0 VA: 0x3859EF0
	private void TryHideBuffCustomVfx() { }

	// RVA: 0x3857204 Offset: 0x3857204 VA: 0x3857204
	private void ReleaseAllBuffCustomVfxHolders() { }

	// RVA: 0x38565E4 Offset: 0x38565E4 VA: 0x38565E4
	private void CheckUseInidaNoBloodStyle() { }

	// RVA: 0x385B220 Offset: 0x385B220 VA: 0x385B220
	public void .ctor() { }

	// RVA: 0x385B38C Offset: 0x385B38C VA: 0x385B38C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x385B394 Offset: 0x385B394 VA: 0x385B394
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x385B39C Offset: 0x385B39C VA: 0x385B39C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x385B3A4 Offset: 0x385B3A4 VA: 0x385B3A4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
