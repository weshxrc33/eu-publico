// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMatchNpc_RewardBoxItemController : UIBaseController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14945
{

	// Fields
	private UIMatchNpc_RewardBoxItemView m_View; // 0xB0
	private uint m_RequestNum; // 0xB8
	private List<BaseItemInfo> m_ShowRewardBaseItemInfoList; // 0xC0
	private UIModelBigEvent_MatchNPC m_ModelMatchNpc; // 0xC8
	private UIModelBigEventTemplate m_ModelTemplate; // 0xD0
	private bool isGrandReward; // 0xD8
	private bool m_ShowVFX; // 0xD9
	private bool m_ShowRedTexture; // 0xDA
	private GameObject m_NormalRewardBoxEffectGO; // 0xE0
	private GameObject m_GrandRewardBoxEffectGO; // 0xE8
	private GameObject m_RewardBoxSpecialEffect; // 0xF0
	private GameObject m_PoolGetResGO; // 0xF8
	private ResourceID m_PoolGetResID; // 0x100
	private CustomEventMatchNPCProcessDesc m_ProcessDesc; // 0x108
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x110

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x17DA33C Offset: 0x17DA33C VA: 0x17DA33C
	public static ResourceID GetResourceID() { }

	// RVA: 0x17DA3E8 Offset: 0x17DA3E8 VA: 0x17DA3E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17DA75C Offset: 0x17DA75C VA: 0x17DA75C Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x17DA97C Offset: 0x17DA97C VA: 0x17DA97C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17DAB0C Offset: 0x17DAB0C VA: 0x17DAB0C
	private void InitRewardBoxEffect() { }

	// RVA: 0x17DABF4 Offset: 0x17DABF4 VA: 0x17DABF4
	private void InitRewardTextShowColor() { }

	// RVA: 0x17DAC74 Offset: 0x17DAC74 VA: 0x17DAC74
	private void OnRewardClick() { }

	// RVA: 0x17DB4D8 Offset: 0x17DB4D8 VA: 0x17DB4D8
	private GameObject GetTipsObject() { }

	// RVA: 0x17DB558 Offset: 0x17DB558 VA: 0x17DB558
	public void SetViewData(uint request_Num) { }

	// RVA: 0x17DB83C Offset: 0x17DB83C VA: 0x17DB83C
	private void RefreshEffecShowState() { }

	// RVA: 0x17DBF58 Offset: 0x17DBF58 VA: 0x17DBF58
	public void RefreshTips() { }

	// RVA: 0x17DBC24 Offset: 0x17DBC24 VA: 0x17DBC24
	private void RefreshBoxIconShowState(uint processs_amount = 0) { }

	// RVA: 0x17DC160 Offset: 0x17DC160 VA: 0x17DC160
	private void CloseBoxEffect() { }

	// RVA: 0x17DC228 Offset: 0x17DC228 VA: 0x17DC228 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17DC38C Offset: 0x17DC38C VA: 0x17DC38C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17DC410 Offset: 0x17DC410 VA: 0x17DC410 Slot: 61
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17DC468 Offset: 0x17DC468 VA: 0x17DC468 Slot: 58
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17DC470 Offset: 0x17DC470 VA: 0x17DC470
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17DA880 Offset: 0x17DA880 VA: 0x17DA880 Slot: 60
	public void OnTemplateUIInit() { }

	// RVA: 0x17DC478 Offset: 0x17DC478 VA: 0x17DC478
	public void .ctor() { }

	// RVA: 0x17DC500 Offset: 0x17DC500 VA: 0x17DC500
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17DC508 Offset: 0x17DC508 VA: 0x17DC508
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x17DC510 Offset: 0x17DC510 VA: 0x17DC510
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14944
{

	// Fields
	public static readonly UIMatchNpc_RewardBoxItemController.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__22_0; // 0x8

	// Methods

	// RVA: 0x17DC518 Offset: 0x17DC518 VA: 0x17DC518
	private static void .cctor() { }

	// RVA: 0x17DC57C Offset: 0x17DC57C VA: 0x17DC57C
	public void .ctor() { }

	// RVA: 0x17DC584 Offset: 0x17DC584 VA: 0x17DC584
	internal BaseItemInfo <SetViewData>b__22_0(AwardDesc item) { }
}
