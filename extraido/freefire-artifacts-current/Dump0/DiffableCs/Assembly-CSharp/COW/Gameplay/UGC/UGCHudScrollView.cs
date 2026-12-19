// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudScrollView : UGCUIPanel // TypeDefIndex: 33590
{

	// Fields
	public UIScrollView m_ScrollView; // 0x120
	public UGCHudScrollBar m_ScrollBarH; // 0x128
	public UGCHudScrollBar m_ScrollBarV; // 0x130
	public GameObject m_SVCollider; // 0x138
	public UIPanel m_SVPanel; // 0x140
	private int m_ContentOrigin; // 0x148
	private int m_VerticalBar; // 0x14C
	private int m_HorizontalBar; // 0x150
	private Vector2 m_CustomXY; // 0x154
	private Vector2 m_ShowPosition; // 0x15C
	public bool m_Drag; // 0x164
	private bool m_NeedRefreshPosition; // 0x165
	private static readonly StringBuilder m_LogSb; // 0x0

	// Properties
	public UIScrollView ScrollView { get; }
	public UGCHudScrollBar ScrollBarH { get; }
	public UGCHudScrollBar ScrollBarV { get; }
	public GameObject SVCollider { get; }
	public UIPanel SVPanel { get; }
	public int ContentOrigin { get; set; }
	public int VerticalBar { get; set; }
	public int HorizontalBar { get; set; }
	public Vector2 CustomXY { get; set; }
	public Vector2 ShowPosition { get; set; }

	// Methods

	// RVA: 0x59E3768 Offset: 0x59E3768 VA: 0x59E3768
	public UIScrollView get_ScrollView() { }

	// RVA: 0x59E3870 Offset: 0x59E3870 VA: 0x59E3870
	public UGCHudScrollBar get_ScrollBarH() { }

	// RVA: 0x59E38D0 Offset: 0x59E38D0 VA: 0x59E38D0
	public UGCHudScrollBar get_ScrollBarV() { }

	// RVA: 0x59E3930 Offset: 0x59E3930 VA: 0x59E3930
	public GameObject get_SVCollider() { }

	// RVA: 0x59E3990 Offset: 0x59E3990 VA: 0x59E3990
	public UIPanel get_SVPanel() { }

	// RVA: 0x59E39F0 Offset: 0x59E39F0 VA: 0x59E39F0
	public int get_ContentOrigin() { }

	// RVA: 0x59E3A50 Offset: 0x59E3A50 VA: 0x59E3A50
	public void set_ContentOrigin(int value) { }

	// RVA: 0x59E3C64 Offset: 0x59E3C64 VA: 0x59E3C64 Slot: 33
	protected virtual void OnContentOriginChanged() { }

	// RVA: 0x59E3CC0 Offset: 0x59E3CC0 VA: 0x59E3CC0
	public int get_VerticalBar() { }

	// RVA: 0x59E3D20 Offset: 0x59E3D20 VA: 0x59E3D20
	public void set_VerticalBar(int value) { }

	// RVA: 0x59E3D88 Offset: 0x59E3D88 VA: 0x59E3D88
	public int get_HorizontalBar() { }

	// RVA: 0x59E3DE8 Offset: 0x59E3DE8 VA: 0x59E3DE8
	public void set_HorizontalBar(int value) { }

	// RVA: 0x59E3E50 Offset: 0x59E3E50 VA: 0x59E3E50
	public Vector2 get_CustomXY() { }

	// RVA: 0x59E3EB8 Offset: 0x59E3EB8 VA: 0x59E3EB8
	public void set_CustomXY(Vector2 value) { }

	// RVA: 0x59E3F48 Offset: 0x59E3F48 VA: 0x59E3F48
	public Vector2 get_ShowPosition() { }

	// RVA: 0x59E3FB0 Offset: 0x59E3FB0 VA: 0x59E3FB0
	public void set_ShowPosition(Vector2 value) { }

	// RVA: 0x59E40B0 Offset: 0x59E40B0 VA: 0x59E40B0 Slot: 25
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59E4110 Offset: 0x59E4110 VA: 0x59E4110 Slot: 32
	public override void SetSVClipType() { }

	// RVA: 0x59E43B4 Offset: 0x59E43B4 VA: 0x59E43B4
	public float GetVerticalScrollAmount() { }

	// RVA: 0x59E44BC Offset: 0x59E44BC VA: 0x59E44BC
	public float GetHorizontalScrollAmount() { }

	// RVA: 0x59E45C4 Offset: 0x59E45C4 VA: 0x59E45C4
	public void SetVerticalScrollAmount(float value) { }

	// RVA: 0x59E4768 Offset: 0x59E4768 VA: 0x59E4768
	public void SetHorizontalScrollAmount(float value) { }

	// RVA: 0x59E490C Offset: 0x59E490C VA: 0x59E490C
	public void RefreshPosition() { }

	// RVA: 0x59E3C00 Offset: 0x59E3C00 VA: 0x59E3C00
	public void MarkNeedRefreshPosition() { }

	// RVA: 0x59E4A88 Offset: 0x59E4A88 VA: 0x59E4A88 Slot: 34
	protected virtual void LateUpdate() { }

	// RVA: 0x59E4B04 Offset: 0x59E4B04 VA: 0x59E4B04 Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59E4CCC Offset: 0x59E4CCC VA: 0x59E4CCC
	public void NoDragRefreshPosition() { }

	// RVA: 0x59E4D60 Offset: 0x59E4D60 VA: 0x59E4D60
	public void AddDragScrollViewInChildren() { }

	// RVA: 0x59E4E8C Offset: 0x59E4E8C VA: 0x59E4E8C Slot: 19
	public override void SetLayer(int layer) { }

	// RVA: 0x59E531C Offset: 0x59E531C VA: 0x59E531C Slot: 20
	public override Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59E56C8 Offset: 0x59E56C8 VA: 0x59E56C8
	public void .ctor() { }

	// RVA: 0x59E57DC Offset: 0x59E57DC VA: 0x59E57DC
	private static void .cctor() { }

	// RVA: 0x59E5860 Offset: 0x59E5860 VA: 0x59E5860
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59E5920 Offset: 0x59E5920 VA: 0x59E5920
	public void <>iFixBaseProxy_SetSVClipType() { }

	// RVA: 0x59E59D8 Offset: 0x59E59D8 VA: 0x59E59D8
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x59E59DC Offset: 0x59E59DC VA: 0x59E59DC
	public void <>iFixBaseProxy_SetLayer(int P0) { }

	// RVA: 0x59E5B94 Offset: 0x59E5B94 VA: 0x59E5B94
	public Vector2Int <>iFixBaseProxy_SetDepth(Vector2Int P0, int P1) { }
}
