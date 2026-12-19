// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMapUtil // TypeDefIndex: 24484
{

	// Fields
	public static Dictionary<int, uint> NamePlateColorDict; // 0x0
	public static Dictionary<int, uint> NamePlateColorDict4CS; // 0x8
	public static int NAME_PLATE_COLOR_COUNT; // 0x10
	public static int NAME_PLATE_COLOR_COUNT_CS; // 0x14
	private static readonly int OuterColorPropertyID; // 0x18
	private static readonly int OuterInnerCenterPosPropertyID; // 0x1C
	private static readonly int NextCircleCenterPosPropertyID; // 0x20
	private static readonly int DottedCircleCenterPosPropertyID; // 0x24
	private static readonly int CircleRadiusPropertyID; // 0x28
	private static readonly int CircleLineWidthPropertyID; // 0x2C
	private static readonly int GlobalMissionZonePropertyID; // 0x30
	private static readonly int VehicleChipScanRangeZonePropertyID; // 0x34
	private static readonly int OuterCenterForwardPropertyID; // 0x38
	private static readonly int OuterSizePropertyID; // 0x3C
	private static readonly int OuterCircleLineWidthPropertyID; // 0x40
	private static readonly int InnerCenterForwardPropertyID; // 0x44
	private static readonly int InnerSizePropertyID; // 0x48
	private static readonly int TechBuildSafeZone; // 0x4C
	public static readonly int InfoType_InfoBox; // 0x50
	public static readonly int InfoType_GlobalMission; // 0x54
	public static readonly int InfoType_TechBuilding; // 0x58
	public static readonly int InfoType_EnergyDevice; // 0x5C
	public static Vector4 DEFAULT_MAP_OFFSET; // 0x60
	public static Dictionary<uint, Vector4> MAPOFFSET_DICT; // 0x70
	private static Vector4 CurrentMapOffset; // 0x78
	private static UIMapUtil.MapOffsetContext CurrentMapOffsetContext; // 0x88
	public const float ZONE_DIAMETER_MAP = 1024;
	public static float MAP_WIDTH; // 0x90
	public static float MAP_DOTTED_WIDTH; // 0x94
	public static float MAP_DOTTED_WIDTH_SCALE; // 0x98
	public static float OUTER_LINEWIDTH; // 0x9C
	public static float MAP_OUTZONE_TRANSPARENCY; // 0xA0
	private static Vector3 m_InnerCenterPos; // 0xA4
	private static Vector3 m_InnerZoneScale; // 0xB0
	public static Vector4 OUTER_COLOR_BLUE; // 0xBC
	public static Vector4 OUTER_COLOR_WHITE; // 0xCC
	public static Vector4 OUTER_COLOR_TRANSPARENT; // 0xDC
	public static Vector4 SAFE_ZONE_CHOOSE_MASK_OUTER_COLOR; // 0xEC
	public static Vector4 COLOR_CELL_GAME_CIRCLE_BG; // 0xFC
	public static Vector4 COLOR_CELL_GAME_CIRCLE_RING; // 0x10C
	public const string DEFAULT_MAP_RES_NAME = "minimap_bermuda";
	private const int DRAW_CACHE_INFO_COUNT = 4;
	private static readonly UIMapUtil.DrawCacheInfo[] m_arrCacheInfo; // 0x120
	private static readonly bool[] m_arrCacheInfoValid; // 0x128
	private static readonly UIMapUtil.DrawCacheInfo s_FallbackCacheInfo; // 0x130
	private static Vector4 s_GlobalCachedShaderOuterInnerCenter; // 0x138
	private static Vector4 s_GlobalCachedShaderRadii; // 0x148
	private static Vector4 s_GlobalCachedShaderLineWidth; // 0x158
	private static Dictionary<int, string> m_TeamSpritesDict; // 0x168
	private static readonly int[] EradicateZoneCenterPosPropertyIDs; // 0x170
	private static readonly int CircleRadiusOuterPropertyID; // 0x178
	private static readonly int CircleRadiusInnerPropertyID; // 0x17C
	private static Vector4 m_CacheCircleRadiusOuter; // 0x180
	private static Vector4 m_CacheCircleRadiusInner; // 0x190
	private static Vector4 m_CacheLineWidth; // 0x1A0
	private static int UGCSafeZoneIndex; // 0x1B0

	// Properties
	public static float MIN_OFFSET_X { get; }
	public static float MAX_OFFSET_X { get; }
	public static float MIN_OFFSET_Z { get; }
	public static float MAX_OFFSET_Z { get; }
	private static float ZONE_DIAMETER { get; }

	// Methods

	// RVA: 0x43F63B4 Offset: 0x43F63B4 VA: 0x43F63B4
	public static uint GetNamePlateColor(byte teamId, bool skipModeCheck = false) { }

	// RVA: 0x43F658C Offset: 0x43F658C VA: 0x43F658C
	public static void InitCurrentMapOffset(uint serverMapID) { }

	// RVA: 0x43F67FC Offset: 0x43F67FC VA: 0x43F67FC
	public static void UpdateMapOffset(Vector4 offset) { }

	// RVA: 0x43F6A10 Offset: 0x43F6A10 VA: 0x43F6A10
	public static Vector4 GetCurrentGlobalMapOffset() { }

	// RVA: 0x43F6AC0 Offset: 0x43F6AC0 VA: 0x43F6AC0
	public static UIMapUtil.MapOffsetContext GetCurrentGlobalMapOffsetContext() { }

	// RVA: 0x43F6B64 Offset: 0x43F6B64 VA: 0x43F6B64
	public static float get_MIN_OFFSET_X() { }

	// RVA: 0x43F6C08 Offset: 0x43F6C08 VA: 0x43F6C08
	public static float get_MAX_OFFSET_X() { }

	// RVA: 0x43F6CAC Offset: 0x43F6CAC VA: 0x43F6CAC
	public static float get_MIN_OFFSET_Z() { }

	// RVA: 0x43F6D50 Offset: 0x43F6D50 VA: 0x43F6D50
	public static float get_MAX_OFFSET_Z() { }

	// RVA: 0x43F6DF4 Offset: 0x43F6DF4 VA: 0x43F6DF4
	private static float get_ZONE_DIAMETER() { }

	// RVA: 0x43F6E9C Offset: 0x43F6E9C VA: 0x43F6E9C
	private static UIMapUtil.DrawCacheInfo[] CreateDrawCacheInfos() { }

	// RVA: 0x43F7010 Offset: 0x43F7010 VA: 0x43F7010
	private static UIMapUtil.DrawCacheInfo GetDrawCacheInfo(UIMapUtil.EMapType mapType, Material mat) { }

	// RVA: 0x43F7390 Offset: 0x43F7390 VA: 0x43F7390
	public static void InitializeDrawCacheInfoFromShaderMaterial(UIMapUtil.DrawCacheInfo cacheInfo, Material mat) { }

	// RVA: 0x43F77FC Offset: 0x43F77FC VA: 0x43F77FC
	public static bool IsMiniMapLikeMap(UIMapUtil.EMapType mapType) { }

	// RVA: 0x43F785C Offset: 0x43F785C VA: 0x43F785C
	public static Vector3 GetCenter() { }

	// RVA: 0x43F7934 Offset: 0x43F7934 VA: 0x43F7934
	public static void SetVector4OnBothTextureMaterials(UITexture texture, int propertyNameID, Vector4 value) { }

	// RVA: 0x43F7B84 Offset: 0x43F7B84 VA: 0x43F7B84
	private static void UpdateOuterMaterialColor(Material material, Vector4 color) { }

	// RVA: 0x43F7C70 Offset: 0x43F7C70 VA: 0x43F7C70
	public static void ResetCachedData(bool excludeNextCircle = false) { }

	// RVA: 0x43F7E40 Offset: 0x43F7E40 VA: 0x43F7E40
	internal static void DisableSafezone(SafeZone currentSafeZone, UITexture map) { }

	// RVA: 0x43F8188 Offset: 0x43F8188 VA: 0x43F8188
	public static void SetCircleSafezone(UITexture map) { }

	// RVA: 0x43F8698 Offset: 0x43F8698 VA: 0x43F8698
	public static bool IsShowAirLine() { }

	// RVA: 0x43F8798 Offset: 0x43F8798 VA: 0x43F8798
	public static bool IsMiniMapHideCloseBigMapTips() { }

	// RVA: 0x43F8450 Offset: 0x43F8450 VA: 0x43F8450
	public static void SetRectangleSafezone(UITexture map) { }

	// RVA: 0x43F890C Offset: 0x43F890C VA: 0x43F890C
	internal static void HideVehicleScanRangeCircle(UITexture circle) { }

	// RVA: 0x43F8BE4 Offset: 0x43F8BE4 VA: 0x43F8BE4
	public static void SetGameObjectActive(GameObject go, bool active) { }

	// RVA: 0x43F8C78 Offset: 0x43F8C78 VA: 0x43F8C78
	public static float SimThunderStormRadius(IJGOJPBHHCC.INHLGDLGHCI thunderStormEvent) { }

	// RVA: 0x43F8DDC Offset: 0x43F8DDC VA: 0x43F8DDC
	public static void SetTeamateSpriteByIndex(TeammateGameObject teamGo, int idx, HMGPJFPFGNN playerId) { }

	// RVA: 0x43F908C Offset: 0x43F908C VA: 0x43F908C
	public static void PlayerStartFiring(GameObject firing) { }

	// RVA: 0x43F918C Offset: 0x43F918C VA: 0x43F918C
	public static TeammateGameObject CreateTeammateGameObject(GameObject teammate) { }

	// RVA: 0x43F9224 Offset: 0x43F9224 VA: 0x43F9224
	public static MapUIDeadBox CreateDeadBox(GameObject deadBox) { }

	// RVA: 0x43F92AC Offset: 0x43F92AC VA: 0x43F92AC
	public static void ResetEradicateZoneCachedData() { }

	// RVA: 0x43F9404 Offset: 0x43F9404 VA: 0x43F9404
	internal static void DisableEradicateZone(UITexture map) { }

	// RVA: 0x43F96CC Offset: 0x43F96CC VA: 0x43F96CC
	public static void FlushUGCEradicateZoneRadiusData(UITexture map) { }

	// RVA: 0x43F9A14 Offset: 0x43F9A14 VA: 0x43F9A14
	private static void UpdateUGCMapMask(Material material, int index, Vector2 outerC, Vector2 innerC) { }

	// RVA: 0x43F9B9C Offset: 0x43F9B9C VA: 0x43F9B9C
	internal static void SpecifiedSafeZoneInvalid(UITexture circle, int showType) { }

	// RVA: 0x43F9E9C Offset: 0x43F9E9C VA: 0x43F9E9C
	public static DJPPHMNBDGN GetMarkObjectType(uint itemMarkId) { }

	// RVA: 0x43F9F78 Offset: 0x43F9F78 VA: 0x43F9F78
	public static bool IsParachutePhaseMarkPointType(uint pointType) { }

	// RVA: 0x43F9FE4 Offset: 0x43F9FE4 VA: 0x43F9FE4
	public static uint GetMapMarkDisplayPosType(byte markerTeamId, uint posType, Vector3 realPos) { }

	// RVA: 0x43FA178 Offset: 0x43FA178 VA: 0x43FA178
	public static bool IsInteractingMarkPointType(ODCBFLLAEKD pointType) { }

	[IDTag(0)]
	// RVA: 0x43FA1EC Offset: 0x43FA1EC VA: 0x43FA1EC
	public static bool IsInteractingMarkObjectType(DJPPHMNBDGN objectType) { }

	[IDTag(1)]
	// RVA: 0x43FA328 Offset: 0x43FA328 VA: 0x43FA328
	public static bool IsInteractingMarkObjectType(DJPPHMNBDGN objectType, uint objectID) { }

	// RVA: 0x43FA9A0 Offset: 0x43FA9A0 VA: 0x43FA9A0
	public static float GetBloodmoonGPMarkInteractingHalfExtent(float fallbackHalfExtent) { }

	// RVA: 0x43FAC44 Offset: 0x43FAC44 VA: 0x43FAC44
	public static Vector2 ProjectToMapOffset(Vector2 pos2D, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FB1B4 Offset: 0x43FB1B4 VA: 0x43FB1B4
	public static Vector2 WorldPos2MapLocalPos(Vector3 pos, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FB27C Offset: 0x43FB27C VA: 0x43FB27C
	public static float ProjectToMapRadius(float radius, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FB310 Offset: 0x43FB310 VA: 0x43FB310
	public static Vector3 ProjectToWorldOffset(Vector2 pos2D, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FB400 Offset: 0x43FB400 VA: 0x43FB400
	public static Vector2 ProjectToMapOffsetUnlimited(Vector2 pos2D, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FB4B8 Offset: 0x43FB4B8 VA: 0x43FB4B8
	public static Vector2 ProjectToUVPos(Vector2 pos2D, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FB63C Offset: 0x43FB63C VA: 0x43FB63C
	private static void UpdateMaterialCenterPos(Material material, UIMapUtil.ESafezoneType type, Vector3 pos, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FB958 Offset: 0x43FB958 VA: 0x43FB958
	private static void UpdateMaterialCircleRadius(Material mat, UIMapUtil.ESafezoneType type, float radius, float lineWidth, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FBE68 Offset: 0x43FBE68 VA: 0x43FBE68
	private static void UpdateMaterialRectCommon(Material material, UIMapUtil.ESafezoneType type, Vector3 pos, float length, float width, Vector3 forward, float lineWidth, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FC13C Offset: 0x43FC13C VA: 0x43FC13C
	private static void UpdateInnerCircleMaterial(Material material, Vector3 pos, float radius, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FC25C Offset: 0x43FC25C VA: 0x43FC25C
	private static void UpdateInnerDottedCircleMaterial(Material material, Vector3 pos, float radius, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FC380 Offset: 0x43FC380 VA: 0x43FC380
	private static void UpdateNextCircleMaterial(Material material, Vector3 pos, float radius, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FC4A0 Offset: 0x43FC4A0 VA: 0x43FC4A0
	private static void UpdateOuterCircleMaterial(Material material, Vector3 pos, float radius, Vector4 color, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FC610 Offset: 0x43FC610 VA: 0x43FC610
	private static void UpdateInnerRectMaterial(Material material, Vector3 pos, float length, float width, Vector3 forward, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FC76C Offset: 0x43FC76C VA: 0x43FC76C
	private static void UpdateOuterRectMaterial(Material material, Vector3 pos, Vector4 color, float length, float width, Vector3 forward, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FC8DC Offset: 0x43FC8DC VA: 0x43FC8DC
	private static void DrawInnerCircleZone(UITexture circle, Vector3 pos, float radius, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FCAFC Offset: 0x43FCAFC VA: 0x43FCAFC
	private static void DrawInnerDottedCircleZone(UITexture circle, Vector3 pos, float radius, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FCD1C Offset: 0x43FCD1C VA: 0x43FCD1C
	private static void DrawInnerRectZone(UITexture circle, Vector3 pos, float width, float length, Vector3 forward, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FCF8C Offset: 0x43FCF8C VA: 0x43FCF8C
	private static void DrawOuterCircleZone(UITexture circle, Vector3 pos, float radius, Vector4 color, UIMapUtil.DrawCacheInfo cacheInfo, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FD20C Offset: 0x43FD20C VA: 0x43FD20C
	private static void DrawOuterRectZone(UITexture circle, Vector4 color, Vector3 pos, float width, float length, Vector3 forward, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FD4A0 Offset: 0x43FD4A0 VA: 0x43FD4A0
	public static void SetSafeZoneInvisible(UITexture map, UIMapUtil.ESafezoneType type, UIMapUtil.EMapType mapType, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FD998 Offset: 0x43FD998 VA: 0x43FD998
	internal static void ShowVehicleScanRangeCircle(UITexture circle, Vector3 rangeCenter, float radius, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FDD2C Offset: 0x43FDD2C VA: 0x43FDD2C
	private static void UpdateInnerCenterPosScale(SafeZone currentSafeZone, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FDEFC Offset: 0x43FDEFC VA: 0x43FDEFC
	private static void DrawInnerBorder(UITexture circle, SafeZone currentSafeZone, UIMapUtil.EMapType mapType, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FE450 Offset: 0x43FE450 VA: 0x43FE450
	private static void DrawOuterBorder(UITexture circle, SafeZone currentSafeZone, Vector4 color, UIMapUtil.EMapType mapType, bool forceRefresh, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FE99C Offset: 0x43FE99C VA: 0x43FE99C
	internal static void UpdateSafeZone(SafeZone currentSafeZone, UITexture map, bool isGameSafeZoneIgnoreFirstOne, UIMapUtil.EMapType mapType, bool forceRefresh, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x43FF320 Offset: 0x43FF320 VA: 0x43FF320
	internal static void UpdateGuideToSaveZone(SafeZone currentSafeZone, UISprite guideToSaveZone, Vector3 playerPos, bool forceDeactive, UIMapUtil.EMapType mapType, UIMapUtil.MapOffsetContext ctx, UITexture safeZoneShaderSource) { }

	// RVA: 0x43FFAEC Offset: 0x43FFAEC VA: 0x43FFAEC
	public static void UpdateBombArea(IJGOJPBHHCC bombManager, GameObject bombParent, GameObject bombInstance, List<GameObject> bombAreas, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4400124 Offset: 0x4400124 VA: 0x4400124
	public static void UpdateTeammatePosition(TeammateGameObject teamGo, Vector3 pos, float angle, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4400360 Offset: 0x4400360 VA: 0x4400360
	public static void UpdateEnemyPosition(GameObject enemyGo, Vector3 pos, float angle, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4400504 Offset: 0x4400504 VA: 0x4400504
	public static void UpdateBombPosition(GameObject bomb, Vector3 pos, float angle, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x44006A0 Offset: 0x44006A0 VA: 0x44006A0
	internal static void UpdateSpecifiedSafeZone(SafeZone currentSafeZone, JMGPNDPMAHI.FBAHCJDFIFH data, UITexture circle, int showType, UIMapUtil.MapOffsetContext ctx, bool notify = true) { }

	// RVA: 0x4400B48 Offset: 0x4400B48 VA: 0x4400B48
	internal static void UpdateNextSafeZone(SafeZone currentSafeZone, DMOJOIJFLHG infoboxData, UITexture nextInnerCircle, UIMapUtil.EMapType mapType, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4400FE4 Offset: 0x4400FE4 VA: 0x4400FE4
	public static void UpdateUGCSafeZone(UITexture map, Vector3 outerC, float outerR, Vector3 innerC, float innerR, UIMapUtil.MapOffsetContext ctx) { }

	[IDTag(0)]
	// RVA: 0x4401434 Offset: 0x4401434 VA: 0x4401434
	private static void UpdateUGCEradicateZoneRadius(int index, float innerR, float outerR, UIMapUtil.MapOffsetContext ctx) { }

	[IDTag(1)]
	// RVA: 0x44016D4 Offset: 0x44016D4 VA: 0x44016D4
	public static void UpdateUGCEradicateZoneRadius(GNJPNHGOCHM zone, UIMapUtil.MapOffsetContext ctx) { }

	[IDTag(0)]
	// RVA: 0x4401818 Offset: 0x4401818 VA: 0x4401818
	internal static void UpdateUGCEradicateZonePos(Material material, GNJPNHGOCHM zone, UIMapUtil.MapOffsetContext ctx) { }

	[IDTag(1)]
	// RVA: 0x44019B4 Offset: 0x44019B4 VA: 0x44019B4
	public static void UpdateUGCEradicateZonePos(UITexture map, GNJPNHGOCHM zone, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4401B7C Offset: 0x4401B7C VA: 0x4401B7C
	internal static void ShowSafeZoneChooseMask(UITexture circle, JMGPNDPMAHI.FBAHCJDFIFH data, Vector4 maskColor, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4401D58 Offset: 0x4401D58 VA: 0x4401D58
	public static void SetupAirLine(UISprite airline_start, UISprite airline_end, UISprite airline, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4402314 Offset: 0x4402314 VA: 0x4402314
	internal static void SetCSGameZone(SafeZone currentSafeZone, GameObject zoneTemplate, Transform tr, List<UIHudCSGameZoneView> CSGameZone, UIMapUtil.MapOffsetContext ctx) { }

	[IDTag(0)]
	// RVA: 0x44028AC Offset: 0x44028AC VA: 0x44028AC
	internal static void SetBombZone(SafeZone currentSafeZone, Dictionary<uint, UIHudBombZoneView> zones, bool isMiniMap, UIMapUtil.MapOffsetContext ctx) { }

	[IDTag(1)]
	// RVA: 0x4402C08 Offset: 0x4402C08 VA: 0x4402C08
	internal static void SetBombZone(Vector3 zonecenter, uint zoneIndex, UIHudBombZoneView zoneView, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4402E74 Offset: 0x4402E74 VA: 0x4402E74
	public static void UpdateZeppelinPosition(GameObject zeppelin, Vector3 pos, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4402F80 Offset: 0x4402F80 VA: 0x4402F80
	public static void UpdateSafeZoneCircleShow(Material material, bool show, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x440318C Offset: 0x440318C VA: 0x440318C
	public static void UpdateSafeZoneForReplay(UITexture map, Vector3 outerCenter, float outerRadius, Vector3 innerCenter, float innerRadius, UIMapUtil.EMapType mapType, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x4403600 Offset: 0x4403600 VA: 0x4403600
	public void .ctor() { }

	// RVA: 0x4403608 Offset: 0x4403608 VA: 0x4403608
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DrawCacheInfo // TypeDefIndex: 24480
{

	// Fields
	private bool m_UseOwnShaderDrawCache; // 0x10
	public Vector3 InnerCenter; // 0x14
	public float InnerWidth; // 0x20
	public float InnerLength; // 0x24
	public Vector3 InnerForward; // 0x28
	public float InnerRadius; // 0x34
	public Vector3 OuterCenter; // 0x38
	public float OuterWidth; // 0x44
	public float OuterLength; // 0x48
	public Vector3 OuterForward; // 0x4C
	public Vector4 OuterColor; // 0x58
	public float OuterRadius; // 0x68
	private Vector4 m_CachedShaderOuterInnerCenter; // 0x6C
	private Vector4 m_CachedShaderRadii; // 0x7C
	private Vector4 m_CachedShaderLineWidth; // 0x8C

	// Methods

	// RVA: 0x43F6FE8 Offset: 0x43F6FE8 VA: 0x43F6FE8
	public void .ctor() { }

	// RVA: 0x43FB894 Offset: 0x43FB894 VA: 0x43FB894
	public Vector4 GetCachedShaderOuterInnerCenter() { }

	// RVA: 0x43F74F0 Offset: 0x43F74F0 VA: 0x43F74F0
	public void SetCachedShaderOuterInnerCenter(Vector4 v) { }

	// RVA: 0x43FBCE0 Offset: 0x43FBCE0 VA: 0x43FBCE0
	public Vector4 GetCachedShaderRadii() { }

	// RVA: 0x43F75F4 Offset: 0x43F75F4 VA: 0x43F75F4
	public void SetCachedShaderRadii(Vector4 v) { }

	// RVA: 0x43FBDA4 Offset: 0x43FBDA4 VA: 0x43FBDA4
	public Vector4 GetCachedShaderLineWidth() { }

	// RVA: 0x43F76F8 Offset: 0x43F76F8 VA: 0x43F76F8
	public void SetCachedShaderLineWidth(Vector4 v) { }

	// RVA: 0x43F71DC Offset: 0x43F71DC VA: 0x43F71DC
	public void Reset() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EMapType // TypeDefIndex: 24481
{

	// Fields
	public int value__; // 0x0
	public const UIMapUtil.EMapType Minimap = 0;
	public const UIMapUtil.EMapType Bigmap = 1;
	public const UIMapUtil.EMapType Sidemap = 2;
	public const UIMapUtil.EMapType ExtraMiniMap = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESafezoneType // TypeDefIndex: 24482
{

	// Fields
	public int value__; // 0x0
	public const UIMapUtil.ESafezoneType Outer = 0;
	public const UIMapUtil.ESafezoneType Inner = 1;
	public const UIMapUtil.ESafezoneType Next = 2;
	public const UIMapUtil.ESafezoneType InnerDotted = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MapOffsetContext // TypeDefIndex: 24483
{

	// Fields
	private Vector4 m_Offset; // 0x10
	private readonly bool m_MapOffsetUsingNew; // 0x20

	// Properties
	public Vector4 Offset { get; }
	public float MinOffsetX { get; }
	public float MaxOffsetX { get; }
	public float MinOffsetZ { get; }
	public float MaxOffsetZ { get; }
	public float ZoneDiameter { get; }
	public float OffsetScaleRatioX { get; }
	public Vector3 Center { get; }

	// Methods

	// RVA: 0x43FB568 Offset: 0x43FB568 VA: 0x43FB568
	public Vector4 get_Offset() { }

	// RVA: 0x43FAEE4 Offset: 0x43FAEE4 VA: 0x43FAEE4
	public float get_MinOffsetX() { }

	// RVA: 0x43FAE34 Offset: 0x43FAE34 VA: 0x43FAE34
	public float get_MaxOffsetX() { }

	// RVA: 0x43FB044 Offset: 0x43FB044 VA: 0x43FB044
	public float get_MinOffsetZ() { }

	// RVA: 0x43FAF94 Offset: 0x43FAF94 VA: 0x43FAF94
	public float get_MaxOffsetZ() { }

	// RVA: 0x43FBC68 Offset: 0x43FBC68 VA: 0x43FBC68
	public float get_ZoneDiameter() { }

	// RVA: 0x43FB0F4 Offset: 0x43FB0F4 VA: 0x43FB0F4
	public float get_OffsetScaleRatioX() { }

	// RVA: 0x43FAD7C Offset: 0x43FAD7C VA: 0x43FAD7C
	public Vector3 get_Center() { }

	// RVA: 0x44045A4 Offset: 0x44045A4 VA: 0x44045A4
	public void .ctor(Vector4 offset) { }

	// RVA: 0x43F697C Offset: 0x43F697C VA: 0x43F697C
	public void UpdateOffset(Vector4 offset) { }

	// RVA: 0x4404648 Offset: 0x4404648 VA: 0x4404648
	public static UIMapUtil.MapOffsetContext CreateFromMapID(uint serverMapID) { }

	// RVA: 0x43F66CC Offset: 0x43F66CC VA: 0x43F66CC
	public static UIMapUtil.MapOffsetContext CreateFromCurrent() { }

	// RVA: 0x4404834 Offset: 0x4404834 VA: 0x4404834
	public bool IsPositionValidInBlueTearsMap(Vector3 pos) { }
}
