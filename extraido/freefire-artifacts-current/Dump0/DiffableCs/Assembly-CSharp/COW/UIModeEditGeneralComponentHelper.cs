// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModeEditGeneralComponentHelper // TypeDefIndex: 25153
{

	// Fields
	public UIModelUGCModeEdit Model; // 0x10
	public GeneralComponentData GeneralData; // 0x18
	public UIBaseController Context; // 0x20
	private UISprite BG; // 0x28
	private Action EnabledChanged; // 0x30
	private UIModeEditGeneralComponentHelper m_ParentGeneralHelper; // 0x38

	// Methods

	// RVA: 0x45C4498 Offset: 0x45C4498 VA: 0x45C4498
	public void .ctor(UIBaseController context, GeneralComponentData generalData, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x45C4E3C Offset: 0x45C4E3C VA: 0x45C4E3C
	public void .ctor(UIBaseController context, GeneralComponentData generalData, UILabel title, UISprite bg, UIButton tip, UIModeEditGeneralComponentHelper parentGeneralHelper) { }

	// RVA: 0x45C50F0 Offset: 0x45C50F0 VA: 0x45C50F0
	public void Destroy() { }

	// RVA: 0x45C53F4 Offset: 0x45C53F4 VA: 0x45C53F4
	public void HideBG() { }

	// RVA: 0x45C546C Offset: 0x45C546C VA: 0x45C546C
	public void ShowTip() { }

	// RVA: 0x45C5698 Offset: 0x45C5698 VA: 0x45C5698
	private void OnEnabledChanged() { }

	// RVA: 0x45C574C Offset: 0x45C574C VA: 0x45C574C
	public void AddOnEnableChanged(Action callback) { }

	// RVA: 0x45C5848 Offset: 0x45C5848 VA: 0x45C5848
	public bool IsInHierarchyEnable() { }
}
