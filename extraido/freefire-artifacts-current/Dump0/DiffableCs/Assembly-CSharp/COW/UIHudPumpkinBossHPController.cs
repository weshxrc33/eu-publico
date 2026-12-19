// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPumpkinBossHPController : UIHudNameBaseController // TypeDefIndex: 21843
{

	// Fields
	private UIHudPumpkinBossHPView m_View; // 0x108
	private NetworkAIPawn m_BindBoss; // 0x110
	private HMGPJFPFGNN m_BindBossID; // 0x118
	private HitDetectColliderHelper m_HeadCollider; // 0x130
	private uint m_LastKnownHp; // 0x138
	private float m_LastAttackedTime; // 0x13C
	private float m_HideIdleSeconds; // 0x140

	// Methods

	// RVA: 0x380BD74 Offset: 0x380BD74 VA: 0x380BD74
	public static ResourceID GetResourceID() { }

	// RVA: 0x380BE20 Offset: 0x380BE20 VA: 0x380BE20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x380C100 Offset: 0x380C100 VA: 0x380C100 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x380C2EC Offset: 0x380C2EC VA: 0x380C2EC
	private void OnBossDead(ulong id) { }

	// RVA: 0x380C464 Offset: 0x380C464 VA: 0x380C464
	public void BindBoss(HMGPJFPFGNN bossID) { }

	// RVA: 0x380C220 Offset: 0x380C220 VA: 0x380C220
	public void UnBindBoss() { }

	// RVA: 0x380C980 Offset: 0x380C980 VA: 0x380C980 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x380C9E0 Offset: 0x380C9E0 VA: 0x380C9E0
	private bool NeedShow() { }

	// RVA: 0x380CD00 Offset: 0x380CD00 VA: 0x380CD00 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x380D1E8 Offset: 0x380D1E8 VA: 0x380D1E8 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x380C77C Offset: 0x380C77C VA: 0x380C77C
	private static HitDetectColliderHelper FindHeadCollider(NetworkAIPawn boss) { }

	// RVA: 0x380D438 Offset: 0x380D438 VA: 0x380D438
	private void OnBossHpChanged(UiPveBossHpChangedContext ctx) { }

	// RVA: 0x380CE84 Offset: 0x380CE84 VA: 0x380CE84
	private void RefreshLastAttackedByHp() { }

	// RVA: 0x380D614 Offset: 0x380D614 VA: 0x380D614
	private void RefreshHpShowTimer(uint curHp) { }

	// RVA: 0x380C914 Offset: 0x380C914 VA: 0x380C914
	private void MarkBossAttacked(uint curHp) { }

	// RVA: 0x380CC6C Offset: 0x380CC6C VA: 0x380CC6C
	private bool IsIdleHideExpired() { }

	// RVA: 0x380CFC8 Offset: 0x380CFC8 VA: 0x380CFC8
	private void UpdateHP() { }

	// RVA: 0x380D698 Offset: 0x380D698 VA: 0x380D698
	public void .ctor() { }

	// RVA: 0x380D730 Offset: 0x380D730 VA: 0x380D730
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x380D738 Offset: 0x380D738 VA: 0x380D738
	public void <>iFixBaseProxy_LateUpdate() { }

	// RVA: 0x380D740 Offset: 0x380D740 VA: 0x380D740
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x380D748 Offset: 0x380D748 VA: 0x380D748
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x380D750 Offset: 0x380D750 VA: 0x380D750
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
