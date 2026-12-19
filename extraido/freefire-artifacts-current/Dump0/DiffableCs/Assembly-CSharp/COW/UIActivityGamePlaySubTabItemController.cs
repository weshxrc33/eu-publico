// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityGamePlaySubTabItemController : UIBaseController // TypeDefIndex: 15343
{

	// Fields
	protected GameObject m_Selected; // 0xB0
	protected GameObject m_UnSelected; // 0xB8
	protected UIButton m_Btn; // 0xC0
	protected UILabel m_SelectedLabel; // 0xC8
	protected UILabel m_UnSelectedLabel; // 0xD0
	protected GameObject m_Line; // 0xD8
	protected BigEventGameplayTipsSettingDesc m_Desc; // 0xE0
	protected IActivityGamePlayContext m_Context; // 0xE8

	// Methods

	// RVA: 0x194C378 Offset: 0x194C378 VA: 0x194C378
	public static ResourceID GetResourceID() { }

	//  Slot: 56
	protected abstract void InitComponents();

	// RVA: 0x194C41C Offset: 0x194C41C VA: 0x194C41C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x194C6F0 Offset: 0x194C6F0 VA: 0x194C6F0
	public void SetViewData(BigEventGameplayTipsSettingDesc desc, IActivityGamePlayContext context) { }

	// RVA: 0x194C8B4 Offset: 0x194C8B4 VA: 0x194C8B4
	public void RefreshView() { }

	// RVA: 0x194C5A4 Offset: 0x194C5A4 VA: 0x194C5A4
	private void ResetSelectState(bool selected) { }

	// RVA: 0x194CAF8 Offset: 0x194CAF8 VA: 0x194CAF8
	private void OnClick() { }

	// RVA: 0x194CC08 Offset: 0x194CC08 VA: 0x194CC08
	protected void .ctor() { }

	// RVA: 0x194CC90 Offset: 0x194CC90 VA: 0x194CC90
	public void <>iFixBaseProxy_OnUIInit() { }
}
