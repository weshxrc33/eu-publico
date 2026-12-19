// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAgeVerifyController : UIPopupWindowController // TypeDefIndex: 19726
{

	// Fields
	public UIAgeVerifyView m_View; // 0xF0
	public Action m_OnClose; // 0xF8
	private UIModelAntiAddiction m_AntiAddictionModel; // 0x100
	private EAntiAddiction.AgeState m_SelectedAge; // 0x108

	// Methods

	// RVA: 0x2D108D4 Offset: 0x2D108D4 VA: 0x2D108D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D10980 Offset: 0x2D10980 VA: 0x2D10980
	public void SetOnClose(Action onClose) { }

	// RVA: 0x2D109F0 Offset: 0x2D109F0 VA: 0x2D109F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D10D2C Offset: 0x2D10D2C VA: 0x2D10D2C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2D10F94 Offset: 0x2D10F94 VA: 0x2D10F94
	private void BindAndSend() { }

	// RVA: 0x2D1118C Offset: 0x2D1118C VA: 0x2D1118C
	private void Send() { }

	// RVA: 0x2D11278 Offset: 0x2D11278 VA: 0x2D11278
	private void OnLowAgeClick() { }

	// RVA: 0x2D112E0 Offset: 0x2D112E0 VA: 0x2D112E0
	private void OnHighAgeClick() { }

	// RVA: 0x2D11348 Offset: 0x2D11348 VA: 0x2D11348 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D11438 Offset: 0x2D11438 VA: 0x2D11438
	private void OnSkipClick() { }

	// RVA: 0x2D114A0 Offset: 0x2D114A0 VA: 0x2D114A0 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x2D11500 Offset: 0x2D11500 VA: 0x2D11500
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D11510 Offset: 0x2D11510 VA: 0x2D11510
	private void <Send>b__9_0() { }

	// RVA: 0x2D115B8 Offset: 0x2D115B8 VA: 0x2D115B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D115C0 Offset: 0x2D115C0 VA: 0x2D115C0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2D115C8 Offset: 0x2D115C8 VA: 0x2D115C8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2D115D0 Offset: 0x2D115D0 VA: 0x2D115D0
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
