// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudEvoGunKillCountController : UIBaseController // TypeDefIndex: 16676
{

	// Fields
	private UIHudEvoGunKillCountView m_View; // 0xB0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xB8
	private ResourceID m_VFXResId; // 0xC0
	private VisualInstanceHolder m_VFXHolder; // 0xC8

	// Methods

	// RVA: 0x1EADC5C Offset: 0x1EADC5C VA: 0x1EADC5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1EADD08 Offset: 0x1EADD08 VA: 0x1EADD08 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x1EADD68 Offset: 0x1EADD68 VA: 0x1EADD68
	public static bool DontDestroy() { }

	// RVA: 0x1EADDB4 Offset: 0x1EADDB4 VA: 0x1EADDB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1EADF30 Offset: 0x1EADF30 VA: 0x1EADF30 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1EADFF4 Offset: 0x1EADFF4 VA: 0x1EADFF4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1EAE190 Offset: 0x1EAE190 VA: 0x1EAE190
	public void SetKillCountView(uint weaponSkinID, uint killCount) { }

	// RVA: 0x1EAE88C Offset: 0x1EAE88C VA: 0x1EAE88C
	private VisualInstanceHolder EnsureVisualInstanceHolder() { }

	// RVA: 0x1EAE10C Offset: 0x1EAE10C VA: 0x1EAE10C
	private void TryReleasePreviousHolder() { }

	// RVA: 0x1EAE94C Offset: 0x1EAE94C VA: 0x1EAE94C
	public void .ctor() { }

	// RVA: 0x1EAEA28 Offset: 0x1EAEA28 VA: 0x1EAEA28
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x1EAEA30 Offset: 0x1EAEA30 VA: 0x1EAEA30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1EAEA38 Offset: 0x1EAEA38 VA: 0x1EAEA38
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1EAEA40 Offset: 0x1EAEA40 VA: 0x1EAEA40
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
