// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWorkshopMapItemController : UIBaseController // TypeDefIndex: 23923
{

	// Fields
	private UIWorkshopMapItemView m_View; // 0xB0
	public int ItemIdx; // 0xB8
	private Action m_ClickCallBack; // 0xC0
	private Texture2D m_OwnedCDNTexture; // 0xC8

	// Methods

	// RVA: 0x41DF9B0 Offset: 0x41DF9B0 VA: 0x41DF9B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x41DFA5C Offset: 0x41DFA5C VA: 0x41DFA5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41DFC70 Offset: 0x41DFC70 VA: 0x41DFC70 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x41DFCD4 Offset: 0x41DFCD4 VA: 0x41DFCD4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x41DFD38 Offset: 0x41DFD38 VA: 0x41DFD38 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x41D9D28 Offset: 0x41D9D28 VA: 0x41D9D28
	public void SetUISize(int width, int height) { }

	[IDTag(0)]
	// RVA: 0x41DA098 Offset: 0x41DA098 VA: 0x41DA098
	public void SetCDNData(string url) { }

	[IDTag(1)]
	// RVA: 0x41E02FC Offset: 0x41E02FC VA: 0x41E02FC
	public void SetCDNData(byte[] cdnData) { }

	// RVA: 0x41DFDB8 Offset: 0x41DFDB8 VA: 0x41DFDB8
	private void ReleaseOwnedCDNTexture() { }

	// RVA: 0x41DFFF4 Offset: 0x41DFFF4 VA: 0x41DFFF4
	private void ReleaseLocalMapTexture() { }

	// RVA: 0x41DA29C Offset: 0x41DA29C VA: 0x41DA29C
	public void SetGameMapData(SceneEditSlotInfo info, string defaultUrl) { }

	// RVA: 0x41DEC84 Offset: 0x41DEC84 VA: 0x41DEC84
	public void SetBtnClick(Action callback) { }

	// RVA: 0x41DF444 Offset: 0x41DF444 VA: 0x41DF444
	public void OnClick() { }

	// RVA: 0x41E0584 Offset: 0x41E0584 VA: 0x41E0584
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x41E060C Offset: 0x41E060C VA: 0x41E060C
	private void <SetCDNData>b__10_0() { }

	[CompilerGenerated]
	// RVA: 0x41E0700 Offset: 0x41E0700 VA: 0x41E0700
	private void <SetGameMapData>b__14_0() { }

	// RVA: 0x41E07F4 Offset: 0x41E07F4 VA: 0x41E07F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41E07FC Offset: 0x41E07FC VA: 0x41E07FC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x41E0804 Offset: 0x41E0804 VA: 0x41E0804
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x41E080C Offset: 0x41E080C VA: 0x41E080C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
