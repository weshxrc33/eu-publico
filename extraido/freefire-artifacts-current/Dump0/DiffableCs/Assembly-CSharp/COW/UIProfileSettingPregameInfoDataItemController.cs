// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileSettingPregameInfoDataItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23155
{

	// Fields
	private UIProfileSettingPregameInfoDataItemView m_View; // 0xB0
	private EAccount.Choices m_DataType; // 0xB8
	private UIModelProfile m_ModelProfile; // 0xC0
	private ELoadingBattleType m_LoadingBattleType; // 0xC8

	// Methods

	// RVA: 0x3E59DF0 Offset: 0x3E59DF0 VA: 0x3E59DF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E59E9C Offset: 0x3E59E9C VA: 0x3E59E9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E5A13C Offset: 0x3E5A13C VA: 0x3E5A13C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E5A2E4 Offset: 0x3E5A2E4 VA: 0x3E5A2E4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E4D684 Offset: 0x3E4D684 VA: 0x3E4D684
	public void SetViewData(ELoadingBattleType loadingBattleType, EAccount.Choices eDataType, BattleStatsInfo statsInfo) { }

	// RVA: 0x3E4EAC8 Offset: 0x3E4EAC8 VA: 0x3E4EAC8
	public void ShowGuide(Transform rootGuide, int depth) { }

	// RVA: 0x3E5A1FC Offset: 0x3E5A1FC VA: 0x3E5A1FC
	private void RefreshSelectState() { }

	// RVA: 0x3E5A370 Offset: 0x3E5A370 VA: 0x3E5A370
	private void OnBtnClick() { }

	// RVA: 0x3E5A400 Offset: 0x3E5A400 VA: 0x3E5A400
	public void .ctor() { }

	// RVA: 0x3E5A488 Offset: 0x3E5A488 VA: 0x3E5A488
	public void <>iFixBaseProxy_OnUIInit() { }
}
