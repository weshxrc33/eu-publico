// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildLoadoutController : UIBaseLoadoutItemController // TypeDefIndex: 19941
{

	// Fields
	private UIBuildLoadoutView m_View; // 0x150
	private UIModelUser m_ModelUser; // 0x158
	private UILockController m_LockCtrl; // 0x160
	private uint m_CurrentLoadout; // 0x168
	private UICommonGuideController m_TutorialGuideCtrl; // 0x170

	// Properties
	public UIWidget GuideWidget { get; }
	public UIButton GuideButton { get; }

	// Methods

	// RVA: 0x2E5B26C Offset: 0x2E5B26C VA: 0x2E5B26C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E5B318 Offset: 0x2E5B318 VA: 0x2E5B318 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E5B51C Offset: 0x2E5B51C VA: 0x2E5B51C Slot: 56
	protected override void InitView() { }

	// RVA: 0x2E5B7C8 Offset: 0x2E5B7C8 VA: 0x2E5B7C8 Slot: 57
	public override void SetData(uint loadoutId = 520093696, bool isV2Open = false, uint loadoutV2Id = 0) { }

	// RVA: 0x2E5BAB0 Offset: 0x2E5BAB0 VA: 0x2E5BAB0
	private void OnLoadoutBtnClick() { }

	// RVA: 0x2E5BC28 Offset: 0x2E5BC28 VA: 0x2E5BC28
	private void OnMaskBtnClick() { }

	// RVA: 0x2E5BBAC Offset: 0x2E5BBAC VA: 0x2E5BBAC
	public void SetSelectHighLight(bool state) { }

	// RVA: 0x2E5BCD8 Offset: 0x2E5BCD8 VA: 0x2E5BCD8
	public UIWidget get_GuideWidget() { }

	// RVA: 0x2E5BD70 Offset: 0x2E5BD70 VA: 0x2E5BD70
	public UIButton get_GuideButton() { }

	// RVA: 0x2E5BDD8 Offset: 0x2E5BDD8 VA: 0x2E5BDD8
	public bool LoadoutEquiped() { }

	// RVA: 0x2E5BF30 Offset: 0x2E5BF30 VA: 0x2E5BF30
	public void ShowLoadoutTutorial() { }

	// RVA: 0x2E5C31C Offset: 0x2E5C31C VA: 0x2E5C31C
	public void HideLoadoutTutorial() { }

	// RVA: 0x2E5C46C Offset: 0x2E5C46C VA: 0x2E5C46C
	public void .ctor() { }

	// RVA: 0x2E5C474 Offset: 0x2E5C474 VA: 0x2E5C474
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E5C47C Offset: 0x2E5C47C VA: 0x2E5C47C
	public void <>iFixBaseProxy_InitView() { }
}
