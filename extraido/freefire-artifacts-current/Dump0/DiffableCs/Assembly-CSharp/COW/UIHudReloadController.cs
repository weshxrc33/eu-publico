// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReloadController : UIHudButtonBaseController // TypeDefIndex: 21880
{

	// Fields
	private UIHudReloadView m_View; // 0xB8
	private UIHudWeaponAttributeTipsController m_TipCtrl; // 0xC0

	// Methods

	// RVA: 0x3831AD0 Offset: 0x3831AD0 VA: 0x3831AD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3831B7C Offset: 0x3831B7C VA: 0x3831B7C Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3831BDC Offset: 0x3831BDC VA: 0x3831BDC
	public static bool DontDestroy() { }

	// RVA: 0x3831C28 Offset: 0x3831C28 VA: 0x3831C28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3831DA4 Offset: 0x3831DA4 VA: 0x3831DA4 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3832054 Offset: 0x3832054 VA: 0x3832054
	public void RegisterPinMark(Action pinMark) { }

	// RVA: 0x3832118 Offset: 0x3832118 VA: 0x3832118 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3832338 Offset: 0x3832338 VA: 0x3832338 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x38323C0 Offset: 0x38323C0 VA: 0x38323C0
	public void ShowWarningTip(bool show) { }

	// RVA: 0x3832470 Offset: 0x3832470 VA: 0x3832470
	private void OnReloadTutorialShow(int tutorialEvent) { }

	// RVA: 0x3832578 Offset: 0x3832578 VA: 0x3832578
	private void ShowWeaponAttributeTips(bool show) { }

	// RVA: 0x3832A6C Offset: 0x3832A6C VA: 0x3832A6C
	public void Update() { }

	// RVA: 0x3832AE8 Offset: 0x3832AE8 VA: 0x3832AE8
	private void OnFootballGunGuideShow(int value) { }

	// RVA: 0x3832BE8 Offset: 0x3832BE8 VA: 0x3832BE8
	public void .ctor() { }

	// RVA: 0x3832BF0 Offset: 0x3832BF0 VA: 0x3832BF0
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3832BF8 Offset: 0x3832BF8 VA: 0x3832BF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3832C00 Offset: 0x3832C00 VA: 0x3832C00
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3832C08 Offset: 0x3832C08 VA: 0x3832C08
	public void <>iFixBaseProxy_OnUIDestory() { }
}
