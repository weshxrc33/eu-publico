// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudFeedbackPopOverController : UIBaseController // TypeDefIndex: 21367
{

	// Fields
	private UIHudFeedbackPopOverView m_View; // 0xB0
	private List<UIHudFeedbackPopOverItem> m_DebuffDetailItems; // 0xB8
	private UIClickMask m_ClickMask; // 0xC0
	private const int MaxHeight = 220;
	private int TopMarginHeight; // 0xC8
	private int BottomMarginHeight; // 0xCC

	// Methods

	// RVA: 0x34FF86C Offset: 0x34FF86C VA: 0x34FF86C
	public static ResourceID GetResourceID() { }

	// RVA: 0x34FF918 Offset: 0x34FF918 VA: 0x34FF918 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34FFD0C Offset: 0x34FFD0C VA: 0x34FFD0C
	private void OnClickMask() { }

	// RVA: 0x34FFD70 Offset: 0x34FFD70 VA: 0x34FFD70
	private bool OnEscapeClick() { }

	// RVA: 0x34FFE0C Offset: 0x34FFE0C VA: 0x34FFE0C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x34FFE9C Offset: 0x34FFE9C VA: 0x34FFE9C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x34FFF4C Offset: 0x34FFF4C VA: 0x34FFF4C
	private void CreateDetailItems(int count) { }

	// RVA: 0x3500160 Offset: 0x3500160 VA: 0x3500160
	public void ShowMedals(uint[] groupMedals, Vector3 clickWorldPos) { }

	// RVA: 0x35003E4 Offset: 0x35003E4 VA: 0x35003E4
	private void UpdateDetailItems(uint[] groupMedals, ref int contentHeight) { }

	// RVA: 0x35007B8 Offset: 0x35007B8 VA: 0x35007B8
	public void ShowPlayerMedals(List<IngameFeedbackData> data, Vector3 clickWorldPos) { }

	// RVA: 0x3500BA0 Offset: 0x3500BA0 VA: 0x3500BA0
	private void UpdatePlayerBadgeItems(List<IngameFeedbackData> data, ref int contentHeight) { }

	// RVA: 0x35010B8 Offset: 0x35010B8 VA: 0x35010B8
	public void SetPanelDepth(int increaseDepth) { }

	// RVA: 0x3501198 Offset: 0x3501198 VA: 0x3501198
	public void .ctor() { }

	// RVA: 0x350125C Offset: 0x350125C VA: 0x350125C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3501264 Offset: 0x3501264 VA: 0x3501264
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x350126C Offset: 0x350126C VA: 0x350126C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
