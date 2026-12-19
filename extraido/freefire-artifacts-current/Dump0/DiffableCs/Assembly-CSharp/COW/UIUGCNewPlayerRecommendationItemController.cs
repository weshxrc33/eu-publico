// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCNewPlayerRecommendationItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23746
{

	// Fields
	private UIUGCNewPlayerRecommendationItemView m_View; // 0xB0
	private UIModelNewPlayerRecommendation m_Model; // 0xB8
	private List<UIUGCUnifiedMapSlot1Controller> m_CachedMapItemList; // 0xC0
	private bool m_IsInitialized; // 0xC8
	private uint m_DisplayCount; // 0xCC
	private int m_DisplayNum; // 0xD0

	// Methods

	// RVA: 0x40E8164 Offset: 0x40E8164 VA: 0x40E8164
	public static ResourceID GetResourceID() { }

	// RVA: 0x40E8218 Offset: 0x40E8218 VA: 0x40E8218 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40E85E0 Offset: 0x40E85E0 VA: 0x40E85E0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x40E872C Offset: 0x40E872C VA: 0x40E872C
	public void RefreshNewPlayerRecommendation() { }

	// RVA: 0x40E88F8 Offset: 0x40E88F8 VA: 0x40E88F8
	private void RefreshMapItems(List<SceneEditSlotInfo> dataList) { }

	// RVA: 0x40E8FA8 Offset: 0x40E8FA8 VA: 0x40E8FA8
	private void OnShowTutorial(bool openMoreGuide = true) { }

	// RVA: 0x40E93FC Offset: 0x40E93FC VA: 0x40E93FC
	private void OnShowMoreGuideEvent() { }

	// RVA: 0x40E9668 Offset: 0x40E9668 VA: 0x40E9668
	private void OnShowMoreGuideFinished() { }

	// RVA: 0x40E9720 Offset: 0x40E9720 VA: 0x40E9720
	private void OnMoreBtnClick() { }

	// RVA: 0x40E9F3C Offset: 0x40E9F3C VA: 0x40E9F3C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x40EA058 Offset: 0x40EA058 VA: 0x40EA058 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x40EA0F0 Offset: 0x40EA0F0 VA: 0x40EA0F0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x40EA160 Offset: 0x40EA160 VA: 0x40EA160
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40EA224 Offset: 0x40EA224 VA: 0x40EA224
	private void <OnUIInit>b__7_0() { }

	// RVA: 0x40EA22C Offset: 0x40EA22C VA: 0x40EA22C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40EA234 Offset: 0x40EA234 VA: 0x40EA234
	public void <>iFixBaseProxy_OnUIDestory() { }
}
