// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICustomCardBaseInfoController : UIEasyListItemController, IBigEventTemplateIdentifier // TypeDefIndex: 14882
{

	// Fields
	protected CustomCard_CardData m_Data; // 0xC8
	protected UINetworkTexture networkTexture; // 0xD0
	protected Animation m_Anim; // 0xD8
	protected string m_strCdnUrl; // 0xE0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xE8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17801C4 Offset: 0x17801C4 VA: 0x17801C4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17802D4 Offset: 0x17802D4 VA: 0x17802D4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1780518 Offset: 0x1780518 VA: 0x1780518 Slot: 67
	protected virtual string GetCdnUrl() { }

	// RVA: 0x178061C Offset: 0x178061C VA: 0x178061C
	public float PlayAnim(string strAnim) { }

	// RVA: 0x1780758 Offset: 0x1780758 VA: 0x1780758 Slot: 68
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17807B0 Offset: 0x17807B0 VA: 0x17807B0 Slot: 64
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17807B8 Offset: 0x17807B8 VA: 0x17807B8
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17807C0 Offset: 0x17807C0 VA: 0x17807C0 Slot: 66
	public void OnTemplateUIInit() { }

	// RVA: 0x178083C Offset: 0x178083C VA: 0x178083C
	public void .ctor() { }

	// RVA: 0x1780844 Offset: 0x1780844 VA: 0x1780844
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
