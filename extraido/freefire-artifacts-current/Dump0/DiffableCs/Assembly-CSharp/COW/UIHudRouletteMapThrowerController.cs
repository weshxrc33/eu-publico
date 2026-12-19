// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudRouletteMapThrowerController : UIBaseController // TypeDefIndex: 17404
{

	// Fields
	private static float MaxMoveDis; // 0x0
	private static float CancelRadius; // 0x4
	private static float CancelRadiusSquare; // 0x8
	private UIHudRouletteMapThrowerView m_View; // 0xB0
	private List<UIHudMapThrowerItem> m_ItemList; // 0xB8
	private UIHudMapThrowerItem m_SelectItem; // 0xC0
	private int m_SelectIndex; // 0xC8
	private float m_FixedRatio; // 0xCC

	// Methods

	// RVA: 0x223F908 Offset: 0x223F908 VA: 0x223F908
	public static ResourceID GetResourceID() { }

	// RVA: 0x223F9BC Offset: 0x223F9BC VA: 0x223F9BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x223FB58 Offset: 0x223FB58 VA: 0x223FB58 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x223FF80 Offset: 0x223FF80 VA: 0x223FF80 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x223FFE4 Offset: 0x223FFE4 VA: 0x223FFE4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2240048 Offset: 0x2240048 VA: 0x2240048 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2240150 Offset: 0x2240150 VA: 0x2240150
	public void SetViewData(Vector3 curDirection, bool isShow, bool globalStop) { }

	// RVA: 0x224079C Offset: 0x224079C VA: 0x224079C
	private void SetSelectItem(UIHudMapThrowerItem item) { }

	// RVA: 0x2240804 Offset: 0x2240804 VA: 0x2240804 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShowOrCreate, Action OnHideOrDestory) { }

	// RVA: 0x22409FC Offset: 0x22409FC VA: 0x22409FC
	public void .ctor() { }

	// RVA: 0x2240A94 Offset: 0x2240A94 VA: 0x2240A94
	private static void .cctor() { }

	// RVA: 0x2240AF4 Offset: 0x2240AF4 VA: 0x2240AF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2240AFC Offset: 0x2240AFC VA: 0x2240AFC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2240B04 Offset: 0x2240B04 VA: 0x2240B04
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2240B0C Offset: 0x2240B0C VA: 0x2240B0C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2240B14 Offset: 0x2240B14 VA: 0x2240B14
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17403
{

	// Fields
	public static readonly UIHudRouletteMapThrowerController.<>c <>9; // 0x0
	public static Action <>9__16_0; // 0x8
	public static Action <>9__16_1; // 0x10

	// Methods

	// RVA: 0x2240B1C Offset: 0x2240B1C VA: 0x2240B1C
	private static void .cctor() { }

	// RVA: 0x2240B80 Offset: 0x2240B80 VA: 0x2240B80
	public void .ctor() { }

	// RVA: 0x2240B88 Offset: 0x2240B88 VA: 0x2240B88
	internal void <SetControllerCursorEvent>b__16_0() { }

	// RVA: 0x2240BE0 Offset: 0x2240BE0 VA: 0x2240BE0
	internal void <SetControllerCursorEvent>b__16_1() { }
}
