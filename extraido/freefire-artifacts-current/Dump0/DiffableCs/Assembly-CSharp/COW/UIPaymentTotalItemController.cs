// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentTotalItemController : UIBaseController // TypeDefIndex: 22948
{

	// Fields
	private UIPaymentTotalItemView m_View; // 0xB0
	private UIPaymentTotalItemController.BtnOperateType m_curOperation; // 0xB8
	private ClientActivityDesc m_Data; // 0xC0
	private List<UIPaymentTotalContentItemController> m_ContentItems; // 0xC8

	// Methods

	// RVA: 0x3D3FE4C Offset: 0x3D3FE4C VA: 0x3D3FE4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D3FEF8 Offset: 0x3D3FEF8 VA: 0x3D3FEF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D4012C Offset: 0x3D4012C VA: 0x3D4012C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D3ECE0 Offset: 0x3D3ECE0 VA: 0x3D3ECE0
	public void SetData(ClientActivityDesc desc) { }

	// RVA: 0x3D402E8 Offset: 0x3D402E8 VA: 0x3D402E8
	private void OnGetRewardClick() { }

	// RVA: 0x3D401D0 Offset: 0x3D401D0 VA: 0x3D401D0
	private void UpdateBtnOperateStatus() { }

	// RVA: 0x3D40410 Offset: 0x3D40410 VA: 0x3D40410
	public void .ctor() { }

	// RVA: 0x3D404C8 Offset: 0x3D404C8 VA: 0x3D404C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D404D0 Offset: 0x3D404D0 VA: 0x3D404D0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BtnOperateType // TypeDefIndex: 22947
{

	// Fields
	public int value__; // 0x0
	public const UIPaymentTotalItemController.BtnOperateType GetReward = 0;
	public const UIPaymentTotalItemController.BtnOperateType RewardFinished = 1;
	public const UIPaymentTotalItemController.BtnOperateType RewardUnfinish = 2;
	public const UIPaymentTotalItemController.BtnOperateType Forcast = 3;
}
