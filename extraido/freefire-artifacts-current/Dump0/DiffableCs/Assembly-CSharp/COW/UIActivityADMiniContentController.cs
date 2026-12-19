// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityADMiniContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15293
{

	// Fields
	private UIActivityADMiniContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private ActivityGroupDesc m_Descs; // 0xC0
	private UIActivityContentController m_Content; // 0xC8
	private UIActivityExchangeContentController m_ExchangeContentController; // 0xD0
	private Dictionary<uint, GameObject> m_ThirdTabTipsDict; // 0xD8
	private List<UIToggleButton> m_ThirdToggles; // 0xE0
	private UIGrid m_ThirdTabsGrid; // 0xE8

	// Methods

	// RVA: 0x1925F58 Offset: 0x1925F58 VA: 0x1925F58
	public static ResourceID GetResourceID() { }

	// RVA: 0x1925FFC Offset: 0x1925FFC VA: 0x1925FFC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1926264 Offset: 0x1926264 VA: 0x1926264 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19262D4 Offset: 0x19262D4 VA: 0x19262D4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1926330 Offset: 0x1926330 VA: 0x1926330 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x19273C4 Offset: 0x19273C4 VA: 0x19273C4 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19275B4 Offset: 0x19275B4 VA: 0x19275B4 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1927638 Offset: 0x1927638 VA: 0x1927638
	public void SetAD(string url) { }

	// RVA: 0x19264AC Offset: 0x19264AC VA: 0x19264AC
	private void UpdateIntroData() { }

	// RVA: 0x1927710 Offset: 0x1927710 VA: 0x1927710
	private void UpdateActivityInfo() { }

	// RVA: 0x1926934 Offset: 0x1926934 VA: 0x1926934
	private bool CreateThirdTabs() { }

	// RVA: 0x1927C5C Offset: 0x1927C5C VA: 0x1927C5C Slot: 65
	public override void Reload() { }

	// RVA: 0x1927A04 Offset: 0x1927A04 VA: 0x1927A04
	private void UpdateThirdTabsTips() { }

	// RVA: 0x1927238 Offset: 0x1927238 VA: 0x1927238
	private void OnThirdTabSelected(int index) { }

	// RVA: 0x1927D64 Offset: 0x1927D64 VA: 0x1927D64
	private void CloseOldContent() { }

	// RVA: 0x1927EBC Offset: 0x1927EBC VA: 0x1927EBC
	private UIActivityContentController OpenThirdTabContent(int index, out object data) { }

	// RVA: 0x19282D8 Offset: 0x19282D8 VA: 0x19282D8
	public void .ctor() { }

	// RVA: 0x19283B8 Offset: 0x19283B8 VA: 0x19283B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19283C0 Offset: 0x19283C0 VA: 0x19283C0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19283C8 Offset: 0x19283C8 VA: 0x19283C8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19283D0 Offset: 0x19283D0 VA: 0x19283D0
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19283D8 Offset: 0x19283D8 VA: 0x19283D8
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 15291
{

	// Fields
	public uint activityId; // 0x10

	// Methods

	// RVA: 0x19275AC Offset: 0x19275AC VA: 0x19275AC
	public void .ctor() { }

	// RVA: 0x19283E0 Offset: 0x19283E0 VA: 0x19283E0
	internal bool <OnDataChanged>b__0(ClientActivityDesc temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 15292
{

	// Fields
	public int tempIndex; // 0x10
	public UIActivityADMiniContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x1927C54 Offset: 0x1927C54 VA: 0x1927C54
	public void .ctor() { }

	// RVA: 0x1928404 Offset: 0x1928404 VA: 0x1928404
	internal void <CreateThirdTabs>b__0() { }
}
