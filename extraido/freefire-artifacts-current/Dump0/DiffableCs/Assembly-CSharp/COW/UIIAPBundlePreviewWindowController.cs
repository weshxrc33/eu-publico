// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIIAPBundlePreviewWindowController : UIPopupWindowController // TypeDefIndex: 22328
{

	// Fields
	private UIIAPBundlePreviewWindowView m_View; // 0xF0
	private int m_ScreenshotIndex; // 0xF8
	private const float DELAY_DETAIL = 0.25;
	private const float DELAY_BACK = 0.5;
	private const float DELAY_SCREENSHOT = 1;
	private List<UIIAPBundlePreviewItemController> m_ItemControllers; // 0x100
	private List<IAPBundleStoreData> m_IAPBundles; // 0x108

	// Methods

	// RVA: 0x3A3BE28 Offset: 0x3A3BE28 VA: 0x3A3BE28
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A3BED4 Offset: 0x3A3BED4 VA: 0x3A3BED4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A3C2F4 Offset: 0x3A3C2F4 VA: 0x3A3C2F4
	private string ScreenshotFilePath(IAPBundleStoreData data) { }

	// RVA: 0x3A3C19C Offset: 0x3A3C19C VA: 0x3A3C19C
	private void TakeScreenshots(int index = 0) { }

	// RVA: 0x3A3C440 Offset: 0x3A3C440 VA: 0x3A3C440 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3A3C55C Offset: 0x3A3C55C VA: 0x3A3C55C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3A3C61C Offset: 0x3A3C61C VA: 0x3A3C61C
	private void ClearItemControllers() { }

	// RVA: 0x3A3C814 Offset: 0x3A3C814 VA: 0x3A3C814
	private void UpdateItemControllers() { }

	// RVA: 0x3A3CFF4 Offset: 0x3A3CFF4 VA: 0x3A3CFF4
	private void OnItemClick(IAPBundleStoreData data) { }

	// RVA: 0x3A3C13C Offset: 0x3A3C13C VA: 0x3A3C13C
	private void UpdateData() { }

	// RVA: 0x3A3D118 Offset: 0x3A3D118 VA: 0x3A3D118
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A3D200 Offset: 0x3A3D200 VA: 0x3A3D200
	private void <AfterScreenshot>b__9_0() { }

	// RVA: 0x3A3D314 Offset: 0x3A3D314 VA: 0x3A3D314
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A3D31C Offset: 0x3A3D31C VA: 0x3A3D31C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3A3D324 Offset: 0x3A3D324 VA: 0x3A3D324
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22325
{

	// Fields
	public static readonly UIIAPBundlePreviewWindowController.<>c <>9; // 0x0
	public static Comparison<IAPBundleStoreData> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x3A3D32C Offset: 0x3A3D32C VA: 0x3A3D32C
	private static void .cctor() { }

	// RVA: 0x3A3D390 Offset: 0x3A3D390 VA: 0x3A3D390
	public void .ctor() { }

	// RVA: 0x3A3D398 Offset: 0x3A3D398 VA: 0x3A3D398
	internal int <UpdateItemControllers>b__14_0(IAPBundleStoreData a, IAPBundleStoreData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 22326
{

	// Fields
	public int[] reviewList; // 0x10

	// Methods

	// RVA: 0x3A3CFAC Offset: 0x3A3CFAC VA: 0x3A3CFAC
	public void .ctor() { }

	// RVA: 0x3A3D3C0 Offset: 0x3A3D3C0 VA: 0x3A3D3C0
	internal bool <UpdateItemControllers>b__1(IAPBundleStoreData d) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 22327
{

	// Fields
	public int index; // 0x10
	public UIIAPBundlePreviewWindowController <>4__this; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x3A3C438 Offset: 0x3A3C438 VA: 0x3A3C438
	public void .ctor() { }

	// RVA: 0x3A3D430 Offset: 0x3A3D430 VA: 0x3A3D430
	internal void <TakeScreenshots>b__0() { }

	// RVA: 0x3A3D5A0 Offset: 0x3A3D5A0 VA: 0x3A3D5A0
	internal void <TakeScreenshots>b__1() { }
}
