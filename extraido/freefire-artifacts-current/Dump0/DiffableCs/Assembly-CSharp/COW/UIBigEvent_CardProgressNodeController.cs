// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CardProgressNodeController : UIBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 14840
{

	// Fields
	private UIBigEvent_CardProgressNodeView m_View; // 0xB0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xB8
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0xC0
	private CustomCardProgressRewardData mData; // 0xC8
	private ResourceID m_EffectVFXResID; // 0xD0
	private GameObject m_EffectVFXGO; // 0xD8
	private const string SHAKE_ANIM = "UIFX_Ui_Progress_Shake";
	private const string STAND_ANIM = "UIFX_Ui_Progress_Stand";
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0xE0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1761D74 Offset: 0x1761D74 VA: 0x1761D74
	public static ResourceID GetResourceID() { }

	// RVA: 0x1761E20 Offset: 0x1761E20 VA: 0x1761E20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17620DC Offset: 0x17620DC VA: 0x17620DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17622E4 Offset: 0x17622E4 VA: 0x17622E4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x1762480 Offset: 0x1762480 VA: 0x1762480
	private void OnClickBoxBtn() { }

	// RVA: 0x1762140 Offset: 0x1762140 VA: 0x1762140
	private void Clear() { }

	// RVA: 0x1762890 Offset: 0x1762890 VA: 0x1762890
	private void InitCDN() { }

	// RVA: 0x1760F14 Offset: 0x1760F14 VA: 0x1760F14
	public void SetData(CustomCardProgressRewardData data) { }

	// RVA: 0x17629B0 Offset: 0x17629B0 VA: 0x17629B0 Slot: 59
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1762A08 Offset: 0x1762A08 VA: 0x1762A08 Slot: 56
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1762A10 Offset: 0x1762A10 VA: 0x1762A10
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x1762428 Offset: 0x1762428 VA: 0x1762428 Slot: 58
	public void OnTemplateUIInit() { }

	// RVA: 0x1762A18 Offset: 0x1762A18 VA: 0x1762A18
	public void .ctor() { }

	// RVA: 0x1762AF4 Offset: 0x1762AF4 VA: 0x1762AF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1762AFC Offset: 0x1762AFC VA: 0x1762AFC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1762B04 Offset: 0x1762B04 VA: 0x1762B04
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14839
{

	// Fields
	public static readonly UIBigEvent_CardProgressNodeController.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__12_0; // 0x8

	// Methods

	// RVA: 0x1762B0C Offset: 0x1762B0C VA: 0x1762B0C
	private static void .cctor() { }

	// RVA: 0x1762B70 Offset: 0x1762B70 VA: 0x1762B70
	public void .ctor() { }

	// RVA: 0x1762B78 Offset: 0x1762B78 VA: 0x1762B78
	internal BaseItemInfo <OnClickBoxBtn>b__12_0(AwardDesc item) { }
}
