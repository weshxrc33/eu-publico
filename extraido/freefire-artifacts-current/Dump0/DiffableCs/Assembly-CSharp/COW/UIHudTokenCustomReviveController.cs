// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTokenCustomReviveController : UIBaseController // TypeDefIndex: 22146
{

	// Fields
	private UIHudTokenCustomReviveView m_View; // 0xB0
	private bool m_IsCountdownActive; // 0xB8
	private UIColor[] m_TeammateColors; // 0xC0
	private bool m_UpdateProtectingState; // 0xC8
	private UIClickMask m_TipsMask; // 0xD0

	// Methods

	// RVA: 0x395DB34 Offset: 0x395DB34 VA: 0x395DB34
	public static ResourceID GetResourceID() { }

	// RVA: 0x395DBE0 Offset: 0x395DBE0 VA: 0x395DBE0
	public bool TryGetProtectStateIconWorldPos(out Vector3 worldPos) { }

	// RVA: 0x395DD38 Offset: 0x395DD38 VA: 0x395DD38 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x395E0F4 Offset: 0x395E0F4 VA: 0x395E0F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x395E248 Offset: 0x395E248 VA: 0x395E248 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x395E4DC Offset: 0x395E4DC VA: 0x395E4DC
	private void Update() { }

	// RVA: 0x395E554 Offset: 0x395E554 VA: 0x395E554
	private void RefreshProtectingState() { }

	// RVA: 0x395E718 Offset: 0x395E718 VA: 0x395E718
	public void SetView(GEvent evt) { }

	// RVA: 0x395EEC0 Offset: 0x395EEC0 VA: 0x395EEC0
	private void OnBtnClick(GameObject go) { }

	// RVA: 0x395E2E4 Offset: 0x395E2E4 VA: 0x395E2E4
	private void RefreshTipsPanel(bool isShow) { }

	// RVA: 0x395E1C4 Offset: 0x395E1C4 VA: 0x395E1C4
	private void DestroyTipsMask() { }

	// RVA: 0x395EA94 Offset: 0x395EA94 VA: 0x395EA94
	private void RefreshCountdownState(GEvent evt) { }

	// RVA: 0x395EF50 Offset: 0x395EF50 VA: 0x395EF50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x395EFD8 Offset: 0x395EFD8 VA: 0x395EFD8
	private void <RefreshTipsPanel>b__14_0() { }

	// RVA: 0x395EFE0 Offset: 0x395EFE0 VA: 0x395EFE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x395EFE8 Offset: 0x395EFE8 VA: 0x395EFE8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x395EFF0 Offset: 0x395EFF0 VA: 0x395EFF0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
