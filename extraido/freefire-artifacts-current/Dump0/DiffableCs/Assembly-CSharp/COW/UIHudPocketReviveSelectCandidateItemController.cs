// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPocketReviveSelectCandidateItemController : UIBaseController // TypeDefIndex: 21822
{

	// Fields
	private bool m_Selected; // 0xAA
	private UIHudPocketReviveSelectCandidateItemView m_View; // 0xB0
	private UIHudPocketReviveSelectCandidateItemViewData m_ViewData; // 0xB8

	// Properties
	public bool Selected { get; }
	public HMGPJFPFGNN SelectedPlayer { get; }
	private bool IsSingleSelection { get; }

	// Methods

	// RVA: 0x37EB530 Offset: 0x37EB530 VA: 0x37EB530
	public bool get_Selected() { }

	// RVA: 0x37EB588 Offset: 0x37EB588 VA: 0x37EB588
	public HMGPJFPFGNN get_SelectedPlayer() { }

	// RVA: 0x37EB678 Offset: 0x37EB678 VA: 0x37EB678
	private bool get_IsSingleSelection() { }

	// RVA: 0x37EB6D8 Offset: 0x37EB6D8 VA: 0x37EB6D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x37EB78C Offset: 0x37EB78C VA: 0x37EB78C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37EBA74 Offset: 0x37EBA74 VA: 0x37EBA74
	private void AddEventDelegates() { }

	// RVA: 0x37EBB78 Offset: 0x37EBB78 VA: 0x37EBB78
	private void OnSelectBtnClick() { }

	// RVA: 0x37EBE94 Offset: 0x37EBE94 VA: 0x37EBE94
	public void SetViewData(UIHudPocketReviveSelectCandidateItemViewData viewData) { }

	// RVA: 0x37EC390 Offset: 0x37EC390 VA: 0x37EC390
	public void UpdateSelectedState(bool selected) { }

	// RVA: 0x37EB924 Offset: 0x37EB924 VA: 0x37EB924
	private void SetupDefaultState() { }

	// RVA: 0x37EBF24 Offset: 0x37EBF24 VA: 0x37EBF24
	private void SetSelectionMode() { }

	// RVA: 0x37EC08C Offset: 0x37EC08C VA: 0x37EC08C
	private void SetReviveCandidateName() { }

	// RVA: 0x37EC100 Offset: 0x37EC100 VA: 0x37EC100
	private void SetColoredTeamIndex() { }

	// RVA: 0x37EC224 Offset: 0x37EC224 VA: 0x37EC224
	private void UpdateSelectedStateInternal(bool selected) { }

	// RVA: 0x37EC3FC Offset: 0x37EC3FC VA: 0x37EC3FC
	public void .ctor() { }

	// RVA: 0x37EC484 Offset: 0x37EC484 VA: 0x37EC484
	public void <>iFixBaseProxy_OnUIInit() { }
}
