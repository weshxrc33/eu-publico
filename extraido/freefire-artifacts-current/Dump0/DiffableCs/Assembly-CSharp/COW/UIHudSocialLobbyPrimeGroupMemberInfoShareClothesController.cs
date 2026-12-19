// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSocialLobbyPrimeGroupMemberInfoShareClothesController : UIBaseController // TypeDefIndex: 22054
{

	// Fields
	private UIHudSocialLobbyPrimeGroupMemberInfoShareClothesView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private ulong m_AccountID; // 0xC0
	private const string COUNTDOWN_TIME_FORMAT = "({0}s)";
	private EPrimeSetShareState m_State; // 0xC8
	private UIModelMatch m_ModelMatch; // 0xD0

	// Methods

	// RVA: 0x38F128C Offset: 0x38F128C VA: 0x38F128C
	public static ResourceID GetResourceID() { }

	// RVA: 0x38F1340 Offset: 0x38F1340 VA: 0x38F1340 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38F15CC Offset: 0x38F15CC VA: 0x38F15CC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38F1630 Offset: 0x38F1630 VA: 0x38F1630
	private void InitView() { }

	// RVA: 0x38F1718 Offset: 0x38F1718 VA: 0x38F1718
	private void OnApplySetShareInit() { }

	// RVA: 0x38F19CC Offset: 0x38F19CC VA: 0x38F19CC
	private void OnOfferSetShareInit() { }

	// RVA: 0x38F1C80 Offset: 0x38F1C80 VA: 0x38F1C80
	private void OnApplyAndOfferSetShareInit() { }

	// RVA: 0x38F204C Offset: 0x38F204C VA: 0x38F204C
	public void SetViewData(EPrimeSetShareState state, ulong accountID) { }

	// RVA: 0x38F20F8 Offset: 0x38F20F8 VA: 0x38F20F8
	private void ApplyCurrentStateView() { }

	// RVA: 0x38F1D8C Offset: 0x38F1D8C VA: 0x38F1D8C
	private void RegisterApplyAndOfferSetShareDelegate() { }

	// RVA: 0x38F21A8 Offset: 0x38F21A8 VA: 0x38F21A8
	private bool CheckInMatchMaking() { }

	// RVA: 0x38F22AC Offset: 0x38F22AC VA: 0x38F22AC
	private void OnExpandClick() { }

	// RVA: 0x38F2374 Offset: 0x38F2374 VA: 0x38F2374
	private void OnExpandCloseMaskClick() { }

	// RVA: 0x38F2424 Offset: 0x38F2424 VA: 0x38F2424
	private void OnExpandClickView() { }

	// RVA: 0x38F2484 Offset: 0x38F2484 VA: 0x38F2484
	private void DisableExpand() { }

	// RVA: 0x38F267C Offset: 0x38F267C VA: 0x38F267C
	private void TryDisableExpand(ulong accountID) { }

	// RVA: 0x38F2708 Offset: 0x38F2708 VA: 0x38F2708
	private void OnExpandApplyClick() { }

	// RVA: 0x38F2884 Offset: 0x38F2884 VA: 0x38F2884
	private void OnExpandOfferClick() { }

	// RVA: 0x38F2A00 Offset: 0x38F2A00 VA: 0x38F2A00
	private void OnClickDisable() { }

	// RVA: 0x38F1808 Offset: 0x38F1808 VA: 0x38F1808
	private void RegisterApplySetShareDelegate() { }

	// RVA: 0x38F2AE8 Offset: 0x38F2AE8 VA: 0x38F2AE8
	private void OnApplyClick() { }

	// RVA: 0x38F1ABC Offset: 0x38F1ABC VA: 0x38F1ABC
	private void RegisterOfferSetShareDelegate() { }

	// RVA: 0x38F2D4C Offset: 0x38F2D4C VA: 0x38F2D4C
	private void OnOfferClick() { }

	// RVA: 0x38F2818 Offset: 0x38F2818 VA: 0x38F2818
	private void RequestApplySetShare() { }

	// RVA: 0x38F2994 Offset: 0x38F2994 VA: 0x38F2994
	private void RequestOfferSetShare() { }

	// RVA: 0x38F2FB0 Offset: 0x38F2FB0 VA: 0x38F2FB0
	public UIWidget GetGuideWidget() { }

	// RVA: 0x38F3018 Offset: 0x38F3018 VA: 0x38F3018
	public void .ctor() { }

	// RVA: 0x38F30A0 Offset: 0x38F30A0 VA: 0x38F30A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38F30A8 Offset: 0x38F30A8 VA: 0x38F30A8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
