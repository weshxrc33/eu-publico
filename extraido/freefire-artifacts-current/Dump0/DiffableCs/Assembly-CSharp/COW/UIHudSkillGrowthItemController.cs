// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSkillGrowthItemController : UIBaseController // TypeDefIndex: 22033
{

	// Fields
	private UIHudSkillGrowthItemView m_View; // 0xB0
	private AvatarSkillData m_Data; // 0xB8
	private uint m_Skill2Learn; // 0xC0
	private bool m_IsNewSkill; // 0xC4

	// Methods

	// RVA: 0x38DA4C0 Offset: 0x38DA4C0 VA: 0x38DA4C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x38DA56C Offset: 0x38DA56C VA: 0x38DA56C Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x38D8218 Offset: 0x38D8218 VA: 0x38D8218
	public void SetView(uint skillID, bool isRecommended) { }

	[IDTag(1)]
	// RVA: 0x38D8308 Offset: 0x38D8308 VA: 0x38D8308
	public void SetView(GJGHHDOCGBM skill) { }

	// RVA: 0x38DA858 Offset: 0x38DA858 VA: 0x38DA858
	private void SetViewInternal(bool newSkill) { }

	// RVA: 0x38DAF1C Offset: 0x38DAF1C VA: 0x38DAF1C
	private void OnSkillClick() { }

	// RVA: 0x38DAFFC Offset: 0x38DAFFC VA: 0x38DAFFC
	private void OnDragScrollClick() { }

	// RVA: 0x38DB10C Offset: 0x38DB10C VA: 0x38DB10C
	private void OnItemSelect(uint id, bool flag1) { }

	// RVA: 0x38DB1F4 Offset: 0x38DB1F4 VA: 0x38DB1F4
	public void .ctor() { }

	// RVA: 0x38DB27C Offset: 0x38DB27C VA: 0x38DB27C
	public void <>iFixBaseProxy_OnUIInit() { }
}
