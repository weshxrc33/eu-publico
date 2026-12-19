// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBuildChooseLoadoutSideV2Controller : UIBaseChooseLoadoutV2Controller // TypeDefIndex: 19933
{

	// Fields
	private UIBuildChooseLoadoutSideV2View m_View; // 0x128
	private UICommonGuideController m_GuideController; // 0x130
	private const float ARROW_EFFECT_CD = 8.5;
	private uint m_DelayCall; // 0x138

	// Methods

	// RVA: 0x2E52A00 Offset: 0x2E52A00 VA: 0x2E52A00
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E52AAC Offset: 0x2E52AAC VA: 0x2E52AAC Slot: 58
	protected override void InitView() { }

	// RVA: 0x2E52D6C Offset: 0x2E52D6C VA: 0x2E52D6C Slot: 61
	protected override void RefreshLoadoutLevelList() { }

	// RVA: 0x2E53014 Offset: 0x2E53014 VA: 0x2E53014 Slot: 60
	protected override void RefreshSelectedMode() { }

	// RVA: 0x2E53080 Offset: 0x2E53080 VA: 0x2E53080
	private void CheckLoadoutV2Guide() { }

	// RVA: 0x2E5338C Offset: 0x2E5338C VA: 0x2E5338C
	private void OnGuideFinish() { }

	// RVA: 0x2E5346C Offset: 0x2E5346C VA: 0x2E5346C Slot: 59
	public override UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2E53628 Offset: 0x2E53628 VA: 0x2E53628 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E52EA0 Offset: 0x2E52EA0 VA: 0x2E52EA0
	private void PlayItemArrow() { }

	// RVA: 0x2E536E0 Offset: 0x2E536E0 VA: 0x2E536E0
	public void .ctor() { }

	// RVA: 0x2E536E8 Offset: 0x2E536E8 VA: 0x2E536E8
	public void <>iFixBaseProxy_RefreshLoadoutLevelList() { }

	// RVA: 0x2E536F0 Offset: 0x2E536F0 VA: 0x2E536F0
	public void <>iFixBaseProxy_RefreshSelectedMode() { }

	// RVA: 0x2E536F8 Offset: 0x2E536F8 VA: 0x2E536F8
	public UIEasyListItemController <>iFixBaseProxy_OpenItemController(Transform P0) { }

	// RVA: 0x2E53700 Offset: 0x2E53700 VA: 0x2E53700
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
