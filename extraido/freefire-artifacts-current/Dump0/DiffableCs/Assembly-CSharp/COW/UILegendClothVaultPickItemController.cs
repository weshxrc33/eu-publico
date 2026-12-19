// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILegendClothVaultPickItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22498
{

	// Fields
	private ClothVaultData m_Data; // 0xC8
	private UIModelTailor m_ModelTailor; // 0xD0
	private GoPos m_GoPosData; // 0xD8
	private ItemChannelInfo m_ChannelGoposInfo; // 0xE0
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0xE8
	private readonly Vector3 LaunchTagPos_WithoutNumber; // 0xF0
	private UILegendClothVaultPickItemView m_View; // 0x100
	private UIModelInventory m_ModelInventory; // 0x108

	// Methods

	// RVA: 0x3B2CAC0 Offset: 0x3B2CAC0 VA: 0x3B2CAC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B2CB6C Offset: 0x3B2CB6C VA: 0x3B2CB6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B2CEFC Offset: 0x3B2CEFC VA: 0x3B2CEFC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3B2D4BC Offset: 0x3B2D4BC VA: 0x3B2D4BC
	private void RefreshBottomView() { }

	// RVA: 0x3B2DB34 Offset: 0x3B2DB34 VA: 0x3B2DB34 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x3B2DE90 Offset: 0x3B2DE90 VA: 0x3B2DE90
	private void GoPosButtonOnClick() { }

	// RVA: 0x3B2DDD4 Offset: 0x3B2DDD4 VA: 0x3B2DDD4
	private void ResetRedDot() { }

	// RVA: 0x3B2D6E0 Offset: 0x3B2D6E0 VA: 0x3B2D6E0
	private void ShowLaunchTag() { }

	// RVA: 0x3B2DFFC Offset: 0x3B2DFFC VA: 0x3B2DFFC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B2E0BC Offset: 0x3B2E0BC VA: 0x3B2E0BC Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B2E148 Offset: 0x3B2E148 VA: 0x3B2E148
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3B2E160 Offset: 0x3B2E160 VA: 0x3B2E160
	private bool <SetViewData>b__10_0(AdvertDesc x) { }

	// RVA: 0x3B2E190 Offset: 0x3B2E190 VA: 0x3B2E190
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B2E198 Offset: 0x3B2E198 VA: 0x3B2E198
	public void <>iFixBaseProxy_OnItemBtnClick2() { }
}
