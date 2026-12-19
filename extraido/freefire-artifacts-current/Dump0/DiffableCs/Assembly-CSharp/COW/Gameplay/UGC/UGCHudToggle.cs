// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudToggle : UGCHudWidget // TypeDefIndex: 33596
{

	// Fields
	public UISprite m_UnSelectedSprite; // 0x118
	public UISprite m_SelectedSprite; // 0x120
	protected UIToggle m_Toggle; // 0x128
	protected BoxCollider m_Col; // 0x130

	// Properties
	public UIToggle Toggle { get; }
	public BoxCollider Col { get; }

	// Methods

	// RVA: 0x59E6DD4 Offset: 0x59E6DD4 VA: 0x59E6DD4 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59E6E34 Offset: 0x59E6E34 VA: 0x59E6E34
	public UIToggle get_Toggle() { }

	// RVA: 0x59E6F44 Offset: 0x59E6F44 VA: 0x59E6F44
	public BoxCollider get_Col() { }

	// RVA: 0x59E7054 Offset: 0x59E7054 VA: 0x59E7054 Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59E7258 Offset: 0x59E7258 VA: 0x59E7258 Slot: 16
	public override void AddDragScrollView(UIScrollView scrollView) { }

	// RVA: 0x59E73E0 Offset: 0x59E73E0 VA: 0x59E73E0
	public void SetValue(bool value) { }

	// RVA: 0x59E7500 Offset: 0x59E7500 VA: 0x59E7500
	public bool GetValue() { }

	// RVA: 0x59E75E4 Offset: 0x59E75E4 VA: 0x59E75E4
	public void RefreshImage() { }

	// RVA: 0x59E7754 Offset: 0x59E7754 VA: 0x59E7754 Slot: 19
	public override void SetLayer(int layer) { }

	// RVA: 0x59E782C Offset: 0x59E782C VA: 0x59E782C Slot: 20
	public override Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59E7A1C Offset: 0x59E7A1C VA: 0x59E7A1C Slot: 18
	public override void SetParentHasChanged() { }

	// RVA: 0x59E7C14 Offset: 0x59E7C14 VA: 0x59E7C14
	public void .ctor() { }

	// RVA: 0x59E7CA0 Offset: 0x59E7CA0 VA: 0x59E7CA0
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59E7CA8 Offset: 0x59E7CA8 VA: 0x59E7CA8
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x59E7CB0 Offset: 0x59E7CB0 VA: 0x59E7CB0
	public void <>iFixBaseProxy_AddDragScrollView(UIScrollView P0) { }

	// RVA: 0x59E7CB8 Offset: 0x59E7CB8 VA: 0x59E7CB8
	public void <>iFixBaseProxy_SetLayer(int P0) { }

	// RVA: 0x59E7CC0 Offset: 0x59E7CC0 VA: 0x59E7CC0
	public Vector2Int <>iFixBaseProxy_SetDepth(Vector2Int P0, int P1) { }

	// RVA: 0x59E7CC8 Offset: 0x59E7CC8 VA: 0x59E7CC8
	public void <>iFixBaseProxy_SetParentHasChanged() { }
}
