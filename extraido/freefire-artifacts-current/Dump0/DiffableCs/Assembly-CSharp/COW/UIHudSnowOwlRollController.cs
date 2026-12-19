// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSnowOwlRollController : UIBaseController // TypeDefIndex: 22050
{

	// Fields
	private UIHudSnowOwlRollView m_View; // 0xB0
	private Player m_Player; // 0xB8
	private float m_LastRollCooldownTipsTime; // 0xC0
	private EntityVisualEffectManager m_VisualEffectManager; // 0xC8
	private uint m_RollReadyVfxUniqueID; // 0xD0

	// Methods

	// RVA: 0x38EB7DC Offset: 0x38EB7DC VA: 0x38EB7DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x38EB890 Offset: 0x38EB890 VA: 0x38EB890 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38EBE20 Offset: 0x38EBE20 VA: 0x38EBE20 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38EC05C Offset: 0x38EC05C VA: 0x38EC05C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38EC138 Offset: 0x38EC138 VA: 0x38EC138 Slot: 34
	protected override void OnUIActiveGroupSwitch(UInt128 activeGroup) { }

	// RVA: 0x38EBB50 Offset: 0x38EBB50 VA: 0x38EBB50
	private void BindLocalPlayer() { }

	// RVA: 0x38EC45C Offset: 0x38EC45C VA: 0x38EC45C
	private void Update() { }

	// RVA: 0x38EC1C8 Offset: 0x38EC1C8 VA: 0x38EC1C8
	private void RefreshState(Player.DPOJFHJMAPD state) { }

	// RVA: 0x38EC560 Offset: 0x38EC560 VA: 0x38EC560
	private void RefreshRollVfx(bool enabled) { }

	// RVA: 0x38EBFE0 Offset: 0x38EBFE0 VA: 0x38EBFE0
	private void ReleaseRollVfx() { }

	// RVA: 0x38EC760 Offset: 0x38EC760 VA: 0x38EC760
	private void OnBtnClick() { }

	// RVA: 0x38ECB50 Offset: 0x38ECB50 VA: 0x38ECB50
	public void .ctor() { }

	// RVA: 0x38ECBD8 Offset: 0x38ECBD8 VA: 0x38ECBD8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38ECBE0 Offset: 0x38ECBE0 VA: 0x38ECBE0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x38ECBE8 Offset: 0x38ECBE8 VA: 0x38ECBE8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x38ECBF0 Offset: 0x38ECBF0 VA: 0x38ECBF0
	public void <>iFixBaseProxy_OnUIActiveGroupSwitch(UInt128 P0) { }
}
