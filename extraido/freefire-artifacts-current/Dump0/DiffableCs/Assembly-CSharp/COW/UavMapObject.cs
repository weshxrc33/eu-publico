// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UavMapObject // TypeDefIndex: 24476
{

	// Fields
	private const float UI_CIRCLE_FILL_RATIO = 0.9;
	private const float UI_PLAYER_CNT_OFFSET = -10;
	private LevelUAV m_Uav; // 0x10
	public UIUAVMapObjectView m_UavObjectView; // 0x18
	private float m_UavFadeStartTime; // 0x20
	private float m_UavFadeEndTime; // 0x24
	private float m_UavFadeTime; // 0x28
	public List<UavMapObject.UavPoint> m_UavPoints; // 0x30
	private bool m_KeepUavIconUp; // 0x38
	private float m_Scale; // 0x3C
	private float m_RangeOnMap; // 0x40
	private float m_RangeExtendedOnMap; // 0x44
	private float m_UAVRange; // 0x48
	private float m_UAVRangeExtended; // 0x4C
	private float m_UAVPointTweenDurationExtension; // 0x50
	private Transform m_MapContainer; // 0x58
	public UISprite m_UavPoint; // 0x60
	private TweenAlpha m_PlayerTween; // 0x68
	private TweenScale m_CircleTween; // 0x70
	public UISprite m_Circle; // 0x78
	public UISprite m_CircleExtneded; // 0x80
	private int m_LastUpdateFrame; // 0x88
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0x90
	private static bool m_IgnoreSubsequentLocalPlayerReveal; // 0x0
	private bool m_ShowPlayerCnt; // 0x98
	private float m_UAVRevealTime; // 0x9C
	protected BitArrayBoolean m_OrVisible; // 0xA0
	protected BitArrayBoolean m_Visible; // 0xA8
	protected const uint ISVISIBLE_ALL = 1;
	protected const uint ISVISIBLE_FRIENDLY = 2;
	protected const uint ISVISIBLE_REVEAL = 8;
	protected const uint ISVISIBLE_ALWAYS_SHOWN = 16;
	protected const uint VISIBLE_OR = 1;
	protected const uint VISIBLE_GAMEGLOBALMISSION = 2;
	protected const uint VISIBLE_TEAM_FILTER = 4;
	private KJAOJHPDDDP m_VisualType; // 0xB0
	private VisualInstanceHolder m_ScanningVfxHolder; // 0xB8
	private bool m_ScannedTipsShowed; // 0xC0

	// Properties
	public KJAOJHPDDDP VisualType { get; }

	// Methods

	// RVA: 0x43D808C Offset: 0x43D808C VA: 0x43D808C
	public KJAOJHPDDDP get_VisualType() { }

	// RVA: 0x43D80EC Offset: 0x43D80EC VA: 0x43D80EC
	public void SetMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43D8154 Offset: 0x43D8154 VA: 0x43D8154
	public void OnUIInit(Transform container, UIUAVMapObjectView uav, UISprite circle, UISprite circleExtneded, UISprite point, TweenAlpha tweenAlpha, TweenScale tweenScale, float scale) { }

	// RVA: 0x43D8668 Offset: 0x43D8668 VA: 0x43D8668
	public void OnUIDestory() { }

	// RVA: 0x43D87A8 Offset: 0x43D87A8 VA: 0x43D87A8
	public void OnUavCreate(object[] data) { }

	// RVA: 0x43DA174 Offset: 0x43DA174 VA: 0x43DA174
	public void SetOffsetScaleRatio(float scale) { }

	// RVA: 0x43D9520 Offset: 0x43D9520 VA: 0x43D9520
	private void UpdateUAVCircleRange() { }

	// RVA: 0x43DA2DC Offset: 0x43DA2DC VA: 0x43DA2DC
	private void UpdateShowPlayerCntPosition() { }

	// RVA: 0x43DA510 Offset: 0x43DA510 VA: 0x43DA510
	private EFactionRelationType GetRelationWithTrackedPlayer() { }

	// RVA: 0x43D90AC Offset: 0x43D90AC VA: 0x43D90AC
	private void SetupStyleContent(EFPPNBLNFOB style) { }

	// RVA: 0x43DAAC0 Offset: 0x43DAAC0 VA: 0x43DAAC0
	private void UpdateFactionStyleContent(EFactionRelationType relationType, IFAOJCGMPGD styleConfigData) { }

	// RVA: 0x43DAEBC Offset: 0x43DAEBC VA: 0x43DAEBC
	private void UpdateFactionVisibility(EFactionRelationType relationType) { }

	// RVA: 0x43D8C64 Offset: 0x43D8C64 VA: 0x43D8C64
	private bool TryReleaseAllVfxHolders() { }

	// RVA: 0x43DB06C Offset: 0x43DB06C VA: 0x43DB06C
	private void LoadScanningVfxForOwnedUav(ResourceID scanningVfxResID) { }

	// RVA: 0x43DB270 Offset: 0x43DB270 VA: 0x43DB270
	private void OnScanningVfxAttached(GameObject vfxInstance) { }

	// RVA: 0x43DB54C Offset: 0x43DB54C VA: 0x43DB54C
	public void OnUavRecycle(object[] data) { }

	// RVA: 0x43DB958 Offset: 0x43DB958 VA: 0x43DB958
	private void OnUavReveal(UavRevealContext ctx) { }

	// RVA: 0x43D8CDC Offset: 0x43D8CDC VA: 0x43D8CDC
	private void SetShowPlayerCnt(bool show, int cnt) { }

	// RVA: 0x43DC400 Offset: 0x43DC400 VA: 0x43DC400
	private void NotifyLocalPlayerRevealed(bool isPersonalUAV = false) { }

	// RVA: 0x43DCB9C Offset: 0x43DCB9C VA: 0x43DCB9C
	private static void UpdateLocalPlayerRevealed(LevelUAV m_Uav, bool rangeChecked, bool outRange) { }

	// RVA: 0x43DCDA4 Offset: 0x43DCDA4 VA: 0x43DCDA4
	private static Player GetLocalPlayer() { }

	// RVA: 0x43DCF58 Offset: 0x43DCF58 VA: 0x43DCF58
	public void SetMapIconScale(Vector3 mapIconScale) { }

	// RVA: 0x43DD178 Offset: 0x43DD178 VA: 0x43DD178
	public void UpdateIconRotationUp(Quaternion mapIconRotation) { }

	// RVA: 0x43DD254 Offset: 0x43DD254 VA: 0x43DD254
	public void UpdateWhenTrackedTargetChanged(object[] data) { }

	// RVA: 0x43D8ED0 Offset: 0x43D8ED0 VA: 0x43D8ED0
	private void RefreshTeamFilterVisibility() { }

	// RVA: 0x43D96B8 Offset: 0x43D96B8 VA: 0x43D96B8
	public void UpdateUAVPosition(bool updateInterval = false) { }

	// RVA: 0x43DB760 Offset: 0x43DB760 VA: 0x43DB760
	private void HideUavPoints() { }

	// RVA: 0x43DCAB4 Offset: 0x43DCAB4 VA: 0x43DCAB4
	private void ShowPlayerTween() { }

	// RVA: 0x43D8530 Offset: 0x43D8530 VA: 0x43D8530
	private void HidePlayerTween() { }

	// RVA: 0x43DCB2C Offset: 0x43DCB2C VA: 0x43DCB2C
	private void ShowCircleTween() { }

	// RVA: 0x43D85CC Offset: 0x43D85CC VA: 0x43D85CC
	private void HideCircleTween() { }

	// RVA: 0x43DD400 Offset: 0x43DD400 VA: 0x43DD400
	public bool IsSelf(uint uavID) { }

	// RVA: 0x43DD4F4 Offset: 0x43DD4F4 VA: 0x43DD4F4
	public bool IsRecycled() { }

	// RVA: 0x43DAA18 Offset: 0x43DAA18 VA: 0x43DAA18
	private void SetVisibleState(uint flag, bool v) { }

	// RVA: 0x43DD5A8 Offset: 0x43DD5A8 VA: 0x43DD5A8
	public bool OwnerIsLocal() { }

	// RVA: 0x43DD804 Offset: 0x43DD804 VA: 0x43DD804
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x43DD898 Offset: 0x43DD898 VA: 0x43DD898
	private void <SetupStyleContent>b__49_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UavPoint // TypeDefIndex: 24475
{

	// Fields
	public UISprite Sprite; // 0x10
	public TweenAlpha TweenAlpha; // 0x18
	public Transform SpriteTrans; // 0x20

	// Methods

	// RVA: 0x43DCB24 Offset: 0x43DCB24 VA: 0x43DCB24
	public void .ctor() { }
}
