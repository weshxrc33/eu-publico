// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMatchNpc_RewardWndController : UIPopupWindowController, IBigEventTemplateIdentifier // TypeDefIndex: 14947
{

	// Fields
	private UIMatchNpc_RewardWndView m_View; // 0xF0
	private List<UIStandardItemMAXBController> m_RewardItemCtrl; // 0xF8
	private UIModelBigEvent_MatchNPC m_ModelMatchNpc; // 0x100
	private BigEventMatchNpcRewardBoxClass m_RewardBoxInfo; // 0x108
	private uint m_RewardProcessAmount; // 0x110
	private bool m_ClaimedRepeat; // 0x114
	private const int MAX_ITEM_COUNT = 5;
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x118

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17DCF6C Offset: 0x17DCF6C VA: 0x17DCF6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x17DD018 Offset: 0x17DD018 VA: 0x17DD018 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17DD2C8 Offset: 0x17DD2C8 VA: 0x17DD2C8 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x17DD458 Offset: 0x17DD458 VA: 0x17DD458
	private void InitTitleAndBGCdn() { }

	// RVA: 0x17DD578 Offset: 0x17DD578 VA: 0x17DD578
	public void InitRewardItem(AutoOpenIntegrationData autoOpenIntegrationData, uint process_amount = 0, bool claimSpecial = false) { }

	// RVA: 0x17DDAC4 Offset: 0x17DDAC4 VA: 0x17DDAC4
	private void OnClaimBtnClick() { }

	// RVA: 0x17DDBA8 Offset: 0x17DDBA8 VA: 0x17DDBA8 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x17DDC00 Offset: 0x17DDC00 VA: 0x17DDC00 Slot: 81
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17DDC58 Offset: 0x17DDC58 VA: 0x17DDC58 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17DDC60 Offset: 0x17DDC60 VA: 0x17DDC60
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17DD400 Offset: 0x17DD400 VA: 0x17DD400 Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x17DDC68 Offset: 0x17DDC68 VA: 0x17DDC68
	public void .ctor() { }

	// RVA: 0x17DDC70 Offset: 0x17DDC70 VA: 0x17DDC70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17DDC78 Offset: 0x17DDC78 VA: 0x17DDC78
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x17DDC80 Offset: 0x17DDC80 VA: 0x17DDC80
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
