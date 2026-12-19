// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassMatchResultItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 19877
{

	// Fields
	private bool m_HasShowAnimation; // 0xAA
	private UIBooyahPassMatchResultItemView m_View; // 0xB0
	private UIModelBooyahPass m_ModelBooyahPass; // 0xB8
	private bool m_HasLevelUp; // 0xC0
	private IEnumerator m_StartShowEffect; // 0xC8
	private List<UIBooyahPassMatchResultMiniItemController> m_MiniItemCtrlList; // 0xD0
	private float m_NowExp; // 0xD8
	private float m_TargetExp; // 0xDC
	private bool m_IsUpdateProgress; // 0xE0
	private uint m_TargetGrade; // 0xE4
	private uint m_TargetRewardGrade; // 0xE8
	private uint m_DelayCallId; // 0xEC
	private const string ProgressKey = "{0} / {1}";

	// Methods

	// RVA: 0x2DE3DAC Offset: 0x2DE3DAC VA: 0x2DE3DAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DE3E58 Offset: 0x2DE3E58 VA: 0x2DE3E58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DE4050 Offset: 0x2DE4050 VA: 0x2DE4050 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2DE40B4 Offset: 0x2DE40B4 VA: 0x2DE40B4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2DE417C Offset: 0x2DE417C VA: 0x2DE417C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2DE41E0 Offset: 0x2DE41E0 VA: 0x2DE41E0
	public void SetViewData() { }

	// RVA: 0x2DE423C Offset: 0x2DE423C VA: 0x2DE423C
	private void LateUpdate() { }

	// RVA: 0x2DE4370 Offset: 0x2DE4370 VA: 0x2DE4370
	private void ShowUpdateProgress() { }

	// RVA: 0x2DE4504 Offset: 0x2DE4504 VA: 0x2DE4504
	private void RefreshViewAfterProgressStopRise() { }

	// RVA: 0x2DE4D00 Offset: 0x2DE4D00 VA: 0x2DE4D00
	public void RefreshView() { }

	// RVA: 0x2DE4868 Offset: 0x2DE4868 VA: 0x2DE4868
	private void RefreshRewardItemView(uint curGrade) { }

	// RVA: 0x2DE5028 Offset: 0x2DE5028 VA: 0x2DE5028
	private void RedreshCountDownView() { }

	// RVA: 0x2DE4694 Offset: 0x2DE4694 VA: 0x2DE4694
	private void RefreshGainView(uint curExp) { }

	// RVA: 0x2DE4594 Offset: 0x2DE4594 VA: 0x2DE4594
	private void RefreshGradeView(uint curGrade) { }

	// RVA: 0x2DE5100 Offset: 0x2DE5100 VA: 0x2DE5100
	private void RefreshScrollBarView(uint curExp) { }

	// RVA: 0x2DE4F14 Offset: 0x2DE4F14 VA: 0x2DE4F14
	private void RefreshIconView() { }

	// RVA: 0x2DE51F8 Offset: 0x2DE51F8 VA: 0x2DE51F8 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2DE52B0 Offset: 0x2DE52B0 VA: 0x2DE52B0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2DE5348 Offset: 0x2DE5348 VA: 0x2DE5348 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2DE53C4 Offset: 0x2DE53C4 VA: 0x2DE53C4
	public void .ctor() { }

	// RVA: 0x2DE547C Offset: 0x2DE547C VA: 0x2DE547C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DE5484 Offset: 0x2DE5484 VA: 0x2DE5484
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2DE548C Offset: 0x2DE548C VA: 0x2DE548C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2DE5494 Offset: 0x2DE5494 VA: 0x2DE5494
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
