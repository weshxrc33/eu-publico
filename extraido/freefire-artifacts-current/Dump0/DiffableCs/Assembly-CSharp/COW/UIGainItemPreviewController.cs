// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGainItemPreviewController : UIPreviewNavigationController // TypeDefIndex: 20938
{

	// Fields
	private uint m_previewItemId; // 0x14C
	private UIGainItemPreviewView m_View; // 0x150
	private CSSharedItemData m_ItemData; // 0x158
	private UIUtils.ScreenshotType m_CurrentScreenshotType; // 0x160

	// Methods

	// RVA: 0x32F9CB4 Offset: 0x32F9CB4 VA: 0x32F9CB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x32F9D60 Offset: 0x32F9D60 VA: 0x32F9D60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32FA388 Offset: 0x32FA388 VA: 0x32FA388 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x32FA4A8 Offset: 0x32FA4A8 VA: 0x32FA4A8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x32FA50C Offset: 0x32FA50C VA: 0x32FA50C
	private void OnShareBtnClick() { }

	// RVA: 0x32FA668 Offset: 0x32FA668 VA: 0x32FA668
	private void OnClose() { }

	// RVA: 0x32FA20C Offset: 0x32FA20C VA: 0x32FA20C
	private void RefreshUserInfo() { }

	[IDTag(2)]
	// RVA: 0x32FA758 Offset: 0x32FA758 VA: 0x32FA758
	private void UpdateHeadshot() { }

	[IDTag(1)]
	// RVA: 0x32FA948 Offset: 0x32FA948 VA: 0x32FA948
	private void UpdateHeadshot(uint iid) { }

	[IDTag(0)]
	// RVA: 0x32FAA38 Offset: 0x32FAA38 VA: 0x32FAA38
	private void UpdateHeadshot(HeadPicData data) { }

	// RVA: 0x32FAB60 Offset: 0x32FAB60 VA: 0x32FAB60 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x32FAC14 Offset: 0x32FAC14 VA: 0x32FAC14 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x32FAD10 Offset: 0x32FAD10 VA: 0x32FAD10
	private void OnShowPreview(uint id, int value1) { }

	// RVA: 0x32FAE48 Offset: 0x32FAE48 VA: 0x32FAE48
	private void SetRare() { }

	// RVA: 0x32FB014 Offset: 0x32FB014 VA: 0x32FB014
	private void _ShowPreview() { }

	// RVA: 0x32FB0E8 Offset: 0x32FB0E8 VA: 0x32FB0E8 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x32FB150 Offset: 0x32FB150 VA: 0x32FB150 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x32FB1B0 Offset: 0x32FB1B0 VA: 0x32FB1B0
	public void .ctor() { }

	// RVA: 0x32FB1C0 Offset: 0x32FB1C0 VA: 0x32FB1C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x32FB1C8 Offset: 0x32FB1C8 VA: 0x32FB1C8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32FB1D0 Offset: 0x32FB1D0 VA: 0x32FB1D0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x32FB1D8 Offset: 0x32FB1D8 VA: 0x32FB1D8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x32FB1E0 Offset: 0x32FB1E0 VA: 0x32FB1E0
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
