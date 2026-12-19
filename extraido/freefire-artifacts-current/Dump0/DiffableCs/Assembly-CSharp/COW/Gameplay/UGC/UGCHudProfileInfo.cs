// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudProfileInfo : UGCHudWidget // TypeDefIndex: 33588
{

	// Fields
	public UIEffectSprite m_Bg; // 0x118
	public UIEffectSprite m_DefaultBg; // 0x120
	public UIEffectSprite m_HeadSprite; // 0x128
	public UIEffectSprite m_DefaultHeadSprite; // 0x130
	public UISprite m_HeadFrame; // 0x138
	public UISprite m_PinIcon; // 0x140
	public Transform m_Node; // 0x148
	public Transform m_Type1; // 0x150
	public Transform m_Type2; // 0x158
	public UILabel m_Name1; // 0x160
	public UILabel m_Name2; // 0x168
	public UISprite m_BRRank; // 0x170
	public UISprite m_CSRank; // 0x178
	private Vector3 m_Scale; // 0x180
	private Vector2Int m_HeadBaseDepth; // 0x18C
	private Vector2Int m_BgBaseDepth; // 0x194
	private bool m_ShowPin; // 0x19C
	private uint m_PinID; // 0x1A0

	// Properties
	public Vector3 Scale { get; set; }

	// Methods

	// RVA: 0x59E1290 Offset: 0x59E1290 VA: 0x59E1290
	public Vector3 get_Scale() { }

	// RVA: 0x59E12FC Offset: 0x59E12FC VA: 0x59E12FC
	public void set_Scale(Vector3 value) { }

	// RVA: 0x59E1424 Offset: 0x59E1424 VA: 0x59E1424 Slot: 18
	public override void SetParentHasChanged() { }

	// RVA: 0x59E1628 Offset: 0x59E1628 VA: 0x59E1628 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59E1688 Offset: 0x59E1688 VA: 0x59E1688 Slot: 19
	public override void SetLayer(int layer) { }

	// RVA: 0x59E18F4 Offset: 0x59E18F4 VA: 0x59E18F4 Slot: 20
	public override Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59E1EC8 Offset: 0x59E1EC8 VA: 0x59E1EC8
	public Vector2Int SetChildrenDepth(Transform parent, Vector2Int depth, int stepDepth, ref Vector2Int baseDepth) { }

	// RVA: 0x59E2174 Offset: 0x59E2174 VA: 0x59E2174
	public void OnHeadIDChanged(string cur) { }

	// RVA: 0x59E2328 Offset: 0x59E2328 VA: 0x59E2328
	public void OnBannerIDChanged(string cur) { }

	// RVA: 0x59E24DC Offset: 0x59E24DC VA: 0x59E24DC
	public void OnPinIDChanged(string cur) { }

	// RVA: 0x59E2758 Offset: 0x59E2758 VA: 0x59E2758
	public void OnNickNameChanged(string cur) { }

	// RVA: 0x59E2854 Offset: 0x59E2854 VA: 0x59E2854
	public void OnBRRankChanged(int rank, int peakrank) { }

	// RVA: 0x59E2978 Offset: 0x59E2978 VA: 0x59E2978
	public void OnCSRankChanged(int rank, int peakrank) { }

	// RVA: 0x59E2A9C Offset: 0x59E2A9C VA: 0x59E2A9C
	public void OnShowTypeChanged(int cur) { }

	// RVA: 0x59E2B9C Offset: 0x59E2B9C VA: 0x59E2B9C
	public void OnShowPinChanged(bool cur) { }

	// RVA: 0x59E2C10 Offset: 0x59E2C10 VA: 0x59E2C10
	public void OnShowNameChanged(bool cur) { }

	// RVA: 0x59E2CF8 Offset: 0x59E2CF8 VA: 0x59E2CF8
	public void OnShowRankChanged(int cur) { }

	// RVA: 0x59E259C Offset: 0x59E259C VA: 0x59E259C
	private void RefreshPinIcon(bool show, uint id) { }

	// RVA: 0x59E2E1C Offset: 0x59E2E1C VA: 0x59E2E1C
	public void .ctor() { }

	// RVA: 0x59E2EF0 Offset: 0x59E2EF0 VA: 0x59E2EF0
	public void <>iFixBaseProxy_SetParentHasChanged() { }

	// RVA: 0x59E2EF8 Offset: 0x59E2EF8 VA: 0x59E2EF8
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59E2F00 Offset: 0x59E2F00 VA: 0x59E2F00
	public void <>iFixBaseProxy_SetLayer(int P0) { }

	// RVA: 0x59E2F08 Offset: 0x59E2F08 VA: 0x59E2F08
	public Vector2Int <>iFixBaseProxy_SetDepth(Vector2Int P0, int P1) { }
}
