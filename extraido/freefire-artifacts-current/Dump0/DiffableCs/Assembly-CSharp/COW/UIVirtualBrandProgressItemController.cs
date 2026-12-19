// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandProgressItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23996
{

	// Fields
	private UIVirtualBrandProgressItemView m_View; // 0xB0
	private UIModelVirtualBrand m_Model; // 0xB8
	private uint m_CurBrandID; // 0xC0
	private ConditionNode m_CurCondition; // 0xC8
	private UIStandardItemMiniController m_ItemCtrl; // 0xD0
	private bool m_IsClaimed; // 0xD8
	private bool m_Claimable; // 0xD9
	private VirtualBrandCollectionValueRewardDesc m_RewardDesc; // 0xE0

	// Properties
	public VirtualBrandCollectionValueRewardDesc RewardDesc { get; }

	// Methods

	// RVA: 0x42215E0 Offset: 0x42215E0 VA: 0x42215E0
	public VirtualBrandCollectionValueRewardDesc get_RewardDesc() { }

	// RVA: 0x4221684 Offset: 0x4221684 VA: 0x4221684
	public static ResourceID GetResourceID() { }

	// RVA: 0x4221730 Offset: 0x4221730 VA: 0x4221730 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42210BC Offset: 0x42210BC VA: 0x42210BC
	public void SetViewData(uint brandID, ConditionNode condition, bool isFirstNode) { }

	// RVA: 0x42219D0 Offset: 0x42219D0 VA: 0x42219D0
	public void RefreshState() { }

	// RVA: 0x4221F04 Offset: 0x4221F04 VA: 0x4221F04 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4221FC4 Offset: 0x4221FC4 VA: 0x4221FC4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4221A50 Offset: 0x4221A50 VA: 0x4221A50
	private void RefreshProgressBar() { }

	// RVA: 0x4221BA4 Offset: 0x4221BA4 VA: 0x4221BA4
	private void RefreshBtnState() { }

	// RVA: 0x4221CA8 Offset: 0x4221CA8 VA: 0x4221CA8
	private void RefreshObtainBtn() { }

	// RVA: 0x4221D44 Offset: 0x4221D44 VA: 0x4221D44
	private void RefreshClaimedState() { }

	// RVA: 0x4221E20 Offset: 0x4221E20 VA: 0x4221E20
	private void RefreshLabelStyle() { }

	// RVA: 0x4222050 Offset: 0x4222050 VA: 0x4222050
	private void OnBtnObtainClick() { }

	// RVA: 0x42220D8 Offset: 0x42220D8 VA: 0x42220D8
	public void .ctor() { }

	// RVA: 0x4222160 Offset: 0x4222160 VA: 0x4222160
	public void <>iFixBaseProxy_OnUIInit() { }
}
