// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIMailTopTabController : UIStandardTopTabController // TypeDefIndex: 22689
{

	// Fields
	internal const int TabWidth = 260;
	internal const int TabHeight = 96;
	private const float ScrollViewLeftInset = 22;
	private List<MailTopTabItemViewData> m_TabDataList; // 0xC8
	private UIMailTabChangeDelegate m_TabChangeDelegate; // 0xD0
	private UIModelMail m_ModelMail; // 0xD8

	// Methods

	// RVA: 0x3C171C0 Offset: 0x3C171C0 VA: 0x3C171C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C1726C Offset: 0x3C1726C VA: 0x3C1726C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C17DE0 Offset: 0x3C17DE0 VA: 0x3C17DE0 Slot: 58
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3C17EC0 Offset: 0x3C17EC0 VA: 0x3C17EC0
	public void SetTabChangeDelegate(UIMailTabChangeDelegate callback) { }

	// RVA: 0x3C1744C Offset: 0x3C1744C VA: 0x3C1744C
	public void RefreshTabs() { }

	// RVA: 0x3C18388 Offset: 0x3C18388 VA: 0x3C18388
	private void OnClickSpecialTab(uint tabID) { }

	// RVA: 0x3C17C20 Offset: 0x3C17C20 VA: 0x3C17C20
	public bool SelectTab(MailTab tab, uint specialTabID = 0) { }

	// RVA: 0x3C17FB8 Offset: 0x3C17FB8 VA: 0x3C17FB8
	public void RefreshDot() { }

	// RVA: 0x3C1852C Offset: 0x3C1852C VA: 0x3C1852C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C185B8 Offset: 0x3C185B8 VA: 0x3C185B8
	private void <RefreshTabs>b__10_0() { }

	[CompilerGenerated]
	// RVA: 0x3C185C4 Offset: 0x3C185C4 VA: 0x3C185C4
	private void <RefreshTabs>b__10_1() { }

	[CompilerGenerated]
	// RVA: 0x3C185D0 Offset: 0x3C185D0 VA: 0x3C185D0
	private void <RefreshTabs>b__10_2() { }

	// RVA: 0x3C185DC Offset: 0x3C185DC VA: 0x3C185DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C185E4 Offset: 0x3C185E4 VA: 0x3C185E4
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 22687
{

	// Fields
	public uint tabID; // 0x10
	public UIMailTopTabController <>4__this; // 0x18

	// Methods

	// RVA: 0x3C17FB0 Offset: 0x3C17FB0 VA: 0x3C17FB0
	public void .ctor() { }

	// RVA: 0x3C185EC Offset: 0x3C185EC VA: 0x3C185EC
	internal void <RefreshTabs>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 22688
{

	// Fields
	public MailTab tab; // 0x10
	public uint specialTabID; // 0x14

	// Methods

	// RVA: 0x3C184E4 Offset: 0x3C184E4 VA: 0x3C184E4
	public void .ctor() { }

	// RVA: 0x3C1860C Offset: 0x3C1860C VA: 0x3C1860C
	internal bool <SelectTab>b__0(MailTopTabItemViewData item) { }
}
