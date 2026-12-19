// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGameShowInfoController : UIBaseController // TypeDefIndex: 21415
{

	// Fields
	private uint m_ShowinfodelayCall; // 0xAC
	private UIHudGameShowInfoView m_View; // 0xB0
	public Dictionary<int, UIHudGameShowInfoStyleController> m_StyleCtrlDict; // 0xB8

	// Methods

	// RVA: 0x35711E4 Offset: 0x35711E4 VA: 0x35711E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3571290 Offset: 0x3571290 VA: 0x3571290 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x357142C Offset: 0x357142C VA: 0x357142C
	public void SetUIdata(EGameShowStyle style, string introKey = "", string introDeatil = "", float duration = 2) { }

	// RVA: 0x3571D74 Offset: 0x3571D74 VA: 0x3571D74 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3571E3C Offset: 0x3571E3C VA: 0x3571E3C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3571F04 Offset: 0x3571F04 VA: 0x3571F04
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3571FBC Offset: 0x3571FBC VA: 0x3571FBC
	private void <SetUIdata>b__5_0() { }

	// RVA: 0x3571FF0 Offset: 0x3571FF0 VA: 0x3571FF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3571FF8 Offset: 0x3571FF8 VA: 0x3571FF8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3572000 Offset: 0x3572000 VA: 0x3572000
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
