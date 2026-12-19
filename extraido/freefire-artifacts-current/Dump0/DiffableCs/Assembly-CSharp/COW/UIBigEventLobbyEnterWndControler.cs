// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventLobbyEnterWndControler : UIABigEventLobbyEnterWndControler, IEasyList // TypeDefIndex: 15448
{

	// Fields
	private UIBigEventLobbyEnterWndView m_View; // 0xF0
	private UIModelBigEvent m_ModelBigEvent; // 0xF8
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0x100
	private BigEventEntryDesc m_DescData; // 0x108
	private CustomEventEntryDesc m_TemplateDescData; // 0x110
	private string m_CdnImage; // 0x118
	private string m_TitleCdn; // 0x120
	private const uint MAIN_ENTRY_DESC_INDEX = 1;
	protected Transform ItemRoot; // 0x128

	// Methods

	// RVA: 0x19CF3D4 Offset: 0x19CF3D4 VA: 0x19CF3D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x19CF478 Offset: 0x19CF478 VA: 0x19CF478 Slot: 83
	public virtual UIBigEventLobbyEnterItemControler GetLobbyEnterItem() { }

	// RVA: 0x19CF564 Offset: 0x19CF564 VA: 0x19CF564 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19CF874 Offset: 0x19CF874 VA: 0x19CF874 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x19CF8D0 Offset: 0x19CF8D0 VA: 0x19CF8D0 Slot: 78
	public override void TransferEndTimeStamp(uint end_timestamp) { }

	// RVA: 0x19CF9AC Offset: 0x19CF9AC VA: 0x19CF9AC Slot: 79
	public override void TransferEntryDesc(List<BigEventEntryDesc> entryDesc) { }

	// RVA: 0x19CFE3C Offset: 0x19CFE3C VA: 0x19CFE3C Slot: 80
	public override void TransferTemplateEntryDes(uint useType, List<CustomEventEntryDesc> entryDesc) { }

	// RVA: 0x19CFC4C Offset: 0x19CFC4C VA: 0x19CFC4C
	private void RefreshView() { }

	// RVA: 0x19D0170 Offset: 0x19D0170 VA: 0x19D0170 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19D01CC Offset: 0x19D01CC VA: 0x19D01CC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x19D0228 Offset: 0x19D0228 VA: 0x19D0228 Slot: 81
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x19D029C Offset: 0x19D029C VA: 0x19D029C Slot: 82
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x19D0304 Offset: 0x19D0304 VA: 0x19D0304
	public void .ctor() { }

	// RVA: 0x19D030C Offset: 0x19D030C VA: 0x19D030C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19D0314 Offset: 0x19D0314 VA: 0x19D0314
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19D031C Offset: 0x19D031C VA: 0x19D031C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19D0324 Offset: 0x19D0324 VA: 0x19D0324
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15447
{

	// Fields
	public static readonly UIBigEventLobbyEnterWndControler.<>c <>9; // 0x0
	public static Predicate<BigEventEntryDesc> <>9__14_0; // 0x8
	public static Predicate<CustomEventEntryDesc> <>9__15_0; // 0x10

	// Methods

	// RVA: 0x19D032C Offset: 0x19D032C VA: 0x19D032C
	private static void .cctor() { }

	// RVA: 0x19D0390 Offset: 0x19D0390 VA: 0x19D0390
	public void .ctor() { }

	// RVA: 0x19D0398 Offset: 0x19D0398 VA: 0x19D0398
	internal bool <TransferEntryDesc>b__14_0(BigEventEntryDesc x) { }

	// RVA: 0x19D03B8 Offset: 0x19D03B8 VA: 0x19D03B8
	internal bool <TransferTemplateEntryDes>b__15_0(CustomEventEntryDesc x) { }
}
