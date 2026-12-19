// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_Template_TokenItemBaseController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14819
{

	// Fields
	protected UISprite TokenIcon; // 0xB0
	protected Transform TokenTipsTrans; // 0xB8
	protected UILabel TokenCount; // 0xC0
	protected UIButton TokenBtn; // 0xC8
	protected UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xD0
	private uint m_TokenId; // 0xD8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xDC

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1744AC8 Offset: 0x1744AC8 VA: 0x1744AC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1750938 Offset: 0x1750938 VA: 0x1750938 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1750A48 Offset: 0x1750A48 VA: 0x1750A48 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1750ACC Offset: 0x1750ACC VA: 0x1750ACC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1744C90 Offset: 0x1744C90 VA: 0x1744C90 Slot: 61
	public virtual void SetViewData(uint tokenId) { }

	// RVA: 0x1750B98 Offset: 0x1750B98 VA: 0x1750B98
	private void InitTokenBtn(UISprite tokenSprite, UIButton btnToken, UILabel tokenCount, Transform tipPos) { }

	// RVA: 0x1750F9C Offset: 0x1750F9C VA: 0x1750F9C
	private void OnTokenTipClick(uint tokenId, Transform trans) { }

	// RVA: 0x17510A4 Offset: 0x17510A4 VA: 0x17510A4 Slot: 62
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17510F8 Offset: 0x17510F8 VA: 0x17510F8 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1751100 Offset: 0x1751100 VA: 0x1751100
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1751108 Offset: 0x1751108 VA: 0x1751108 Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x1744D84 Offset: 0x1744D84 VA: 0x1744D84
	public void .ctor() { }

	// RVA: 0x1751184 Offset: 0x1751184 VA: 0x1751184
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x175118C Offset: 0x175118C VA: 0x175118C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 14818
{

	// Fields
	public UIBigEvent_Template_TokenItemBaseController <>4__this; // 0x10
	public Transform tipPos; // 0x18

	// Methods

	// RVA: 0x1751194 Offset: 0x1751194 VA: 0x1751194
	public void .ctor() { }

	// RVA: 0x175119C Offset: 0x175119C VA: 0x175119C
	internal void <InitTokenBtn>b__0() { }
}
