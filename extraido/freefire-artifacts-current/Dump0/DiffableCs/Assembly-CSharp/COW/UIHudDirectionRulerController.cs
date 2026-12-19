// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudDirectionRulerController : UIBaseController // TypeDefIndex: 21325
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	private UIHudDirectionRulerView m_View; // 0xB0
	private UILabel[] m_ScaleValues; // 0xB8
	private UISprite[] m_TeamMark; // 0xC0
	private float m_RulerPosY; // 0xC8
	private float m_MarkPosY; // 0xCC
	private int m_NumScaleInternal; // 0xD0
	private Vector3 m_SinglePlayerMarkPos; // 0xD4
	private Vector3 m_SaveZonePos; // 0xE0
	private SafeZone m_SafeZone; // 0xF0
	private float m_ScaleDisDelta; // 0xF8
	private const int m_AngleInterval = 15;
	private Vector3 hideMarkPosition; // 0xFC
	private Dictionary<int, string> m_ScaleStringDic; // 0x108
	private bool isSolo; // 0x110
	private Dictionary<uint, string> m_CurAngleStringDic; // 0x118
	private Dictionary<uint, GameObject> m_TreasureMarkDict; // 0x120
	private Dictionary<uint, Vector3> m_TreasureMarkPosDict; // 0x128
	private LBFLHGKMFDM m_HuntReviveInfo; // 0x130
	private Vector3 m_HuntReviveMarkPos; // 0x138
	private float m_HuntReviveTickCount; // 0x144
	private const float TIME_TO_REFRESH = 1;
	private const float m_length = 432;
	private float m_ruler1PosX; // 0x148
	private float m_ruler2PosX; // 0x14C
	private UIHudDirectionRulerTeamMarkItem m_teamMarkOrig; // 0x150
	private List<UIHudDirectionRulerTeamMarkItem> m_teamMarkInfos; // 0x158
	private Queue<UIHudDirectionRulerTeamMarkItem> m_teamMarkInfoPool; // 0x160
	private static readonly Comparison<UIHudDirectionRulerTeamMarkItem> s_teamMarkComparer; // 0x0
	private UIHudDirectionRulerRetreatPointMarkItem m_retreatPointMarkOrigin; // 0x168
	private Dictionary<uint, UIHudDirectionRulerRetreatPointMarkItem> m_hippoCrisisRetreatMarks; // 0x170
	private Queue<UIHudDirectionRulerRetreatPointMarkItem> m_hippoCrisisRetreatMarksPool; // 0x178
	private Dictionary<uint, UIReviveBoxRulerIconController> m_reviveBoxRulerMarks; // 0x180
	private Queue<UIReviveBoxRulerIconController> m_reviveBoxRulerMarkPool; // 0x188
	private HashSet<uint> m_visibleReviveBoxRulerMarkIDs; // 0x190
	private List<uint> m_tmpReviveBoxRulerMarkIDs; // 0x198
	private Dictionary<HMGPJFPFGNN, Vector3> m_reviveBoxMapMarkPositions; // 0x1A0
	private const float ReviveBoxMapMarkMatchDistanceSqr = 25;
	private const float LockAirDropRulerMarkYOffset = -8;
	private Dictionary<uint, UIHudDirectionRulerLockAirDropItem> m_lockAirDropRulerMarks; // 0x1A8

	// Methods

	// RVA: 0x34D17F4 Offset: 0x34D17F4 VA: 0x34D17F4
	private void RemoveTeamMark(HMGPJFPFGNN playerID) { }

	// RVA: 0x34D19E0 Offset: 0x34D19E0 VA: 0x34D19E0
	private void ShowTeamMark(Vector3 pos, int teamIndex, HMGPJFPFGNN playerId) { }

	// RVA: 0x34D1F10 Offset: 0x34D1F10 VA: 0x34D1F10
	private void UpdateTeamMark(float rulerPosX, int startDirection, Player m_Player) { }

	// RVA: 0x34D267C Offset: 0x34D267C VA: 0x34D267C
	private void ClipMarkPos(UIHudDirectionRulerTeamMarkItem item) { }

	// RVA: 0x34D2970 Offset: 0x34D2970 VA: 0x34D2970
	private void OnSyncLockAirDropRulerIcon(GEvent gEvent) { }

	// RVA: 0x34D3110 Offset: 0x34D3110 VA: 0x34D3110
	private void ResetLockAirDropRulerMarkTransform(Transform markTransform) { }

	// RVA: 0x34D2D90 Offset: 0x34D2D90 VA: 0x34D2D90
	private void RemoveLockAirDropRulerMark(uint objectID) { }

	// RVA: 0x34D3628 Offset: 0x34D3628 VA: 0x34D3628
	private void ClearLockAirDropRulerMarks() { }

	// RVA: 0x34D3AA4 Offset: 0x34D3AA4 VA: 0x34D3AA4
	private void OnLockAirDropIntStateChanged(uint id, int stateValue) { }

	// RVA: 0x34D3C80 Offset: 0x34D3C80 VA: 0x34D3C80
	private void OnLockAirDropIntStepChanged(uint id, int step) { }

	// RVA: 0x34D3E5C Offset: 0x34D3E5C VA: 0x34D3E5C
	private void OnLockAirDropIntTimeChanged(uint id, int time) { }

	// RVA: 0x34D4038 Offset: 0x34D4038 VA: 0x34D4038
	private void OnLocAirdropAlarmTipsFinished() { }

	// RVA: 0x34D4444 Offset: 0x34D4444 VA: 0x34D4444
	private static float GetHorizontalDistanceSqr(Vector3 position, Vector3 playerPosition) { }

	// RVA: 0x34D456C Offset: 0x34D456C VA: 0x34D456C
	private void UpdateLockAirDropRulerMarks(int startDirection, Player player) { }

	// RVA: 0x34D4A50 Offset: 0x34D4A50 VA: 0x34D4A50
	private void ClipLockAirDropRulerMark(UIHudDirectionRulerLockAirDropItem mark) { }

	// RVA: 0x34D5088 Offset: 0x34D5088 VA: 0x34D5088
	private void OnRemoveMapMark(UiRemovemapmarkContext ctx) { }

	// RVA: 0x34D5180 Offset: 0x34D5180 VA: 0x34D5180
	private void OnUpdateMapMark(UiUpdatemapmarkContext ctx) { }

	// RVA: 0x34D524C Offset: 0x34D524C VA: 0x34D524C
	private void UpdateReviveBoxMapMark(HMGPJFPFGNN playerId, UiUpdatemapmarkContext ctx) { }

	// RVA: 0x34D53D4 Offset: 0x34D53D4 VA: 0x34D53D4
	private bool TryGetUInt(object value, out uint result) { }

	// RVA: 0x34D5578 Offset: 0x34D5578 VA: 0x34D5578
	public static ResourceID GetResourceID() { }

	// RVA: 0x34D5624 Offset: 0x34D5624 VA: 0x34D5624 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34D6D80 Offset: 0x34D6D80 VA: 0x34D6D80 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34D7360 Offset: 0x34D7360 VA: 0x34D7360
	private void Update() { }

	// RVA: 0x34D7958 Offset: 0x34D7958 VA: 0x34D7958
	private float GetRotationAngleFromView(Player m_Player) { }

	// RVA: 0x34D21FC Offset: 0x34D21FC VA: 0x34D21FC
	private static Vector3 GetRulerViewPosition(Player player) { }

	// RVA: 0x34D8EC0 Offset: 0x34D8EC0 VA: 0x34D8EC0
	private float GetFinalRulerScaleByVector3(Vector3 v) { }

	// RVA: 0x34D89F8 Offset: 0x34D89F8 VA: 0x34D89F8
	private void UpdateReviveBoxRulerMarks(int startDirection, Player m_Player) { }

	// RVA: 0x34D9380 Offset: 0x34D9380 VA: 0x34D9380
	private bool ShouldShowReviveBoxRulerMark(LevelReviveBox reviveBox, Player m_Player) { }

	// RVA: 0x34D9830 Offset: 0x34D9830 VA: 0x34D9830
	private bool IsReviveBoxMapMarked(LevelReviveBox reviveBox, Player m_Player) { }

	// RVA: 0x34D95BC Offset: 0x34D95BC VA: 0x34D95BC
	private UIReviveBoxRulerIconController GetOrCreateReviveBoxRulerMark(LevelReviveBox reviveBox) { }

	// RVA: 0x34D900C Offset: 0x34D900C VA: 0x34D900C
	private void RecycleInvisibleReviveBoxRulerMarks() { }

	// RVA: 0x34D7018 Offset: 0x34D7018 VA: 0x34D7018
	private void ClearReviveBoxRulerMarks() { }

	// RVA: 0x34D801C Offset: 0x34D801C VA: 0x34D801C
	private void UpdateMarkAndSaveZoneDirection(int startDirection, Player m_Player) { }

	// RVA: 0x34D68F0 Offset: 0x34D68F0 VA: 0x34D68F0
	private void InitCurAngleStringDic() { }

	// RVA: 0x34D7C68 Offset: 0x34D7C68 VA: 0x34D7C68
	private void RefreshCurAngleLabel(int angle) { }

	// RVA: 0x34D2394 Offset: 0x34D2394 VA: 0x34D2394
	private void UpdateMarkUI(int startDirection, Vector3 markPos, Transform markSprite, Player m_Player, float markPosY, bool forceShow = false) { }

	// RVA: 0x34D9B70 Offset: 0x34D9B70 VA: 0x34D9B70
	private void OnTreasureMarked(UiOnTreasureMarkedContext ctx) { }

	// RVA: 0x34D9DA0 Offset: 0x34D9DA0 VA: 0x34D9DA0
	private void OnTreasureContainerDelete(uint id) { }

	// RVA: 0x34D9F48 Offset: 0x34D9F48 VA: 0x34D9F48
	private void OnHuntRevivePlayerChanged(LBFLHGKMFDM ctx) { }

	// RVA: 0x34DA0E0 Offset: 0x34DA0E0 VA: 0x34DA0E0
	private void OnRetreatPointChanged(uint retreatPointID, bool isRetreatPointShow) { }

	// RVA: 0x34DA540 Offset: 0x34DA540 VA: 0x34DA540
	private void OnRetreatPointMarkShow() { }

	// RVA: 0x34D85F4 Offset: 0x34D85F4 VA: 0x34D85F4
	private void UpdateRetreatPointMarks(int startDirection, Player m_Player) { }

	// RVA: 0x34DA71C Offset: 0x34DA71C VA: 0x34DA71C
	public Vector3 GetRetreatPointMarkPos(uint retreatPointID) { }

	// RVA: 0x34D7D78 Offset: 0x34D7D78 VA: 0x34D7D78
	private void UpdateHuntRevivePlayerMark(bool forceUpdateProgress = false) { }

	// RVA: 0x34DA850 Offset: 0x34DA850 VA: 0x34DA850
	private void OnStartMatchEndShow() { }

	// RVA: 0x34DA8B4 Offset: 0x34DA8B4 VA: 0x34DA8B4
	public void .ctor() { }

	// RVA: 0x34DADAC Offset: 0x34DADAC VA: 0x34DADAC
	private static void .cctor() { }

	// RVA: 0x34DAE78 Offset: 0x34DAE78 VA: 0x34DAE78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34DAE80 Offset: 0x34DAE80 VA: 0x34DAE80
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21324
{

	// Fields
	public static readonly UIHudDirectionRulerController.<>c <>9; // 0x0

	// Methods

	// RVA: 0x34DAE88 Offset: 0x34DAE88 VA: 0x34DAE88
	private static void .cctor() { }

	// RVA: 0x34DAEEC Offset: 0x34DAEEC VA: 0x34DAEEC
	public void .ctor() { }

	// RVA: 0x34DAEF4 Offset: 0x34DAEF4 VA: 0x34DAEF4
	internal int <.cctor>b__87_0(UIHudDirectionRulerTeamMarkItem a, UIHudDirectionRulerTeamMarkItem b) { }
}
