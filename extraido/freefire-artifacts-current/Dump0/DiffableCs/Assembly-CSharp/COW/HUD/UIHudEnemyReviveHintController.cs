// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudEnemyReviveHintController : UIBaseController // TypeDefIndex: 32185
{

	// Fields
	private readonly Stack<UIHudEnemyReviveHintItemController> m_HintCtrlPool; // 0xB0
	private Dictionary<HMGPJFPFGNN, float> m_InvisibleQueue; // 0xB8
	private Dictionary<HMGPJFPFGNN, UIHudEnemyReviveHintItemController> m_VisibleQueue; // 0xC0
	private Dictionary<HMGPJFPFGNN, UIHud3DHint> m_VisibleQueue3D; // 0xC8
	private List<HMGPJFPFGNN> m_PlayerIdCache; // 0xD0
	private readonly float m_RangeSqr; // 0xD8
	private readonly float m_MaxDis; // 0xDC
	private readonly int MaxInvisiableDuration; // 0xE0
	private float m_LastUpdateInvisiableRevivedPlayerTs; // 0xE4

	// Methods

	// RVA: 0x556D2BC Offset: 0x556D2BC VA: 0x556D2BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x556D368 Offset: 0x556D368 VA: 0x556D368 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x556D494 Offset: 0x556D494 VA: 0x556D494 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x556D830 Offset: 0x556D830 VA: 0x556D830 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x556D89C Offset: 0x556D89C VA: 0x556D89C
	private void LateUpdate() { }

	// RVA: 0x556F110 Offset: 0x556F110 VA: 0x556F110
	private void OnPlayerRevive(uint playerId) { }

	// RVA: 0x556F2E4 Offset: 0x556F2E4 VA: 0x556F2E4
	private void OnPlayerStateChange(uint playerId) { }

	// RVA: 0x556F57C Offset: 0x556F57C VA: 0x556F57C
	private bool IsSnowOwlGliding(Player player) { }

	// RVA: 0x556D90C Offset: 0x556D90C VA: 0x556D90C
	private void UpdateInvisiableQueue() { }

	// RVA: 0x556DFAC Offset: 0x556DFAC VA: 0x556DFAC
	private void UpdateVisiableQueue() { }

	// RVA: 0x556E784 Offset: 0x556E784 VA: 0x556E784
	private void UpdateVisiableQueue3D() { }

	// RVA: 0x556D56C Offset: 0x556D56C VA: 0x556D56C
	private void RemoveAllHints() { }

	// RVA: 0x556F6C0 Offset: 0x556F6C0 VA: 0x556F6C0
	private void RemoveHintUI(HMGPJFPFGNN playerId) { }

	// RVA: 0x556FBEC Offset: 0x556FBEC VA: 0x556FBEC
	private void HideHintUI(HMGPJFPFGNN playerId) { }

	// RVA: 0x556F8C8 Offset: 0x556F8C8 VA: 0x556F8C8
	private void ShowHintUI(HMGPJFPFGNN playerId, float angle, float distance) { }

	// RVA: 0x556FD60 Offset: 0x556FD60 VA: 0x556FD60
	private void Remove3DHintUI(HMGPJFPFGNN playerId) { }

	// RVA: 0x556FF78 Offset: 0x556FF78 VA: 0x556FF78
	private void Hide3DHintUI(HMGPJFPFGNN playerId) { }

	// RVA: 0x55701D8 Offset: 0x55701D8 VA: 0x55701D8
	public void .ctor() { }

	// RVA: 0x5570424 Offset: 0x5570424 VA: 0x5570424
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x557042C Offset: 0x557042C VA: 0x557042C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x5570434 Offset: 0x5570434 VA: 0x5570434
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
