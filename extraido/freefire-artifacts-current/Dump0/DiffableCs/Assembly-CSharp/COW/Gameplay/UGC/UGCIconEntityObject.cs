// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCIconEntityObject : BaseAutoGenIDLevelObject // TypeDefIndex: 32758
{

	// Fields
	private Color m_selectColor; // 0x138
	[SerializeField]
	protected MultiBillboard m_Billboard; // 0x148
	[SerializeField]
	protected UISprite m_Sprite; // 0x150
	[SerializeField]
	protected UIPanel m_Panel; // 0x158
	[SerializeField]
	protected Transform m_Scaleable; // 0x160
	[SerializeField]
	protected UGCPrettyUI3DSize m_autoSize; // 0x168
	private UGCResourceUIAtlas m_resAtlas; // 0x170
	private bool m_activeSelf; // 0x178
	private List<object> m_visiblePlayers; // 0x180
	private UGCDistanceVisibilityRuntime m_distanceVisibilityRuntime; // 0x188
	private UIHUDUGC_TextIconMarkShowController m_Hud; // 0x190
	private string m_iconType; // 0x198
	private Color m_IconColor; // 0x1A0
	private string m_followTarget; // 0x1B0
	private bool m_isIgnoreDepth; // 0x1B8
	private bool m_isAlwaysInScreen; // 0x1B9
	private bool m_isBillboard; // 0x1BA
	private Vector3 m_OffsetPos; // 0x1BC
	private int m_Width; // 0x1C8
	private int m_Height; // 0x1CC
	private int m_RenderType; // 0x1D0

	// Properties
	public string IconType { get; set; }
	public Color IconColor { get; set; }
	public string FollowTarget { get; set; }
	public bool IsIgnoreDepth { get; set; }
	public bool IsAlwaysInScreen { get; set; }
	public bool Billboard { get; set; }
	public Vector3 OffsetPos { get; set; }
	public int Width { get; set; }
	public int Height { get; set; }
	public int RenderType { get; set; }
	public int Depth { get; set; }

	// Methods

	// RVA: 0x5703640 Offset: 0x5703640 VA: 0x5703640
	public string get_IconType() { }

	// RVA: 0x57036A0 Offset: 0x57036A0 VA: 0x57036A0
	public void set_IconType(string value) { }

	// RVA: 0x5703958 Offset: 0x5703958 VA: 0x5703958
	public Color get_IconColor() { }

	// RVA: 0x57039C8 Offset: 0x57039C8 VA: 0x57039C8
	public void set_IconColor(Color value) { }

	// RVA: 0x5703B54 Offset: 0x5703B54 VA: 0x5703B54
	public string get_FollowTarget() { }

	// RVA: 0x5703BB4 Offset: 0x5703BB4 VA: 0x5703BB4
	public void set_FollowTarget(string value) { }

	// RVA: 0x5703CCC Offset: 0x5703CCC VA: 0x5703CCC
	public bool get_IsIgnoreDepth() { }

	// RVA: 0x5703D2C Offset: 0x5703D2C VA: 0x5703D2C
	public void set_IsIgnoreDepth(bool value) { }

	// RVA: 0x5703E60 Offset: 0x5703E60 VA: 0x5703E60
	public bool get_IsAlwaysInScreen() { }

	// RVA: 0x5703EC0 Offset: 0x5703EC0 VA: 0x5703EC0
	public void set_IsAlwaysInScreen(bool value) { }

	// RVA: 0x570430C Offset: 0x570430C VA: 0x570430C
	public bool get_Billboard() { }

	// RVA: 0x570436C Offset: 0x570436C VA: 0x570436C
	public void set_Billboard(bool value) { }

	// RVA: 0x5704690 Offset: 0x5704690 VA: 0x5704690
	public Vector3 get_OffsetPos() { }

	// RVA: 0x57046FC Offset: 0x57046FC VA: 0x57046FC
	public void set_OffsetPos(Vector3 value) { }

	// RVA: 0x570485C Offset: 0x570485C VA: 0x570485C
	public int get_Width() { }

	// RVA: 0x57048BC Offset: 0x57048BC VA: 0x57048BC
	public void set_Width(int value) { }

	// RVA: 0x57049CC Offset: 0x57049CC VA: 0x57049CC
	public int get_Height() { }

	// RVA: 0x5704A2C Offset: 0x5704A2C VA: 0x5704A2C
	public void set_Height(int value) { }

	// RVA: 0x5704B3C Offset: 0x5704B3C VA: 0x5704B3C
	public int get_RenderType() { }

	// RVA: 0x5704B9C Offset: 0x5704B9C VA: 0x5704B9C
	public void set_RenderType(int value) { }

	// RVA: 0x5704CB8 Offset: 0x5704CB8 VA: 0x5704CB8
	public int get_Depth() { }

	// RVA: 0x5704D90 Offset: 0x5704D90 VA: 0x5704D90
	public void set_Depth(int value) { }

	// RVA: 0x5704E84 Offset: 0x5704E84 VA: 0x5704E84
	public bool IsVisibility() { }

	// RVA: 0x5704F8C Offset: 0x5704F8C VA: 0x5704F8C
	public void SetSelected(bool selected) { }

	// RVA: 0x5704574 Offset: 0x5704574 VA: 0x5704574
	private void ResizeCollider() { }

	// RVA: 0x5705040 Offset: 0x5705040 VA: 0x5705040 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x57051F8 Offset: 0x57051F8 VA: 0x57051F8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x570530C Offset: 0x570530C VA: 0x570530C Slot: 57
	public override void OnUGCEntityCreated(string entityID, string archTypeID) { }

	// RVA: 0x57053C4 Offset: 0x57053C4 VA: 0x57053C4 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x57037C4 Offset: 0x57037C4 VA: 0x57037C4
	private void OnIconTypeChanged(string valueNew) { }

	// RVA: 0x570543C Offset: 0x570543C VA: 0x570543C
	private void LoadAtlasResAndSprite(string atlasAndSpriteStr, Action<UGCResourceUIAtlas, string> callback) { }

	// RVA: 0x5705844 Offset: 0x5705844 VA: 0x5705844
	private void OnRefreshActive() { }

	// RVA: 0x57059D4 Offset: 0x57059D4 VA: 0x57059D4
	private bool IsVisiblePlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x5703FB8 Offset: 0x5703FB8 VA: 0x5703FB8
	private void AddIconHUD() { }

	// RVA: 0x570416C Offset: 0x570416C VA: 0x570416C
	private void RemoveIconHUD() { }

	// RVA: 0x5705B58 Offset: 0x5705B58 VA: 0x5705B58 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5705BE0 Offset: 0x5705BE0 VA: 0x5705BE0 Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5706144 Offset: 0x5706144 VA: 0x5706144
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x57061D8 Offset: 0x57061D8 VA: 0x57061D8
	private void <OnIconTypeChanged>b__61_0(UGCResourceUIAtlas atlasRes, string spriteName) { }

	// RVA: 0x570639C Offset: 0x570639C VA: 0x570639C
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x57063A4 Offset: 0x57063A4 VA: 0x57063A4
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x57063AC Offset: 0x57063AC VA: 0x57063AC
	public void <>iFixBaseProxy_OnUGCEntityCreated(string P0, string P1) { }

	// RVA: 0x57063B4 Offset: 0x57063B4 VA: 0x57063B4
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x57063BC Offset: 0x57063BC VA: 0x57063BC
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x57063C4 Offset: 0x57063C4 VA: 0x57063C4
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}
