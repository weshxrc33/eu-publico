// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPresetPickSkillItemController : UIBaseController // TypeDefIndex: 21841
{

	// Fields
	private UIHudPresetPickSkillItemView m_View; // 0xB0
	private uint m_SkillID; // 0xB8
	private Color m_GreenNormalBGColor; // 0xBC
	private Color m_YellowNormalBGColor; // 0xCC
	private Color m_RedNormalBGColor; // 0xDC
	private Color m_WhiteNormalBGColor; // 0xEC

	// Methods

	// RVA: 0x380A768 Offset: 0x380A768 VA: 0x380A768
	public static ResourceID GetResourceID() { }

	// RVA: 0x380A81C Offset: 0x380A81C VA: 0x380A81C Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x380A87C Offset: 0x380A87C VA: 0x380A87C
	public static bool DontDestroy() { }

	// RVA: 0x380A8C8 Offset: 0x380A8C8 VA: 0x380A8C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x380AAFC Offset: 0x380AAFC VA: 0x380AAFC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x380ABE4 Offset: 0x380ABE4 VA: 0x380ABE4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x380A59C Offset: 0x380A59C VA: 0x380A59C
	public void SetEmptyView(bool isPetSkill = false, bool isTeammateSkill = false) { }

	// RVA: 0x380A278 Offset: 0x380A278 VA: 0x380A278
	public void SetViewData(uint SkillID, bool isPetSkill, bool skillBtnEnable = false, bool isTeammateSkill = false, bool isActiveSkill = false) { }

	// RVA: 0x380AD8C Offset: 0x380AD8C VA: 0x380AD8C
	private void OnSkillBtnClick() { }

	// RVA: 0x380AC60 Offset: 0x380AC60 VA: 0x380AC60
	private void SetNormalBGColor(char type) { }

	// RVA: 0x380AFF8 Offset: 0x380AFF8 VA: 0x380AFF8
	public void .ctor() { }

	// RVA: 0x380B080 Offset: 0x380B080 VA: 0x380B080
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x380B088 Offset: 0x380B088 VA: 0x380B088
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x380B090 Offset: 0x380B090 VA: 0x380B090
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x380B098 Offset: 0x380B098 VA: 0x380B098
	public void <>iFixBaseProxy_OnUIDestory() { }
}
