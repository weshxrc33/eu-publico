// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICdnGuideController : UIPopupWindowController // TypeDefIndex: 19955
{

	// Fields
	private UICdnGuideView m_View; // 0xF0
	private int m_CurIndex; // 0xF8
	private List<string> m_Urls; // 0x100
	private List<string> m_Keys; // 0x108
	private Action m_CloseAction; // 0x110

	// Methods

	// RVA: 0x2E6E2E8 Offset: 0x2E6E2E8 VA: 0x2E6E2E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E6E394 Offset: 0x2E6E394 VA: 0x2E6E394 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E6E6F0 Offset: 0x2E6E6F0 VA: 0x2E6E6F0
	public void SetUrl(List<string> urls, ECdnGuideBGType bgType, int defaultIndex = 0, List<string> keys) { }

	// RVA: 0x2E6EB6C Offset: 0x2E6EB6C VA: 0x2E6EB6C
	private void SetCDNBG(ECdnGuideBGType bgType) { }

	// RVA: 0x2E6EBF4 Offset: 0x2E6EBF4 VA: 0x2E6EBF4
	private void OnBtnLeftClick() { }

	// RVA: 0x2E6EDB8 Offset: 0x2E6EDB8 VA: 0x2E6EDB8
	private void OnBtnRightClick() { }

	// RVA: 0x2E6E97C Offset: 0x2E6E97C VA: 0x2E6E97C
	private void UpdateLabelTip(int index) { }

	// RVA: 0x2E6EF80 Offset: 0x2E6EF80 VA: 0x2E6EF80
	private void OnCloseClick() { }

	// RVA: 0x2E6EFE4 Offset: 0x2E6EFE4 VA: 0x2E6EFE4
	public void SetCloseCallback(Action action) { }

	// RVA: 0x2E6F04C Offset: 0x2E6F04C VA: 0x2E6F04C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E6F0E4 Offset: 0x2E6F0E4 VA: 0x2E6F0E4
	public void .ctor() { }

	// RVA: 0x2E6F0EC Offset: 0x2E6F0EC VA: 0x2E6F0EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E6F0F4 Offset: 0x2E6F0F4 VA: 0x2E6F0F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
