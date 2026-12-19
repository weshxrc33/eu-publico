// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchTeamJoinItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16382
{

	// Fields
	private UICupMatchTeamJoinItemView m_View; // 0xC8
	private UIModelCupMatch m_ModelCupMatch; // 0xD0
	private FriendAccountInfoWithCupTeamInfo m_AccountInfoWithCupTeamInfo; // 0xD8
	private UICupMatchTeamJoinController m_Parent; // 0xE0
	private int m_CupMatchKey; // 0xE8

	// Methods

	// RVA: 0x1D6DC08 Offset: 0x1D6DC08 VA: 0x1D6DC08
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D6DCAC Offset: 0x1D6DCAC VA: 0x1D6DCAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D6DFA4 Offset: 0x1D6DFA4 VA: 0x1D6DFA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D6B73C Offset: 0x1D6B73C VA: 0x1D6B73C
	public void SetCupMatchKey(int cupMatchKey) { }

	// RVA: 0x1D6E014 Offset: 0x1D6E014 VA: 0x1D6E014 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1D6E748 Offset: 0x1D6E748 VA: 0x1D6E748
	private void LookOver() { }

	// RVA: 0x1D6E8D8 Offset: 0x1D6E8D8 VA: 0x1D6E8D8
	private void ApplyFor() { }

	// RVA: 0x1D6E500 Offset: 0x1D6E500 VA: 0x1D6E500
	private void UpdateApplyButtonView() { }

	// RVA: 0x1D6EA3C Offset: 0x1D6EA3C VA: 0x1D6EA3C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D6EC84 Offset: 0x1D6EC84 VA: 0x1D6EC84 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D6ED08 Offset: 0x1D6ED08 VA: 0x1D6ED08
	public void .ctor() { }

	// RVA: 0x1D6ED10 Offset: 0x1D6ED10 VA: 0x1D6ED10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D6ED18 Offset: 0x1D6ED18 VA: 0x1D6ED18
	public void <>iFixBaseProxy_OnUIDestory() { }
}
