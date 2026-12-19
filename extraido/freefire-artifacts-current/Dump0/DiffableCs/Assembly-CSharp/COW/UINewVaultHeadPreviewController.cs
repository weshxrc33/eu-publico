// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewVaultHeadPreviewController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22866
{

	// Fields
	private UINewVaultHeadPreviewView m_View; // 0xB0
	private UIBaseProfileInfoController m_ProfilePreview; // 0xB8
	private UIModelCollection m_modelCollection; // 0xC0
	private UINewDownloadInfoController m_DownloadCtrl; // 0xC8
	private uint m_HeadID; // 0xD0
	private uint m_PinID; // 0xD4
	private uint m_BannerID; // 0xD8
	private bool m_NeedDownload; // 0xDC
	private UIModelNewVault.eSecondTab m_SecondTab; // 0xE0

	// Methods

	// RVA: 0x3CF8B34 Offset: 0x3CF8B34 VA: 0x3CF8B34
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CF8BE0 Offset: 0x3CF8BE0 VA: 0x3CF8BE0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CF9180 Offset: 0x3CF9180 VA: 0x3CF9180
	public void SetProfilePreviewPos(UIModelNewVault.eSecondTab secondTab) { }

	// RVA: 0x3CF8EDC Offset: 0x3CF8EDC VA: 0x3CF8EDC
	private void UpdatePreview() { }

	// RVA: 0x3CF937C Offset: 0x3CF937C VA: 0x3CF937C
	public void UpdataHeadPic(uint headID) { }

	// RVA: 0x3CF94D0 Offset: 0x3CF94D0 VA: 0x3CF94D0
	public void UpdateBriefBanner(uint bannerId) { }

	// RVA: 0x3CF95A0 Offset: 0x3CF95A0 VA: 0x3CF95A0
	public void UpdatePin(uint pinId) { }

	// RVA: 0x3CF9C20 Offset: 0x3CF9C20 VA: 0x3CF9C20 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3CF9D28 Offset: 0x3CF9D28 VA: 0x3CF9D28 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3CF971C Offset: 0x3CF971C VA: 0x3CF971C
	public void SetHotFixDownload() { }

	// RVA: 0x3CF9DEC Offset: 0x3CF9DEC VA: 0x3CF9DEC
	public void .ctor() { }

	// RVA: 0x3CF9E74 Offset: 0x3CF9E74 VA: 0x3CF9E74
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 22865
{

	// Fields
	public UINewVaultHeadPreviewController <>4__this; // 0x10
	public List<ResourceID> res_list; // 0x18
	public string tempname; // 0x20

	// Methods

	// RVA: 0x3CF9DE4 Offset: 0x3CF9DE4 VA: 0x3CF9DE4
	public void .ctor() { }

	// RVA: 0x3CF9E7C Offset: 0x3CF9E7C VA: 0x3CF9E7C
	internal void <SetHotFixDownload>b__0() { }
}
