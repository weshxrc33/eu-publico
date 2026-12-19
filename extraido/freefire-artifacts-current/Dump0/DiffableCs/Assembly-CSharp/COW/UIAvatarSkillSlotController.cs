// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAvatarSkillSlotController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19770
{

	// Fields
	private uint m_AvatarID; // 0xAC
	private int m_SlotIndex; // 0xB0
	private bool m_IsSharedSkill; // 0xB4
	private UIAvatarSkillSlotView m_View; // 0xB8
	private UIModelAvatarProfile m_Model; // 0xC0
	private AvatarProfile m_AvatarProfile; // 0xC8
	private UIModelBanPick m_ModelBanPick; // 0xD0
	private uint m_DelayCallID; // 0xD8
	private AvatarSkillData m_Skilldata; // 0xE0
	private bool m_IsCSBPMode; // 0xE8

	// Properties
	public bool IsCSBPMode { get; set; }

	// Methods

	// RVA: 0x2D767F8 Offset: 0x2D767F8 VA: 0x2D767F8
	public bool get_IsCSBPMode() { }

	// RVA: 0x2D76858 Offset: 0x2D76858 VA: 0x2D76858
	public void set_IsCSBPMode(bool value) { }

	// RVA: 0x2D768C0 Offset: 0x2D768C0 VA: 0x2D768C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D76CF4 Offset: 0x2D76CF4 VA: 0x2D76CF4
	public List<EventDelegate> SlotBtnOnClickDelegates() { }

	// RVA: 0x2D76D64 Offset: 0x2D76D64 VA: 0x2D76D64
	public void SetEmptySkillIcon() { }

	// RVA: 0x2D76E54 Offset: 0x2D76E54 VA: 0x2D76E54
	public void SetData(uint skillID, int slotindex, bool isLocked, uint avatarid, bool isUnReachLv = false, bool isSharedSkill = false) { }

	// RVA: 0x2D77260 Offset: 0x2D77260 VA: 0x2D77260
	private void SetSharedSkillView(uint skillId, bool isSharedSkill) { }

	// RVA: 0x2D77368 Offset: 0x2D77368 VA: 0x2D77368
	private void RefreshSharedSkillViewAfterRequest() { }

	// RVA: 0x2D77400 Offset: 0x2D77400 VA: 0x2D77400
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D770A8 Offset: 0x2D770A8 VA: 0x2D770A8
	private void SetBgColor(char type) { }

	// RVA: 0x2D774AC Offset: 0x2D774AC VA: 0x2D774AC
	public void SetNotOwnIcon() { }

	// RVA: 0x2D775A4 Offset: 0x2D775A4 VA: 0x2D775A4
	public void OnSlotClick() { }

	[IDTag(1)]
	// RVA: 0x2D77908 Offset: 0x2D77908 VA: 0x2D77908
	private void OnSkillWindowClose(UiAvatarprofileEquipskillContext ctx) { }

	[IDTag(0)]
	// RVA: 0x2D77970 Offset: 0x2D77970 VA: 0x2D77970
	private void OnSkillWindowClose() { }

	// RVA: 0x2D77A70 Offset: 0x2D77A70 VA: 0x2D77A70
	public void DisableSlotBtn() { }

	// RVA: 0x2D77B00 Offset: 0x2D77B00 VA: 0x2D77B00
	public void ClearData() { }

	// RVA: 0x2D77B9C Offset: 0x2D77B9C VA: 0x2D77B9C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D77C68 Offset: 0x2D77C68 VA: 0x2D77C68 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D77CF0 Offset: 0x2D77CF0 VA: 0x2D77CF0
	public void ChangeLoadoutPlan() { }

	// RVA: 0x2D77E84 Offset: 0x2D77E84 VA: 0x2D77E84
	public void SetEmptyIconVisible(bool visible) { }

	// RVA: 0x2D77F00 Offset: 0x2D77F00 VA: 0x2D77F00
	public void .ctor() { }

	// RVA: 0x2D77F88 Offset: 0x2D77F88 VA: 0x2D77F88
	public void <>iFixBaseProxy_OnUIInit() { }
}
