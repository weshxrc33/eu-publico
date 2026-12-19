// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditHudTemplateSaveController : UIPopupWindowController // TypeDefIndex: 21977
{

	// Fields
	public const string PREF_SKIP_HUD_TEMPLATE_SECOND_CONFIRM = "UGCHudTemplate_SkipSecondConfirm";
	private UIHudSceneEditHudTemplateSaveView m_View; // 0xF0
	private string m_Name; // 0xF8
	private Texture2D m_CoverTexture; // 0x100
	private LEJFMDDMNOH m_HudData; // 0x108
	private UISceneEditGameScene m_Scene; // 0x110
	private UIModelUGCHudEdit m_Model; // 0x118
	private UISecondConfirmContoller m_SecondConfirmCtrl; // 0x120
	private bool m_SkipSecondConfirm; // 0x128

	// Methods

	// RVA: 0x38A8F54 Offset: 0x38A8F54 VA: 0x38A8F54
	public static ResourceID GetResourceID() { }

	// RVA: 0x38A9008 Offset: 0x38A9008 VA: 0x38A9008 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38A9430 Offset: 0x38A9430 VA: 0x38A9430 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x38A95A0 Offset: 0x38A95A0 VA: 0x38A95A0
	public void SetViewData(LEJFMDDMNOH hudData, Texture2D imageTexture) { }

	// RVA: 0x38A97F0 Offset: 0x38A97F0 VA: 0x38A97F0
	private void OnNameReset() { }

	// RVA: 0x38A98FC Offset: 0x38A98FC VA: 0x38A98FC
	private void OnNameSubmit() { }

	// RVA: 0x38A9B58 Offset: 0x38A9B58 VA: 0x38A9B58
	private void OnBtnCreate() { }

	// RVA: 0x38A9EFC Offset: 0x38A9EFC VA: 0x38A9EFC
	private void ShowSecondConfirmDialog() { }

	// RVA: 0x38AA320 Offset: 0x38AA320 VA: 0x38AA320
	private void OnSecondConfirmConfirm() { }

	// RVA: 0x38AA4A8 Offset: 0x38AA4A8 VA: 0x38AA4A8
	private void OnSecondConfirmCancel() { }

	// RVA: 0x38AA5C4 Offset: 0x38AA5C4 VA: 0x38AA5C4
	public void .ctor() { }

	// RVA: 0x38AA628 Offset: 0x38AA628 VA: 0x38AA628
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38AA630 Offset: 0x38AA630 VA: 0x38AA630
	public void <>iFixBaseProxy_OnUIDestory() { }
}
