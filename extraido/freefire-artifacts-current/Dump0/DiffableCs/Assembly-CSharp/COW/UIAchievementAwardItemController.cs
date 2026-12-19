// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAchievementAwardItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 14710
{

	// Fields
	private UIModelAchievement m_Model; // 0xC8
	private UIAchievementAwardItemView m_View; // 0xD0
	private AchievementConfigDesc m_ConfigDesc; // 0xD8
	private const int MAX_AWARD_ITEMS_COUNT = 3;
	private List<UIStandardItemMiniController> m_AwardItemCtrlList; // 0xE0

	// Methods

	// RVA: 0x16E0378 Offset: 0x16E0378 VA: 0x16E0378
	public static ResourceID GetResourceID() { }

	// RVA: 0x16E041C Offset: 0x16E041C VA: 0x16E041C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16E06AC Offset: 0x16E06AC VA: 0x16E06AC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x16E0D38 Offset: 0x16E0D38 VA: 0x16E0D38
	private void OnBtnClaimeClick() { }

	// RVA: 0x16E0DB0 Offset: 0x16E0DB0 VA: 0x16E0DB0 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x16E0FCC Offset: 0x16E0FCC VA: 0x16E0FCC Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x16E1050 Offset: 0x16E1050 VA: 0x16E1050
	public void .ctor() { }

	// RVA: 0x16E10DC Offset: 0x16E10DC VA: 0x16E10DC
	public void <>iFixBaseProxy_OnUIInit() { }
}
