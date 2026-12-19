// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudHEXCSLeaderboardItemController : UIHudCSLeaderboardItemController // TypeDefIndex: 16294
{

	// Fields
	private const int BuildIconCount = 5;
	private const int BuildIconDepth = 23;
	private const int BuildTouchDepth = 30;
	private readonly List<UIHUDHEXBRBuildIconController> m_BuildIcons; // 0x198
	private UIHexBRBuildTipsController m_BuildTips; // 0x1A0

	// Methods

	// RVA: 0x1D0BFEC Offset: 0x1D0BFEC VA: 0x1D0BFEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D0C090 Offset: 0x1D0C090 VA: 0x1D0C090 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D0C164 Offset: 0x1D0C164 VA: 0x1D0C164 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1D0C2F4 Offset: 0x1D0C2F4 VA: 0x1D0C2F4 Slot: 56
	protected override void OnInitData(Player player) { }

	// RVA: 0x1D0C404 Offset: 0x1D0C404 VA: 0x1D0C404
	private void RefreshBuildIcons() { }

	// RVA: 0x1D0CC80 Offset: 0x1D0CC80 VA: 0x1D0CC80
	private void OnBuildIconPress(GameObject go, bool pressed) { }

	// RVA: 0x1D0CD08 Offset: 0x1D0CD08 VA: 0x1D0CD08
	private void ShowBuildTips() { }

	// RVA: 0x1D0C214 Offset: 0x1D0C214 VA: 0x1D0C214
	private void CloseBuildTips() { }

	// RVA: 0x1D0D31C Offset: 0x1D0D31C VA: 0x1D0D31C
	public void .ctor() { }

	// RVA: 0x1D0D3A8 Offset: 0x1D0D3A8 VA: 0x1D0D3A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D0D3B0 Offset: 0x1D0D3B0 VA: 0x1D0D3B0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1D0D3B8 Offset: 0x1D0D3B8 VA: 0x1D0D3B8
	public void <>iFixBaseProxy_OnInitData(Player P0) { }
}
