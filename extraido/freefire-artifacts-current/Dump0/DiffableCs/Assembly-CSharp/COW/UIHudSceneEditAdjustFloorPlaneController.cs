// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneEditAdjustFloorPlaneController : UIHudUGCTutorialRestrictionBaseController // TypeDefIndex: 18704
{

	// Fields
	private const uint VISIBILITY_STATE_TUTORIAL_RESTRICTION = 268435456;
	private UIHudSceneEditAdjustFloorPlaneView m_View; // 0xB8
	private float mPressIntevalMin; // 0xC0
	private float mPressIntevalMax; // 0xC4
	private float mCurrentPressInterval; // 0xC8
	private float mLastClickTime; // 0xCC
	private float mSpeed; // 0xD0
	private float mLastPressTime; // 0xD4

	// Methods

	// RVA: 0x2881BF4 Offset: 0x2881BF4 VA: 0x2881BF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2881CA0 Offset: 0x2881CA0 VA: 0x2881CA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28820A0 Offset: 0x28820A0 VA: 0x28820A0 Slot: 39
	public override void Show() { }

	// RVA: 0x2882140 Offset: 0x2882140 VA: 0x2882140 Slot: 40
	public override void Hide() { }

	// RVA: 0x28821E0 Offset: 0x28821E0 VA: 0x28821E0
	private void Update() { }

	// RVA: 0x28825E4 Offset: 0x28825E4 VA: 0x28825E4
	private void OnSubmitInputNum() { }

	// RVA: 0x28823A4 Offset: 0x28823A4 VA: 0x28823A4
	private void OnBtnMoveUp() { }

	// RVA: 0x28824C4 Offset: 0x28824C4 VA: 0x28824C4
	private void OnBtnMoveDown() { }

	// RVA: 0x2882814 Offset: 0x2882814 VA: 0x2882814
	private void OnEnableFloorAdjust(UiHudSceneeditEnableFloorAdjustContext ctx) { }

	// RVA: 0x288299C Offset: 0x288299C VA: 0x288299C
	public void EnableFloorAdjust(bool enable) { }

	// RVA: 0x2882ABC Offset: 0x2882ABC VA: 0x2882ABC
	private void OnItemPanelChanged(bool show, bool fold) { }

	// RVA: 0x2882C38 Offset: 0x2882C38 VA: 0x2882C38
	public void .ctor() { }

	// RVA: 0x2882C48 Offset: 0x2882C48 VA: 0x2882C48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2882C50 Offset: 0x2882C50 VA: 0x2882C50
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2882C58 Offset: 0x2882C58 VA: 0x2882C58
	public void <>iFixBaseProxy_Hide() { }
}
