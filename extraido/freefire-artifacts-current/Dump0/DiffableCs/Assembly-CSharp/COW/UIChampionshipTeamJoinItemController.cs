// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipTeamJoinItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 16176
{

	// Fields
	private UIChampionshipTeamJoinItemView m_View; // 0xC8
	private UIModelChampionship m_ModelChampionship; // 0xD0
	private FriendAccountInfo m_AccountInfo; // 0xD8
	private UIChampionshipTeamJoinController m_Parent; // 0xE0
	private uint m_ChampionshipType; // 0xE8

	// Methods

	// RVA: 0x1C714C8 Offset: 0x1C714C8 VA: 0x1C714C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C7156C Offset: 0x1C7156C VA: 0x1C7156C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C71864 Offset: 0x1C71864 VA: 0x1C71864 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C707CC Offset: 0x1C707CC VA: 0x1C707CC
	public void SetChampionshipType(uint championshipType) { }

	// RVA: 0x1C718D4 Offset: 0x1C718D4 VA: 0x1C718D4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1C71F9C Offset: 0x1C71F9C VA: 0x1C71F9C
	private void LookOver() { }

	// RVA: 0x1C72080 Offset: 0x1C72080 VA: 0x1C72080
	private void ApplyFor() { }

	// RVA: 0x1C71D5C Offset: 0x1C71D5C VA: 0x1C71D5C
	private void UpdateApplyButtonView() { }

	// RVA: 0x1C7210C Offset: 0x1C7210C VA: 0x1C7210C Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1C72298 Offset: 0x1C72298 VA: 0x1C72298 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1C7231C Offset: 0x1C7231C VA: 0x1C7231C
	public void .ctor() { }

	// RVA: 0x1C72324 Offset: 0x1C72324 VA: 0x1C72324
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C7232C Offset: 0x1C7232C VA: 0x1C7232C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
