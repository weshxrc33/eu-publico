// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityAnnouncementController : UIActivityBaseController // TypeDefIndex: 15298
{

	// Fields
	private UIActivityAnnouncementView m_View; // 0xB0
	private List<AnnoucementInfo> m_GroupDescs; // 0xB8
	private AnnoucementInfo m_SelectInfo; // 0xC0
	private CommunityWebsiteData m_websiteData; // 0xC8
	private UIModelAnnouncement m_ModelAnnouncement; // 0xD0
	private List<StandardTabItemViewData> m_TabDataList; // 0xD8
	private UIStandardTabController m_TabCtrl; // 0xE0
	private UIActivityADContentController m_ADCtrl; // 0xE8
	private UIActivityWebviewController m_WebViewCtrl; // 0xF0
	private uint m_CurrentSelectedGroupId; // 0xF8

	// Methods

	// RVA: 0x1928424 Offset: 0x1928424 VA: 0x1928424
	public static ResourceID GetResourceID() { }

	// RVA: 0x19284C8 Offset: 0x19284C8 VA: 0x19284C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1928CCC Offset: 0x1928CCC VA: 0x1928CCC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1928D28 Offset: 0x1928D28 VA: 0x1928D28 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1928E50 Offset: 0x1928E50 VA: 0x1928E50 Slot: 56
	public override uint GetCurrentSelectedGroupId() { }

	// RVA: 0x1928EA8 Offset: 0x1928EA8 VA: 0x1928EA8 Slot: 58
	public override void SelectItem(uint id, bool needScroll = true) { }

	// RVA: 0x1929014 Offset: 0x1929014 VA: 0x1929014
	public void ActivityGroupSelected(AnnoucementInfo info) { }

	// RVA: 0x19296A8 Offset: 0x19296A8 VA: 0x19296A8 Slot: 57
	public override void SetData(object data) { }

	// RVA: 0x1929B20 Offset: 0x1929B20 VA: 0x1929B20
	private int GetDefaultSelectIndex() { }

	// RVA: 0x1929DEC Offset: 0x1929DEC VA: 0x1929DEC
	private void OnTabItemSelect(StandardTabItemViewData viewData) { }

	// RVA: 0x1929F04 Offset: 0x1929F04 VA: 0x1929F04
	private void OnOperate() { }

	// RVA: 0x192A148 Offset: 0x192A148 VA: 0x192A148
	private void OpenCommunityWebsite(bool facebook = false, bool offical = false, bool ins = false) { }

	// RVA: 0x1928978 Offset: 0x1928978 VA: 0x1928978
	private CommunityWebsiteData GetCommunityWebsiteData() { }

	// RVA: 0x192A420 Offset: 0x192A420 VA: 0x192A420
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x192A590 Offset: 0x192A590 VA: 0x192A590
	private void <OnUIInit>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x192A5A0 Offset: 0x192A5A0 VA: 0x192A5A0
	private void <OnUIInit>b__11_1() { }

	[CompilerGenerated]
	// RVA: 0x192A5B0 Offset: 0x192A5B0 VA: 0x192A5B0
	private void <OnUIInit>b__11_2() { }

	// RVA: 0x192A5C0 Offset: 0x192A5C0 VA: 0x192A5C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x192A5C8 Offset: 0x192A5C8 VA: 0x192A5C8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x192A5D0 Offset: 0x192A5D0 VA: 0x192A5D0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x192A5D8 Offset: 0x192A5D8 VA: 0x192A5D8
	public uint <>iFixBaseProxy_GetCurrentSelectedGroupId() { }

	// RVA: 0x192A680 Offset: 0x192A680 VA: 0x192A680
	public void <>iFixBaseProxy_SelectItem(uint P0, bool P1) { }

	// RVA: 0x192A760 Offset: 0x192A760 VA: 0x192A760
	public void <>iFixBaseProxy_SetData(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15294
{

	// Fields
	public static readonly UIActivityAnnouncementController.<>c <>9; // 0x0
	public static Predicate<StandardTabItemViewData> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x192A818 Offset: 0x192A818 VA: 0x192A818
	private static void .cctor() { }

	// RVA: 0x192A87C Offset: 0x192A87C VA: 0x192A87C
	public void .ctor() { }

	// RVA: 0x192A884 Offset: 0x192A884 VA: 0x192A884
	internal bool <GetDefaultSelectIndex>b__18_0(StandardTabItemViewData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 15295
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x192900C Offset: 0x192900C VA: 0x192900C
	public void .ctor() { }

	// RVA: 0x192A89C Offset: 0x192A89C VA: 0x192A89C
	internal bool <SelectItem>b__0(AnnoucementInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 15296
{

	// Fields
	public StandardTabItemViewData tabData; // 0x10
	public UIActivityAnnouncementController <>4__this; // 0x18

	// Methods

	// RVA: 0x1929B18 Offset: 0x1929B18 VA: 0x1929B18
	public void .ctor() { }

	// RVA: 0x192A8CC Offset: 0x192A8CC VA: 0x192A8CC
	internal void <SetData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 15297
{

	// Fields
	public uint pendingId; // 0x10

	// Methods

	// RVA: 0x1929DE4 Offset: 0x1929DE4 VA: 0x1929DE4
	public void .ctor() { }

	// RVA: 0x192A8EC Offset: 0x192A8EC VA: 0x192A8EC
	internal bool <GetDefaultSelectIndex>b__1(AnnoucementInfo e) { }
}
