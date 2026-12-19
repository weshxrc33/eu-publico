// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTextEntityObject : BaseAutoGenIDLevelObject // TypeDefIndex: 32774
{

	// Fields
	[SerializeField]
	protected Transform m_Scaleable; // 0x138
	[SerializeField]
	protected UILabel m_Label; // 0x140
	[SerializeField]
	protected UIPanel m_Panel; // 0x148
	[SerializeField]
	protected MultiBillboard m_Billboard; // 0x150
	[SerializeField]
	protected UGCPrettyUI3DSize m_autoSize; // 0x158
	[SerializeField]
	protected BoxCollider m_BoxCollider; // 0x160
	private const int FONTSIZE_MIN = 8;
	private Color m_selectColor; // 0x168
	private bool m_activeSelf; // 0x178
	private UIHUDUGC_TextIconMarkShowController m_Hud; // 0x180
	private UGCDistanceVisibilityRuntime m_distanceVisibilityRuntime; // 0x188
	private List<object> m_visiblePlayers; // 0x190
	private Material m_noZMaterial; // 0x198
	private string m_Text; // 0x1A0
	private Color m_FontColor; // 0x1A8
	private int m_FontSize; // 0x1B8
	private string m_followTarget; // 0x1C0
	private bool m_isIgnoreDepth; // 0x1C8
	private bool m_isAlwaysInScreen; // 0x1C9
	private bool m_isBillboard; // 0x1CA
	private Vector3 m_OffsetPos; // 0x1CC
	private int m_fontStyle; // 0x1D8
	private string m_fontType; // 0x1E0
	private int m_depth; // 0x1E8
	private int m_width; // 0x1EC
	private int m_height; // 0x1F0
	private int m_overflowMode; // 0x1F4

	// Properties
	public string Text { get; set; }
	public Color FontColor { get; set; }
	public int FontSize { get; set; }
	public string FollowTarget { get; set; }
	public bool IsIgnoreDepth { get; set; }
	public bool IsAlwaysInScreen { get; set; }
	public bool Billboard { get; set; }
	public Vector3 OffsetPos { get; set; }
	public int FontStyle { get; set; }
	public string FontType { get; set; }
	public int Depth { get; set; }
	public int Width { get; set; }
	public int Height { get; set; }
	public int OverflowMode { get; set; }

	// Methods

	// RVA: 0x57144D0 Offset: 0x57144D0 VA: 0x57144D0
	public Material GetNoZMaterial() { }

	// RVA: 0x5714694 Offset: 0x5714694 VA: 0x5714694
	public string get_Text() { }

	// RVA: 0x57146EC Offset: 0x57146EC VA: 0x57146EC
	public void set_Text(string value) { }

	// RVA: 0x5714804 Offset: 0x5714804 VA: 0x5714804
	public Color get_FontColor() { }

	// RVA: 0x5714874 Offset: 0x5714874 VA: 0x5714874
	public void set_FontColor(Color value) { }

	// RVA: 0x5714A00 Offset: 0x5714A00 VA: 0x5714A00
	public int get_FontSize() { }

	// RVA: 0x5714A60 Offset: 0x5714A60 VA: 0x5714A60
	public void set_FontSize(int value) { }

	// RVA: 0x5714C88 Offset: 0x5714C88 VA: 0x5714C88
	public string get_FollowTarget() { }

	// RVA: 0x5714CE8 Offset: 0x5714CE8 VA: 0x5714CE8
	public void set_FollowTarget(string value) { }

	// RVA: 0x5714E00 Offset: 0x5714E00 VA: 0x5714E00
	public bool get_IsIgnoreDepth() { }

	// RVA: 0x5714E60 Offset: 0x5714E60 VA: 0x5714E60
	public void set_IsIgnoreDepth(bool value) { }

	// RVA: 0x5714FC0 Offset: 0x5714FC0 VA: 0x5714FC0
	public bool get_IsAlwaysInScreen() { }

	// RVA: 0x5715020 Offset: 0x5715020 VA: 0x5715020
	public void set_IsAlwaysInScreen(bool value) { }

	// RVA: 0x571546C Offset: 0x571546C VA: 0x571546C
	public bool get_Billboard() { }

	// RVA: 0x57154CC Offset: 0x57154CC VA: 0x57154CC
	public void set_Billboard(bool value) { }

	// RVA: 0x57156CC Offset: 0x57156CC VA: 0x57156CC
	public Vector3 get_OffsetPos() { }

	// RVA: 0x5715738 Offset: 0x5715738 VA: 0x5715738
	public void set_OffsetPos(Vector3 value) { }

	// RVA: 0x5715898 Offset: 0x5715898 VA: 0x5715898
	public int get_FontStyle() { }

	// RVA: 0x57158F8 Offset: 0x57158F8 VA: 0x57158F8
	public void set_FontStyle(int value) { }

	// RVA: 0x57159FC Offset: 0x57159FC VA: 0x57159FC
	public string get_FontType() { }

	// RVA: 0x5715A5C Offset: 0x5715A5C VA: 0x5715A5C
	public void set_FontType(string value) { }

	// RVA: 0x5715DF4 Offset: 0x5715DF4 VA: 0x5715DF4
	public int get_Depth() { }

	// RVA: 0x5715E54 Offset: 0x5715E54 VA: 0x5715E54
	public void set_Depth(int value) { }

	// RVA: 0x5715F58 Offset: 0x5715F58 VA: 0x5715F58
	public int get_Width() { }

	// RVA: 0x5715FB8 Offset: 0x5715FB8 VA: 0x5715FB8
	public void set_Width(int value) { }

	// RVA: 0x57160D4 Offset: 0x57160D4 VA: 0x57160D4
	public int get_Height() { }

	// RVA: 0x5716134 Offset: 0x5716134 VA: 0x5716134
	public void set_Height(int value) { }

	// RVA: 0x5716250 Offset: 0x5716250 VA: 0x5716250
	public int get_OverflowMode() { }

	// RVA: 0x57162B0 Offset: 0x57162B0 VA: 0x57162B0
	public void set_OverflowMode(int value) { }

	// RVA: 0x5716460 Offset: 0x5716460 VA: 0x5716460
	public bool IsVisibility() { }

	// RVA: 0x5716568 Offset: 0x5716568 VA: 0x5716568 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x5715118 Offset: 0x5715118 VA: 0x5715118
	private void AddTextHUD() { }

	// RVA: 0x57152CC Offset: 0x57152CC VA: 0x57152CC
	private void RemoveTextHUD() { }

	// RVA: 0x571667C Offset: 0x571667C VA: 0x571667C
	private void OnRefreshActive() { }

	// RVA: 0x571680C Offset: 0x571680C VA: 0x571680C
	private bool IsVisiblePlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x5714B74 Offset: 0x5714B74 VA: 0x5714B74
	public void ResizeCollider() { }

	// RVA: 0x5716990 Offset: 0x5716990 VA: 0x5716990 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x5716B64 Offset: 0x5716B64 VA: 0x5716B64 Slot: 57
	public override void OnUGCEntityCreated(string entityID, string archTypeID) { }

	// RVA: 0x5716C20 Offset: 0x5716C20 VA: 0x5716C20 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x5716C98 Offset: 0x5716C98 VA: 0x5716C98 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5716D20 Offset: 0x5716D20 VA: 0x5716D20
	public void SetSelected(bool selected) { }

	// RVA: 0x5716DC8 Offset: 0x5716DC8 VA: 0x5716DC8
	private void ApplyAlignment(int alignment) { }

	// RVA: 0x5716EC4 Offset: 0x5716EC4 VA: 0x5716EC4
	private void ApplyAlignmentVertical(int alignmentVertical) { }

	// RVA: 0x5716FC0 Offset: 0x5716FC0 VA: 0x5716FC0
	private void ApplyLineSpacing(float lineSpacing) { }

	// RVA: 0x57170D0 Offset: 0x57170D0 VA: 0x57170D0
	private void ApplyShadow(bool enabled) { }

	// RVA: 0x57171C4 Offset: 0x57171C4 VA: 0x57171C4
	private void ApplyShadowColor(int color) { }

	// RVA: 0x57172C4 Offset: 0x57172C4 VA: 0x57172C4
	private void ApplyShadowOffset(Vector2 offset) { }

	// RVA: 0x57173C4 Offset: 0x57173C4 VA: 0x57173C4
	private void ApplyShadowAlpha(float alpha) { }

	// RVA: 0x57174E0 Offset: 0x57174E0 VA: 0x57174E0
	private void ApplyOutline(bool enabled) { }

	// RVA: 0x57175DC Offset: 0x57175DC VA: 0x57175DC
	private void ApplyOutlineColor(int color) { }

	// RVA: 0x57176DC Offset: 0x57176DC VA: 0x57176DC
	private void ApplyOutlineAlpha(float alpha) { }

	// RVA: 0x57177F8 Offset: 0x57177F8 VA: 0x57177F8
	private void ApplyOutlineOffset(float offset) { }

	// RVA: 0x5717904 Offset: 0x5717904 VA: 0x5717904
	private void ApplyGradient(int gradient) { }

	// RVA: 0x5717AB4 Offset: 0x5717AB4 VA: 0x5717AB4
	private void ApplyGradientTop(int color) { }

	// RVA: 0x5717BB4 Offset: 0x5717BB4 VA: 0x5717BB4
	private void ApplyGradientBottom(int color) { }

	// RVA: 0x5717CB4 Offset: 0x5717CB4 VA: 0x5717CB4
	private void ApplyGradientTopAlpha(float alpha) { }

	// RVA: 0x5717DD0 Offset: 0x5717DD0 VA: 0x5717DD0
	private void ApplyGradientBottomAlpha(float alpha) { }

	// RVA: 0x5717EEC Offset: 0x5717EEC VA: 0x5717EEC Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5718740 Offset: 0x5718740 VA: 0x5718740
	public void .ctor() { }

	// RVA: 0x57187E4 Offset: 0x57187E4 VA: 0x57187E4
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x57187EC Offset: 0x57187EC VA: 0x57187EC
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x57187F4 Offset: 0x57187F4 VA: 0x57187F4
	public void <>iFixBaseProxy_OnUGCEntityCreated(string P0, string P1) { }

	// RVA: 0x57187FC Offset: 0x57187FC VA: 0x57187FC
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x5718804 Offset: 0x5718804 VA: 0x5718804
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x571880C Offset: 0x571880C VA: 0x571880C
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
