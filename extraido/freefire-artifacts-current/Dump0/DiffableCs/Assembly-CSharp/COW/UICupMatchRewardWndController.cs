// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchRewardWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16367
{

	// Fields
	private UICupMatchRewardWndView m_View; // 0xF0
	private UIModelCupMatch m_ModelCupMatch; // 0xF8
	private uint m_CupMatchType; // 0x100
	private uint m_CupMatchID; // 0x104
	private int m_CupMatchKey; // 0x108
	private UICupMatchRewardBoxAnimController m_BoxCtrl; // 0x110

	// Methods

	// RVA: 0x1D6294C Offset: 0x1D6294C VA: 0x1D6294C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D629F0 Offset: 0x1D629F0 VA: 0x1D629F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D62EEC Offset: 0x1D62EEC VA: 0x1D62EEC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D62F5C Offset: 0x1D62F5C VA: 0x1D62F5C
	public void SetData(uint cupMatchType, uint cupMatchID) { }

	// RVA: 0x1D63090 Offset: 0x1D63090 VA: 0x1D63090
	private void RefreshView() { }

	// RVA: 0x1D62D8C Offset: 0x1D62D8C VA: 0x1D62D8C
	private void HideAllUI() { }

	// RVA: 0x1D632F4 Offset: 0x1D632F4 VA: 0x1D632F4
	private void OnClaimBtnClick() { }

	// RVA: 0x1D6335C Offset: 0x1D6335C VA: 0x1D6335C
	private void OnConfirmBtnClick() { }

	// RVA: 0x1D633B8 Offset: 0x1D633B8 VA: 0x1D633B8
	private void OnGotoBtnClick() { }

	// RVA: 0x1D63498 Offset: 0x1D63498 VA: 0x1D63498 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x1D634F0 Offset: 0x1D634F0 VA: 0x1D634F0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x1D63544 Offset: 0x1D63544 VA: 0x1D63544 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D63744 Offset: 0x1D63744 VA: 0x1D63744 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D637C8 Offset: 0x1D637C8 VA: 0x1D637C8
	public void .ctor() { }

	// RVA: 0x1D637D0 Offset: 0x1D637D0 VA: 0x1D637D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D637D8 Offset: 0x1D637D8 VA: 0x1D637D8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D637E0 Offset: 0x1D637E0 VA: 0x1D637E0
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x1D637E8 Offset: 0x1D637E8 VA: 0x1D637E8
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
