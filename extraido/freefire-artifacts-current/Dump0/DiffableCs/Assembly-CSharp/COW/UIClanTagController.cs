// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanTagController : UIPopupWindowController // TypeDefIndex: 13575
{

	// Fields
	private UIClanTagView m_View; // 0xF0
	private Dictionary<uint, List<ClanTagData>> m_DictTypeToData; // 0xF8
	private Dictionary<uint, UIClanTagItemController> m_DictSingleSelectTag; // 0x100
	private Dictionary<uint, UIClanMainTagItemController> m_DictMainTag; // 0x108
	private Dictionary<uint, UIClanTagItemController> m_DictMultiSelectTag; // 0x110
	private List<ClanTagData> m_CurrentSelectTagDataList; // 0x118
	private UITipsNormalController m_TipsCtrl; // 0x120

	// Methods

	// RVA: 0x61A2868 Offset: 0x61A2868 VA: 0x61A2868 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x61A39D0 Offset: 0x61A39D0 VA: 0x61A39D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x61A3E78 Offset: 0x61A3E78 VA: 0x61A3E78
	public static ResourceID GetResourceID() { }

	// RVA: 0x61A3F1C Offset: 0x61A3F1C VA: 0x61A3F1C
	public void SetViewData(List<uint> tagIdList) { }

	// RVA: 0x61A2A00 Offset: 0x61A2A00 VA: 0x61A2A00
	private void InitEvent() { }

	// RVA: 0x61A2ADC Offset: 0x61A2ADC VA: 0x61A2ADC
	private void InitData() { }

	// RVA: 0x61A2EC0 Offset: 0x61A2EC0 VA: 0x61A2EC0
	private void InitView() { }

	// RVA: 0x61A3B08 Offset: 0x61A3B08 VA: 0x61A3B08
	private void SetClanMainTagTips() { }

	// RVA: 0x61A4800 Offset: 0x61A4800 VA: 0x61A4800
	private void OnTagSelected(UiClanTagStateChangedContext ctx) { }

	// RVA: 0x61A52DC Offset: 0x61A52DC VA: 0x61A52DC
	public void .ctor() { }

	// RVA: 0x61A5488 Offset: 0x61A5488 VA: 0x61A5488
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x61A5490 Offset: 0x61A5490 VA: 0x61A5490
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 13573
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x61A517C Offset: 0x61A517C VA: 0x61A517C
	public void .ctor() { }

	// RVA: 0x61A5498 Offset: 0x61A5498 VA: 0x61A5498
	internal bool <OnTagSelected>b__0(ClanTagData item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 13574
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x61A5294 Offset: 0x61A5294 VA: 0x61A5294
	public void .ctor() { }

	// RVA: 0x61A54BC Offset: 0x61A54BC VA: 0x61A54BC
	internal bool <OnTagSelected>b__1(ClanTagData item) { }
}
