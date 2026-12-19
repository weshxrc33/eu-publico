// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIProfileCustomCollectionItemBaseController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 18344
{

	// Fields
	protected Vector3 m_Table2ItemOffset; // 0xAC
	protected UIProfileCustomController ProfileCustomNaviCtrl; // 0xB8
	public ProfileCustomModuleData CustomModuleData; // 0xC0
	protected bool m_InEditScene; // 0xC8
	protected bool m_InBriefBox; // 0xC9
	protected bool m_IsSelf; // 0xCA
	protected ProfileDataPunishSwitchConfig m_ProfileDataPunishConfig; // 0xD0

	// Properties
	public int ModuleID { get; }

	// Methods

	// RVA: 0x272DBC0 Offset: 0x272DBC0 VA: 0x272DBC0
	public int get_ModuleID() { }

	// RVA: 0x272CC44 Offset: 0x272CC44 VA: 0x272CC44 Slot: 26
	protected override void OnUIInit() { }

	//  Slot: 59
	protected abstract ProfileCustomDragDropItem GetDragDropItem();

	//  Slot: 60
	public abstract GameObject GetIcon();

	// RVA: 0x272AAF0 Offset: 0x272AAF0 VA: 0x272AAF0
	public void InitItemConfig(bool inBriefBox, bool inEditScene, bool isSelf, ProfileCustomDragTemplate template, UIDragDropItem.Restriction restriction = 1) { }

	// RVA: 0x272DD50 Offset: 0x272DD50 VA: 0x272DD50
	public void SetProfileDataPunishConfig(ProfileDataPunishSwitchConfig config) { }

	// RVA: 0x272DDC0 Offset: 0x272DDC0 VA: 0x272DDC0
	protected void SendItemClickEvent() { }

	// RVA: 0x272E12C Offset: 0x272E12C VA: 0x272E12C
	protected void SendItemDeleteEvent() { }

	// RVA: 0x272E248 Offset: 0x272E248 VA: 0x272E248 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x272E364 Offset: 0x272E364 VA: 0x272E364 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x272E3FC Offset: 0x272E3FC VA: 0x272E3FC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x272E494 Offset: 0x272E494 VA: 0x272E494 Slot: 61
	protected virtual void CaclulateItemOffset() { }

	// RVA: 0x272D160 Offset: 0x272D160 VA: 0x272D160 Slot: 62
	public virtual void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x272E520 Offset: 0x272E520 VA: 0x272E520 Slot: 63
	public virtual void ShowBgByBriefBox() { }

	// RVA: 0x272DCC0 Offset: 0x272DCC0 VA: 0x272DCC0
	protected void .ctor() { }

	// RVA: 0x272E57C Offset: 0x272E57C VA: 0x272E57C
	public void <>iFixBaseProxy_OnUIInit() { }
}
