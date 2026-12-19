// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileSettingPregameInfoSubDataItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23156
{

	// Fields
	private UIProfileSettingPregameInfoSubDataItemView m_View; // 0xB0
	private EAccount.Choices m_DataType; // 0xB8
	private UIModelProfile m_ModelProfile; // 0xC0
	private ELoadingBattleType m_LoadingBattleType; // 0xC8

	// Methods

	// RVA: 0x3E5A490 Offset: 0x3E5A490 VA: 0x3E5A490
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E5A544 Offset: 0x3E5A544 VA: 0x3E5A544 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E5A7E4 Offset: 0x3E5A7E4 VA: 0x3E5A7E4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E5A994 Offset: 0x3E5A994 VA: 0x3E5A994 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E4D7E8 Offset: 0x3E4D7E8 VA: 0x3E4D7E8
	public void SetViewData(ELoadingBattleType loadingBattleType, EAccount.Choices eDataType, BattleStatsInfo statsInfo) { }

	// RVA: 0x3E5AA20 Offset: 0x3E5AA20 VA: 0x3E5AA20
	public void ShowGuide(Transform rootGuide, int depth) { }

	// RVA: 0x3E5A8A4 Offset: 0x3E5A8A4 VA: 0x3E5A8A4
	private void RefreshSelectState() { }

	// RVA: 0x3E5AC7C Offset: 0x3E5AC7C VA: 0x3E5AC7C
	private void OnBtnClick() { }

	// RVA: 0x3E5AD0C Offset: 0x3E5AD0C VA: 0x3E5AD0C
	public void .ctor() { }

	// RVA: 0x3E5AD94 Offset: 0x3E5AD94 VA: 0x3E5AD94
	public void <>iFixBaseProxy_OnUIInit() { }
}
