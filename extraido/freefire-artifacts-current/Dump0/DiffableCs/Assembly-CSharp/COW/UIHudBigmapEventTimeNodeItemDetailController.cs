// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBigmapEventTimeNodeItemDetailController : UIBaseController // TypeDefIndex: 21148
{

	// Fields
	private UIHudBigmapEventTimeNodeItemDetailView m_View; // 0xB0
	private UIClickMask m_ClickMask; // 0xB8
	private uint m_OpenTime; // 0xC0
	private int m_LastCountdownSeconds; // 0xC4

	// Methods

	// RVA: 0x340E43C Offset: 0x340E43C VA: 0x340E43C
	public static ResourceID GetResourceID() { }

	// RVA: 0x340E4F0 Offset: 0x340E4F0 VA: 0x340E4F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x340CF4C Offset: 0x340CF4C VA: 0x340CF4C
	public void SetViewData(float positionRatio, EUIHudBigmapEventTimeNodeType eventType, uint openTime) { }

	// RVA: 0x340EB70 Offset: 0x340EB70 VA: 0x340EB70
	private void Update() { }

	// RVA: 0x340E68C Offset: 0x340E68C VA: 0x340E68C
	private void RefreshCountdown() { }

	// RVA: 0x340E960 Offset: 0x340E960 VA: 0x340E960
	private void RefreshText(EUIHudBigmapEventTimeNodeType eventType) { }

	// RVA: 0x340CED0 Offset: 0x340CED0 VA: 0x340CED0
	public static bool HasDetailContent(EUIHudBigmapEventTimeNodeType eventType) { }

	// RVA: 0x340EBD0 Offset: 0x340EBD0 VA: 0x340EBD0
	private static bool TryGetTextKeys(EUIHudBigmapEventTimeNodeType eventType, out string titleKey, out string contextKey) { }

	// RVA: 0x340EE8C Offset: 0x340EE8C VA: 0x340EE8C Slot: 40
	public override void Hide() { }

	// RVA: 0x340EF5C Offset: 0x340EF5C VA: 0x340EF5C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x340EAEC Offset: 0x340EAEC VA: 0x340EAEC
	private void DestroyClickMask() { }

	// RVA: 0x340F02C Offset: 0x340F02C VA: 0x340F02C
	public void .ctor() { }

	// RVA: 0x340F0C4 Offset: 0x340F0C4 VA: 0x340F0C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x340F0CC Offset: 0x340F0CC VA: 0x340F0CC
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x340F0D4 Offset: 0x340F0D4 VA: 0x340F0D4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
