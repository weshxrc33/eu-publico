// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIPrimeGroupMemberInfoShareClothesController : UIBaseController // TypeDefIndex: 23033
{

	// Fields
	private UIPrimeGroupMemberInfoShareClothesView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private ulong m_AccountID; // 0xC0
	private const string COUNTDOWN_TIME_FORMAT = "({0}s)";
	private EPrimeSetShareState m_State; // 0xC8
	private UIModelMatch m_ModelMatch; // 0xD0
	private UIModelCustomRoom m_ModelRoom; // 0xD8

	// Methods

	// RVA: 0x3D87E94 Offset: 0x3D87E94 VA: 0x3D87E94
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D87F40 Offset: 0x3D87F40 VA: 0x3D87F40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D88204 Offset: 0x3D88204 VA: 0x3D88204 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D88268 Offset: 0x3D88268 VA: 0x3D88268
	private void InitView() { }

	// RVA: 0x3D88350 Offset: 0x3D88350 VA: 0x3D88350
	private void OnApplySetShareInit() { }

	// RVA: 0x3D88604 Offset: 0x3D88604 VA: 0x3D88604
	private void OnOfferSetShareInit() { }

	// RVA: 0x3D888B8 Offset: 0x3D888B8 VA: 0x3D888B8
	private void OnApplyAndOfferSetShareInit() { }

	// RVA: 0x3D88C84 Offset: 0x3D88C84 VA: 0x3D88C84
	public void SetViewData(EPrimeSetShareState state, ulong accountID) { }

	// RVA: 0x3D889C4 Offset: 0x3D889C4 VA: 0x3D889C4
	private void RegisterApplyAndOfferSetShareDelegate() { }

	// RVA: 0x3D88D78 Offset: 0x3D88D78 VA: 0x3D88D78
	private bool CheckInMatchMaking() { }

	// RVA: 0x3D88E7C Offset: 0x3D88E7C VA: 0x3D88E7C
	private void OnExpandClick() { }

	// RVA: 0x3D88F44 Offset: 0x3D88F44 VA: 0x3D88F44
	private void OnExpandCloseMaskClick() { }

	// RVA: 0x3D88FF4 Offset: 0x3D88FF4 VA: 0x3D88FF4
	private void OnExpandClickView() { }

	// RVA: 0x3D89054 Offset: 0x3D89054 VA: 0x3D89054
	private void DisableExpand() { }

	// RVA: 0x3D8924C Offset: 0x3D8924C VA: 0x3D8924C
	private void TryDisableExpand(ulong accountID) { }

	// RVA: 0x3D892D8 Offset: 0x3D892D8 VA: 0x3D892D8
	private void OnExpandApplyClick() { }

	// RVA: 0x3D89454 Offset: 0x3D89454 VA: 0x3D89454
	private void OnExpandOfferClick() { }

	// RVA: 0x3D895D0 Offset: 0x3D895D0 VA: 0x3D895D0
	private void OnClickDisable() { }

	// RVA: 0x3D88440 Offset: 0x3D88440 VA: 0x3D88440
	private void RegisterApplySetShareDelegate() { }

	// RVA: 0x3D896B8 Offset: 0x3D896B8 VA: 0x3D896B8
	private void OnApplyClick() { }

	// RVA: 0x3D886F4 Offset: 0x3D886F4 VA: 0x3D886F4
	private void RegisterOfferSetShareDelegate() { }

	// RVA: 0x3D8991C Offset: 0x3D8991C VA: 0x3D8991C
	private void OnOfferClick() { }

	// RVA: 0x3D893E8 Offset: 0x3D893E8 VA: 0x3D893E8
	private void RequestApplySetShare() { }

	// RVA: 0x3D89564 Offset: 0x3D89564 VA: 0x3D89564
	private void RequestOfferSetShare() { }

	// RVA: 0x3D89B80 Offset: 0x3D89B80 VA: 0x3D89B80
	public UIWidget GetGuideWidget() { }

	// RVA: 0x3D89BE8 Offset: 0x3D89BE8 VA: 0x3D89BE8
	public void .ctor() { }

	// RVA: 0x3D89C70 Offset: 0x3D89C70 VA: 0x3D89C70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D89C78 Offset: 0x3D89C78 VA: 0x3D89C78
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
