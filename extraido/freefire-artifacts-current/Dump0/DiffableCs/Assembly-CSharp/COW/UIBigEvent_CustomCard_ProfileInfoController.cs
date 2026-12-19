// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_ProfileInfoController : UIBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 14874
{

	// Fields
	private UIBigEvent_CustomCard_ProfileInfoView m_View; // 0xB0
	private ulong m_AccountId; // 0xB8
	private uint m_Serial; // 0xC0
	private UIModelProfile m_UIModelProfile; // 0xC8
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xD0
	private UIBaseProfileInfoController m_BaseProfile; // 0xD8
	private float m_ShowTime; // 0xE0
	private readonly float Duration; // 0xE4
	private bool m_ShowStatus; // 0xE8
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xEC

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x177ACD8 Offset: 0x177ACD8 VA: 0x177ACD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x177AD84 Offset: 0x177AD84 VA: 0x177AD84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x177B058 Offset: 0x177B058 VA: 0x177B058 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x177B0C0 Offset: 0x177B0C0 VA: 0x177B0C0 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x176DA34 Offset: 0x176DA34 VA: 0x176DA34
	public bool SetFriendData(ulong account_id, uint serial) { }

	// RVA: 0x176D004 Offset: 0x176D004 VA: 0x176D004
	public bool RefershShowStatus(bool active) { }

	// RVA: 0x177B2D4 Offset: 0x177B2D4 VA: 0x177B2D4 Slot: 59
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x177B32C Offset: 0x177B32C VA: 0x177B32C Slot: 56
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x177B334 Offset: 0x177B334 VA: 0x177B334
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x177B1E4 Offset: 0x177B1E4 VA: 0x177B1E4 Slot: 58
	public void OnTemplateUIInit() { }

	// RVA: 0x177B33C Offset: 0x177B33C VA: 0x177B33C
	public void .ctor() { }

	// RVA: 0x177B3D4 Offset: 0x177B3D4 VA: 0x177B3D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x177B3DC Offset: 0x177B3DC VA: 0x177B3DC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x177B3E4 Offset: 0x177B3E4 VA: 0x177B3E4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
