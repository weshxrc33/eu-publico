// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentGrowthFundItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22931
{

	// Fields
	private UIPaymentGrowthFundItemView m_View; // 0xC8
	private PayLevelRewardDesc m_Data; // 0xD0
	private UIModelPayment m_Payment; // 0xD8
	private PlayLevelInfo m_Info; // 0xE0
	private Color m_NormalColor; // 0xE8
	private Color m_DisableColor; // 0xF8

	// Methods

	// RVA: 0x3D305A8 Offset: 0x3D305A8 VA: 0x3D305A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D30654 Offset: 0x3D30654 VA: 0x3D30654 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D30928 Offset: 0x3D30928 VA: 0x3D30928 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D309A0 Offset: 0x3D309A0 VA: 0x3D309A0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3D31050 Offset: 0x3D31050 VA: 0x3D31050
	private void ApplyCdnUrlToNetworkTexture(UINetworkTextureExt networkTexture, string url) { }

	// RVA: 0x3D30B34 Offset: 0x3D30B34 VA: 0x3D30B34
	private void UpdateContents() { }

	// RVA: 0x3D310E8 Offset: 0x3D310E8 VA: 0x3D310E8
	private void OnClaimClick() { }

	// RVA: 0x3D31360 Offset: 0x3D31360 VA: 0x3D31360 Slot: 65
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D31440 Offset: 0x3D31440 VA: 0x3D31440 Slot: 64
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D315A8 Offset: 0x3D315A8 VA: 0x3D315A8
	public void .ctor() { }

	// RVA: 0x3D315B0 Offset: 0x3D315B0 VA: 0x3D315B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D315B8 Offset: 0x3D315B8 VA: 0x3D315B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
