// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIActivityGamePlayTabItemController : UIBaseController // TypeDefIndex: 15344
{

	// Fields
	protected GameObject m_Selected; // 0xB0
	protected GameObject m_UnSelected; // 0xB8
	protected UIButton m_Btn; // 0xC0
	protected UILabel m_SelectedLabel; // 0xC8
	protected UILabel m_UnSelectedLabel; // 0xD0
	protected UIActivityGamePlayWndController.TabGroup m_Group; // 0xD8
	protected IActivityGamePlayContext m_Context; // 0xE0

	// Methods

	// RVA: 0x194CC98 Offset: 0x194CC98 VA: 0x194CC98
	public static ResourceID GetResourceID() { }

	//  Slot: 56
	protected abstract void InitComponents();

	// RVA: 0x194CD3C Offset: 0x194CD3C VA: 0x194CD3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x194CEB8 Offset: 0x194CEB8 VA: 0x194CEB8
	public void SetViewData(UIActivityGamePlayWndController.TabGroup group, IActivityGamePlayContext context) { }

	// RVA: 0x194D07C Offset: 0x194D07C VA: 0x194D07C
	public void RefreshSelect() { }

	// RVA: 0x194D288 Offset: 0x194D288 VA: 0x194D288
	private void OnClick() { }

	// RVA: 0x194D39C Offset: 0x194D39C VA: 0x194D39C
	protected void .ctor() { }

	// RVA: 0x194D424 Offset: 0x194D424 VA: 0x194D424
	public void <>iFixBaseProxy_OnUIInit() { }
}
