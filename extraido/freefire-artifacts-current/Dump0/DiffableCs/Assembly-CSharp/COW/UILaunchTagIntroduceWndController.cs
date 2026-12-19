// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILaunchTagIntroduceWndController : UIPopupWindowController // TypeDefIndex: 17369
{

	// Fields
	private UILaunchTagIntroduceWndView m_View; // 0xF0
	private List<UILaunchTagIntroduceItemController> m_ItemList; // 0xF8
	private UIModelCDNAd m_ModelCDN; // 0x100
	private List<AdvertDesc> m_CDNList; // 0x108
	private OgTagConfigDesc m_TagConfigDesc; // 0x110
	private bool m_IsCommonLaunchTag; // 0x118
	private const uint COMMON_LAUNCH_TAG_CDN_SUBTYPE_START = 6;

	// Methods

	// RVA: 0x2220D90 Offset: 0x2220D90 VA: 0x2220D90
	public static ResourceID GetResourceID() { }

	// RVA: 0x2220E3C Offset: 0x2220E3C VA: 0x2220E3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22210C0 Offset: 0x22210C0 VA: 0x22210C0
	private void InitViewData() { }

	// RVA: 0x221EA88 Offset: 0x221EA88 VA: 0x221EA88
	public bool RefreshLaunchTagDesc(uint tagID) { }

	// RVA: 0x222173C Offset: 0x222173C VA: 0x222173C
	private void RefreshCdnByIndex(UILaunchTagIntroduceItemController.EIntroduceIndex index) { }

	// RVA: 0x221EBA4 Offset: 0x221EBA4 VA: 0x221EBA4
	public void SetCurrentIndex(UILaunchTagIntroduceItemController.EIntroduceIndex index) { }

	// RVA: 0x2221D90 Offset: 0x2221D90 VA: 0x2221D90
	public void .ctor() { }

	// RVA: 0x2221E1C Offset: 0x2221E1C VA: 0x2221E1C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 17367
{

	// Fields
	public long subType; // 0x10

	// Methods

	// RVA: 0x2221D48 Offset: 0x2221D48 VA: 0x2221D48
	public void .ctor() { }

	// RVA: 0x2221E24 Offset: 0x2221E24 VA: 0x2221E24
	internal bool <RefreshCdnByIndex>b__0(AdvertDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 17368
{

	// Fields
	public uint subType; // 0x10

	// Methods

	// RVA: 0x2221734 Offset: 0x2221734 VA: 0x2221734
	public void .ctor() { }

	// RVA: 0x2221E48 Offset: 0x2221E48 VA: 0x2221E48
	internal bool <InitViewData>b__0(AdvertDesc x) { }
}
