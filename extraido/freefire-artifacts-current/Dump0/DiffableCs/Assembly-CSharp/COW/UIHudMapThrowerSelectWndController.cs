// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMapThrowerSelectWndController : UIBaseController // TypeDefIndex: 17393
{

	// Fields
	private UIHudMapThrowerSelectWndView m_View; // 0xB0
	private VisualInstanceHolder m_UIFXHolder; // 0xB8
	private Action<Vector3, uint> m_ItemClick; // 0xC0
	private Vector3 m_RightPos; // 0xC8
	private Vector3 m_LeftPos; // 0xD4
	private Vector3 m_TopPos; // 0xE0
	private Vector3 m_BottomPos; // 0xEC

	// Methods

	// RVA: 0x223408C Offset: 0x223408C VA: 0x223408C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2234140 Offset: 0x2234140 VA: 0x2234140 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x223446C Offset: 0x223446C VA: 0x223446C
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x2234568 Offset: 0x2234568 VA: 0x2234568
	public void SetDragBounds(UIWidget widget, float offset) { }

	// RVA: 0x22345F4 Offset: 0x22345F4 VA: 0x22345F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2234684 Offset: 0x2234684 VA: 0x2234684
	private void OnItemBtnClick(uint itemIndex) { }

	[IDTag(1)]
	// RVA: 0x2234734 Offset: 0x2234734 VA: 0x2234734
	public void RefreshView(Vector3 localPos) { }

	[IDTag(0)]
	// RVA: 0x2234830 Offset: 0x2234830 VA: 0x2234830
	public void RefreshView(uint selectItemId) { }

	// RVA: 0x2234D18 Offset: 0x2234D18 VA: 0x2234D18
	private void RefreshUIFX(bool show) { }

	// RVA: 0x2234EC0 Offset: 0x2234EC0 VA: 0x2234EC0
	public void SetItemClickAction(Action<Vector3, uint> itemClick) { }

	// RVA: 0x2234F28 Offset: 0x2234F28 VA: 0x2234F28
	public bool NeedAdjustMapThrowerSelectWnd() { }

	// RVA: 0x223506C Offset: 0x223506C VA: 0x223506C
	public Vector3[] GetWidgetCorners() { }

	// RVA: 0x22350F0 Offset: 0x22350F0 VA: 0x22350F0
	public void SetItemPosition(bool isLeftClipped, bool isRightClipped, bool isTopClipped, bool isBottomClipped) { }

	// RVA: 0x223533C Offset: 0x223533C VA: 0x223533C
	public void UpdateMainAlpha(float alpha) { }

	// RVA: 0x2234FBC Offset: 0x2234FBC VA: 0x2234FBC
	public bool GetIsVisible() { }

	// RVA: 0x22353E0 Offset: 0x22353E0 VA: 0x22353E0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2235480 Offset: 0x2235480 VA: 0x2235480
	private void <OnUIInit>b__8_0() { }

	[CompilerGenerated]
	// RVA: 0x2235488 Offset: 0x2235488 VA: 0x2235488
	private void <OnUIInit>b__8_1() { }

	[CompilerGenerated]
	// RVA: 0x2235490 Offset: 0x2235490 VA: 0x2235490
	private void <OnUIInit>b__8_2() { }

	// RVA: 0x2235498 Offset: 0x2235498 VA: 0x2235498
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22354A0 Offset: 0x22354A0 VA: 0x22354A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
