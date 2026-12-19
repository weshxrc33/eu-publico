// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAnniversaryRemindWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 14739
{

	// Fields
	private UIAnniversaryRemindWndView m_View; // 0xF0
	private UIStandardItemMiniController m_ItemCtrl; // 0xF8
	private BirthdayConfigData m_Data; // 0x100
	private UIModelAchievement m_Model; // 0x108
	private AchievementEntryDesc m_EntryDesc; // 0x110
	private bool m_NeedRequestUpdate; // 0x118
	private ulong m_StartShowTime; // 0x120

	// Methods

	// RVA: 0x17003B4 Offset: 0x17003B4 VA: 0x17003B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1700458 Offset: 0x1700458 VA: 0x1700458 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x170089C Offset: 0x170089C VA: 0x170089C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1700970 Offset: 0x1700970 VA: 0x1700970 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1700AB8 Offset: 0x1700AB8 VA: 0x1700AB8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1701194 Offset: 0x1701194 VA: 0x1701194 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1701218 Offset: 0x1701218 VA: 0x1701218 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17013A4 Offset: 0x17013A4 VA: 0x17013A4
	public void SetViewData(uint anniversaryYear, bool isAutoTask) { }

	// RVA: 0x1701B50 Offset: 0x1701B50 VA: 0x1701B50
	private void OnShareBtnClick() { }

	// RVA: 0x1701CA4 Offset: 0x1701CA4 VA: 0x1701CA4
	private void OnClaimBtnCLick() { }

	// RVA: 0x1701DBC Offset: 0x1701DBC VA: 0x1701DBC
	private void OnCloseBtnClick() { }

	// RVA: 0x1700D6C Offset: 0x1700D6C VA: 0x1700D6C
	private void RefreshItem() { }

	// RVA: 0x1701ABC Offset: 0x1701ABC VA: 0x1701ABC
	private void PlayAnimIn() { }

	// RVA: 0x1701E34 Offset: 0x1701E34 VA: 0x1701E34
	private void PlayAnimReward() { }

	// RVA: 0x1701D28 Offset: 0x1701D28 VA: 0x1701D28
	private void PlayAnimInWithGiftGot() { }

	// RVA: 0x1701EC8 Offset: 0x1701EC8 VA: 0x1701EC8
	public void .ctor() { }

	// RVA: 0x1701ED0 Offset: 0x1701ED0 VA: 0x1701ED0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1701ED8 Offset: 0x1701ED8 VA: 0x1701ED8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1701EE0 Offset: 0x1701EE0 VA: 0x1701EE0
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x1701EE8 Offset: 0x1701EE8 VA: 0x1701EE8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
