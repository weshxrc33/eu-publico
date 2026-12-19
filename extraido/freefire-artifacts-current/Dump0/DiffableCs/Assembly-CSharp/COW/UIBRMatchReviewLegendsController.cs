// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewLegendsController : UIBaseController // TypeDefIndex: 16075
{

	// Fields
	private UIBRMatchReviewLegendsView m_View; // 0xB0
	private List<UIBRMatchReviewLegendItemController> m_ItemControllers; // 0xB8
	private Dictionary<uint, bool> m_ToggleStates; // 0xC0

	// Properties
	private UIBRMatchReviewController ReviewCtrl { get; }

	// Methods

	// RVA: 0x1C0E948 Offset: 0x1C0E948 VA: 0x1C0E948
	private UIBRMatchReviewController get_ReviewCtrl() { }

	// RVA: 0x1C0EA08 Offset: 0x1C0EA08 VA: 0x1C0EA08
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C0EAB4 Offset: 0x1C0EAB4 VA: 0x1C0EAB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C0ECE0 Offset: 0x1C0ECE0 VA: 0x1C0ECE0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C0ED44 Offset: 0x1C0ED44 VA: 0x1C0ED44 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C0A350 Offset: 0x1C0A350 VA: 0x1C0A350
	public void SetData(List<JOMMKIDBGDJ> mapObjects) { }

	// RVA: 0x1C0EF2C Offset: 0x1C0EF2C VA: 0x1C0EF2C
	private void AddLegendItem(EBRMatchReviewLegendType type, bool defaultOn) { }

	// RVA: 0x1C0F46C Offset: 0x1C0F46C VA: 0x1C0F46C
	private bool GetOrCreateToggleState(EBRMatchReviewLegendType type, bool defaultOn) { }

	// RVA: 0x1C0F110 Offset: 0x1C0F110 VA: 0x1C0F110
	private void ApplyToggleStatesToReview() { }

	// RVA: 0x1C0F92C Offset: 0x1C0F92C VA: 0x1C0F92C
	private static HashSet<uint> CollectInteractedTypes(List<JOMMKIDBGDJ> mapObjects) { }

	// RVA: 0x1C0E644 Offset: 0x1C0E644 VA: 0x1C0E644
	public void OnLegendItemToggled(EBRMatchReviewLegendType type, bool isOn) { }

	// RVA: 0x1C0FB68 Offset: 0x1C0FB68 VA: 0x1C0FB68
	public bool GetToggleState(EBRMatchReviewLegendType type) { }

	// RVA: 0x1C07CC0 Offset: 0x1C07CC0 VA: 0x1C07CC0
	public void ClearData() { }

	// RVA: 0x1C0EDA0 Offset: 0x1C0EDA0 VA: 0x1C0EDA0
	private void ClearItems() { }

	// RVA: 0x1C0FC48 Offset: 0x1C0FC48 VA: 0x1C0FC48
	private void OnCloseClicked() { }

	// RVA: 0x1C0F564 Offset: 0x1C0F564 VA: 0x1C0F564
	private static string GetLegendSpriteName(EBRMatchReviewLegendType type) { }

	// RVA: 0x1C0F6CC Offset: 0x1C0F6CC VA: 0x1C0F6CC
	private static string GetLegendLocKey(EBRMatchReviewLegendType type) { }

	// RVA: 0x1C0FCB4 Offset: 0x1C0FCB4 VA: 0x1C0FCB4
	public void .ctor() { }

	// RVA: 0x1C0FDC4 Offset: 0x1C0FDC4 VA: 0x1C0FDC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C0FDCC Offset: 0x1C0FDCC VA: 0x1C0FDCC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C0FDD4 Offset: 0x1C0FDD4 VA: 0x1C0FDD4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
