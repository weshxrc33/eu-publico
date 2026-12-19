// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHexBRBuildTipsController : UIBaseController // TypeDefIndex: 16897
{

	// Fields
	private UIHexBRBuildTipsView m_View; // 0xB0
	private readonly List<UIHexBRBuildTipsItemController> m_Items; // 0xB8
	private const float HeightSpace = 40;
	private const int BgPadX = 24;
	private const int BgPadY = 10;
	private UIRoot m_UIRoot; // 0xC0

	// Methods

	// RVA: 0x1F98CC4 Offset: 0x1F98CC4 VA: 0x1F98CC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F98D70 Offset: 0x1F98D70 VA: 0x1F98D70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F98FF4 Offset: 0x1F98FF4 VA: 0x1F98FF4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F991EC Offset: 0x1F991EC VA: 0x1F991EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F99258 Offset: 0x1F99258 VA: 0x1F99258
	public void SetViewData(Vector3 itemPos, List<IHexBuildCardInfo> builds, Vector3 localPosOffset) { }

	// RVA: 0x1F9A060 Offset: 0x1F9A060 VA: 0x1F9A060
	public UIWidget GetBg() { }

	// RVA: 0x1F9A0D8 Offset: 0x1F9A0D8 VA: 0x1F9A0D8
	public void SetPanelDepth(int increaseDepth) { }

	// RVA: 0x1F99A54 Offset: 0x1F99A54 VA: 0x1F99A54
	private void FitBackground() { }

	// RVA: 0x1F99CB8 Offset: 0x1F99CB8 VA: 0x1F99CB8
	private void SetPosition(Vector3 itemPos, Vector3 localPosOffset) { }

	// RVA: 0x1F99060 Offset: 0x1F99060 VA: 0x1F99060
	private void ClearItems() { }

	// RVA: 0x1F9A1BC Offset: 0x1F9A1BC VA: 0x1F9A1BC
	public void .ctor() { }

	// RVA: 0x1F9A274 Offset: 0x1F9A274 VA: 0x1F9A274
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F9A27C Offset: 0x1F9A27C VA: 0x1F9A27C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F9A284 Offset: 0x1F9A284 VA: 0x1F9A284
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
