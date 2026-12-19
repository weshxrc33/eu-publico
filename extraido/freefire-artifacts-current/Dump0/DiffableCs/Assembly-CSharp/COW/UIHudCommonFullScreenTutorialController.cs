// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCommonFullScreenTutorialController : UIPopupWindowController // TypeDefIndex: 21250
{

	// Fields
	private UIHudCommonFullScreenTutorialView m_View; // 0xF0
	private uint m_BtnEnabledDelayCall; // 0xF8
	private Action m_CloseCallBack; // 0x100
	private bool m_CloseEnabled; // 0x108
	private int m_StartCountDown; // 0x10C
	private const int MASK_CLOSE_TIME = 3;

	// Methods

	// RVA: 0x349B310 Offset: 0x349B310 VA: 0x349B310
	public static ResourceID GetResourceID() { }

	// RVA: 0x349B3BC Offset: 0x349B3BC VA: 0x349B3BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x349B7B0 Offset: 0x349B7B0 VA: 0x349B7B0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x349B880 Offset: 0x349B880 VA: 0x349B880
	private void OnMaskBtnClick() { }

	// RVA: 0x349B924 Offset: 0x349B924 VA: 0x349B924
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x349B92C Offset: 0x349B92C VA: 0x349B92C
	private void <OnUIInit>b__7_0() { }

	// RVA: 0x349BB3C Offset: 0x349BB3C VA: 0x349BB3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x349BB44 Offset: 0x349BB44 VA: 0x349BB44
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
