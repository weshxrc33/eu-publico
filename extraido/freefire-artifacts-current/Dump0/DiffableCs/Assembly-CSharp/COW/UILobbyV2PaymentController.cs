// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2PaymentController : UIBaseController // TypeDefIndex: 17544
{

	// Fields
	private UILobbyV2PaymentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIModelPayment m_ModelPayment; // 0xC0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xC8
	private UICountDownController m_PaymentCountDownCtrl; // 0xD0
	private uint m_PaymentType; // 0xD8
	private uint m_AnimDelayCall; // 0xDC
	private float m_FlyTime; // 0xE0
	private uint m_LastPaymentType; // 0xE4
	private Vector3 m_StartPos; // 0xE8
	private Vector3 m_EndPos; // 0xF4
	private ResourceID m_VFXResId; // 0x100
	private GameObject m_VFXObj; // 0x108
	private UITipsNormalController m_TipsCtrl; // 0x110
	private UILobbyV2PaymentSquadTreasureDAController m_SquadTreasureDACtrl; // 0x118

	// Methods

	// RVA: 0x2304224 Offset: 0x2304224 VA: 0x2304224
	public static ResourceID GetResourceID() { }

	// RVA: 0x23042D0 Offset: 0x23042D0 VA: 0x23042D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2304624 Offset: 0x2304624 VA: 0x2304624 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x230480C Offset: 0x230480C VA: 0x230480C
	private void OnPaymentBtnClick() { }

	// RVA: 0x2305220 Offset: 0x2305220 VA: 0x2305220
	public void RefreshPaymentView(ulong paymentEndTime, uint paymentType, uint entranceType) { }

	// RVA: 0x2305B00 Offset: 0x2305B00 VA: 0x2305B00
	private void RefreshVFX() { }

	// RVA: 0x23058F4 Offset: 0x23058F4 VA: 0x23058F4
	private void RefreshSpecialVFX() { }

	// RVA: 0x2305808 Offset: 0x2305808 VA: 0x2305808
	private void HideSpecialVFX() { }

	// RVA: 0x2305E44 Offset: 0x2305E44 VA: 0x2305E44
	private void InstantVFXObj() { }

	// RVA: 0x23046F0 Offset: 0x23046F0 VA: 0x23046F0
	private void DestroyVFXObj() { }

	// RVA: 0x23060F0 Offset: 0x23060F0 VA: 0x23060F0
	public void ResetTipsContainer(bool isShow) { }

	// RVA: 0x230616C Offset: 0x230616C VA: 0x230616C
	private void OnGrowthFundV2Close() { }

	// RVA: 0x23061E4 Offset: 0x23061E4 VA: 0x23061E4
	private void ExecuteFlyEffect() { }

	// RVA: 0x230642C Offset: 0x230642C VA: 0x230642C
	private string GetTitleLabel() { }

	// RVA: 0x2305CA0 Offset: 0x2305CA0 VA: 0x2305CA0
	private void InitTipsView() { }

	// RVA: 0x2306500 Offset: 0x2306500 VA: 0x2306500
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x23065F0 Offset: 0x23065F0 VA: 0x23065F0
	private void <ExecuteFlyEffect>b__27_0() { }

	// RVA: 0x2306650 Offset: 0x2306650 VA: 0x2306650
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2306658 Offset: 0x2306658 VA: 0x2306658
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 17543
{

	// Fields
	public uint entranceType; // 0x10

	// Methods

	// RVA: 0x2305800 Offset: 0x2305800 VA: 0x2305800
	public void .ctor() { }

	// RVA: 0x2306660 Offset: 0x2306660 VA: 0x2306660
	internal void <RefreshPaymentView>b__0() { }
}
