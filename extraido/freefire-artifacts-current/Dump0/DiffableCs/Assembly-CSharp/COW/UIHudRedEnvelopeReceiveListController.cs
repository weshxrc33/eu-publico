// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRedEnvelopeReceiveListController : UIPopupWindowController // TypeDefIndex: 21871
{

	// Fields
	private UIHudRedEnvelopeReceiveListView m_View; // 0xF0
	private List<RedEnvelopeAwardItemView> m_ItemViewList; // 0xF8

	// Methods

	// RVA: 0x382CCFC Offset: 0x382CCFC VA: 0x382CCFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x382CDA8 Offset: 0x382CDA8 VA: 0x382CDA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x382D11C Offset: 0x382D11C VA: 0x382D11C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x382D23C Offset: 0x382D23C VA: 0x382D23C
	private int GetSortOrder(RedEnvelopeAwardDisplayInfo award) { }

	// RVA: 0x382D2D0 Offset: 0x382D2D0 VA: 0x382D2D0
	public void SetReceiveData(List<RedEnvelopeAwardDisplayInfo> itemList, string ownerName) { }

	// RVA: 0x382D748 Offset: 0x382D748 VA: 0x382D748
	private void OnEventClose() { }

	// RVA: 0x382D7AC Offset: 0x382D7AC VA: 0x382D7AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x382D838 Offset: 0x382D838 VA: 0x382D838
	private int <SetReceiveData>b__6_0(RedEnvelopeAwardDisplayInfo a, RedEnvelopeAwardDisplayInfo b) { }

	// RVA: 0x382D9A8 Offset: 0x382D9A8 VA: 0x382D9A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x382D9B0 Offset: 0x382D9B0 VA: 0x382D9B0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
