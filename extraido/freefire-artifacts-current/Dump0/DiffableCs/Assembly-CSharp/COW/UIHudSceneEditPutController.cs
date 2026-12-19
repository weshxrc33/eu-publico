// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditPutController : UIBaseController // TypeDefIndex: 18793
{

	// Fields
	private UIHudSceneEditPutView m_View; // 0xB0
	private float mLastPutDownTime; // 0xB8
	private const string ENABLE_PUT_ICON = "UI_Customize_Confirm_icon";
	private const string DISABLE_PUT_ICON = "UI_Customize_Canot_icon";
	private bool m_CheckValid; // 0xBC
	private bool m_ItemGenPanelPop; // 0xBD
	private BNOIPMIBMLF m_Game; // 0xC0
	private SceneEditAgent m_Agent; // 0xC8

	// Properties
	private SceneEditAgent Agent { get; }

	// Methods

	// RVA: 0x28E7B04 Offset: 0x28E7B04 VA: 0x28E7B04
	private SceneEditAgent get_Agent() { }

	// RVA: 0x28E7C14 Offset: 0x28E7C14 VA: 0x28E7C14
	public static ResourceID GetResourceID() { }

	// RVA: 0x28E7CC0 Offset: 0x28E7CC0 VA: 0x28E7CC0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28E82A8 Offset: 0x28E82A8 VA: 0x28E82A8
	private void RefreshShow() { }

	// RVA: 0x28E8138 Offset: 0x28E8138 VA: 0x28E8138
	private void RefreshDesc() { }

	// RVA: 0x28E85C8 Offset: 0x28E85C8 VA: 0x28E85C8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x28E8480 Offset: 0x28E8480 VA: 0x28E8480
	private void UpdateConfirm() { }

	// RVA: 0x28E87A4 Offset: 0x28E87A4 VA: 0x28E87A4
	private bool CheckPutCooldown() { }

	// RVA: 0x28E8844 Offset: 0x28E8844 VA: 0x28E8844
	private void OnBtnConfirm() { }

	// RVA: 0x28E8A48 Offset: 0x28E8A48 VA: 0x28E8A48
	private void OnBtnCancel() { }

	// RVA: 0x28E8660 Offset: 0x28E8660 VA: 0x28E8660
	private void TutorialPutDownBoj() { }

	// RVA: 0x28E8C40 Offset: 0x28E8C40 VA: 0x28E8C40
	private void OnItemGenPanelAppear() { }

	// RVA: 0x28E8D40 Offset: 0x28E8D40 VA: 0x28E8D40
	private void OnItemGenPanelDisappear(bool showToggle) { }

	// RVA: 0x28E8CA8 Offset: 0x28E8CA8 VA: 0x28E8CA8
	private void RefreshPos() { }

	// RVA: 0x28E8DAC Offset: 0x28E8DAC VA: 0x28E8DAC
	public void .ctor() { }

	// RVA: 0x28E8E44 Offset: 0x28E8E44 VA: 0x28E8E44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x28E8E4C Offset: 0x28E8E4C VA: 0x28E8E4C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
