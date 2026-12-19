// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditItemAttributeSelector : UISceneEditItemAttributeControllerBase // TypeDefIndex: 18541
{

	// Fields
	private UISceneEditItemAttributeSelectorView m_View; // 0xC8
	private UIModelUGCResourceSelect m_ModelResSelect; // 0xD0
	protected string m_TipKey; // 0xD8
	private string m_CurValue; // 0xE0
	private string m_UGCType; // 0xE8
	private UIModelUGCResourceSelect.ETableType m_TableType; // 0xF0
	private List<GNLMCDANCJO> m_Data; // 0xF8

	// Properties
	private string CurValue { get; set; }

	// Methods

	// RVA: 0x27EF304 Offset: 0x27EF304 VA: 0x27EF304
	public static ResourceID GetResourceID() { }

	// RVA: 0x27EF3B0 Offset: 0x27EF3B0 VA: 0x27EF3B0
	private void set_CurValue(string value) { }

	// RVA: 0x27EF464 Offset: 0x27EF464 VA: 0x27EF464
	private string get_CurValue() { }

	// RVA: 0x27EF4C4 Offset: 0x27EF4C4 VA: 0x27EF4C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27EF750 Offset: 0x27EF750 VA: 0x27EF750 Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27F0554 Offset: 0x27F0554 VA: 0x27F0554
	public void OnSelectorBtnClick() { }

	// RVA: 0x27EFECC Offset: 0x27EFECC VA: 0x27EFECC
	private void OnFinalSelected(string resourceName, int itemID) { }

	// RVA: 0x27F0668 Offset: 0x27F0668 VA: 0x27F0668
	protected void OnClickHintButton() { }

	// RVA: 0x27F088C Offset: 0x27F088C VA: 0x27F088C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x27F08F8 Offset: 0x27F08F8 VA: 0x27F08F8
	private bool <InitShowData>b__12_0(GNLMCDANCJO x) { }

	[CompilerGenerated]
	// RVA: 0x27F091C Offset: 0x27F091C VA: 0x27F091C
	private bool <OnFinalSelected>b__14_0(GNLMCDANCJO x) { }

	[CompilerGenerated]
	// RVA: 0x27F099C Offset: 0x27F099C VA: 0x27F099C
	private void <OnFinalSelected>b__14_1(bool succ, UGCTexture resObj) { }

	[CompilerGenerated]
	// RVA: 0x27F0AC0 Offset: 0x27F0AC0 VA: 0x27F0AC0
	private void <OnFinalSelected>b__14_2(UIAtlas atlas, string spriteName) { }

	// RVA: 0x27F0C10 Offset: 0x27F0C10 VA: 0x27F0C10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27F0C18 Offset: 0x27F0C18 VA: 0x27F0C18
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}
