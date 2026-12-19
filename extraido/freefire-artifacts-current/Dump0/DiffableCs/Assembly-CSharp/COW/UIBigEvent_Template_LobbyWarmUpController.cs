// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_Template_LobbyWarmUpController : UIPopupWindowController // TypeDefIndex: 14810
{

	// Fields
	private UIBigEvent_Template_LobbyWarmUpView m_View; // 0xF0
	private UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xF8
	private EBigEventTemplateUseType m_TemplateUseType; // 0x100
	protected CountDownConfig m_Config; // 0x108
	private ulong m_StartShowTime; // 0x110

	// Methods

	// RVA: 0x1749C6C Offset: 0x1749C6C VA: 0x1749C6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1749D10 Offset: 0x1749D10 VA: 0x1749D10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x174A03C Offset: 0x174A03C VA: 0x174A03C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x174A39C Offset: 0x174A39C VA: 0x174A39C
	public void SetTemplateUseType(EBigEventTemplateUseType useType) { }

	// RVA: 0x174A400 Offset: 0x174A400 VA: 0x174A400
	protected void InitUI() { }

	// RVA: 0x174AA28 Offset: 0x174AA28 VA: 0x174AA28 Slot: 78
	protected virtual void OnTimeout() { }

	// RVA: 0x174AA94 Offset: 0x174AA94 VA: 0x174AA94 Slot: 79
	protected virtual void SetCountDown() { }

	// RVA: 0x174AEA8 Offset: 0x174AEA8 VA: 0x174AEA8 Slot: 80
	protected virtual void OnCloseClick() { }

	// RVA: 0x174AF04 Offset: 0x174AF04 VA: 0x174AF04
	public void .ctor() { }

	// RVA: 0x174AF0C Offset: 0x174AF0C VA: 0x174AF0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x174AF14 Offset: 0x174AF14 VA: 0x174AF14
	public void <>iFixBaseProxy_OnUIClose() { }
}
