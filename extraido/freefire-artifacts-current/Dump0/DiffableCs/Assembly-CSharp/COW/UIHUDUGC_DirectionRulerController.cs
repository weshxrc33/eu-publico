// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_DirectionRulerController : UIHUDUGC_InternalHudController // TypeDefIndex: 19585
{

	// Fields
	private const int m_AngleInterval = 15;
	private const float m_RulerLength = 432;
	private readonly Vector3 m_HideMarkPosition; // 0xC8
	private UIHUDUGC_DirectionRulerView m_View; // 0xD8
	private UGCDirectionRulerHudRepItem m_RepItem; // 0xE0
	private UGCEntityDataStore m_DateStore; // 0xE8
	private readonly Queue<UISprite> m_IconPool; // 0xF0
	private readonly Queue<UISprite> m_TagPool; // 0xF8
	private readonly Dictionary<int, string> m_ScaleStringDict; // 0x100
	private readonly Dictionary<int, UIHUDUGC_DirectionRulerController.TagMarkInfo> m_StaticIcons; // 0x108
	private readonly Dictionary<GameObject, UIHUDUGC_DirectionRulerController.TagMarkInfo> m_TargetIcons; // 0x110
	private readonly List<UIHUDUGC_DirectionRulerController.TagMarkInfo> m_TagMarkInfos; // 0x118
	private Transform m_Recycle; // 0x120
	private UILabel[] m_ScaleValues; // 0x128
	private float m_ScaleDisDelta; // 0x130
	private int m_NumScaleInternal; // 0x134
	private float m_StepPerAngle; // 0x138
	private float m_RulerPosY; // 0x13C
	private float m_Ruler1PosX; // 0x140
	private float m_Ruler2PosX; // 0x144
	private float m_MarkPosY; // 0x148

	// Methods

	// RVA: 0x2C4B084 Offset: 0x2C4B084 VA: 0x2C4B084
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C4B130 Offset: 0x2C4B130 VA: 0x2C4B130 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C4BF54 Offset: 0x2C4BF54 VA: 0x2C4BF54 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C4C1D8 Offset: 0x2C4C1D8 VA: 0x2C4C1D8 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C4B598 Offset: 0x2C4B598 VA: 0x2C4B598
	private void InitAngleScale() { }

	// RVA: 0x2C4C268 Offset: 0x2C4C268 VA: 0x2C4C268
	private void Update() { }

	// RVA: 0x2C4C6F0 Offset: 0x2C4C6F0 VA: 0x2C4C6F0
	private float GetRotationAngleFromView(Player player) { }

	// RVA: 0x2C4D6B0 Offset: 0x2C4D6B0 VA: 0x2C4D6B0
	private float GetFinalRulerScaleByVector3(Vector3 v) { }

	// RVA: 0x2C4D7FC Offset: 0x2C4D7FC VA: 0x2C4D7FC
	private int FixAngle(int angle) { }

	// RVA: 0x2C4D888 Offset: 0x2C4D888 VA: 0x2C4D888
	private UISprite GetIcon() { }

	// RVA: 0x2C4D9F4 Offset: 0x2C4D9F4 VA: 0x2C4D9F4
	private UISprite GetTag() { }

	// RVA: 0x2C4DB60 Offset: 0x2C4DB60 VA: 0x2C4DB60
	private void ReleaseIcon(UISprite icon) { }

	// RVA: 0x2C4DC80 Offset: 0x2C4DC80 VA: 0x2C4DC80
	private void ReleaseTag(UISprite tag) { }

	// RVA: 0x2C4C930 Offset: 0x2C4C930 VA: 0x2C4C930
	private void UpdateTargetIcons(float rulerPosX, int startDirection, Player player) { }

	// RVA: 0x2C4DE08 Offset: 0x2C4DE08 VA: 0x2C4DE08
	private void UpdateMarkUI(int startDirection, Vector3 markPos, Transform markSprite, Player player, float posY, bool forceShow = false) { }

	// RVA: 0x2C4E728 Offset: 0x2C4E728 VA: 0x2C4E728
	private void ShowTagMark(Vector3 pos, int teamIndex, HMGPJFPFGNN playerId) { }

	// RVA: 0x2C4EC8C Offset: 0x2C4EC8C VA: 0x2C4EC8C
	private void RemoveTagMark(HMGPJFPFGNN playerID) { }

	// RVA: 0x2C4CF78 Offset: 0x2C4CF78 VA: 0x2C4CF78
	private void UpdateTagMark(float rulerPosX, int startDirection, Player player) { }

	// RVA: 0x2C4E0E0 Offset: 0x2C4E0E0 VA: 0x2C4E0E0
	private void ClipTagMark(UIHUDUGC_DirectionRulerController.TagMarkInfo tag) { }

	// RVA: 0x2C4EFF4 Offset: 0x2C4EFF4 VA: 0x2C4EFF4
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x2C4F084 Offset: 0x2C4F084 VA: 0x2C4F084
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x2C4F120 Offset: 0x2C4F120 VA: 0x2C4F120
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C4F190 Offset: 0x2C4F190 VA: 0x2C4F190
	private void OnShowTagChange(bool cur) { }

	// RVA: 0x2C4F458 Offset: 0x2C4F458 VA: 0x2C4F458
	private void OnTargetIconsChanged(Dictionary<object, object> value) { }

	// RVA: 0x2C4FBB4 Offset: 0x2C4FBB4 VA: 0x2C4FBB4
	private void OnTargetIconColorsChanged(Dictionary<object, object> value) { }

	// RVA: 0x2C50054 Offset: 0x2C50054 VA: 0x2C50054
	private void OnStaticIconsChanged(Dictionary<object, object> value) { }

	// RVA: 0x2C5091C Offset: 0x2C5091C VA: 0x2C5091C
	private void OnStaticIconColorsChanged(Dictionary<object, object> value) { }

	// RVA: 0x2C4D30C Offset: 0x2C4D30C VA: 0x2C4D30C
	private void UpdateStaticIcons(float rulerPosX, int startDirection, Player player) { }

	// RVA: 0x2C50CE8 Offset: 0x2C50CE8 VA: 0x2C50CE8
	public void .ctor() { }

	// RVA: 0x2C50F00 Offset: 0x2C50F00 VA: 0x2C50F00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C50F08 Offset: 0x2C50F08 VA: 0x2C50F08
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C50F10 Offset: 0x2C50F10 VA: 0x2C50F10
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum AngleDirection // TypeDefIndex: 19580
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_DirectionRulerController.AngleDirection N = 0;
	public const UIHUDUGC_DirectionRulerController.AngleDirection NE = 45;
	public const UIHUDUGC_DirectionRulerController.AngleDirection E = 90;
	public const UIHUDUGC_DirectionRulerController.AngleDirection SE = 135;
	public const UIHUDUGC_DirectionRulerController.AngleDirection S = 180;
	public const UIHUDUGC_DirectionRulerController.AngleDirection SW = 225;
	public const UIHUDUGC_DirectionRulerController.AngleDirection W = 270;
	public const UIHUDUGC_DirectionRulerController.AngleDirection NW = 315;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TagMarkInfo // TypeDefIndex: 19581
{

	// Fields
	private UISprite m_Sprite; // 0x10
	private Transform m_LeftArrow; // 0x18
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0x20
	[CompilerGenerated]
	private HMGPJFPFGNN <PlayerID>k__BackingField; // 0x30

	// Properties
	public Vector3 Position { get; set; }
	public HMGPJFPFGNN PlayerID { get; set; }
	public UISprite Sprite { get; set; }
	public Transform LeftArrow { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2C50F18 Offset: 0x2C50F18 VA: 0x2C50F18
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x2C50F24 Offset: 0x2C50F24 VA: 0x2C50F24
	public void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x2C50F30 Offset: 0x2C50F30 VA: 0x2C50F30
	public HMGPJFPFGNN get_PlayerID() { }

	[CompilerGenerated]
	// RVA: 0x2C50F44 Offset: 0x2C50F44 VA: 0x2C50F44
	public void set_PlayerID(HMGPJFPFGNN value) { }

	// RVA: 0x2C4DDA8 Offset: 0x2C4DDA8 VA: 0x2C4DDA8
	public UISprite get_Sprite() { }

	// RVA: 0x2C4EB3C Offset: 0x2C4EB3C VA: 0x2C4EB3C
	public void set_Sprite(UISprite value) { }

	// RVA: 0x2C4EF94 Offset: 0x2C4EF94 VA: 0x2C4EF94
	public Transform get_LeftArrow() { }

	// RVA: 0x2C4EB34 Offset: 0x2C4EB34 VA: 0x2C4EB34
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 19582
{

	// Fields
	public Vector3 playerOff; // 0x10

	// Methods

	// RVA: 0x2C4DDA0 Offset: 0x2C4DDA0 VA: 0x2C4DDA0
	public void .ctor() { }

	// RVA: 0x2C50F58 Offset: 0x2C50F58 VA: 0x2C50F58
	internal int <UpdateTargetIcons>b__0(UIHUDUGC_DirectionRulerController.TagMarkInfo x, UIHUDUGC_DirectionRulerController.TagMarkInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 19583
{

	// Fields
	public HMGPJFPFGNN playerId; // 0x10

	// Methods

	// RVA: 0x2C4EB2C Offset: 0x2C4EB2C VA: 0x2C4EB2C
	public void .ctor() { }

	// RVA: 0x2C50FD8 Offset: 0x2C50FD8 VA: 0x2C50FD8
	internal bool <ShowTagMark>b__0(UIHUDUGC_DirectionRulerController.TagMarkInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 19584
{

	// Fields
	public Vector3 playerOff; // 0x10

	// Methods

	// RVA: 0x2C4EF8C Offset: 0x2C4EF8C VA: 0x2C4EF8C
	public void .ctor() { }

	// RVA: 0x2C51098 Offset: 0x2C51098 VA: 0x2C51098
	internal int <UpdateTagMark>b__0(UIHUDUGC_DirectionRulerController.TagMarkInfo x, UIHUDUGC_DirectionRulerController.TagMarkInfo y) { }
}
