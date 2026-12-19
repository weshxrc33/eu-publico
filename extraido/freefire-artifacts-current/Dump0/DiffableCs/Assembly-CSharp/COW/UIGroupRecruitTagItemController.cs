// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGroupRecruitTagItemController : UIBaseController // TypeDefIndex: 21029
{

	// Fields
	private UIGroupRecruitTagItemView m_View; // 0xB0
	private string m_TagIconName; // 0xB8
	private string m_TagName; // 0xC0
	private bool m_CanClick; // 0xC8
	private bool m_IsSelected; // 0xC9
	private bool m_IsFullSelected; // 0xCA
	private bool m_IsOccupationLimit; // 0xCB
	private uint m_TagId; // 0xCC
	private RecruitTagStyle m_TagStyle; // 0xD0
	private UIModelRecruit m_ModelRecruit; // 0xD8

	// Properties
	public uint TagId { get; set; }

	// Methods

	// RVA: 0x338D994 Offset: 0x338D994 VA: 0x338D994
	public uint get_TagId() { }

	// RVA: 0x338D9F4 Offset: 0x338D9F4 VA: 0x338D9F4
	public void set_TagId(uint value) { }

	// RVA: 0x338DA5C Offset: 0x338DA5C VA: 0x338DA5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x338DB08 Offset: 0x338DB08 VA: 0x338DB08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x338DD90 Offset: 0x338DD90 VA: 0x338DD90
	public void SetTagView(uint tagId, RecruitTagStyle tagStyle) { }

	// RVA: 0x338E11C Offset: 0x338E11C VA: 0x338E11C
	public void SetBtnClickState(bool canClick) { }

	// RVA: 0x338E19C Offset: 0x338E19C VA: 0x338E19C
	public void SetFullSelectState(bool fullSelected) { }

	// RVA: 0x338E20C Offset: 0x338E20C VA: 0x338E20C
	public void SetOccupationState(bool occupationSelected) { }

	// RVA: 0x338E274 Offset: 0x338E274 VA: 0x338E274
	public void SetSelectState(bool isSelect) { }

	// RVA: 0x338E2DC Offset: 0x338E2DC VA: 0x338E2DC
	public void OnTagBtnClick() { }

	// RVA: 0x338E5A4 Offset: 0x338E5A4 VA: 0x338E5A4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x338E608 Offset: 0x338E608 VA: 0x338E608
	public void .ctor() { }

	// RVA: 0x338E690 Offset: 0x338E690 VA: 0x338E690
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x338E698 Offset: 0x338E698 VA: 0x338E698
	public void <>iFixBaseProxy_OnUIDestory() { }
}
