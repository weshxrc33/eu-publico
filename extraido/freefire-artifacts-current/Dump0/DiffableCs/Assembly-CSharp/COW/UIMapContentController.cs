// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMapContentController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18060
{

	// Fields
	public const uint VISIBILITY_STATE_FloatingLand = 268435456;
	private UIMapContentView m_View; // 0xB0
	private readonly Dictionary<uint, UIMapContentController.TimelinePromptTarget> m_TimelinePromptEffects; // 0xB8
	private Player m_Player; // 0xC0
	private Vector3 m_Center; // 0xC8
	protected UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xD8
	public static float SIZE_MAP_PIXEL_X; // 0x0
	public static int UPDATE_INTERVAL_FRAME_COUNT; // 0x4
	public static float SIZE_MAP_PIXEL_Y; // 0x8
	public float ZONE_DIAMETER; // 0xE0
	public float ZONE_DIAMETER_MAP; // 0xE4
	private float SIZE_MAP_X; // 0xE8
	private float SIZE_MAP_Z; // 0xEC
	private float OFFSET_SCALE_RATIO_X; // 0xF0
	private float m_rotz; // 0xF4
	private float m_peoplerotz; // 0xF8
	private const float BIG_MAP_MARK_SCALE = 0.75;
	private const int DarkCircleHeight = 120;
	private const int DarkCircleWidth = 120;
	private GameObject m_LocalMapMark; // 0x100
	private UIHudPlayerMarkController m_LocalMapMarkController; // 0x108
	private UIBigMapObEventController m_ObEventController; // 0x110
	private float MOVE_SENSITIVITY; // 0x118
	private Dictionary<HMGPJFPFGNN, float> m_TeammateMapMarkScale; // 0x120
	private List<UIArcGeneratorLineController> m_AIrcGeneratorLineCtrls; // 0x128
	private const float m_MiniMapTeammateMarkIconScale = 0.55;
	private Dictionary<int, UIHudPlayerMarkIcon> m_MiniMapTeammateMarkIcons; // 0x130
	private Dictionary<HMGPJFPFGNN, UIHudPlayerMarkController> m_TeammateMapMarkDict; // 0x138
	private Dictionary<HMGPJFPFGNN, TeammateGameObject> m_TeammatesMap; // 0x140
	private Queue<TeammateGameObject> m_TeammateObjectPool; // 0x148
	private List<HMGPJFPFGNN> m_TeammateRecycleBuffer; // 0x150
	private Dictionary<HMGPJFPFGNN, uint> m_DeadHideDelayCallMap; // 0x158
	private bool m_HasDeadGhostTeammateIcon; // 0x160
	private Dictionary<HMGPJFPFGNN, UIHudRoomOBPlayerMapIconController> m_RoomOBPlayerMapIcons; // 0x168
	private List<HMGPJFPFGNN> m_RoomOBPlayerMapIconRemoveBuffer; // 0x170
	private Dictionary<uint, uint> m_TeamRallyDelayCallMap; // 0x178
	private readonly List<UIManagedMapContentIconController> m_ManagedMapContentIcons; // 0x180
	private readonly List<int> m_TmpMarkedForDeletedMapContentIcons; // 0x188
	private readonly Dictionary<uint, UIManagedLevelObjectMapIconController> m_ManagedLevelObjectMapIcons; // 0x190
	private readonly Dictionary<uint, HMGPJFPFGNN> m_ReviveBoxMapIconPlayers; // 0x198
	private readonly Dictionary<HMGPJFPFGNN, int> m_ReviveBoxMapIconPlayerCounts; // 0x1A0
	private Dictionary<HMGPJFPFGNN, List<UIHudRoutePlanningMapMarkerController>> m_RoutePlanningMarkers; // 0x1A8
	private Dictionary<uint, ScanByTypeResultData> m_ScanByTypeResults; // 0x1B0
	private Dictionary<HMGPJFPFGNN, MapUIDeadBox> m_DeadBoxMap; // 0x1B8
	private Dictionary<uint, GameObject> m_CampFireDict; // 0x1C0
	private Dictionary<uint, GameObject> m_CarePackageDict; // 0x1C8
	private Dictionary<uint, GameObject> m_WereWolvesTaskDict; // 0x1D0
	private Dictionary<uint, GameObject> m_WereWolvesEmergencyTaskDict; // 0x1D8
	private Dictionary<HMGPJFPFGNN, GameObject> m_ZombieDict; // 0x1E0
	private Dictionary<HMGPJFPFGNN, GameObject> m_ZombieBossDict; // 0x1E8
	private Dictionary<uint, GameObject> m_PumpkinDict; // 0x1F0
	private Dictionary<HMGPJFPFGNN, PlayerPumpkinInfo> m_PumpkinHighScoreDict; // 0x1F8
	private EBigMapType m_BigMapType; // 0x200
	private Dictionary<uint, GameObject> m_HotzoneObjects; // 0x208
	private List<UIHudBloodmoon_GP_MapIconController> m_BloodmoonGPMapCache; // 0x210
	private Dictionary<uint, UIRevivePointMapIconController> m_RevivePointIcons; // 0x218
	private Dictionary<uint, GameObject> m_ReviveChestIcons; // 0x220
	private Dictionary<uint, BTFishMapIcon> m_BTFishingPoolIcons; // 0x228
	private Dictionary<uint, GameObject> m_BTTeleportIcons; // 0x230
	private uint m_BTIslandEntryID; // 0x238
	private GameObject m_BTIslandEntry; // 0x240
	private List<Vector3> m_ShopPoslist; // 0x248
	private readonly HashSet<HMGPJFPFGNN> m_ShopFadeTeammateIDs; // 0x250
	private List<UIShopPointMapIconController> m_ShopPointIcons; // 0x258
	private Dictionary<uint, UIShopPointMapIconController> m_ShopPointIconByShopID; // 0x260
	private bool m_HasPlayedPOIMissionMapIconVfx; // 0x268
	private List<uint> m_POIMissionMapIconVfxIDs; // 0x270
	private List<UIStropPointMapIconController> m_StropPointIcons; // 0x278
	private Vector3 m_HGEndPointPos; // 0x280
	private GameObject m_HGEndPoint; // 0x290
	private List<UIHudCSGameZoneView> CSGameZone; // 0x298
	private Dictionary<uint, UIHudEnergyDeviceMapItemController> m_EnergyDeviceIcons; // 0x2A0
	private Dictionary<uint, UIHudWL26_GPOccupyAirdropMapIconController> m_WL26_GPOccupyAirdropIcons; // 0x2A8
	private Dictionary<uint, UILockAirDropIconController> m_LockAirDropIcons; // 0x2B0
	private Dictionary<uint, UIMeteorAirdropIconController> m_MeteorAirDropIcons; // 0x2B8
	private HashSet<uint> m_RecycledMeteorAirDropIconIDs; // 0x2C0
	private Dictionary<uint, UIMapContenBigItemIconController> m_BigItemIcons; // 0x2C8
	private List<UIHud2NBGPMapContentBloodMoonIconController> m_2NBGPBloodMoonIcons; // 0x2D0
	private Dictionary<uint, UIHud2NBGPMapContentBloodMoonAirdropIconController> m_2NBGPBloodMoonAirdropIcons; // 0x2D8
	private Dictionary<uint, UIMapContentHiraishinIconController> m_HiraishinIcons; // 0x2E0
	private Dictionary<uint, UIHudTreasuryMapItemController> m_TreasuryPointIcons; // 0x2E8
	private Dictionary<uint, UIHudSFRoleplayNotebookMapItemController> m_NotebookPointIcons; // 0x2F0
	private Dictionary<ulong, UIHudMapThrowerMapIconView> m_MapThrowerIcons; // 0x2F8
	private Dictionary<uint, UIhudTreasureHuntMapIconView> m_TreasureHuntUnderTreasuryIcons; // 0x300
	private Dictionary<uint, UIhudTreasureHuntMapIconView> m_TreasureHuntNormalTreasureIcons; // 0x308
	private Dictionary<uint, UIHudInteractionPlatformMapItemView> m_InteractionPlatformIcons; // 0x310
	private UIHudMapThrowerSelectWndController m_MapThrowerSelectWndCtrl; // 0x318
	private UIHudMapAstrolGateWndController m_MapAstrolGateSelectWndCtrl; // 0x320
	private Dictionary<uint, UIMapAstrolGateIconController> m_AstrolGateIcons; // 0x328
	private UIHudMapCatapultLaunchLineView m_MapCatapultLaunchLineObj; // 0x330
	private Vector3 m_CatapultHitPosition; // 0x338
	private Queue<UIHudMapThrowerMapIconView> m_MapThrowerQueue; // 0x348
	private Dictionary<uint, UIHudCyberMushroomScanItemController> m_CyberMushroomScans; // 0x350
	private Queue<UIHudItemGeneratorController> m_ItemGeneratorCache; // 0x358
	private Dictionary<uint, UIHudItemGeneratorController> m_ItemGenerators; // 0x360
	private readonly List<uint> m_InvalidItemGeneratorIds; // 0x368
	private Dictionary<uint, GameObject> m_TreasureMarks; // 0x370
	private Dictionary<uint, GameObject> m_TreasuryMarks; // 0x378
	private Dictionary<uint, GameObject> m_WishingTreeMarks; // 0x380
	private Dictionary<uint, GameObject> m_OniZoneMarks; // 0x388
	private Dictionary<uint, GameObject> m_OniBossMarks; // 0x390
	private Dictionary<uint, UIHudGeneralConstructionMapItemController> m_GeneralConstructionMarks; // 0x398
	private GameObject m_OniBirdMark; // 0x3A0
	private Dictionary<uint, GameObject> m_EnergyStoneBoxObjects; // 0x3A8
	private Dictionary<uint, UIMapBossZoneView> m_BossZoneObjects; // 0x3B0
	private Dictionary<uint, UISprite> m_InstrumentIcons; // 0x3B8
	private Dictionary<string, GameObject> m_ActiveSupplyBoxTriggerObjects; // 0x3C0
	private List<GameObject> m_SupplyBoxTriggerObjectsPool; // 0x3C8
	private List<GameObject> m_BuffHintMarks; // 0x3D0
	private List<GameObject> m_FateRandomZones; // 0x3D8
	private Dictionary<uint, GameObject> m_RmdSnackBars; // 0x3E0
	private Dictionary<uint, UIHudBombZoneView> m_BombZones; // 0x3E8
	private Dictionary<uint, UIHudReviveMissionMarkController> m_ReviveMissionMarks; // 0x3F0
	private UIHudAdminAbuseGamePlayKillEventMapWantedIconController m_KillEventTargetMark; // 0x3F8
	private uint m_KillEventTargetPlayerID; // 0x400
	private VisualInstanceHolder m_AdminAbuseWantedVfxHolder; // 0x408
	private Dictionary<uint, UIHudMetropolisMapAreaIconController> m_MetropolisAreaIcons; // 0x410
	private Dictionary<uint, UIHudTokenMachineMapMark> m_TokenMachineIcons; // 0x418
	private GameObject m_WL26_GPPOIIcon; // 0x420
	private Dictionary<uint, VisualInstanceHolder> m_IIVCursedEnergyIcons; // 0x428
	private Dictionary<uint, VisualInstanceHolder> m_BRWaggorPickupIcons; // 0x430
	private Dictionary<uint, VisualInstanceHolder> m_CatapultIcons; // 0x438
	private Dictionary<uint, UIHudShibuya_GP_DoorIconController> m_IIVTeleportDoorIcons; // 0x440
	private Dictionary<uint, UIHudSeafoodCookieShopMapMark> m_SeafoodCookieShopIcons; // 0x448
	private Dictionary<uint, UIHudSeafoodLittleGirlMapMark> m_SeafoodLittleGirlIcons; // 0x450
	private Dictionary<uint, UIHudSeafoodGlassBridgeMapMark> m_SeafoodGlassBridgeIcons; // 0x458
	private Dictionary<uint, UIHudInfiniteCakeMapMark> m_InfiniteCakeIcons; // 0x460
	private Dictionary<uint, UIHudPOIMissionMapIconController> m_POIMissions; // 0x468
	private UIHudMapKingClownController m_KingClownController; // 0x470
	private uint m_ShowKingDelayCallID; // 0x478
	private uint m_KingClownTicket; // 0x47C
	private HMGPJFPFGNN m_KingClownPlayerId; // 0x480
	private float m_KingClownTime; // 0x498
	private Vector3 m_KingClownPos; // 0x49C
	private Dictionary<uint, UIMapContentController.EnermyPointObject> m_CSPickupBuffDetectEnemies; // 0x4A8
	private Queue<GameObject> m_CSPickupBuffDetectPointCache; // 0x4B0
	private uint m_DefaultGeekSpiderId; // 0x4B8
	private List<uint> m_GeekSpiderIconGoKeys; // 0x4C0
	private Dictionary<uint, GameObject> m_GeekSpiderIconGos; // 0x4C8
	private Dictionary<uint, LevelAutoPathBomb> m_GeekSpiderIconData; // 0x4D0
	private Dictionary<uint, UIHudMapBuffECAExposurePosController> m_BuffECAExposurePosDict; // 0x4D8
	private Queue<UIHudMapBuffECAExposurePosController> m_BuffECAExposurePosCache; // 0x4E0
	private Stack<GameObject> m_GeekSpiderIconGoPool; // 0x4E8
	private Dictionary<uint, UIHudLockBountyVehicleMapItem> m_LockBountyVehicleIcons; // 0x4F0
	private List<GameObject> m_BountyBoxIcons; // 0x4F8
	private Dictionary<uint, UIHudIceSculptureMapItemController> m_IceSculptureMarks; // 0x500
	private Dictionary<uint, UIPetSkillBigMapRangeController> m_PetSkillRangeDict; // 0x508
	private Dictionary<uint, List<UIHotPursuitBigMapRangeController>> m_HotPursuitScanDict; // 0x510
	private Queue<UIHotPursuitBigMapRangeController> m_HotPursuitScanCache; // 0x518
	private List<GameObject> m_CabinMapObj; // 0x520
	private List<GameObject> m_WeRunRetreatPointIcons; // 0x528
	private List<UISprite> m_WeRunRetreatPointSprites; // 0x530
	private List<Vector3> m_WeRunRetreatPointIconsRealPos; // 0x538
	private Dictionary<uint, GameObject> m_HippoCrisisBoxIcons; // 0x540
	private Dictionary<uint, List<uint>> m_HippoCrisisBoxDrops; // 0x548
	private Dictionary<uint, UIHudMissionMachineMapInfoController> m_MissionMachineInfos; // 0x550
	private UIHudHypercrateMapInfoController m_HypercrateInfo; // 0x558
	private UIHUDSFRoleplayMapGhostCircleController m_GhostCircleController; // 0x560
	private Dictionary<HMGPJFPFGNN, GameObject> m_SummonerActionIcons; // 0x568
	private Dictionary<HMGPJFPFGNN, GameObject> m_SummonerActionArrowIcons; // 0x570
	private Dictionary<HMGPJFPFGNN, Vector3> m_SummonerActionIconsRealPos; // 0x578
	private Queue<GameObject> m_SummonerActionIconsCache; // 0x580
	private MapContentWinterlandIconController m_WinterlandIcon; // 0x588
	private MapContentWinterlandMoveLineController m_WinterlandMoveLine; // 0x590
	private UIHudPickupProbeMapIconController m_PickupProbePlacementPreviewIcon; // 0x598
	private readonly List<uint> m_PickupProbePlaceUIFXIDs; // 0x5A0
	private Dictionary<uint, GameObject> m_RevivePointBuffShopIcons; // 0x5A8
	private Dictionary<uint, uint> m_RevivePointBuffShopIconIDToTickets; // 0x5B0
	private Dictionary<uint, Vector3> m_RevivePointIDToPos; // 0x5B8
	private UIHudBombZoneView m_ControllZone; // 0x5C0
	private bool m_ShowUGCFactionUI; // 0x5C8
	private Color BOMB_ZONE_NO_BOMB; // 0x5CC
	private Color BOMB_ZONE_HAS_BOMB; // 0x5DC
	private Vector3 m_ZeppelinCurPos; // 0x5EC
	private Vector3 m_ZeppelinNextPos; // 0x5F8
	private bool m_UpdateZeppeline; // 0x604
	private UIMapContentController.DeliveryEnermyPointObject m_DeliverySkillMarkEnemyPoint; // 0x608
	private Dictionary<HMGPJFPFGNN, UIMapContentController.EnermyPointObject> m_SlowDownMarkEnemyPointDict; // 0x610
	private Dictionary<HMGPJFPFGNN, UIMapContentController.FateRandomRevivePositionObject> m_FateRandomRevivePositionDict; // 0x618
	private Queue<GameObject> m_AirDropCache; // 0x620
	private Dictionary<uint, GameObject> m_AirDropDict; // 0x628
	private Queue<GameObject> m_AirDropVariantCache; // 0x630
	private Dictionary<uint, bool> m_AirDropVariantStates; // 0x638
	private Queue<GameObject> m_AirDropSignalFlareCache; // 0x640
	private Dictionary<uint, GameObject> m_AirDropSignalFlareDict; // 0x648
	private Queue<GameObject> m_CampFireCache; // 0x650
	private Queue<GameObject> m_CarePackageCache; // 0x658
	private bool m_HasClearLockAirDropIcon; // 0x660
	private Queue<GameObject> m_WereWolvesTaskCache; // 0x668
	private Queue<GameObject> m_WereWolvesEmergencyTaskCache; // 0x670
	private List<GameObject> m_BombCache; // 0x678
	private List<UIHudMapBomberMakerRangeController> m_BomberMakerCache; // 0x680
	private List<UIHudMapBomberMakerRange_NBREController> m_SplitBomberMakerCache; // 0x688
	private List<UIHudCarni25MusicBombMapRangeController> m_Carni25MusicBombCache; // 0x690
	private List<UIHudThunderStormBombMapRangeController> m_ThunderStormBombCache; // 0x698
	private Queue<GameObject> m_ZombieCache; // 0x6A0
	private Queue<GameObject> m_ZombieBossCache; // 0x6A8
	private Queue<GameObject> m_EnermyPointCache; // 0x6B0
	private Queue<GameObject> m_PumpkinCache; // 0x6B8
	private Queue<GameObject> m_SlowDownPointCache; // 0x6C0
	private Queue<UIMapContentController.FateRandomRevivePositionObject> m_FateRandomRevivePositionCache; // 0x6C8
	private Queue<PlayerPumpkinInfo> m_PumpkinHighScoreCache; // 0x6D0
	private List<GameObject> m_ToxicCache; // 0x6D8
	private bool m_ToxicZoneDirty; // 0x6E0
	private Dictionary<HMGPJFPFGNN, MaxHypePlayerHint> m_RevengeMarkMap; // 0x6E8
	private Queue<GameObject> m_RevengeMarkCache; // 0x6F0
	private Dictionary<HMGPJFPFGNN, MaxHypePlayerHint> m_MaxHypePlayerDic; // 0x6F8
	private Queue<GameObject> m_MaxHypePlayerCache; // 0x700
	private Queue<GameObject> m_GeneratedItemCache; // 0x708
	private Dictionary<uint, GeneratedItemHint> m_GeneratedItemDic; // 0x710
	private Dictionary<int, List<TeleportDoorHintInfo>> m_TeleportDoors; // 0x718
	private readonly Dictionary<uint, RiftPassageMapIcon> m_RiftMapIcons; // 0x720
	private readonly List<uint> m_RiftMapRemoved; // 0x728
	private readonly HashSet<uint> m_RiftVisiblePairs; // 0x730
	private readonly Dictionary<uint, HMGPJFPFGNN> m_RiftMapMarkOwners; // 0x738
	private readonly Dictionary<int, UIHudPlayerMarkController> m_RiftBigMapMarks; // 0x740
	private readonly Dictionary<int, UIHudPlayerMarkIcon> m_RiftMiniMapMarks; // 0x748
	private readonly List<UIHudSpeedRunwayMapIconController> m_SpeedRunwayMapIcons; // 0x750
	private List<GameObject> m_TrainingAroundEnermyPoints; // 0x758
	private List<UISprite> m_TeammateSprites; // 0x760
	private Vector3 m_InnerCenterPos; // 0x768
	private Vector3 m_InnerZoneScale; // 0x774
	private Queue m_QueueDeadTeammates; // 0x780
	private List<UavMapObject> m_UAVObjects; // 0x788
	private UIUAVMapObjectView m_PreInstantiatedUAVObjectView; // 0x790
	private List<CSRoundDragonMapObject> m_CSRoundDragonObjects; // 0x798
	private MiniMapPermanentScan m_PermanentScan; // 0x7A0
	private BountyScannerMapObject m_BountyScanner; // 0x7A8
	private DetectorMapObject m_Detector; // 0x7B0
	private SearchMapObject m_SearchMapObject; // 0x7B8
	private float m_BigMapSliderValue; // 0x7C0
	public float m_MapContainerScale; // 0x7C4
	public float m_MapPanelScale; // 0x7C8
	private Vector3 m_MapIconScale; // 0x7CC
	private Vector3 m_MapIconScaleOfPlayerArrow; // 0x7D8
	private Vector3 m_MapIconScaleOfTeammateArrow; // 0x7E4
	private Quaternion m_MapIconRotation; // 0x7F0
	private Vector3 m_SafeZoneChooseRegionCenter; // 0x800
	private const float mc_fBigMapPlayerArrowExScale = 1.4;
	private const float mc_fBigMapTeamArrowExScale = 1.3;
	[Obsolete("Don't use this field to cal icon scale, see SetMapIconScale(Vector3, bool)")]
	private float m_CurrentScaleRatio; // 0x80C
	private Vector3 m_BigmapScaleMin; // 0x810
	public UIMapUtil.EMapType MapType; // 0x81C
	private float m_ClipHeight; // 0x820
	private float m_ClipWidth; // 0x824
	private Dictionary<GameObject, bool[]> m_ObjectGroupSetting; // 0x828
	private SafeZone m_CurrentSafeZone; // 0x830
	private bool m_CurrentSafeZoneRect; // 0x838
	private bool m_BombPositionInited; // 0x839
	private List<UISprite> m_ReaperPlayerFlag; // 0x840
	private List<float> m_quadrantLength; // 0x848
	private List<Vector3> m_quadrantPoint; // 0x850
	private List<GameMissionPlayerRangeObject> m_PlayerRangeObjects; // 0x858
	private Dictionary<HMGPJFPFGNN, GameObject> m_BanHighZoneEnemiesMap; // 0x860
	private Queue<GameObject> m_BanHighZoneCache; // 0x868
	private List<GameObject> m_DetectiveMarkPoints; // 0x870
	private Dictionary<uint, GameObject> m_MarkPointsByCyberMushroom; // 0x878
	private Dictionary<uint, float> m_MarkPointsByCyberMushroomDisappearTime; // 0x880
	private Dictionary<uint, GameObject> m_DetectiveMarkPointsByTBD; // 0x888
	private Dictionary<uint, float> m_DetectiveMarkPointsDisappearTime; // 0x890
	private Dictionary<uint, GameObject> m_DetectiveEffectByTBD; // 0x898
	private Dictionary<uint, float> m_DetectiveEffectDisappearTime; // 0x8A0
	private List<GameObject> m_PointObjPool; // 0x8A8
	private List<GameObject> m_DetectiveEffectObjPool; // 0x8B0
	private List<GameObject> m_MorseEffectObjPool; // 0x8B8
	private GameObject m_SpecifiedTargetScanEffect; // 0x8C0
	private uint m_SpecifiedTargetScanEffectPlayerID; // 0x8C8
	private UITexture m_SafeZoneTargetBg; // 0x8D0
	private bool m_UGCSafeZoneDirty; // 0x8D8
	private Material m_LastKnownSafeZoneDynMat; // 0x8E0
	private bool m_IsReplayMode; // 0x8E8
	private Material m_SafeZoneMat; // 0x8F0
	private List<uint> m_TmpList; // 0x8F8
	private UIHudMapContentAreaNamesView m_AreaNamesView; // 0x900
	private ResourceID m_AreaNameResID; // 0x908
	private bool m_BRMinimapAreaNamesHidden; // 0x90C
	private UITexture m_SafeZoneMask; // 0x910
	private UIHudLandCollapseMapItemController m_LandCollapseMapItemController; // 0x918
	private IJGOJPBHHCC m_BombManager; // 0x920
	private bool m_HasPlayerRangeObjects; // 0x928
	private bool m_HasDeathMatchKillerKing; // 0x929
	private bool m_ShowGuideToSafeZone; // 0x92A
	private bool m_IsGameSafeZoneIgnoreFirstOne; // 0x92B
	private EAirWallMapEnum m_AirWallMapIndex; // 0x92C
	private GameObject airWallMapGo; // 0x930
	private UIMiniMapAirWall m_AirWallMap; // 0x938
	private Dictionary<uint, UIMapObjectRadarView> radarViews; // 0x940
	private Dictionary<uint, UIMapObjectMapScanView> mapScanViews; // 0x948
	private uint m_MapId; // 0x950
	private bool m_ShowNewTag; // 0x954
	private UIMapSpeicalSafeZoneInfoView m_SpeicalSafeZoneInfoView; // 0x958
	private bool m_IsRankShowJumpSuggest; // 0x960
	private Color m_SuggestJumpNormalColor; // 0x964
	private Color m_SuggestJumpOverRatioColor; // 0x974
	private bool m_IsOverSuggestJumpRatio; // 0x984
	private bool m_IsReachSuggestJumpRatio; // 0x985
	private const float UNREACHABLE_SUGGEST_JUMP_THRESLINE_SCALE = 0.5;
	private Vector3 m_SuggestJumpThreslineDefaultScale; // 0x988
	private bool m_PendingRefreshJumpSuggestOnAirTransportReady; // 0x994
	private bool m_HasLocalMapMarkRealPos; // 0x995
	private Vector3 m_LocalMapMarkRealPos; // 0x998
	private Dictionary<HMGPJFPFGNN, Vector3> m_TeamMapMarkRealPos; // 0x9A8
	private Action m_MapOffsetUpdateCallback; // 0x9B0
	private uint m_AsyncLoadTicket; // 0x9B8
	private Dictionary<string, UISprite> m_WorkShopItemIconMap; // 0x9C0
	private Queue<UISprite> m_WorkShopItemIconCache; // 0x9C8
	private Vector4 m_CacheLastSafeZonePos; // 0x9D0
	private Vector2 m_CacheLastSafeZoneRadius; // 0x9E0
	private UISprite m_CheckPointIcon; // 0x9E8
	private bool m_SafeZoneMoveVFXInit; // 0x9F0
	private Vector3 m_ReplayAirLineStartMapPos; // 0x9F4
	private Vector3 m_ReplayAirLineEndMapPos; // 0xA00
	private Vector3 m_ReplayAirLineRot; // 0xA0C
	private UIMapContentController.JumpSuggestViewMode m_JumpSuggestViewMode; // 0xA18
	private VisualInstanceHolder m_EnergyDeviceSafeZoneUIFXHolder; // 0xA20
	private bool m_EnergyDeviceSafeZoneUIFXIsPreview; // 0xA28
	private bool m_EnergyDeviceSafeZoneValid; // 0xA29
	private JMGPNDPMAHI.FBAHCJDFIFH m_EnergyDevicePreviewSafeZoneData; // 0xA30
	private bool m_bIsUpdateAircraft; // 0xA38
	private bool m_NeedInitAircraft; // 0xA39
	private VisualInstanceHolder m_AircraftTrailUIFXHolder; // 0xA40
	private Vector3 m_airlineOffset; // 0xA48
	private float m_airlineResidueOriWidth; // 0xA54
	private int m_nMaintex_ST_PropID; // 0xA58
	private UIMapAirLineCurveController m_UIAirLineCurve; // 0xA60
	private bool m_bIsInitAirLineAlphaByUserState; // 0xA68
	private Dictionary<HMGPJFPFGNN, Vector3> playerPos; // 0xA70
	private Dictionary<HMGPJFPFGNN, float> playerAngle; // 0xA78
	private const string DefaultPlayerArrowName = "UI_minimap_icon_outset";
	private const string JSGhostPlayerArrowName = "FF_ingame_hud_JS_GP_icon_Ghost_MinimapSign";
	private bool m_LastPlayerArrowDeadJSGhost; // 0xA80
	private Vector2 DefaultPlayerArrowSize; // 0xA84
	private UIHudMapPlayerArrowScoutDrivingView m_LocalPlayerScoutDriving; // 0xA90
	private bool m_IsPlayerArrowScoutDriving; // 0xA98
	private Dictionary<HMGPJFPFGNN, UIHudMapScoutView> m_3PScouts; // 0xAA0
	private List<HMGPJFPFGNN> m_3PScoutCachedPlayerIDs2Remove; // 0xAA8
	private float m_UGC_MapMin_Scale; // 0xAB0
	private Vector3 m_UGC_MapCenter_Offset; // 0xAB4
	private float m_HippoCrisis_MapMinScale; // 0xAC0
	private Vector3 m_HippoCrisis_MapCenterOffset; // 0xAC4
	private const string BOSS_ZONE_ICON_SPRITE = "RandomAffix_Icon_PumpkinHead_Sml";
	private static readonly Color BOSS_ZONE_UNBORN_COLOR; // 0xC
	private static readonly Color BOSS_ZONE_BORN_COLOR; // 0x1C
	private uint m_AroundEnemyDelayCall; // 0xAD0
	private List<GameObject> m_goMarkRedPoint; // 0xAD8
	private ResourceID m_mocoMarkPointResID; // 0xAE0
	private int m_nUpdateMarkTick; // 0xAE4
	private VisualInstanceHolder m_MapThrowerUIFXHolder; // 0xAE8
	private VisualInstanceHolder m_MapThrowerPromptUIFXHolder; // 0xAF0
	private IEnumerator CreateItemGeneratorsCO; // 0xAF8
	private NBADOMJDMHP m_CyberMushroomScoutEvent; // 0xB00
	private uint m_CandyHotZoneDelayCallID; // 0xB08
	private Dictionary<uint, UIHUDTrainStationMapIconController> m_StationIconMap; // 0xB10
	private Dictionary<uint, uint> m_RevivePointIDToTickets; // 0xB18
	private Dictionary<uint, UIMapContentController.RevivePointIconState> m_RevivePointIDToState; // 0xB20
	private Dictionary<uint, Transform> m_csMarkPoints; // 0xB28
	private int m_csMarkRange; // 0xB30
	private List<GameObject> m_DebugSafeZoneList; // 0xB38
	private int m_DebugSafeZoneCount; // 0xB40
	private UILabel m_DebugSafeZoneCountLabel; // 0xB48
	private Dictionary<uint, MiniMapMaskData> m_dictIdToMiniMapMaskData; // 0xB50
	private static int SpecificMapBGResultion; // 0x2C
	[CompilerGenerated]
	private UIPanel <ParentPanel>k__BackingField; // 0xB58
	private Dictionary<uint, UIMapContentController.ScanLevelObjIcon> m_ScanLevelObjIconDic; // 0xB60
	private Queue<GameObject> m_LevelObjScanEffect; // 0xB68
	private uint m_TeamScanDelayCallID; // 0xB70
	private const float ORIGIN_DETECTIVE_EFFECT_SHOWTIME = 0.8;
	private Dictionary<int, GameObject> m_TrapIconMap; // 0xB78
	private GameObject m_FloatingLandMap; // 0xB80
	private Material m_SafeZoneTargetDefaultMaterial; // 0xB88
	private Dictionary<uint, UIMapContentController.ScanVehicleIcon> m_ScanVehicleIconDic; // 0xB90
	private Queue<GameObject> m_ScanVehicleIconPool; // 0xB98
	private uint hideVehicleScanRangeDelayCallID; // 0xBA0
	private float m_CachedMapRotZ; // 0xBA4
	private VisualInstanceHolder m_DarkCircleOpenVfx; // 0xBA8
	private VisualInstanceHolder m_WeakDarkCicleVFX; // 0xBB0
	private uint m_WeakVFXDelayCallTime; // 0xBB8
	private VisualInstanceHolder m_changeSafeZoneVfx; // 0xBC0
	private Dictionary<uint, UISensorBeaconMapScanController> m_SensorBeaconMapScanCtrls; // 0xBC8
	private List<uint> m_SensorBeaconsToRemoveCache; // 0xBD0
	private UIMapContentController.WLGP25_DebugIslandMoveLine m_WLGP25_DebugIslandMoveLine; // 0xBD8
	private bool m_HasExtraMap; // 0xBE0
	private bool m_IsBlueTearsMap; // 0xBE1
	private float m_RefreshLegendTime; // 0xBE4
	private List<string> m_MapLegendList; // 0xBE8
	private HashSet<string> m_ToggleHideIcons; // 0xBF0
	private const int AirVortexMapIconMaxCount = 3;
	private readonly Dictionary<uint, UIManagedLevelObjectMapIconController> m_AirVortexMapIcons; // 0xBF8
	private readonly List<uint> m_AirVortexMapIconRemoveList; // 0xC00
	private readonly uint[] m_NearestAirVortexIDs; // 0xC08
	private readonly float[] m_NearestAirVortexSqrDistances; // 0xC10
	private readonly Vector3[] m_NearestAirVortexPositions; // 0xC18
	private int m_LastAirVortexMapIconUpdateFrame; // 0xC20
	private List<GameObject> m_GoListCache; // 0xC28

	// Properties
	public float MapScale { get; }
	public bool ShowNewTag { get; }
	private ResourceID BossZoneAttackVfxResID { get; }
	public UIPanel ParentPanel { get; set; }

	// Methods

	// RVA: 0x254E184 Offset: 0x254E184 VA: 0x254E184
	private void UpdateShowWinterlandIcon() { }

	// RVA: 0x254E6D4 Offset: 0x254E6D4 VA: 0x254E6D4
	public UIHudMetropolisMapAreaIconController GetMetropolisAreaIcon(uint areaID) { }

	// RVA: 0x254E7BC Offset: 0x254E7BC VA: 0x254E7BC
	public void SelectMetropolisArea(uint areaID, bool selected) { }

	// RVA: 0x254EA10 Offset: 0x254EA10 VA: 0x254EA10
	public void TrackMetropolisArea(uint areaID) { }

	// RVA: 0x254EC50 Offset: 0x254EC50 VA: 0x254EC50
	public void HideMetropolisMarking() { }

	// RVA: 0x254EE28 Offset: 0x254EE28 VA: 0x254EE28
	private void ClearSpeedRunwayMapIcons() { }

	// RVA: 0x254F084 Offset: 0x254F084 VA: 0x254F084
	private void UpdateSpeedRunwayMapIcons() { }

	// RVA: 0x254F778 Offset: 0x254F778 VA: 0x254F778
	public bool TryCheckClickSpeedRunwayMapIcon(Vector3 worldPoint, out Vector3 objectPos) { }

	// RVA: 0x254FA64 Offset: 0x254FA64 VA: 0x254FA64
	private void ClearRiftMapMarkers() { }

	// RVA: 0x2550068 Offset: 0x2550068 VA: 0x2550068
	private void UpdateRiftMapMarkers() { }

	// RVA: 0x2550FEC Offset: 0x2550FEC VA: 0x2550FEC
	private static bool IsFriendlyRiftPassage(Player viewer, AHDMHGGDGCF state) { }

	// RVA: 0x25511B0 Offset: 0x25511B0 VA: 0x25511B0
	private void SyncRiftMapMark(uint portalID, Vector3 position, HMGPJFPFGNN owner, int teamIndex) { }

	// RVA: 0x254FE3C Offset: 0x254FE3C VA: 0x254FE3C
	private void RemoveRiftMapMark(uint portalID) { }

	// RVA: 0x25516C0 Offset: 0x25516C0 VA: 0x25516C0
	public bool TryCheckClickRiftPassage(Vector3 worldPoint, out Vector3 objectPos, out uint portalID) { }

	// RVA: 0x2551998 Offset: 0x2551998 VA: 0x2551998
	public float get_MapScale() { }

	// RVA: 0x25519F8 Offset: 0x25519F8 VA: 0x25519F8
	public bool get_ShowNewTag() { }

	// RVA: 0x2551A50 Offset: 0x2551A50 VA: 0x2551A50
	public void RegisterMapOffsetUpdateCallback(Action callback) { }

	// RVA: 0x2551AC0 Offset: 0x2551AC0 VA: 0x2551AC0
	public void SetRot(float rotation) { }

	// RVA: 0x2551B34 Offset: 0x2551B34 VA: 0x2551B34
	public void SetPeopleRot(float rotation) { }

	// RVA: 0x2551BA8 Offset: 0x2551BA8 VA: 0x2551BA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2551C54 Offset: 0x2551C54 VA: 0x2551C54 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x2551CB4 Offset: 0x2551CB4 VA: 0x2551CB4
	public static bool DontDestroy() { }

	// RVA: 0x2551D00 Offset: 0x2551D00 VA: 0x2551D00 Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x2552168 Offset: 0x2552168 VA: 0x2552168 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2552344 Offset: 0x2552344 VA: 0x2552344 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x255BC34 Offset: 0x255BC34 VA: 0x255BC34 Slot: 40
	public override void Hide() { }

	// RVA: 0x255BEF4 Offset: 0x255BEF4 VA: 0x255BEF4
	private void RefreshPanelSelfIntervalFrame() { }

	// RVA: 0x255AB70 Offset: 0x255AB70 VA: 0x255AB70
	private bool IsEnableWorkShopMap() { }

	// RVA: 0x255C110 Offset: 0x255C110 VA: 0x255C110
	private bool ShouldUpdateBigMapGuideToMark() { }

	// RVA: 0x255C170 Offset: 0x255C170 VA: 0x255C170
	private bool TryGetIntersectPoint(Vector3 a, Vector3 b, Vector3 c, Vector3 d, out Vector3 intersectPos) { }

	// RVA: 0x255C554 Offset: 0x255C554 VA: 0x255C554 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x256FA28 Offset: 0x256FA28 VA: 0x256FA28
	private void InitSpritesForSpecialMode() { }

	// RVA: 0x256FF54 Offset: 0x256FF54 VA: 0x256FF54
	public UIWidget GetMapBgWidget() { }

	// RVA: 0x2552EA4 Offset: 0x2552EA4 VA: 0x2552EA4
	private void InitMapTexture() { }

	// RVA: 0x256FFEC Offset: 0x256FFEC VA: 0x256FFEC
	public void ChangeToDefaultMapTexture() { }

	// RVA: 0x25709B4 Offset: 0x25709B4 VA: 0x25709B4
	public void RefreshAllowPOIDisplayInfo() { }

	// RVA: 0x2570594 Offset: 0x2570594 VA: 0x2570594
	private void EnsureAreaNamesView(ResourceID areaNameRes) { }

	// RVA: 0x256BD68 Offset: 0x256BD68 VA: 0x256BD68
	private void DestroyAreaNamesView() { }

	// RVA: 0x2570C7C Offset: 0x2570C7C VA: 0x2570C7C
	private void OnPOIDisplayInfoChanged() { }

	// RVA: 0x2570DB4 Offset: 0x2570DB4 VA: 0x2570DB4
	private void OnPOIDisplayPhysicsStateChange(GEvent data) { }

	// RVA: 0x2570CDC Offset: 0x2570CDC VA: 0x2570CDC
	private void RefreshPOIDisplayInfo() { }

	// RVA: 0x2570E1C Offset: 0x2570E1C VA: 0x2570E1C
	public void OnShowRMDSnackBars(ShowRmdSnackbarMapIconContext ctx) { }

	// RVA: 0x2571100 Offset: 0x2571100 VA: 0x2571100
	private void OnUpdateMapTexture(UiUpdateMapTextureContext ctx) { }

	// RVA: 0x2571FF8 Offset: 0x2571FF8 VA: 0x2571FF8
	private void ChangeMapMainTexture(Texture texture) { }

	// RVA: 0x25721F8 Offset: 0x25721F8 VA: 0x25721F8
	private void OnOnlyChangeMapTexture(uint id) { }

	// RVA: 0x2571DCC Offset: 0x2571DCC VA: 0x2571DCC
	private void OnlyChangeMapTextureByResID(ResourceID resID) { }

	// RVA: 0x25722B4 Offset: 0x25722B4 VA: 0x25722B4
	private void OnRemoveMapAreaName() { }

	// RVA: 0x2572384 Offset: 0x2572384 VA: 0x2572384
	private void OnClipMapBgTexture(object[] data) { }

	// RVA: 0x25726AC Offset: 0x25726AC VA: 0x25726AC
	private void OnMapBGLoaded(uint ticket, bool success, Object resource) { }

	// RVA: 0x2572848 Offset: 0x2572848 VA: 0x2572848
	private void OnAddOrDeleteUGCMiniMapIcon(string iconEntityID, bool add) { }

	// RVA: 0x2572CBC Offset: 0x2572CBC VA: 0x2572CBC
	private void OnChangeIconSprite(string iconEntityID, string resourcePath) { }

	// RVA: 0x255AC70 Offset: 0x255AC70 VA: 0x255AC70
	private void InitWorkShopSafeZoneMask() { }

	// RVA: 0x2572EBC Offset: 0x2572EBC VA: 0x2572EBC
	private void OnEradicateZoneChange() { }

	// RVA: 0x2572F18 Offset: 0x2572F18 VA: 0x2572F18
	public bool CheckUGCSafeZoneDirty(Vector3 outerC, float outerR, Vector3 innerC, float innerR) { }

	// RVA: 0x2573040 Offset: 0x2573040 VA: 0x2573040
	private void UpdateEradicateZone() { }

	// RVA: 0x2573614 Offset: 0x2573614 VA: 0x2573614
	private void UpdateUGCIcon() { }

	// RVA: 0x2573980 Offset: 0x2573980 VA: 0x2573980
	private void OnWorkshopMapRefresh(bool refreshIcon) { }

	// RVA: 0x25739F8 Offset: 0x25739F8 VA: 0x25739F8
	private void RefreshWorkshopMapTexture() { }

	// RVA: 0x2573BF0 Offset: 0x2573BF0 VA: 0x2573BF0
	private void RefreshAllWorkshopMapIcons() { }

	// RVA: 0x2574634 Offset: 0x2574634 VA: 0x2574634
	private UISprite InstantWorkshopIconItem(uint itemID, Vector3 pos) { }

	// RVA: 0x2574908 Offset: 0x2574908 VA: 0x2574908
	private void OnCheckPointChange(UiHudSceneditCheckpointChangeRuntimegameContext ctx) { }

	// RVA: 0x2574CD4 Offset: 0x2574CD4 VA: 0x2574CD4
	private void OnWorkShopSceneRefresh(UiHudSceneeditSceneRefreshContext ctx) { }

	// RVA: 0x25740FC Offset: 0x25740FC VA: 0x25740FC
	private void RefreshWorkshopMapIcon(string id, Vector3 pos, ResourceID iconRes, uint itemID) { }

	// RVA: 0x2572B90 Offset: 0x2572B90 VA: 0x2572B90
	private void RemoveWorkshopMapIcon(string id) { }

	// RVA: 0x255A934 Offset: 0x255A934 VA: 0x255A934
	private void SetWorkShopBg() { }

	// RVA: 0x2574D38 Offset: 0x2574D38 VA: 0x2574D38
	private void OnMapOffsetUpdate() { }

	// RVA: 0x2574FE4 Offset: 0x2574FE4 VA: 0x2574FE4
	private void SetMapOffsetContext(Vector4 offset) { }

	// RVA: 0x2574F28 Offset: 0x2574F28 VA: 0x2574F28
	private void CommonReInitWhenMapOffsetUpdate() { }

	// RVA: 0x2575110 Offset: 0x2575110 VA: 0x2575110
	private void RefreshUAVOffsetScaleRatio() { }

	// RVA: 0x25756A4 Offset: 0x25756A4 VA: 0x25756A4
	private void MapOffsetUpdateCallBack() { }

	// RVA: 0x25755D0 Offset: 0x25755D0 VA: 0x25755D0
	private void UpdateAstrolGateSelectWnd() { }

	// RVA: 0x25532FC Offset: 0x25532FC VA: 0x25532FC
	protected void RegisterEvents() { }

	// RVA: 0x2568CB0 Offset: 0x2568CB0 VA: 0x2568CB0
	protected void UnRegisterEvents() { }

	// RVA: 0x2552CA0 Offset: 0x2552CA0 VA: 0x2552CA0
	protected void InitMapOffsetContext(uint serverMapID) { }

	// RVA: 0x25758B4 Offset: 0x25758B4 VA: 0x25758B4
	public void InitForReplay(uint mapID, uint mapLayerID = 0, CGNABIPCLIJ activityType = 0) { }

	// RVA: 0x2575EDC Offset: 0x2575EDC VA: 0x2575EDC
	private void HideReplayIrrelevantNodes() { }

	[IDTag(0)]
	// RVA: 0x2576E34 Offset: 0x2576E34 VA: 0x2576E34
	private static void HideReplayNode(GameObject gameObject) { }

	[IDTag(1)]
	// RVA: 0x2576F04 Offset: 0x2576F04 VA: 0x2576F04
	private static void HideReplayNode(Component component) { }

	// RVA: 0x2576680 Offset: 0x2576680 VA: 0x2576680
	private void ClearReplayInGamePlayerMarks() { }

	// RVA: 0x2577020 Offset: 0x2577020 VA: 0x2577020
	public bool IsSafeZoneDrawCallReady() { }

	// RVA: 0x2577124 Offset: 0x2577124 VA: 0x2577124
	public void ShowReplaySafeZone(Vector3 outerCenter, float outerRadius, Vector3 innerCenter, float innerRadius) { }

	// RVA: 0x25773F4 Offset: 0x25773F4 VA: 0x25773F4
	public void HideReplaySafeZone() { }

	// RVA: 0x2577588 Offset: 0x2577588 VA: 0x2577588
	public void ShowReplayAirLine(Vector3 startWorld, Vector3 endWorld) { }

	// RVA: 0x2577EF4 Offset: 0x2577EF4 VA: 0x2577EF4
	public void HideReplayAirLine() { }

	// RVA: 0x2578094 Offset: 0x2578094 VA: 0x2578094
	public void UpdateReplayAirLineAircraft(float t) { }

	// RVA: 0x2574E6C Offset: 0x2574E6C VA: 0x2574E6C
	protected void UpdateMapOffsetContext(Vector4 offset) { }

	// RVA: 0x2578418 Offset: 0x2578418 VA: 0x2578418
	public UIMapUtil.MapOffsetContext GetMapOffsetContext() { }

	// RVA: 0x25590BC Offset: 0x25590BC VA: 0x25590BC
	private void InitUIParams() { }

	// RVA: 0x2559514 Offset: 0x2559514 VA: 0x2559514
	private void InitUIElements() { }

	// RVA: 0x257952C Offset: 0x257952C VA: 0x257952C
	public void InitObEventController() { }

	// RVA: 0x2579744 Offset: 0x2579744 VA: 0x2579744
	public bool IsEventIcon(GameObject go) { }

	// RVA: 0x256FDD4 Offset: 0x256FDD4 VA: 0x256FDD4
	private bool ShowAllGameZone() { }

	// RVA: 0x2578D34 Offset: 0x2578D34 VA: 0x2578D34
	private void RefreshPlayerArrow() { }

	// RVA: 0x2579958 Offset: 0x2579958 VA: 0x2579958
	public Vector3 GetPlayerArrowLocalPosition() { }

	// RVA: 0x25799D4 Offset: 0x25799D4 VA: 0x25799D4
	private void OnShowAirWall(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x2579B10 Offset: 0x2579B10 VA: 0x2579B10
	public static Vector3 MultiplyByComponent(Vector3 a, Vector3 b) { }

	// RVA: 0x2579BB4 Offset: 0x2579BB4 VA: 0x2579BB4
	public void MoveMapToPosition(Vector3 pos, float f) { }

	// RVA: 0x257A354 Offset: 0x257A354 VA: 0x257A354
	private Vector3 GetZoomInFinalPosition() { }

	// RVA: 0x256E9F8 Offset: 0x256E9F8 VA: 0x256E9F8
	public void MoveMapOnSliderChange(float f) { }

	// RVA: 0x257A540 Offset: 0x257A540 VA: 0x257A540
	public void SetNewLabelActive(bool show) { }

	// RVA: 0x257A5B4 Offset: 0x257A5B4 VA: 0x257A5B4
	public void RefreshUIGroup() { }

	// RVA: 0x257AF30 Offset: 0x257AF30 VA: 0x257AF30
	public bool ModeRelatedMinimapScale() { }

	// RVA: 0x257B1E4 Offset: 0x257B1E4 VA: 0x257B1E4
	public void InitBountyScanner(UIPanel panel) { }

	// RVA: 0x257B394 Offset: 0x257B394 VA: 0x257B394
	public void UpdateLocalMark(Vector3 p, uint posType, Vector3 realPos, EBigMapType bigMapType = 0) { }

	// RVA: 0x257C7A4 Offset: 0x257C7A4 VA: 0x257C7A4
	public void RemoveMarkOnMap() { }

	// RVA: 0x255B570 Offset: 0x255B570 VA: 0x255B570
	private void InitShowJumpSuggestFlag() { }

	// RVA: 0x257CCE4 Offset: 0x257CCE4 VA: 0x257CCE4
	private bool IsLocalFollowingLeaderMark(HMGPJFPFGNN markOwnerId) { }

	// RVA: 0x257CFA0 Offset: 0x257CFA0 VA: 0x257CFA0
	private bool IsLocalFollowingLeaderTeamIndex(int teamIndex) { }

	// RVA: 0x257D1C4 Offset: 0x257D1C4 VA: 0x257D1C4
	private bool TryShowJumpSuggestForCurrentParachuteMode() { }

	// RVA: 0x257C334 Offset: 0x257C334 VA: 0x257C334
	private void ShowJumpSuggestPos(Vector3 markWorldPos, Vector3 markMapPos, UIMapContentController.JumpSuggestViewMode viewMode = 0) { }

	// RVA: 0x257D47C Offset: 0x257D47C VA: 0x257D47C
	private bool TryCalcJumpSuggestResult(AirtransportParams airline, AirTransporter airTransport, Vector3 markWorldPos, float suggestJumpDis, out UIMapContentController.JumpSuggestResult result) { }

	// RVA: 0x257EC34 Offset: 0x257EC34 VA: 0x257EC34
	private Vector3 GetNearestPointOnAirline(Vector3 pointA, Vector3 pointB, Vector3 target) { }

	// RVA: 0x257E98C Offset: 0x257E98C VA: 0x257E98C
	public bool GetJumpSuggestNearestPoint(Vector3 pointA, Vector3 pointB, Vector3 circlePosition, float circleRadius, ref Vector3 min, ref Vector3 max, ref float t) { }

	// RVA: 0x257CBA4 Offset: 0x257CBA4 VA: 0x257CBA4
	private void HideJumpSuggest() { }

	// RVA: 0x257DCD0 Offset: 0x257DCD0 VA: 0x257DCD0
	private void UpdateJumpSuggestPos(UIMapContentController.JumpSuggestResult result, Vector3 markMapPos, bool isCurveAirline, UIMapContentController.JumpSuggestViewMode viewMode) { }

	// RVA: 0x257ED8C Offset: 0x257ED8C VA: 0x257ED8C
	private void UpdateSuggestJumpLine(UISprite lineSprite, Vector3 startPos, Vector3 endPos) { }

	// RVA: 0x257F174 Offset: 0x257F174 VA: 0x257F174
	private void UpdateSuggestJumpPosView() { }

	// RVA: 0x257F634 Offset: 0x257F634 VA: 0x257F634
	public void OnPlayerHPChangedBigMap(GEvent data) { }

	// RVA: 0x257F94C Offset: 0x257F94C VA: 0x257F94C
	private void OnPlayerDead(UiMapSyncDeadpositionContext ctx) { }

	// RVA: 0x258058C Offset: 0x258058C VA: 0x258058C
	private void OnReEnterSyncPlayerDeadBox(UiMapReEnterSyncPlayerDeadBoxContext ctx) { }

	// RVA: 0x25800B4 Offset: 0x25800B4 VA: 0x25800B4
	private void ShowPlayerDeadBox(uint playerId, Vector3 pos, float createGameTime = 0) { }

	// RVA: 0x2580890 Offset: 0x2580890 VA: 0x2580890
	public void OnPlayerQuit(uint playerID) { }

	// RVA: 0x2580AA0 Offset: 0x2580AA0 VA: 0x2580AA0
	private void OnInfoBoxDataNtf(bool data) { }

	// RVA: 0x2580C6C Offset: 0x2580C6C VA: 0x2580C6C
	public bool TryGetEnergyDevicePreviewSafeZone(out Vector3 center, out uint radius) { }

	// RVA: 0x256C104 Offset: 0x256C104 VA: 0x256C104
	private void ReleaseEnergyDeviceSafeZoneUIFX() { }

	// RVA: 0x2580D90 Offset: 0x2580D90 VA: 0x2580D90
	private void RefreshEnergyDeviceSafeZoneUIFX(bool valid, bool isPreview, JMGPNDPMAHI.FBAHCJDFIFH safeZoneData) { }

	// RVA: 0x255AF24 Offset: 0x255AF24 VA: 0x255AF24
	private void RefreshEnergyDeviceSafeZone() { }

	// RVA: 0x2581118 Offset: 0x2581118 VA: 0x2581118
	private void OnInfoBoxValid(bool data) { }

	// RVA: 0x2581180 Offset: 0x2581180 VA: 0x2581180
	private void OnInfoBoxValidInternal(bool data, bool data2) { }

	// RVA: 0x25814FC Offset: 0x25814FC VA: 0x25814FC
	private void OnGameGlobalMissionSafeZoneValid(bool valid) { }

	// RVA: 0x2581654 Offset: 0x2581654 VA: 0x2581654
	private void OnGameGlobalMissionSafeZoneChanged() { }

	// RVA: 0x25817FC Offset: 0x25817FC VA: 0x25817FC
	public void DeActiveSafeZoneChooseMask() { }

	// RVA: 0x25818A4 Offset: 0x25818A4 VA: 0x25818A4
	internal void ShowSafeZoneChooseMask(JMGPNDPMAHI.FBAHCJDFIFH data, Vector4 maskColor) { }

	// RVA: 0x2581B74 Offset: 0x2581B74 VA: 0x2581B74
	private void OnTechBuildSafeZoneValid(bool valid) { }

	// RVA: 0x2581BE4 Offset: 0x2581BE4 VA: 0x2581BE4
	private void OnTechBuildSafeZoneValidInternal(bool valid, bool sound) { }

	// RVA: 0x2581F94 Offset: 0x2581F94 VA: 0x2581F94
	private void OnTechBuildSafeZoneChanged() { }

	// RVA: 0x2582310 Offset: 0x2582310 VA: 0x2582310
	public void SyncTeamateState(object[] data) { }

	// RVA: 0x2584044 Offset: 0x2584044 VA: 0x2584044
	public Vector3 ChangePosToLocalPos(Vector3 pos1) { }

	// RVA: 0x2583794 Offset: 0x2583794 VA: 0x2583794
	public void CheckTeamInMap(TeammateGameObject go, Vector3 teammatepos, int index, HMGPJFPFGNN playerId) { }

	// RVA: 0x25842C4 Offset: 0x25842C4 VA: 0x25842C4
	private void SetDir(TeammateGameObject go, int index, Vector3 jiaopos, float rotz, HMGPJFPFGNN playerId) { }

	// RVA: 0x2584128 Offset: 0x2584128 VA: 0x2584128
	public bool CheckHasJiao(Vector3 pos1, Vector3 pos2, Vector3 pos3, Vector3 pos4, Vector3[] spriteWorldCorners, out Vector3 jiaopos) { }

	// RVA: 0x25845E8 Offset: 0x25845E8 VA: 0x25845E8
	private bool IsPointInCircle(Vector3[] corners, Vector3 p) { }

	// RVA: 0x25847C8 Offset: 0x25847C8 VA: 0x25847C8
	public void PlayTeammateQuickChatEffect(uint playerID) { }

	// RVA: 0x2584934 Offset: 0x2584934 VA: 0x2584934
	private void OnTeamRallyCooldownSync(uint requesterPlayerID) { }

	// RVA: 0x2584CC8 Offset: 0x2584CC8 VA: 0x2584CC8
	private void HideTeamRallyIconForPlayer(uint playerID) { }

	// RVA: 0x2552968 Offset: 0x2552968 VA: 0x2552968
	private void ClearAllTeamRallyIcons() { }

	// RVA: 0x2584E84 Offset: 0x2584E84 VA: 0x2584E84
	public void OnLocalPlayerLastVehicleChange(uint vehicleObjID, bool need_delay) { }

	// RVA: 0x2579838 Offset: 0x2579838 VA: 0x2579838
	private int GetTeamIndex(Player player) { }

	// RVA: 0x2584F80 Offset: 0x2584F80 VA: 0x2584F80
	private void SwitchUGCFactionUI() { }

	// RVA: 0x2585788 Offset: 0x2585788 VA: 0x2585788
	private void RefreshLocalTeammates(Player player, int oldPlayerTeamIndex, byte newTeamId, List<FFHIKBLJNPL> newTeamMateList) { }

	// RVA: 0x2585CCC Offset: 0x2585CCC VA: 0x2585CCC
	private void RefreshTeammatesUI() { }

	// RVA: 0x2586200 Offset: 0x2586200 VA: 0x2586200
	private void RefreshNewTeammatesMark(byte teamId, List<FFHIKBLJNPL> newTeamMateLists) { }

	// RVA: 0x25866B8 Offset: 0x25866B8 VA: 0x25866B8
	private void Update() { }

	// RVA: 0x259BDD4 Offset: 0x259BDD4 VA: 0x259BDD4
	private void RefreshAircraftTrail(AirtransportParams airLine) { }

	// RVA: 0x2568C28 Offset: 0x2568C28 VA: 0x2568C28
	private void ReleaseAircraftTrail() { }

	// RVA: 0x2552D14 Offset: 0x2552D14 VA: 0x2552D14
	private void CloseAircraftAndResidueAirLine() { }

	// RVA: 0x259BFCC Offset: 0x259BFCC VA: 0x259BFCC
	public void ForceUpdateSafeZone() { }

	// RVA: 0x259C114 Offset: 0x259C114 VA: 0x259C114
	private void UpdateResidueAirLine(AirtransportParams airLine, float curTime) { }

	// RVA: 0x259C724 Offset: 0x259C724 VA: 0x259C724
	public void RefreshAirLineAlphaByPlayerState(bool force = false) { }

	// RVA: 0x259C838 Offset: 0x259C838 VA: 0x259C838
	private void RefreshAirLineAlpha(bool isOnBoard) { }

	// RVA: 0x259CA0C Offset: 0x259CA0C VA: 0x259CA0C
	private void OnDeplane() { }

	// RVA: 0x259BA8C Offset: 0x259BA8C VA: 0x259BA8C
	private void UpdateAircraftAndResidueAirLine() { }

	// RVA: 0x259CA78 Offset: 0x259CA78 VA: 0x259CA78
	private bool ShouldShowRoomOBPlayerBigMapIcons() { }

	// RVA: 0x256BA18 Offset: 0x256BA18 VA: 0x256BA18
	private void ClearRoomOBPlayerMapIconsIfAny() { }

	// RVA: 0x2588DEC Offset: 0x2588DEC VA: 0x2588DEC
	private void UpdateRoomOBPlayerMapIcons() { }

	// RVA: 0x2583554 Offset: 0x2583554 VA: 0x2583554
	private Vector3 GetTeammateMapForward(Player teammate) { }

	// RVA: 0x258A170 Offset: 0x258A170 VA: 0x258A170
	private void UpdateTeamatePosition() { }

	// RVA: 0x258AFB0 Offset: 0x258AFB0 VA: 0x258AFB0
	private void UpdateDeadGhostTeammateIcons() { }

	// RVA: 0x259CD10 Offset: 0x259CD10 VA: 0x259CD10
	private void RestoreDeadGhostTeammateIcons() { }

	// RVA: 0x259CF08 Offset: 0x259CF08 VA: 0x259CF08
	private void RestoreDeadGhostTeammateIcon(TeammateGameObject go, HMGPJFPFGNN ownerID) { }

	// RVA: 0x258B96C Offset: 0x258B96C VA: 0x258B96C
	private void UpdateLocalScoutDriving() { }

	// RVA: 0x259D100 Offset: 0x259D100 VA: 0x259D100
	private void SetLocalPlayerArrowScoutDriving() { }

	// RVA: 0x256C7A8 Offset: 0x256C7A8 VA: 0x256C7A8
	private void RevertLocalPlayerArrowScoutDriving() { }

	// RVA: 0x258BE04 Offset: 0x258BE04 VA: 0x258BE04
	private void Update3PScouts() { }

	// RVA: 0x258DB58 Offset: 0x258DB58 VA: 0x258DB58
	private void UpdateSlowDownPointPosition() { }

	// RVA: 0x258D5B8 Offset: 0x258D5B8 VA: 0x258D5B8
	private void UpdateDeliverySkillEnemyPointPosition() { }

	// RVA: 0x258E198 Offset: 0x258E198 VA: 0x258E198
	private void UpdateMaxHypePlayerPos() { }

	// RVA: 0x259D510 Offset: 0x259D510 VA: 0x259D510
	private void UpdateRevengeMarkPos() { }

	// RVA: 0x258EC80 Offset: 0x258EC80 VA: 0x258EC80
	private void UpdateDeathMatchKillerKingPos() { }

	// RVA: 0x2589764 Offset: 0x2589764 VA: 0x2589764
	private void UpdatePlayerStatus() { }

	// RVA: 0x258A008 Offset: 0x258A008 VA: 0x258A008
	private void UpdateGuideToMark() { }

	// RVA: 0x259E018 Offset: 0x259E018 VA: 0x259E018
	private void OnLandCollapseInfoChanged(UiHudLandcollapseMapInfoChangeContext ctx) { }

	// RVA: 0x2578BCC Offset: 0x2578BCC VA: 0x2578BCC
	private void RefreshLandCollapseMapItems() { }

	// RVA: 0x259E154 Offset: 0x259E154 VA: 0x259E154
	private UIHudLandCollapseMapItemController GetLandCollapseMapItemController() { }

	// RVA: 0x259E080 Offset: 0x259E080 VA: 0x259E080
	private void HideLandCollapseMapItems() { }

	// RVA: 0x256F93C Offset: 0x256F93C VA: 0x256F93C
	private void ClearLandCollapseMapItems() { }

	// RVA: 0x257BCFC Offset: 0x257BCFC VA: 0x257BCFC
	private void UpdateBigMapGuideToMark() { }

	// RVA: 0x259E484 Offset: 0x259E484 VA: 0x259E484
	private bool TeammateIconCanShow(Player teammatePlayer) { }

	// RVA: 0x259E5F0 Offset: 0x259E5F0 VA: 0x259E5F0
	internal void OnObservePlayerBigmap(Player player, bool dontHideTeammateMapMark = false) { }

	// RVA: 0x259F300 Offset: 0x259F300 VA: 0x259F300
	internal void OnObservePlayerMinimap(Player player) { }

	// RVA: 0x25830D8 Offset: 0x25830D8 VA: 0x25830D8
	private void SetTeamateSpriteByIndex(TeammateGameObject teamGo, int idx, HMGPJFPFGNN playerId) { }

	// RVA: 0x259FB08 Offset: 0x259FB08 VA: 0x259FB08
	public void OnObserverTargetChange() { }

	// RVA: 0x259CB74 Offset: 0x259CB74 VA: 0x259CB74
	private void HideAllTeammateObject() { }

	// RVA: 0x2582EC4 Offset: 0x2582EC4 VA: 0x2582EC4
	private TeammateGameObject AcquireTeammateGameObject() { }

	// RVA: 0x259FB78 Offset: 0x259FB78 VA: 0x259FB78
	private void RecycleTeammateGameObject(HMGPJFPFGNN playerID) { }

	// RVA: 0x2583D04 Offset: 0x2583D04 VA: 0x2583D04
	private void ScheduleHideDeadTeammateIcon(HMGPJFPFGNN playerID, TeammateGameObject deadIcon) { }

	// RVA: 0x259FD30 Offset: 0x259FD30 VA: 0x259FD30
	private void CancelDeadHideDelayCall(HMGPJFPFGNN playerID) { }

	// RVA: 0x256C38C Offset: 0x256C38C VA: 0x256C38C
	private void CancelAllDeadHideDelayCalls() { }

	// RVA: 0x2582C2C Offset: 0x2582C2C VA: 0x2582C2C
	private bool IsInViewerTeamForIcon(HMGPJFPFGNN playerID) { }

	// RVA: 0x259ED48 Offset: 0x259ED48 VA: 0x259ED48
	private void RecycleTeammateObjectsNotInViewerTeam() { }

	// RVA: 0x256C5B4 Offset: 0x256C5B4 VA: 0x256C5B4
	private void DestroyTeammateObjectPool() { }

	// RVA: 0x259FEB8 Offset: 0x259FEB8 VA: 0x259FEB8
	public void ShowMapMarkIconByTeamIndexMiniMapEventWrapper(object[] param) { }

	// RVA: 0x25A0748 Offset: 0x25A0748 VA: 0x25A0748
	private bool CheckTeammatePosTypeValid(uint posType, Vector3 realPos) { }

	// RVA: 0x25A0B70 Offset: 0x25A0B70 VA: 0x25A0B70
	private void RefreshArcGeneratorUI(int groupId) { }

	// RVA: 0x25A0CF8 Offset: 0x25A0CF8 VA: 0x25A0CF8
	private UIArcGeneratorLineController GetSlideLineCtrl(int groupId, bool needOpenCtrl = true) { }

	// RVA: 0x25A0FB8 Offset: 0x25A0FB8 VA: 0x25A0FB8
	public void HideMergedMapMarkIconMiniMap(HMGPJFPFGNN playerId, int teamIndex) { }

	// RVA: 0x25A1230 Offset: 0x25A1230 VA: 0x25A1230
	public void RestoreMergedMapMarkIconMiniMap(HMGPJFPFGNN playerId, int teamIndex, uint posType, Vector3 realPos) { }

	// RVA: 0x25A16F8 Offset: 0x25A16F8 VA: 0x25A16F8
	public void HideMapMarkIconByIndexMiniMapEventWrapper(object[] param) { }

	// RVA: 0x25A1A28 Offset: 0x25A1A28 VA: 0x25A1A28
	private void OnAddDetector(DetectorMapObjectModel ctx) { }

	// RVA: 0x25A1A8C Offset: 0x25A1A8C VA: 0x25A1A8C
	private void CreateDetector(DetectorMapObjectModel d) { }

	// RVA: 0x25A1C50 Offset: 0x25A1C50 VA: 0x25A1C50
	private void SetupAirLine() { }

	// RVA: 0x25A2474 Offset: 0x25A2474 VA: 0x25A2474
	public void ShowAirLine() { }

	// RVA: 0x256C20C Offset: 0x256C20C VA: 0x256C20C
	public void HideAirLine() { }

	// RVA: 0x25A2614 Offset: 0x25A2614 VA: 0x25A2614
	public void BigMapCenterPlayerPos() { }

	// RVA: 0x25A295C Offset: 0x25A295C VA: 0x25A295C
	public void BigMapCenterSafeZone(EBigMapInteractionMode interactionMode) { }

	// RVA: 0x256BF44 Offset: 0x256BF44 VA: 0x256BF44
	private void DestroyDetector() { }

	// RVA: 0x25A3278 Offset: 0x25A3278 VA: 0x25A3278
	public void UpdateDetector(float angle) { }

	// RVA: 0x25A3378 Offset: 0x25A3378 VA: 0x25A3378 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x25A33F8 Offset: 0x25A33F8 VA: 0x25A33F8
	public void InitUGCMiniMapParams(float scale, Vector3 centerOffset) { }

	// RVA: 0x25A34EC Offset: 0x25A34EC VA: 0x25A34EC
	public void InitHippoCrisisMapParams(float scale, Vector3 centerOffset) { }

	// RVA: 0x257A2FC Offset: 0x257A2FC VA: 0x257A2FC
	public float GetBigMapMinScale() { }

	// RVA: 0x25A35D8 Offset: 0x25A35D8 VA: 0x25A35D8
	public Vector3 GetSafeZoneInnerCenter() { }

	// RVA: 0x25A36F8 Offset: 0x25A36F8 VA: 0x25A36F8
	public float GetSafeZoneInnerRadius() { }

	// RVA: 0x25A37DC Offset: 0x25A37DC VA: 0x25A37DC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x25A3840 Offset: 0x25A3840 VA: 0x25A3840
	public void OnTreasureMarked(UiOnTreasureMarkedContext ctx) { }

	// RVA: 0x25A3B20 Offset: 0x25A3B20 VA: 0x25A3B20
	private void OnTreasureContainerDelete(uint id) { }

	// RVA: 0x25A3CA0 Offset: 0x25A3CA0 VA: 0x25A3CA0
	public void OnZombieSync(GEvent data) { }

	// RVA: 0x25A4388 Offset: 0x25A4388 VA: 0x25A4388
	private void AddPumpkinPos(uint id, Vector3 pos) { }

	// RVA: 0x25A4748 Offset: 0x25A4748 VA: 0x25A4748
	public void OnPumpkinPosSync(UiMapPumpkinpossyncContext ctx) { }

	// RVA: 0x25A4A04 Offset: 0x25A4A04 VA: 0x25A4A04
	public void OnPumpkinPosListSync(UiMapPumpkinposlistsyncContext ctx) { }

	// RVA: 0x25A4B1C Offset: 0x25A4B1C VA: 0x25A4B1C
	public void OnPlayerPumpkinPosListSync(UiMapPlayerPumpkinposlistsyncContext ctx) { }

	// RVA: 0x25A58BC Offset: 0x25A58BC VA: 0x25A58BC
	internal void ShowTimelineEventPrompts(EUIHudBigmapEventTimeNodeType eventType) { }

	// RVA: 0x25A65E4 Offset: 0x25A65E4 VA: 0x25A65E4
	private GameObject GetTimelinePromptIcon(EUIHudBigmapEventTimeNodeType eventType, uint objectID, bool isSignalFlare) { }

	// RVA: 0x25A699C Offset: 0x25A699C VA: 0x25A699C
	private bool IsTimelinePromptTargetVisible(GameObject icon, UIWidget[] widgets) { }

	// RVA: 0x25A6054 Offset: 0x25A6054 VA: 0x25A6054
	private void AttachTimelineEventPrompt(EUIHudBigmapEventTimeNodeType eventType, uint objectID, bool isSignalFlare = false) { }

	// RVA: 0x25A6C08 Offset: 0x25A6C08 VA: 0x25A6C08
	private void OnTimelinePromptAttached(uint uniqueID, ResourceID resID, GameObject instance) { }

	// RVA: 0x255BCA8 Offset: 0x255BCA8 VA: 0x255BCA8
	private void ClearTimelineEventPrompts() { }

	// RVA: 0x25A6E44 Offset: 0x25A6E44 VA: 0x25A6E44
	public void OnCarePackageSync(GEvent data) { }

	// RVA: 0x25A78B0 Offset: 0x25A78B0 VA: 0x25A78B0
	public void OnSyncWereWolvesTask(UiMapWerewolvesTaskSyncContext ctx) { }

	// RVA: 0x25A7960 Offset: 0x25A7960 VA: 0x25A7960
	private void SyncWereWolvesEmergencyTask(Dictionary<uint, GameObject> dic, Queue<GameObject> queue, uint objID, Vector3 position, bool needDestroy) { }

	// RVA: 0x25A7F44 Offset: 0x25A7F44 VA: 0x25A7F44
	private void SyncWereWolvesTask(Dictionary<uint, GameObject> dic, Queue<GameObject> queue, uint objID, Vector3 position, bool needDestroy) { }

	// RVA: 0x25A8528 Offset: 0x25A8528 VA: 0x25A8528
	private void OnSyncGeneralConstructionMapIcon(GEvent dataEvent) { }

	// RVA: 0x25A8A7C Offset: 0x25A8A7C VA: 0x25A8A7C
	private void OnSyncEnergyDeviceMapIcon(GEvent _gEvent) { }

	// RVA: 0x2599C70 Offset: 0x2599C70 VA: 0x2599C70
	private void UpdateEnergyDevicePoint() { }

	// RVA: 0x25A9064 Offset: 0x25A9064 VA: 0x25A9064
	private void OnSyncWL26_GPOccupyAirdropMapIcon(uint objectID) { }

	// RVA: 0x25A94B4 Offset: 0x25A94B4 VA: 0x25A94B4
	private void OnRemoveWL26_GPOccupyAirdropMapIcon(uint objectID) { }

	// RVA: 0x256D00C Offset: 0x256D00C VA: 0x256D00C
	private void RemoveAllWL26_GPOccupyAirdropMapIcons() { }

	// RVA: 0x255BA44 Offset: 0x255BA44 VA: 0x255BA44
	private void RefreshWL26_GPOccupyAirdropMapIcons() { }

	// RVA: 0x25A919C Offset: 0x25A919C VA: 0x25A919C
	private void SyncWL26_GPOccupyAirdropMapIcon(LGAIBKEDIIM.FMKDHKDNHDG airdrop) { }

	// RVA: 0x259ABAC Offset: 0x259ABAC VA: 0x259ABAC
	private void UpdateWL26_GPOccupyAirdropPoint() { }

	// RVA: 0x259A454 Offset: 0x259A454 VA: 0x259A454
	private void UpdateLockAirDropPoint() { }

	// RVA: 0x25A968C Offset: 0x25A968C VA: 0x25A968C
	private void OnSyncAirDropMapIcon(GEvent _gEvent) { }

	// RVA: 0x25A9FE8 Offset: 0x25A9FE8 VA: 0x25A9FE8
	public void OnSyncBossZone(GEvent data) { }

	// RVA: 0x25AA858 Offset: 0x25AA858 VA: 0x25AA858
	private ResourceID get_BossZoneAttackVfxResID() { }

	// RVA: 0x25AA184 Offset: 0x25AA184 VA: 0x25AA184
	private void SyncBossZone(Dictionary<uint, UIMapBossZoneView> iconDict, uint objID, Vector3 position, GLCAJGACGNL stage, float bossSpawnEndServerTime, float bossHpRatio, bool damagedByNonTeammate = false) { }

	// RVA: 0x25A728C Offset: 0x25A728C VA: 0x25A728C
	private GameObject SyncSimpleMapIcon(GameObject iconTemplate, Dictionary<uint, GameObject> iconDict, Queue<GameObject> iconQueue, uint iconUniqueId, Vector3 worldPos, bool show) { }

	// RVA: -1 Offset: -1
	private T SyncSimpleMapIconWithUIPos<T>(Dictionary<int, T> iconDict, int iconUniqueId, Vector3 iconPos, bool visible) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DDE64 Offset: 0x79DDE64 VA: 0x79DDE64
	|-UIMapContentController.SyncSimpleMapIconWithUIPos<object>
	*/

	// RVA: -1 Offset: -1
	private T SyncSimpleMapIcon<T>(GameObject iconTemplate, Dictionary<int, T> iconDict, Queue<T> iconQueue, int iconUniqueId, Vector3 worldPos, bool visible) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DDD54 Offset: 0x79DDD54 VA: 0x79DDD54
	|-UIMapContentController.SyncSimpleMapIcon<object>
	*/

	// RVA: -1 Offset: -1
	private T SyncSimpleMapIconWithUIPos<T>(GameObject iconTemplate, Dictionary<int, T> iconDict, Queue<T> iconQueue, int iconUniqueId, Vector3 iconPos, bool visible) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DE3A4 Offset: 0x79DE3A4 VA: 0x79DE3A4
	|-UIMapContentController.SyncSimpleMapIconWithUIPos<object>
	*/

	// RVA: 0x25A99A8 Offset: 0x25A99A8 VA: 0x25A99A8
	private void SyncLockAirDropIcon(uint id, Vector3 pos, bool needDestroy, uint interactTime, GKECLCBKHEJ type, bool isSignalFlare) { }

	// RVA: 0x2571610 Offset: 0x2571610 VA: 0x2571610
	private void ResetLockAirDropPos() { }

	// RVA: 0x2571878 Offset: 0x2571878 VA: 0x2571878
	private void ResetMeteorAirDropPos() { }

	// RVA: 0x25AA914 Offset: 0x25AA914 VA: 0x25AA914
	private void OnPlayerMeteorAirdropIconSync(GEvent gevent) { }

	// RVA: 0x25AAE14 Offset: 0x25AAE14 VA: 0x25AAE14
	private void RecycleMeteorAirDropIcon(uint airdropObjectID) { }

	// RVA: 0x25AB0AC Offset: 0x25AB0AC VA: 0x25AB0AC
	private void OnSyncHiraishinIcon(Naru2SyncHiraishinContext ctx) { }

	// RVA: 0x25AB4E8 Offset: 0x25AB4E8 VA: 0x25AB4E8
	private void OnBigItemsIconSync(GEvent gevent) { }

	// RVA: 0x25AB5D4 Offset: 0x25AB5D4 VA: 0x25AB5D4
	private void OnBigItemsIconVisible(uint uniqueID, bool show, Vector3 pos, uint type) { }

	// RVA: 0x25AB914 Offset: 0x25AB914 VA: 0x25AB914
	private void OnInteractAreaStateChanged(GEvent param) { }

	// RVA: 0x25ABA54 Offset: 0x25ABA54 VA: 0x25ABA54
	private void OnInteractAreaTimeChanged(GEvent param) { }

	// RVA: 0x25ABB94 Offset: 0x25ABB94 VA: 0x25ABB94
	private List<UIHud2NBGPMapContentBloodMoonIconController> GetBloodMoonIconsList(int capacity = 0) { }

	// RVA: 0x25ABC88 Offset: 0x25ABC88 VA: 0x25ABC88
	private void SpawnBloodMoonMapIcons() { }

	// RVA: 0x256D288 Offset: 0x256D288 VA: 0x256D288
	private void RemoveAllBloodMoonMapIcons() { }

	// RVA: 0x25AC124 Offset: 0x25AC124 VA: 0x25AC124
	private Dictionary<uint, UIHud2NBGPMapContentBloodMoonAirdropIconController> GetBloodMoonAirdropIcons(int capacity = 0) { }

	// RVA: 0x25AC218 Offset: 0x25AC218 VA: 0x25AC218
	private void AddBloodMoonAirdropMapIcon(uint airdropObjectID, Vector3 worldPosition) { }

	// RVA: 0x25AC52C Offset: 0x25AC52C VA: 0x25AC52C
	private void RemoveBloodMoonAirdropMapIcon(uint airdropObjectID) { }

	// RVA: 0x25AC714 Offset: 0x25AC714 VA: 0x25AC714
	public void BatchShowBloodMoonAirdropMapIcons(Naru2nbgpBloodMoonAirdropsSpawnedContext ctx) { }

	// RVA: 0x25ACC4C Offset: 0x25ACC4C VA: 0x25ACC4C
	private void UpdateBloodMoonAirdropMapIconsRotation() { }

	// RVA: 0x25ACE78 Offset: 0x25ACE78 VA: 0x25ACE78
	private void UpdateBloodMoonAirdropMapIconsScale() { }

	// RVA: 0x256D48C Offset: 0x256D48C VA: 0x256D48C
	private void RemoveAllBloodMoonAirdropMapIcons() { }

	// RVA: -1 Offset: -1
	private TCtrl AllocateManagedMapContentIconController<TCtrl>(Transform parent, Vector3 localPosition, object viewData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DD4C4 Offset: 0x79DD4C4 VA: 0x79DD4C4
	|-UIMapContentController.AllocateManagedMapContentIconController<object>
	*/

	// RVA: -1 Offset: -1
	private void FreeManagedMapContentIconControllerAnyway<TCtrl>(ref TCtrl ctrl) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DDC8C Offset: 0x79DDC8C VA: 0x79DDC8C
	|-UIMapContentController.FreeManagedMapContentIconControllerAnyway<object>
	*/

	// RVA: -1 Offset: -1
	private void FreeManagedMapContentIconController<TCtrl>(TCtrl ctrl) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79DD928 Offset: 0x79DD928 VA: 0x79DD928
	|-UIMapContentController.FreeManagedMapContentIconController<object>
	*/

	// RVA: 0x25AD058 Offset: 0x25AD058 VA: 0x25AD058
	private void SetManagedMapContentIconsRotationUp(Quaternion localRotation) { }

	// RVA: 0x25AD638 Offset: 0x25AD638 VA: 0x25AD638
	private void SetManagedMapContentIconsVisuallyConstantScale(Vector3 localScale) { }

	// RVA: 0x25ADC04 Offset: 0x25ADC04 VA: 0x25ADC04
	private void NotifyManagedMapContentIconsTrackedPlayerChanged(HMGPJFPFGNN trackedPlayer) { }

	// RVA: 0x256F544 Offset: 0x256F544 VA: 0x256F544
	private void CleanupAllManagedMapContentIcons() { }

	// RVA: 0x25AE1A0 Offset: 0x25AE1A0 VA: 0x25AE1A0
	public bool TryCheckClickManagedLevelObjectMapIcon(Vector3 worldPoint, out Vector3 objectPos, out uint levelObjectID, out DJPPHMNBDGN clickObjectType) { }

	// RVA: 0x25AE4E0 Offset: 0x25AE4E0 VA: 0x25AE4E0
	public bool TryGetMarkPointTypeFromManagedLevelObjectIcons(uint levelObjectID, out ODCBFLLAEKD markPointType) { }

	// RVA: 0x25807A4 Offset: 0x25807A4 VA: 0x25807A4
	private bool HasReviveBoxMapIconForPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x25AE5D8 Offset: 0x25AE5D8 VA: 0x25AE5D8
	private void SetDeadBoxHiddenByReviveBoxMapIcon(HMGPJFPFGNN playerID, bool hidden) { }

	// RVA: 0x25AE718 Offset: 0x25AE718 VA: 0x25AE718
	private void TrackReviveBoxMapIcon(uint levelObjectID, LevelReviveBox reviveBox) { }

	// RVA: 0x25AE9AC Offset: 0x25AE9AC VA: 0x25AE9AC
	private void UntrackReviveBoxMapIcon(uint levelObjectID) { }

	// RVA: 0x255B6BC Offset: 0x255B6BC VA: 0x255B6BC
	private void RefreshReviveBoxMapIcons() { }

	// RVA: 0x25AEF70 Offset: 0x25AEF70 VA: 0x25AEF70
	private bool ValidateManagedLevelObjectMapIconParams(DJPPHMNBDGN levelObjectType, uint levelObjectID, out Vector3 levelObjectWorldPos, out BaseLevelObject levelObject, out PBJNFPCLIJA logicLevelObject) { }

	// RVA: 0x25AF4C0 Offset: 0x25AF4C0 VA: 0x25AF4C0
	private UIManagedLevelObjectMapIconController AllocateManagedLevelObjectMapIconController(UIManagedLevelObjectMapIconViewData commonViewData, Vector3 mapContentLocalPos, BaseLevelObject levelObject, PBJNFPCLIJA logicLevelObject) { }

	// RVA: 0x25AEB94 Offset: 0x25AEB94 VA: 0x25AEB94
	private void OnManagedLevelObjectMapIconAdded(GEvent rawEventData) { }

	// RVA: 0x25AF8F4 Offset: 0x25AF8F4 VA: 0x25AF8F4
	private void OnManagedLevelObjectMapIconRemoved(uint levelObjectID) { }

	// RVA: 0x256DBB4 Offset: 0x256DBB4 VA: 0x256DBB4
	private void RemoveAllManagedLevelObjectMapIcons() { }

	// RVA: 0x257A87C Offset: 0x257A87C VA: 0x257A87C
	private void RefreshPickupProbePlacementPreview(bool show) { }

	// RVA: 0x25AFB4C Offset: 0x25AFB4C VA: 0x25AFB4C
	public void PlayPickupProbePlaceUIFX(Vector3 worldPos) { }

	// RVA: 0x25AFEC8 Offset: 0x25AFEC8 VA: 0x25AFEC8
	private void SetupPickupProbePlaceUIFX(GameObject instance, Vector3 worldPos) { }

	// RVA: 0x256F00C Offset: 0x256F00C VA: 0x256F00C
	private void ClearPickupProbePlaceUIFX() { }

	// RVA: 0x25B016C Offset: 0x25B016C VA: 0x25B016C
	public bool PlayReviveBoxHighlightUIFX(uint levelObjectID, ResourceID resID) { }

	// RVA: 0x25B030C Offset: 0x25B030C VA: 0x25B030C
	private Dictionary<HMGPJFPFGNN, List<UIHudRoutePlanningMapMarkerController>> GetRoutePlanningMarkers() { }

	// RVA: 0x25B03E4 Offset: 0x25B03E4 VA: 0x25B03E4
	private List<UIHudRoutePlanningMapMarkerController> GetPlayerRoutePlanningLoadedMarkers(HMGPJFPFGNN player) { }

	// RVA: 0x25B05B8 Offset: 0x25B05B8 VA: 0x25B05B8
	private void UpdateRoutePlanningMarkerVisibility(UIHudRoutePlanningMapMarkerController markerCtrl, HMGPJFPFGNN markerOwner) { }

	// RVA: 0x25B07F4 Offset: 0x25B07F4 VA: 0x25B07F4
	private void UpdateRoutePlanningMarkersVisibility() { }

	// RVA: 0x256D68C Offset: 0x256D68C VA: 0x256D68C
	private void RemoveAllRoutePlanningMarkers() { }

	// RVA: 0x25B0C78 Offset: 0x25B0C78 VA: 0x25B0C78
	private void OnRoutePlanningAllMarkersReady() { }

	// RVA: 0x25B105C Offset: 0x25B105C VA: 0x25B105C
	private void OnRoutePlanningPlayerMarkerAdded(uint playerID, uint addedMarkerUUID) { }

	// RVA: 0x25B14E0 Offset: 0x25B14E0 VA: 0x25B14E0
	private void OnRoutePlanningPlayerMarkerRemoved(uint playerID, uint removedMarkerUUID) { }

	// RVA: 0x25B1918 Offset: 0x25B1918 VA: 0x25B1918
	private void OnRoutePlanningPlayerMarkerReached(uint playerID, uint reachedMarkerUUID) { }

	// RVA: 0x25B1BC8 Offset: 0x25B1BC8 VA: 0x25B1BC8
	private void OnRoutePlanningPlayerAllMarkersRemoved(uint playerID) { }

	// RVA: 0x25B1EE8 Offset: 0x25B1EE8 VA: 0x25B1EE8
	private void OnLockAirDropIntStateChanged(uint id, int stateValue) { }

	// RVA: 0x25B1FC8 Offset: 0x25B1FC8 VA: 0x25B1FC8
	private void OnLockAirDropIntStepChanged(uint id, int step) { }

	// RVA: 0x25B20A8 Offset: 0x25B20A8 VA: 0x25B20A8
	private void OnLockAirDropIntTimeChanged(uint id, int time) { }

	// RVA: 0x25B2188 Offset: 0x25B2188 VA: 0x25B2188
	public void OnCampFireSync(UiMapCampfiresyncContext data) { }

	// RVA: 0x25B26D4 Offset: 0x25B26D4 VA: 0x25B26D4
	public void OnAddPlayer(GEvent data) { }

	// RVA: 0x25B321C Offset: 0x25B321C VA: 0x25B321C
	private bool ShouldShowJKPBuff() { }

	// RVA: 0x25B290C Offset: 0x25B290C VA: 0x25B290C
	private void RefreshAroundEnemy() { }

	// RVA: 0x25B3348 Offset: 0x25B3348 VA: 0x25B3348
	private void HideAroundEnemyPoint() { }

	// RVA: 0x25B34DC Offset: 0x25B34DC VA: 0x25B34DC
	private void OnLocalPlayerJSGhostKindChanged(int kind) { }

	// RVA: 0x25B3658 Offset: 0x25B3658 VA: 0x25B3658
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x25B52D8 Offset: 0x25B52D8 VA: 0x25B52D8
	private void OnSpectatorTrackedTargetChange(UiSpectatorSelfAndTeammateInfoToggleContext ctx) { }

	// RVA: 0x258CDD4 Offset: 0x258CDD4 VA: 0x258CDD4
	private void UpdateMocoMarkPoint2(bool forceUpdate = false) { }

	// RVA: 0x25B5588 Offset: 0x25B5588 VA: 0x25B5588
	private void OnSyncSlowDownEnemyPoint(UiHudSlowdownMarkContext ctx) { }

	// RVA: 0x25B5EA0 Offset: 0x25B5EA0 VA: 0x25B5EA0
	private void OnSyncDeliverySkillEnemyPoint(UiHudShowDeliveryskillEnermyPointContext ctx) { }

	// RVA: 0x25B6220 Offset: 0x25B6220 VA: 0x25B6220
	private void RecycleInvisibleRevengeMark(HMGPJFPFGNN pID) { }

	// RVA: 0x25B64B0 Offset: 0x25B64B0 VA: 0x25B64B0
	private void OnShowItemGeneratorInfo(UiShowItemGeneratorInfoContext ctx) { }

	// RVA: 0x25B6784 Offset: 0x25B6784 VA: 0x25B6784
	public void OnUpdateTreasuryState(UiUpdateTreasuryStateContext ctx) { }

	// RVA: 0x25B6B30 Offset: 0x25B6B30 VA: 0x25B6B30
	public void OnUpdateNotebookState(SFRoleplayNotebookStateChangeContext ctx) { }

	// RVA: 0x25B6E74 Offset: 0x25B6E74 VA: 0x25B6E74
	private void OnUpdateTreasureHuntNormalTreasureState(TreasureHuntNormalTreasureStateChangeContext ctx) { }

	// RVA: 0x25B7488 Offset: 0x25B7488 VA: 0x25B7488
	private void OnUpdateTreasureHuntUnderTreasuryState(TreasureHuntUnderTreasuryStateChangeContext ctx) { }

	// RVA: 0x25B7A64 Offset: 0x25B7A64 VA: 0x25B7A64
	private void OnUpdateInteractionPlatform(uint id) { }

	// RVA: 0x257AB7C Offset: 0x257AB7C VA: 0x257AB7C
	private void RefreshWL26_GPPOIMapIcon() { }

	// RVA: 0x25B8058 Offset: 0x25B8058 VA: 0x25B8058
	private void ReleaseWL26_GPPOIMapIcon() { }

	// RVA: 0x25B81B4 Offset: 0x25B81B4 VA: 0x25B81B4
	public void OnDefaultInteractionModeEnterShowMapContentView() { }

	// RVA: 0x25B879C Offset: 0x25B879C VA: 0x25B879C
	private void OnUpdateMapThrowerState(GEvent data) { }

	// RVA: 0x25B8C80 Offset: 0x25B8C80 VA: 0x25B8C80
	private void EnqueueToMapThrowerQueue(ulong uniqueID) { }

	// RVA: 0x25B8E58 Offset: 0x25B8E58 VA: 0x25B8E58
	public UIHudMapThrowerSelectWndController GetMapThrowerSelectWndController() { }

	// RVA: 0x25B90B8 Offset: 0x25B90B8 VA: 0x25B90B8
	public UIHudMapAstrolGateWndController GetMapAstrolGateSelectWndController() { }

	// RVA: 0x25B9318 Offset: 0x25B9318 VA: 0x25B9318
	private void OnAstrolGateAdd(int astrolGateIDInt) { }

	// RVA: 0x25B99A8 Offset: 0x25B99A8 VA: 0x25B99A8
	private void OnAstrolGateRemove(int astrolGateID) { }

	// RVA: 0x25B9B1C Offset: 0x25B9B1C VA: 0x25B9B1C
	private void OnAstrolGateStateSelected(int astrolGateID) { }

	// RVA: 0x25B97F4 Offset: 0x25B97F4 VA: 0x25B97F4
	private void UpdateAstrolGateIconPosition(uint astrolGateID, Vector3 pos) { }

	// RVA: 0x256CC5C Offset: 0x256CC5C VA: 0x256CC5C
	private void ClearAstrolGateIcons() { }

	// RVA: 0x25B9C98 Offset: 0x25B9C98 VA: 0x25B9C98
	public void RefreshMapSafeZoneUIFX(bool isShowMapThrowerUIFX) { }

	// RVA: 0x25B9EE0 Offset: 0x25B9EE0 VA: 0x25B9EE0
	public void RefreshMapPromptUIFX(bool isShow) { }

	// RVA: 0x25887E8 Offset: 0x25887E8 VA: 0x25887E8
	private void RefreshSafeZoneUIFX(VisualInstanceHolder holder) { }

	// RVA: 0x25BA0DC Offset: 0x25BA0DC VA: 0x25BA0DC
	public Vector3 GetCatapultHitPosition() { }

	// RVA: 0x25BA148 Offset: 0x25BA148 VA: 0x25BA148
	private void OnRefreshCatapultLaunchLine(UiMiniMapCatapultLineStateChangeContext ctx) { }

	// RVA: 0x25BA45C Offset: 0x25BA45C VA: 0x25BA45C
	private void OnLockBountyVehicleStateChanged(UiOnlockbountyvehicleStatechangeContext ctx) { }

	// RVA: 0x25BA764 Offset: 0x25BA764 VA: 0x25BA764
	private void OnDarkCircleStateChanged(UiIngameDarkcircleStateChangeContext ctx) { }

	// RVA: 0x25BAA98 Offset: 0x25BAA98 VA: 0x25BAA98
	private void OnSummonerActionUpdate(UiSummonerActionPointUpdateContext ctx) { }

	// RVA: 0x2599AD0 Offset: 0x2599AD0 VA: 0x2599AD0
	private void UpdateSummonerActionPoint() { }

	// RVA: 0x25BB200 Offset: 0x25BB200 VA: 0x25BB200
	private void RefreshSummonerActionPointPosInMiniMap(HMGPJFPFGNN ownerId) { }

	// RVA: 0x25BB4B4 Offset: 0x25BB4B4 VA: 0x25BB4B4
	private void OnWeRunRetreatPointCreate(UiIngameWerunRetreatCreateContext ctx) { }

	// RVA: 0x2599A24 Offset: 0x2599A24 VA: 0x2599A24
	private void UpdateWeRunRetreatPoint() { }

	// RVA: 0x25BBA18 Offset: 0x25BBA18 VA: 0x25BBA18
	private void RefreshWeRunRetreatPointPosInMiniMap(int index) { }

	[IDTag(1)]
	// RVA: 0x25BBC90 Offset: 0x25BBC90 VA: 0x25BBC90
	private Nullable<Vector3> GetEdgeIntersectPoint(Vector3 realPosInMap, float offset = 0) { }

	[IDTag(0)]
	// RVA: 0x25A8DD8 Offset: 0x25A8DD8 VA: 0x25A8DD8
	private bool GetEdgeIntersectPoint(Vector3 realPosInMap, out Vector3 resultPos, float offset = 0) { }

	// RVA: 0x25BBD98 Offset: 0x25BBD98 VA: 0x25BBD98
	public List<uint> GetHippoCrisisBoxDrops(uint id) { }

	// RVA: 0x25BBE54 Offset: 0x25BBE54 VA: 0x25BBE54
	private void OnHippoCrisisMissionBoxIcon(UiIngameHippocrisismissionBoxIconContext ctx) { }

	// RVA: 0x25BC194 Offset: 0x25BC194 VA: 0x25BC194
	private void OnHippoCrisisBoxIcon(UiIngameHippocrisisboxIconContext ctx) { }

	// RVA: 0x25BC52C Offset: 0x25BC52C VA: 0x25BC52C
	private void OnHippoCrisisBoxOpen(uint id) { }

	// RVA: 0x25BC674 Offset: 0x25BC674 VA: 0x25BC674
	private void OnBountyBoxCreate(UiIngameBountyboxCreateContext ctx) { }

	// RVA: 0x25BCAC4 Offset: 0x25BCAC4 VA: 0x25BCAC4
	private void OnBountyBoxItemGet(bool flag) { }

	// RVA: 0x25BCCAC Offset: 0x25BCCAC VA: 0x25BCCAC
	private void OnIceSculptureSync(UiHudIceSculpturePointContext ctx) { }

	// RVA: 0x25BD07C Offset: 0x25BD07C VA: 0x25BD07C
	private void OnIceSculptureHUDHide(uint id) { }

	// RVA: 0x2552094 Offset: 0x2552094 VA: 0x2552094
	private void StopCreateItemGenerators() { }

	// RVA: 0x25BD178 Offset: 0x25BD178 VA: 0x25BD178
	public void OnCreateItemGenerators(CsitemgeneratorCreateContext param) { }

	[IteratorStateMachine]
	// RVA: 0x25BD27C Offset: 0x25BD27C VA: 0x25BD27C
	private IEnumerator CreateItemGenerator(List<LevelObjectItemGenerator> data) { }

	// RVA: 0x25BD354 Offset: 0x25BD354 VA: 0x25BD354
	public void OnHideItemGenerators(CsitemgeneratorDeadContext param) { }

	// RVA: 0x258E654 Offset: 0x258E654 VA: 0x258E654
	private void UpdateItemGenerators() { }

	// RVA: 0x25BD640 Offset: 0x25BD640 VA: 0x25BD640
	private void OnUsedCSItemGenerator(uint uniqueId) { }

	// RVA: 0x2571AF0 Offset: 0x2571AF0 VA: 0x2571AF0
	private void ResetItemGeneratorPos() { }

	// RVA: 0x25BD804 Offset: 0x25BD804 VA: 0x25BD804
	public void OnUpdateCyberMushroomScan(GEvent data) { }

	// RVA: 0x25BE19C Offset: 0x25BE19C VA: 0x25BE19C
	public void OnCyberMushroomScanEnd(uint id) { }

	// RVA: 0x25BE280 Offset: 0x25BE280 VA: 0x25BE280
	public void OnUpdateWishingTreeState(UiUpdateWishingTreeStateContext ctx) { }

	// RVA: 0x25BE4F8 Offset: 0x25BE4F8 VA: 0x25BE4F8
	public void OnUpdateOniBoss(UiUpdateOniBossMapContext ctx) { }

	// RVA: 0x25BE940 Offset: 0x25BE940 VA: 0x25BE940
	public void OnUpdateOniBirdStay(UiMapOniBirdStayUpdateContext data) { }

	// RVA: 0x25BEC20 Offset: 0x25BEC20 VA: 0x25BEC20
	public void OnUpdateOniZoneState(UiUpdateOniZoneStateContext ctx) { }

	// RVA: 0x25BEF10 Offset: 0x25BEF10 VA: 0x25BEF10
	private void OnUpdateGeneratedItemInfo(UiUpdateGeneratedItemInfoContext ctx) { }

	// RVA: 0x25BF270 Offset: 0x25BF270 VA: 0x25BF270
	private void OnUpdateRevengeInfo(uint playerID, bool isValid) { }

	// RVA: 0x257FE24 Offset: 0x257FE24 VA: 0x257FE24
	private void RecycleInvisibleMaxHypePlayer(HMGPJFPFGNN pID) { }

	// RVA: 0x25BF568 Offset: 0x25BF568 VA: 0x25BF568
	private void OnMaxHypeLevelPlayerOccurs(uint id) { }

	// RVA: 0x2551F34 Offset: 0x2551F34 VA: 0x2551F34
	public void ReleaseMapTexture() { }

	// RVA: 0x25BF93C Offset: 0x25BF93C VA: 0x25BF93C
	private void OnTeleportDoorStateChanged(UiTeleportdoorStateChangedContext data) { }

	// RVA: 0x25C0280 Offset: 0x25C0280 VA: 0x25C0280
	public void SetTeleportDoorVisible(ABFDAELODLA type, bool v) { }

	// RVA: 0x257121C Offset: 0x257121C VA: 0x257121C
	public void ResetTeleportDoorPos() { }

	// RVA: 0x25C0494 Offset: 0x25C0494 VA: 0x25C0494
	public bool HasMaxHypePlayer(HMGPJFPFGNN pId) { }

	// RVA: 0x25C0570 Offset: 0x25C0570 VA: 0x25C0570
	public void ShowMaxHypePlayerShooting(HMGPJFPFGNN pId, float angle) { }

	// RVA: 0x25C07FC Offset: 0x25C07FC VA: 0x25C07FC
	public void OnShowHotzoneOnMap(LevelHotzone ctx) { }

	// RVA: 0x25C0DB4 Offset: 0x25C0DB4 VA: 0x25C0DB4
	public void OnHideHotzoneOnMap(uint param) { }

	// RVA: 0x25C0EE8 Offset: 0x25C0EE8 VA: 0x25C0EE8
	public bool HasLevelHotzoneShowing() { }

	// RVA: 0x25C0F84 Offset: 0x25C0F84 VA: 0x25C0F84
	private void OnBloodmoonGPCircleSync() { }

	// RVA: 0x25784DC Offset: 0x25784DC VA: 0x25784DC
	public void UpdateBloodmoonGPCircles() { }

	// RVA: 0x25C0FDC Offset: 0x25C0FDC VA: 0x25C0FDC
	public float GetBloodmoonGPCenterIconHalfExtent() { }

	// RVA: 0x25C1150 Offset: 0x25C1150 VA: 0x25C1150
	private void OnEnergyStoneBoxStateChange(UiEnergystoneboxStateChangeContext param) { }

	// RVA: 0x25C1804 Offset: 0x25C1804 VA: 0x25C1804
	public void OnShowCandyHotzoneOnMap(UiShowCandyHOTZONEOnmapContext ctx) { }

	// RVA: 0x25C1A00 Offset: 0x25C1A00 VA: 0x25C1A00
	public Vector3 GetMapPanelScale() { }

	// RVA: 0x25C1A68 Offset: 0x25C1A68 VA: 0x25C1A68
	public Vector3 GetMapPanelLocalPos() { }

	// RVA: 0x25C1AD0 Offset: 0x25C1AD0 VA: 0x25C1AD0
	public Transform GetMapPanelTransform() { }

	// RVA: 0x25C1B38 Offset: 0x25C1B38 VA: 0x25C1B38
	public Transform GetDynamicPanelTransform() { }

	// RVA: 0x25C1B98 Offset: 0x25C1B98 VA: 0x25C1B98
	public Dictionary<HMGPJFPFGNN, TeammateGameObject> GetTeammatesMap() { }

	// RVA: 0x257BB8C Offset: 0x257BB8C VA: 0x257BB8C
	private float GetOrCreateMarkScale(HMGPJFPFGNN playerID) { }

	// RVA: 0x25C1BF8 Offset: 0x25C1BF8 VA: 0x25C1BF8
	private void OnLocalPlayerPhysicsStateChange(GEvent data) { }

	// RVA: 0x25C1F54 Offset: 0x25C1F54 VA: 0x25C1F54
	private void OnTeamParachuteModeChange(UiTeamParachuteModeChangeContext ctx) { }

	// RVA: 0x258FBF8 Offset: 0x258FBF8 VA: 0x258FBF8
	public void UpdateMusicBombRange() { }

	// RVA: 0x259006C Offset: 0x259006C VA: 0x259006C
	public void UpdateThunderBombRange() { }

	// RVA: 0x258F204 Offset: 0x258F204 VA: 0x258F204
	private void UpdateBomberMakerRange() { }

	// RVA: 0x25905CC Offset: 0x25905CC VA: 0x25905CC
	private void UpdateToxicZone() { }

	// RVA: 0x25C27AC Offset: 0x25C27AC VA: 0x25C27AC
	private void OnShowToxicZoneOnMap(UiMapShowToxiczoneContext ctx) { }

	// RVA: 0x25C2810 Offset: 0x25C2810 VA: 0x25C2810
	private void OnSyncPetFindMushroomMark(UiMapShowMushroomContext ctx) { }

	// RVA: 0x256EA70 Offset: 0x256EA70 VA: 0x256EA70
	private void SetMushRoomHide() { }

	// RVA: 0x25C29E0 Offset: 0x25C29E0 VA: 0x25C29E0
	private void OnSyncPetFindMushroomRemove(UiMapHideMushroomContext ctx) { }

	// RVA: 0x25C2BAC Offset: 0x25C2BAC VA: 0x25C2BAC
	private void OnShowRandomCenter(bool param) { }

	// RVA: 0x25C2D34 Offset: 0x25C2D34 VA: 0x25C2D34
	private void OnShowRandomMoveArrow(bool param) { }

	// RVA: 0x25C2DC8 Offset: 0x25C2DC8 VA: 0x25C2DC8
	private void OnRadarScanUpdate() { }

	// RVA: 0x25C3178 Offset: 0x25C3178 VA: 0x25C3178
	private void OnRadarRefresh(uint radarID, uint optType) { }

	// RVA: 0x25C32BC Offset: 0x25C32BC VA: 0x25C32BC
	private void OnCreateNBGroundHole(LevelNBOrangeFoxGroundHole ctx) { }

	// RVA: 0x25C3598 Offset: 0x25C3598 VA: 0x25C3598
	private void OnTrainStationStateChange(uint stationUID, bool isHalfJoinOrReEnter) { }

	// RVA: 0x25889B8 Offset: 0x25889B8 VA: 0x25889B8
	private void UpdateSafeZoneRandomMoveArrow() { }

	// RVA: 0x25C3A08 Offset: 0x25C3A08 VA: 0x25C3A08
	private void OnSyncCSGameZone() { }

	// RVA: 0x25C3BD4 Offset: 0x25C3BD4 VA: 0x25C3BD4
	private void OnShowWarningZoneOnMap(UiHudShowWarningzoneContext ctx) { }

	// RVA: 0x25C3E4C Offset: 0x25C3E4C VA: 0x25C3E4C
	public void ShowIconOnMap(UIMapContentController.EIconType iconType, bool show) { }

	// RVA: 0x25C3F5C Offset: 0x25C3F5C VA: 0x25C3F5C
	private void OnShowRevivePointOnMap(UiHudShowRevivePointContext ctx) { }

	// RVA: 0x25C4A74 Offset: 0x25C4A74 VA: 0x25C4A74
	private void OnRevivePointIconLoaded(uint ticket, bool success, Object resource) { }

	// RVA: 0x25C4EC8 Offset: 0x25C4EC8 VA: 0x25C4EC8
	private void OnShowHGEndPointOnMap(GEvent gEvent) { }

	// RVA: 0x2575464 Offset: 0x2575464 VA: 0x2575464
	private void CalAndSetHGEndPointUIPosOnMap() { }

	// RVA: 0x25C5160 Offset: 0x25C5160 VA: 0x25C5160
	private void OnRemoveLevelObjectMapPoint(uint objectType, uint objectID) { }

	// RVA: 0x259889C Offset: 0x259889C VA: 0x259889C
	private void UpdateMinimapTeammateShopAlpha() { }

	// RVA: 0x25C5824 Offset: 0x25C5824 VA: 0x25C5824
	private void OnShowIngameShopOnMap(UiHudShowIngameShopPointContext ctx) { }

	// RVA: 0x25C5EE8 Offset: 0x25C5EE8 VA: 0x25C5EE8
	private void OnChangeIngameShopPointIcon(UiHudChangeIngameshopPointIconContext ctx) { }

	// RVA: 0x25C6038 Offset: 0x25C6038 VA: 0x25C6038
	public void TryPlayPOIMissionMapIconVfxOnFirstOpen() { }

	// RVA: 0x2551D7C Offset: 0x2551D7C VA: 0x2551D7C
	private void ReleasePOIMissionMapIconVfx() { }

	// RVA: 0x25751E4 Offset: 0x25751E4 VA: 0x25751E4
	public void OnMapUpdateOffsetRefreshShopLocation() { }

	// RVA: 0x25C6560 Offset: 0x25C6560 VA: 0x25C6560
	private void OnShowIngameStropOnMap(UiHudShowIngameStropPointContext ctx) { }

	// RVA: 0x25C66B8 Offset: 0x25C66B8 VA: 0x25C66B8
	private void OnAddStropIngameOnMap(MFIFPHKCDAB position, uint stropID) { }

	// RVA: 0x25C695C Offset: 0x25C695C VA: 0x25C695C
	private void OnRemoveIngameStropOnMap(uint stropId) { }

	// RVA: 0x25C6DF4 Offset: 0x25C6DF4 VA: 0x25C6DF4
	private void OnRevivePointStateChanged(uint id, int stateValue) { }

	// RVA: 0x25C6ECC Offset: 0x25C6ECC VA: 0x25C6ECC
	private void OnRevivePointTimeChanged(uint id, int time) { }

	// RVA: 0x25C6FA4 Offset: 0x25C6FA4 VA: 0x25C6FA4
	private void OnRevivePointAdvancedChanged(uint id, bool advanced) { }

	// RVA: 0x25C7084 Offset: 0x25C7084 VA: 0x25C7084
	private void OnReviveChestChanged(UiHudReviveChestChangedContext ctx) { }

	// RVA: 0x25C7414 Offset: 0x25C7414 VA: 0x25C7414
	private void OnShowBTFishingPoolOnMap(UiBigeventBluetearsFishpoolShowOnmapContext param) { }

	// RVA: 0x25C7790 Offset: 0x25C7790 VA: 0x25C7790
	private void OnBTFishingPoolStateChanged(uint id, bool isUsedOut) { }

	// RVA: 0x25C788C Offset: 0x25C788C VA: 0x25C788C
	private void OnShowBTTeleportOnMap(UiBigeventBluetearsTeleportShowOnmapContext ctx) { }

	// RVA: 0x25C7AC8 Offset: 0x25C7AC8 VA: 0x25C7AC8
	private void CreateBTTeleportIconSync(uint id, Vector3 pos) { }

	// RVA: 0x25C7D68 Offset: 0x25C7D68 VA: 0x25C7D68
	private void OnBTTeleportIconPoolLoaded(uint id, Vector3 pos, uint ticket, bool success, Object ret) { }

	// RVA: 0x25C8104 Offset: 0x25C8104 VA: 0x25C8104
	private void OnShowBTIslandEntryOnMap(UiBigeventBluetearsIslandentryShowOnmapContext ctx) { }

	// RVA: 0x25C8368 Offset: 0x25C8368 VA: 0x25C8368
	private void CreateBTIslandEntryIconSync(uint id, Vector3 pos) { }

	// RVA: 0x25C85EC Offset: 0x25C85EC VA: 0x25C85EC
	private void OnBTIslandEntryIconPoolLoaded(uint id, Vector3 pos, uint ticket, bool success, Object ret) { }

	// RVA: 0x25C88F8 Offset: 0x25C88F8 VA: 0x25C88F8
	private void OnBombZoneChanged() { }

	// RVA: 0x25C8D60 Offset: 0x25C8D60 VA: 0x25C8D60
	private void OnControlPointChanged(uint id, int MaxAmount) { }

	// RVA: 0x25C91E8 Offset: 0x25C91E8 VA: 0x25C91E8
	private void OnBombPickupGet(uint id) { }

	// RVA: 0x25C938C Offset: 0x25C938C VA: 0x25C938C
	private void OnBombPickupDrop(UiBombPickupDropContext ctx) { }

	// RVA: 0x25C95B0 Offset: 0x25C95B0 VA: 0x25C95B0
	private void OnBombRoundChange(byte data) { }

	// RVA: 0x25C9688 Offset: 0x25C9688 VA: 0x25C9688
	private void OnBombSettled(UiBombSettledContext ctx) { }

	// RVA: 0x25C99D0 Offset: 0x25C99D0 VA: 0x25C99D0
	private void OnPlayerODFactionChanged(int newFactionID) { }

	// RVA: 0x25C9B00 Offset: 0x25C9B00 VA: 0x25C9B00
	private void OnZeppelinPosUpdate(GEvent data) { }

	// RVA: 0x25C9CE0 Offset: 0x25C9CE0 VA: 0x25C9CE0
	private void OnEscortVehiclePosUpdate(UiEscortVehiclePositionUpdateContext ctx) { }

	// RVA: 0x25C9E2C Offset: 0x25C9E2C VA: 0x25C9E2C
	private void OnZeppelinSpawnNextPosition(GEvent data) { }

	// RVA: 0x259AE54 Offset: 0x259AE54 VA: 0x259AE54
	private void UpdateZepplineMoveDirection() { }

	// RVA: 0x25CA028 Offset: 0x25CA028 VA: 0x25CA028
	private void OnShowBountyContract(UiShowBountyContractIconMapContext ctx) { }

	// RVA: 0x25CA1D4 Offset: 0x25CA1D4 VA: 0x25CA1D4
	private void OnCSRoundDragonCreate(CsrounddragonCreateContext ctx) { }

	// RVA: 0x25CA4C0 Offset: 0x25CA4C0 VA: 0x25CA4C0
	private void OnCSRoundDragonDestroy(object[] data) { }

	// RVA: 0x25CA688 Offset: 0x25CA688 VA: 0x25CA688
	private void OnCSRoundEnd() { }

	// RVA: 0x2590A14 Offset: 0x2590A14 VA: 0x2590A14
	private void UpdateDragonPosition() { }

	// RVA: 0x25CA8EC Offset: 0x25CA8EC VA: 0x25CA8EC
	private void OnUavCreate(LevelUAV ctx) { }

	// RVA: 0x25792CC Offset: 0x25792CC VA: 0x25792CC
	private void PreInstantiateUAVObjectView() { }

	// RVA: 0x25CABC4 Offset: 0x25CABC4 VA: 0x25CABC4
	private UIUAVMapObjectView TakeUAVObjectView() { }

	// RVA: 0x25CAD80 Offset: 0x25CAD80 VA: 0x25CAD80
	private void OnUavDestroy(LevelUAV ctx) { }

	// RVA: 0x25CAEDC Offset: 0x25CAEDC VA: 0x25CAEDC
	private void OnPermanentScan(GEvent data) { }

	// RVA: 0x259B8C4 Offset: 0x259B8C4 VA: 0x259B8C4
	private void UpdateMissionWantedPlayerPosition(float deltaTime) { }

	// RVA: 0x25CB018 Offset: 0x25CB018 VA: 0x25CB018
	private void OnShowPlayerRange(UiGameMissionHudShowPlayerRangeContext ctx) { }

	// RVA: 0x25CB4A0 Offset: 0x25CB4A0 VA: 0x25CB4A0
	private void OnAddHuntPlayer(UiGamemissionAddHuntPlayerContext ctx) { }

	// RVA: 0x25CB874 Offset: 0x25CB874 VA: 0x25CB874
	private void OnRemoveHuntPlayer(UiGameMissionRemoveHuntPlayerContext ctx) { }

	// RVA: 0x2590B88 Offset: 0x2590B88 VA: 0x2590B88
	private void UpdateHuntPlayerPosition() { }

	// RVA: 0x25CBA80 Offset: 0x25CBA80 VA: 0x25CBA80
	private void OnAdminAbuseKillEventStartMark(UiHudAdminabuseEventStartContext data) { }

	// RVA: 0x25CBD38 Offset: 0x25CBD38 VA: 0x25CBD38
	private void OnAdminAbuseKillEventEndMark(UiHudAdminabuseEventEndContext data) { }

	// RVA: 0x25CBE14 Offset: 0x25CBE14 VA: 0x25CBE14
	private void ClearAdminAbuseKillEventMapMarks() { }

	// RVA: 0x25CBE88 Offset: 0x25CBE88 VA: 0x25CBE88
	private void ClearAdminAbuseCommonEnemyEventMapMarks() { }

	// RVA: 0x256E3A0 Offset: 0x256E3A0 VA: 0x256E3A0
	private void ClearKillEventTargetMark() { }

	// RVA: 0x25C56F4 Offset: 0x25C56F4 VA: 0x25C56F4
	private HMGPJFPFGNN GetMapPerspectivePlayerID() { }

	// RVA: 0x25CC074 Offset: 0x25CC074 VA: 0x25CC074
	private bool IsMapPerspectiveBountyTarget(COGOBFBPKKN data) { }

	// RVA: 0x25CC18C Offset: 0x25CC18C VA: 0x25CC18C
	private bool IsMapPerspectiveBountyTargetTeammate(COGOBFBPKKN data) { }

	// RVA: 0x25CC2D8 Offset: 0x25CC2D8 VA: 0x25CC2D8
	private bool IsMapPerspectiveBountyHunter(COGOBFBPKKN data) { }

	// RVA: 0x259F1E8 Offset: 0x259F1E8 VA: 0x259F1E8
	private void RefreshAdminAbuseKillEventMapMarks() { }

	// RVA: 0x25CBB24 Offset: 0x25CBB24 VA: 0x25CBB24
	private void ApplyAdminAbuseKillEventMapMarks(COGOBFBPKKN eventData) { }

	// RVA: 0x25CBC30 Offset: 0x25CBC30 VA: 0x25CBC30
	private void ApplyAdminAbuseCommonEnemyEventMapMarks(COGOBFBPKKN eventData) { }

	// RVA: 0x25CC370 Offset: 0x25CC370 VA: 0x25CC370
	private void ApplyKillEventTargetMark(COGOBFBPKKN eventData) { }

	// RVA: 0x2579184 Offset: 0x2579184 VA: 0x2579184
	private void RefreshAdminAbuseWantedVFX(COGOBFBPKKN eventData) { }

	// RVA: 0x256E504 Offset: 0x256E504 VA: 0x256E504
	private void SetAdminAbuseWantedVFXActive(bool active) { }

	// RVA: 0x25831E8 Offset: 0x25831E8 VA: 0x25831E8
	private void RefreshTeammateAdminAbuseWantedVFX(COGOBFBPKKN eventData) { }

	// RVA: 0x25CBEE8 Offset: 0x25CBEE8 VA: 0x25CBEE8
	private void ClearTeammateAdminAbuseWantedVFX() { }

	// RVA: 0x2591058 Offset: 0x2591058 VA: 0x2591058
	private void UpdateKillEventTargetPosition() { }

	// RVA: 0x2591408 Offset: 0x2591408 VA: 0x2591408
	private void UpdateOniBossPosition() { }

	// RVA: 0x25CC584 Offset: 0x25CC584 VA: 0x25CC584
	private void OnSafeZoneChanged() { }

	// RVA: 0x25CC5D8 Offset: 0x25CC5D8 VA: 0x25CC5D8
	private void OnShowCSMark(int csMarkRange, int csMarkDuration) { }

	// RVA: 0x2591D50 Offset: 0x2591D50 VA: 0x2591D50
	private void UpdateCSMark() { }

	// RVA: 0x25CCE4C Offset: 0x25CCE4C VA: 0x25CCE4C
	private void ClearCsMark() { }

	// RVA: 0x25CD03C Offset: 0x25CD03C VA: 0x25CD03C
	private void OnUGCFactionChange(UgcPlayerFactionChangedContext ctx) { }

	// RVA: 0x25CD62C Offset: 0x25CD62C VA: 0x25CD62C
	private void OnLocalTeamChange(Player.PNMKAFJOPBC evt) { }

	// RVA: 0x25CD75C Offset: 0x25CD75C VA: 0x25CD75C
	private void OnShowMetropolisAreaOnMap(UiMetropolisShowAreaMapiconContext ctx) { }

	// RVA: 0x25CDA1C Offset: 0x25CDA1C VA: 0x25CDA1C
	private void OnMetropolisAreaStateChange(uint areaID, uint id1) { }

	// RVA: 0x25CDB20 Offset: 0x25CDB20 VA: 0x25CDB20
	private void OnMetropolisAreaStateEndTimeChange(uint areaID) { }

	// RVA: 0x25CDC1C Offset: 0x25CDC1C VA: 0x25CDC1C
	private void OnMetropolisAreaCountChange(uint areaid, uint playerCount) { }

	// RVA: 0x25CDD20 Offset: 0x25CDD20 VA: 0x25CDD20
	private void OnLocalPlayerFactionChange(int value) { }

	// RVA: 0x25CDD88 Offset: 0x25CDD88 VA: 0x25CDD88
	private void OnRoleChange() { }

	// RVA: 0x25CDE78 Offset: 0x25CDE78 VA: 0x25CDE78
	private void OnDebugSafeZone(UiDebugSafezoneContext ctx) { }

	// RVA: 0x259D934 Offset: 0x259D934 VA: 0x259D934
	public void UpdateMinimapGuideToMark() { }

	// RVA: 0x25CE700 Offset: 0x25CE700 VA: 0x25CE700
	public void OnPlayerHPChangedMinimap(HMGPJFPFGNN pId) { }

	// RVA: 0x25CEA20 Offset: 0x25CEA20 VA: 0x25CEA20
	public void SetMapMaskSupplement() { }

	// RVA: 0x25CEF48 Offset: 0x25CEF48 VA: 0x25CEF48
	public void EnableBigMap(EBigMapType bigMapType = 0) { }

	// RVA: 0x25CF800 Offset: 0x25CF800 VA: 0x25CF800
	public void UpdateSafeZoneCircleShow() { }

	[IteratorStateMachine]
	// RVA: 0x25CF874 Offset: 0x25CF874 VA: 0x25CF874
	private IEnumerator WaitToUpdateSafeZoneCircleShow(bool show) { }

	// RVA: 0x25CF06C Offset: 0x25CF06C VA: 0x25CF06C
	private void UpdateTeammates() { }

	// RVA: 0x25CF298 Offset: 0x25CF298 VA: 0x25CF298
	private void UpdateDeliverySkillPoint() { }

	// RVA: 0x25CF398 Offset: 0x25CF398 VA: 0x25CF398
	private void UpdateSlowDownMarkPoint() { }

	// RVA: 0x25CF938 Offset: 0x25CF938 VA: 0x25CF938
	public void InitBigmapParams(Vector3 scale, float clipWidth, float clipHeight) { }

	// RVA: 0x25CFAB8 Offset: 0x25CFAB8 VA: 0x25CFAB8
	public void InitSidemapParams(Vector3 scale, float clipWidth, float clipHeight) { }

	// RVA: 0x25CFC38 Offset: 0x25CFC38 VA: 0x25CFC38
	public float GetBigmapCurrentScaleRatio() { }

	[CompilerGenerated]
	// RVA: 0x25CFC98 Offset: 0x25CFC98 VA: 0x25CFC98
	public UIPanel get_ParentPanel() { }

	[CompilerGenerated]
	// RVA: 0x25CFCA0 Offset: 0x25CFCA0 VA: 0x25CFCA0
	public void set_ParentPanel(UIPanel value) { }

	// RVA: 0x25854F4 Offset: 0x25854F4 VA: 0x25854F4
	public void RemoveTeamMapMark(HMGPJFPFGNN playerID, int teamIndex) { }

	// RVA: 0x25CFCAC Offset: 0x25CFCAC VA: 0x25CFCAC
	public void UpdateTeamMapMark(uint playerIDInt, int teamIndex, uint posType, bool hasMark, short posX, short posY, Vector3 realPos) { }

	// RVA: 0x25D05CC Offset: 0x25D05CC VA: 0x25D05CC
	public void TryCheckTeammateMark(Vector3 position) { }

	// RVA: 0x25D0828 Offset: 0x25D0828 VA: 0x25D0828
	public bool TryCheckClickWinterlandMidPoint(Vector3 position, out Vector3 transformPos) { }

	// RVA: 0x25D09D4 Offset: 0x25D09D4 VA: 0x25D09D4
	public bool TryCheckClickWinterlandPoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID) { }

	// RVA: 0x25D0BA0 Offset: 0x25D0BA0 VA: 0x25D0BA0
	public bool TryCheckClickRevivePoint(Vector3 position, out Vector3 transformPos) { }

	// RVA: 0x25D0ED0 Offset: 0x25D0ED0 VA: 0x25D0ED0
	public bool TryCheckClickShopPoint(Vector3 position, out Vector3 transformPos) { }

	// RVA: 0x25D11AC Offset: 0x25D11AC VA: 0x25D11AC
	public bool TryCheckClickMapThrowerPoint(Vector3 position, out Vector3 transformPos, out DJPPHMNBDGN clickObjectType, out uint levelObjectID) { }

	// RVA: 0x25D15B8 Offset: 0x25D15B8 VA: 0x25D15B8
	public bool TryCheckClickAstrolGatePoint(Vector3 position, out Vector3 transformPos, out uint astrolGateID) { }

	// RVA: 0x25D18D0 Offset: 0x25D18D0 VA: 0x25D18D0
	public bool TryCheckClickEnergyDevicePoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID) { }

	// RVA: 0x25D1BEC Offset: 0x25D1BEC VA: 0x25D1BEC
	public bool TryCheckClickStropPoint(Vector3 position, out Vector3 transformPos) { }

	// RVA: 0x25D1EC8 Offset: 0x25D1EC8 VA: 0x25D1EC8
	public bool TryCheckClickSlideStationPoint(Vector3 position, out Vector3 transformPos) { }

	// RVA: 0x25D2534 Offset: 0x25D2534 VA: 0x25D2534
	public bool TryCheckClickIIVTeleportDoor(Vector3 position, out Vector3 transformPos) { }

	// RVA: 0x25D28F4 Offset: 0x25D28F4 VA: 0x25D28F4
	public bool TryCheckClickTreasuryPoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID) { }

	// RVA: 0x25D2C10 Offset: 0x25D2C10 VA: 0x25D2C10
	public bool TryCheckClickBossZonePoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID) { }

	// RVA: 0x25D2F68 Offset: 0x25D2F68 VA: 0x25D2F68
	public bool TryCheckClickBloodmoonGPCircle(Vector3 position, out Vector3 transformPos, out int circleIndex) { }

	// RVA: 0x25D330C Offset: 0x25D330C VA: 0x25D330C
	public bool TryResolveBloodmoonGPCircleMarkPointType(uint circleIndex, out ODCBFLLAEKD markPointType) { }

	// RVA: 0x25D35B8 Offset: 0x25D35B8 VA: 0x25D35B8
	public bool TryCheckClickHippoCrisisBox(Vector3 position, out Vector3 transformPos, out DJPPHMNBDGN clickObjectType, out uint levelObjectID) { }

	// RVA: 0x25D3990 Offset: 0x25D3990 VA: 0x25D3990
	public bool TryCheckClickBTFishingPool(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D3DC4 Offset: 0x25D3DC4 VA: 0x25D3DC4
	public bool TryCheckClickBTTeleport(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D419C Offset: 0x25D419C VA: 0x25D419C
	public bool TryCheckClickBTIslandEntry(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D43F8 Offset: 0x25D43F8 VA: 0x25D43F8
	public bool TryCheckClickHippoCrisisRetreatPoint(Vector3 position, out Vector3 transformPos, out DJPPHMNBDGN clickObjectType) { }

	// RVA: 0x25D4794 Offset: 0x25D4794 VA: 0x25D4794
	public bool TryCheckClickMissionMachinePoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN clickObjectType) { }

	// RVA: 0x25D4B04 Offset: 0x25D4B04 VA: 0x25D4B04
	public bool TryCheckClickMetropolisAreaPoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D4F84 Offset: 0x25D4F84 VA: 0x25D4F84
	public bool TryCheckClickOniZonePoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID) { }

	// RVA: 0x25D52C0 Offset: 0x25D52C0 VA: 0x25D52C0
	public bool TryCheckClickEighthStation(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D563C Offset: 0x25D563C VA: 0x25D563C
	public bool TryCheckClickSFRoleplayNotebook(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D59B8 Offset: 0x25D59B8 VA: 0x25D59B8
	public bool TryCheckClickInteractionPlatform(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D5D34 Offset: 0x25D5D34 VA: 0x25D5D34
	public bool TryCheckClickTreasureHuntUnderTreasury(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25A0834 Offset: 0x25A0834 VA: 0x25A0834
	public bool TryCheckClickTreasureHuntNormalTreasure(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D6070 Offset: 0x25D6070 VA: 0x25D6070
	public bool TryCheckClickIceSculpture(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D63EC Offset: 0x25D63EC VA: 0x25D63EC
	public bool TryCheckClickBigItemPoints(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D675C Offset: 0x25D675C VA: 0x25D675C
	public bool TryCheckClickGeneralConstructionPoints(Vector3 position, out Vector3 transformPos, out uint levelObjectID, out DJPPHMNBDGN type) { }

	// RVA: 0x25D6A98 Offset: 0x25D6A98 VA: 0x25D6A98
	public bool TryCheckClickWL26OccupyAirdrop(Vector3 position, out Vector3 transformPos, out uint levelObjectID) { }

	// RVA: 0x25D6DB4 Offset: 0x25D6DB4 VA: 0x25D6DB4
	public bool TryCheckClickAirDropPoint(Vector3 position, out Vector3 transformPos, out uint levelObjectID) { }

	// RVA: 0x25D74E0 Offset: 0x25D74E0 VA: 0x25D74E0
	private void ShowFateRandomTeamZone(UiFaterandomShowTeamBornPointsContext ctx) { }

	// RVA: 0x25D78CC Offset: 0x25D78CC VA: 0x25D78CC
	private void OnFateRandomStartFight() { }

	// RVA: 0x25D7A24 Offset: 0x25D7A24 VA: 0x25D7A24
	private void OnFateRandomReviveSelect(bool show) { }

	// RVA: 0x25D7E20 Offset: 0x25D7E20 VA: 0x25D7E20
	private void OnFateRandomRevivePosSync(FaterandomRevivePosSyncOtherContext ctx) { }

	// RVA: 0x25D7F4C Offset: 0x25D7F4C VA: 0x25D7F4C
	private void AddFateRandomRevivePos(HMGPJFPFGNN ownerID, Vector3 position) { }

	// RVA: 0x25B4F94 Offset: 0x25B4F94 VA: 0x25B4F94
	private void RemoveFateRandomRevivePos(UIMapContentController.FateRandomRevivePositionObject obj) { }

	[IDTag(0)]
	// RVA: 0x25D7C5C Offset: 0x25D7C5C VA: 0x25D7C5C
	private void UpdateFateRandomReviveMarkState(Vector3 position) { }

	[IDTag(1)]
	// RVA: 0x258E544 Offset: 0x258E544 VA: 0x258E544
	private void UpdateFateRandomReviveMarkState() { }

	// RVA: 0x25D82F4 Offset: 0x25D82F4 VA: 0x25D82F4
	private void OnUGCSupplyBoxTriggerEnable(UgcSupplyboxEnableContext ctx) { }

	// RVA: 0x25D895C Offset: 0x25D895C VA: 0x25D895C
	private void OnUGCSupplyBoxTriggeModelChanged(UgcSupplyboxModelChangedContext ctx) { }

	// RVA: 0x25D8868 Offset: 0x25D8868 VA: 0x25D8868
	private GameObject GetSupplyBoxTriggerObjectFromPool() { }

	// RVA: 0x25D8670 Offset: 0x25D8670 VA: 0x25D8670
	private void RecycleSupplierBoxTriggerObject(string entityID) { }

	// RVA: 0x25A2E70 Offset: 0x25A2E70 VA: 0x25A2E70
	public void ChangeMapPanelScale(Vector3 targetScale) { }

	// RVA: 0x25D8B38 Offset: 0x25D8B38 VA: 0x25D8B38
	public void MoveMap(Vector2 deltaPos) { }

	// RVA: 0x25D9018 Offset: 0x25D9018 VA: 0x25D9018
	private void OnShowLevelObjScan(UiLevelobjScanShowInMapContext ctx) { }

	// RVA: 0x25D9AC8 Offset: 0x25D9AC8 VA: 0x25D9AC8
	private void OnDetectiveMarkEnemy(UiDetectiveMarkenemyContext ctx) { }

	// RVA: 0x25DAB34 Offset: 0x25DAB34 VA: 0x25DAB34
	private void OnDetectiveEnemiesByTBD(UiDetectiveEnemiesByTbdContext ctx) { }

	// RVA: 0x25DB798 Offset: 0x25DB798 VA: 0x25DB798
	private void OnCSBuffDetectEnemies(UiCsbuffDetectememiesContext ctx) { }

	// RVA: 0x2592274 Offset: 0x2592274 VA: 0x2592274
	private void UpdateCSBuffDetectEnemies() { }

	// RVA: 0x25CF5D0 Offset: 0x25CF5D0 VA: 0x25CF5D0
	private void UpdateCSBuffDetectObjScale() { }

	// RVA: 0x25BE0B0 Offset: 0x25BE0B0 VA: 0x25BE0B0
	private GameObject PopPointObjFromPool() { }

	// RVA: 0x259B4C8 Offset: 0x259B4C8 VA: 0x259B4C8
	private void RecyclePointObj(uint playerID) { }

	// RVA: 0x25DB6AC Offset: 0x25DB6AC VA: 0x25DB6AC
	private GameObject PopDetectiveEffectObjFromPool() { }

	// RVA: 0x259B228 Offset: 0x259B228 VA: 0x259B228
	private void RecycleDetectiveEffectObj(uint playerID) { }

	// RVA: 0x25DBDF8 Offset: 0x25DBDF8 VA: 0x25DBDF8
	private void OnSpecifiedTargetScanPulse(ONLNKGLGOPJ ctx) { }

	// RVA: 0x25DA894 Offset: 0x25DA894 VA: 0x25DA894
	private void RefreshDetectiveEffect(float showTime = 0.8) { }

	// RVA: 0x25DC3E4 Offset: 0x25DC3E4 VA: 0x25DC3E4
	private void OnShowVoteBody(UiVoteShowMapBodyContext ctx) { }

	// RVA: 0x256EADC Offset: 0x256EADC VA: 0x256EADC
	private void OnHideVoteBody() { }

	// RVA: 0x25DC634 Offset: 0x25DC634 VA: 0x25DC634
	private void OnTrapCatchPlayer(UiWerewolvesTrapCatchPlayerContext ctx) { }

	// RVA: 0x2591800 Offset: 0x2591800 VA: 0x2591800
	private void UpdateBanHighZoneHint() { }

	// RVA: 0x25DCA44 Offset: 0x25DCA44 VA: 0x25DCA44
	private void OnBanHighZoneHintChange(UiBanHighZoneContext ctx) { }

	// RVA: 0x25DCE38 Offset: 0x25DCE38 VA: 0x25DCE38
	public void UpdateRadarPreScan(bool show, float scanSize, Vector3 position) { }

	// RVA: 0x25DD024 Offset: 0x25DD024 VA: 0x25DD024
	public void ShowBuffECAExposurePos(HMGPJFPFGNN id, float showTime, Vector3 pos) { }

	// RVA: 0x25928CC Offset: 0x25928CC VA: 0x25928CC
	private void UpdateSantinoDummy() { }

	// RVA: 0x25931AC Offset: 0x25931AC VA: 0x25931AC
	private void UpdateAutoPathBomb() { }

	// RVA: 0x25DD634 Offset: 0x25DD634 VA: 0x25DD634
	private void ShowGeekSpiderBombIcon(GameObject go, LevelAutoPathBomb data) { }

	// RVA: 0x25DD930 Offset: 0x25DD930 VA: 0x25DD930
	public void OnShopDiscount() { }

	// RVA: 0x25DDB8C Offset: 0x25DDB8C VA: 0x25DDB8C
	private void OnPlayerRevive(uint data) { }

	// RVA: 0x25DDCE8 Offset: 0x25DDCE8 VA: 0x25DDCE8
	private void OnInstrumentCreated() { }

	// RVA: 0x25DE254 Offset: 0x25DE254 VA: 0x25DE254
	private void OnInstrumentUsed(uint objectID) { }

	// RVA: 0x25DE340 Offset: 0x25DE340 VA: 0x25DE340
	private void OnUIChangeFromWaitingToBattle() { }

	// RVA: 0x255AD60 Offset: 0x255AD60 VA: 0x255AD60
	private void InitSafeZone() { }

	// RVA: 0x25DE3F4 Offset: 0x25DE3F4 VA: 0x25DE3F4
	private void OnTokenMachineChanged(GEvent data) { }

	// RVA: 0x25DE864 Offset: 0x25DE864 VA: 0x25DE864
	private void OnIIVCursedEnergyChanged(GEvent data) { }

	// RVA: 0x25DEB48 Offset: 0x25DEB48 VA: 0x25DEB48
	private void OnBRWaggorPickupShowChanged(GEvent data) { }

	// RVA: 0x25DEE30 Offset: 0x25DEE30 VA: 0x25DEE30
	private void OnCatapultMapIconShowChanged(GEvent data) { }

	// RVA: 0x25DF138 Offset: 0x25DF138 VA: 0x25DF138
	private void OnIIVTeleportDoorChanged(GEvent data) { }

	// RVA: 0x25A068C Offset: 0x25A068C VA: 0x25A068C
	public bool IsFloatingLandMap() { }

	// RVA: 0x25DF490 Offset: 0x25DF490 VA: 0x25DF490
	private void RefreshFloatingLandMap(RefreshFloatingLandMapContext ctx) { }

	// RVA: 0x25DFA00 Offset: 0x25DFA00 VA: 0x25DFA00
	public void InitMapContentForBTUnderwaterMap() { }

	// RVA: 0x25DFCF8 Offset: 0x25DFCF8 VA: 0x25DFCF8
	private void OnPOIMissionShow(GEvent data) { }

	// RVA: 0x25E001C Offset: 0x25E001C VA: 0x25E001C
	private void OnSeafoodGateBuffMapChanged(GEvent data) { }

	// RVA: 0x25E0468 Offset: 0x25E0468 VA: 0x25E0468
	private void OnSeafoodCookieShopShowChanged(GEvent data) { }

	// RVA: 0x25E08BC Offset: 0x25E08BC VA: 0x25E08BC
	private void OnInfiniteCakeShowChanged(GEvent data) { }

	// RVA: 0x25E0D50 Offset: 0x25E0D50 VA: 0x25E0D50
	private void OnAddSeafoodLittleGirl(LevelSeafoodLittleGirl ctx) { }

	// RVA: 0x25E1118 Offset: 0x25E1118 VA: 0x25E1118
	private void OnReviveMissionStart(KIAGACENIBN ctx) { }

	// RVA: 0x25E1194 Offset: 0x25E1194 VA: 0x25E1194
	private void OnReviveMissionEnd(uint id, bool success) { }

	// RVA: 0x25E1224 Offset: 0x25E1224 VA: 0x25E1224
	private void OnMissionMachineChanged(GEvent data) { }

	// RVA: 0x25E1580 Offset: 0x25E1580 VA: 0x25E1580
	private void OnHypercrateInfoShow(GEvent data) { }

	// RVA: 0x25E19D0 Offset: 0x25E19D0 VA: 0x25E19D0
	private void OnCabinWaitingEnd() { }

	// RVA: 0x25E1C0C Offset: 0x25E1C0C VA: 0x25E1C0C
	private void OnBuffECAPlayerExposurePos(UiBuffECAPlayerExposurePosContext ctx) { }

	// RVA: 0x25E1CA4 Offset: 0x25E1CA4 VA: 0x25E1CA4
	private void OnGlobalMissionKingChanged(UiGameGlobalMissionEventShowKingPositionContext ctx) { }

	// RVA: 0x25E1FA4 Offset: 0x25E1FA4 VA: 0x25E1FA4
	private void ShowKingClownInternal() { }

	// RVA: 0x25E2478 Offset: 0x25E2478 VA: 0x25E2478
	private void HideKingClownController() { }

	// RVA: 0x25E2564 Offset: 0x25E2564 VA: 0x25E2564
	public void ShowVehiclChipScanPos(float angle, object[] data) { }

	// RVA: 0x25E2BC8 Offset: 0x25E2BC8 VA: 0x25E2BC8
	public void ShowVehicleScanRange(object[] data) { }

	[IDTag(1)]
	// RVA: 0x25E2F00 Offset: 0x25E2F00 VA: 0x25E2F00
	public void OnUsingHotPursuit(List<uint> idList, float radius, uint playerId, float endTime, bool needTween = false) { }

	[IDTag(0)]
	// RVA: 0x25E33E8 Offset: 0x25E33E8 VA: 0x25E33E8
	public UIHotPursuitBigMapRangeController OnUsingHotPursuit(uint id, float radius, uint playerId, float endTime, bool needTween = false) { }

	// RVA: 0x25E3784 Offset: 0x25E3784 VA: 0x25E3784
	public void OnUsingTelescope(Vector3 pos, float radius, uint playerId, float endTime, bool spBigMap = false) { }

	// RVA: 0x25E3AEC Offset: 0x25E3AEC VA: 0x25E3AEC
	internal void CreateCabinMapObj(DPGEENFOMDH info) { }

	// RVA: 0x25E3F8C Offset: 0x25E3F8C VA: 0x25E3F8C
	private void OnParachuteActiveObjectShow(bool show) { }

	// RVA: 0x256ED14 Offset: 0x256ED14 VA: 0x256ED14
	internal void DestroyCabinMapObj() { }

	// RVA: 0x2593F14 Offset: 0x2593F14 VA: 0x2593F14
	private void UpdateIconsRotationUp() { }

	// RVA: 0x25E4168 Offset: 0x25E4168 VA: 0x25E4168
	public void SetSafeZoneChooseRegionCenter(Vector3 center) { }

	// RVA: 0x25E41F8 Offset: 0x25E41F8 VA: 0x25E41F8
	public void SetBigMapSliderValue(float value) { }

	// RVA: 0x25E4260 Offset: 0x25E4260 VA: 0x25E4260
	private Vector3 CalMapIconLookScale(float mapScale) { }

	// RVA: 0x2570AF0 Offset: 0x2570AF0 VA: 0x2570AF0
	private void RefreshBRMinimapAreaNamesVisibility() { }

	// RVA: 0x25E4584 Offset: 0x25E4584 VA: 0x25E4584
	private Vector3 CalMapIconScaleByMapScale(float mapScale) { }

	// RVA: 0x25E4604 Offset: 0x25E4604 VA: 0x25E4604
	public void SetMapContainerScale(float scale, bool force = false) { }

	// RVA: 0x2575D48 Offset: 0x2575D48 VA: 0x2575D48
	public void SetMapIconScaleByMapPanelScale(float scale, bool force = false) { }

	// RVA: 0x25EC664 Offset: 0x25EC664 VA: 0x25EC664
	private void ShowGhostCircle(GEvent data) { }

	// RVA: 0x25ECA88 Offset: 0x25ECA88 VA: 0x25ECA88
	public Dictionary<uint, UILockAirDropIconController> GetAirdropIconsController() { }

	// RVA: 0x25A6390 Offset: 0x25A6390 VA: 0x25A6390
	internal bool IsMeteorAirdropUsingNormalIcon(uint objectID) { }

	// RVA: 0x25ECAE0 Offset: 0x25ECAE0 VA: 0x25ECAE0
	private void CloseGhostCircle() { }

	// RVA: 0x25E47A0 Offset: 0x25E47A0 VA: 0x25E47A0
	private void SetMapIconScale(Vector3 mapIconScale, bool force = false) { }

	// RVA: 0x25ED08C Offset: 0x25ED08C VA: 0x25ED08C
	public void HideHotPursuitTween() { }

	// RVA: 0x25ED328 Offset: 0x25ED328 VA: 0x25ED328
	public void CheckAndShowAdvancedRevivePoinitNotify() { }

	// RVA: 0x25ED92C Offset: 0x25ED92C VA: 0x25ED92C
	private void OnMapScaneRefresh(UiHudMapScanRefreshContext data) { }

	// RVA: 0x25EDB04 Offset: 0x25EDB04 VA: 0x25EDB04
	private UIMapObjectMapScanView GetMapScanView(uint objID, bool needCreate) { }

	// RVA: 0x25EDD20 Offset: 0x25EDD20 VA: 0x25EDD20
	private void OnMapScaneUpdate() { }

	// RVA: 0x25EDF60 Offset: 0x25EDF60 VA: 0x25EDF60
	public void ShowDarkCircleEffect() { }

	// RVA: 0x25EE1C8 Offset: 0x25EE1C8 VA: 0x25EE1C8
	public void AttachWeakDarkCicleVFX() { }

	// RVA: 0x25EE37C Offset: 0x25EE37C VA: 0x25EE37C
	private void OnWeakDarkCirlceLoopLoaded(GameObject go) { }

	// RVA: 0x25EE4B4 Offset: 0x25EE4B4 VA: 0x25EE4B4
	public void HidekDarkCicleEffect(bool hideWeak = false) { }

	// RVA: 0x25EE53C Offset: 0x25EE53C VA: 0x25EE53C
	public void ShowFFwsSafezoneEffect() { }

	// RVA: 0x2575718 Offset: 0x2575718 VA: 0x2575718
	private void OnSafeZoneEffectChange(GEvent evt) { }

	// RVA: 0x2598FC8 Offset: 0x2598FC8 VA: 0x2598FC8
	private void UpdateSensorBeacon() { }

	// RVA: 0x25EE6C8 Offset: 0x25EE6C8 VA: 0x25EE6C8
	private void WLGP25_DebugShowIslandMoveLine(Wlgp25DebugShowIslandMovelineContext data) { }

	// RVA: 0x25B5184 Offset: 0x25B5184 VA: 0x25B5184
	private void RefreshRevivePointShopIcon() { }

	// RVA: 0x25EF4C4 Offset: 0x25EF4C4 VA: 0x25EF4C4
	private void OnShowRevivePointBuffShopIconOnMap(bool showRevivePointBuffShopIcon) { }

	// RVA: 0x25EFB2C Offset: 0x25EFB2C VA: 0x25EFB2C
	private void CreateRevivePointBuffShopIcon(uint revivePointId, Vector3 position) { }

	// RVA: 0x25EF884 Offset: 0x25EF884 VA: 0x25EF884
	private void CreateRevivePointBuffShopIconAsync(uint revivePointId, Vector3 position) { }

	// RVA: 0x25EFE7C Offset: 0x25EFE7C VA: 0x25EFE7C
	private void OnRevivePointBuffShopIconLoaded(uint ticket, bool success, Object resource) { }

	// RVA: 0x256F164 Offset: 0x256F164 VA: 0x256F164
	private void ClearAllRevivePointBuffShopIcons() { }

	// RVA: 0x25F02AC Offset: 0x25F02AC VA: 0x25F02AC
	public void ShowMapMarkIconByTeamIndexEventWrapper(object[] param) { }

	// RVA: 0x25F0984 Offset: 0x25F0984 VA: 0x25F0984
	public void HideMapMarkIconByIndexEventWrapper(object[] param) { }

	// RVA: 0x256D9D8 Offset: 0x256D9D8 VA: 0x256D9D8
	private void RemoveAllScanByTypeResult() { }

	// RVA: 0x25F0BB8 Offset: 0x25F0BB8 VA: 0x25F0BB8
	private void OnSyncScanByTypeResult(UiDetectiveScanByTypeContext ctx) { }

	// RVA: 0x254F688 Offset: 0x254F688 VA: 0x254F688
	private bool ShouldHandleOnMap(Vector3 pos, bool delete) { }

	// RVA: 0x258F1A4 Offset: 0x258F1A4 VA: 0x258F1A4
	private bool ShouldHandleOnMapSimple() { }

	// RVA: 0x25F1520 Offset: 0x25F1520 VA: 0x25F1520
	public bool HasHomerUAVByLocalPlayer() { }

	// RVA: 0x25F16C4 Offset: 0x25F16C4 VA: 0x25F16C4
	public UITexture GetMapBGTexture() { }

	// RVA: 0x25F172C Offset: 0x25F172C VA: 0x25F172C
	public bool IsMapLegendOpen() { }

	// RVA: 0x25F17D8 Offset: 0x25F17D8 VA: 0x25F17D8
	private void GetLegendIcons(string spriteName, ref List<GameObject> list) { }

	// RVA: 0x25F3514 Offset: 0x25F3514 VA: 0x25F3514
	public List<string> GetMapLegendData() { }

	// RVA: 0x25F423C Offset: 0x25F423C VA: 0x25F423C
	private void OnMapLegendItemToggleChanged(string mapLegendEntryKey, bool selected) { }

	// RVA: 0x25F4304 Offset: 0x25F4304 VA: 0x25F4304
	public void OnMapLegendChange(string key, bool value) { }

	// RVA: 0x25F3EB8 Offset: 0x25F3EB8 VA: 0x25F3EB8
	private void TryAddPOIDisplayAreaMapLegend(HashSet<string> hashSet) { }

	// RVA: 0x25F400C Offset: 0x25F400C VA: 0x25F400C
	private void TryAddLockAirDropMapLegend(HashSet<string> hashSet) { }

	// RVA: 0x25F3C48 Offset: 0x25F3C48 VA: 0x25F3C48
	private void TryAddLandCollapseTreasuryMapLegend(HashSet<string> hashSet) { }

	// RVA: 0x25F4750 Offset: 0x25F4750 VA: 0x25F4750
	private static void TryAddMapLegendByIcon(HashSet<string> hashSet, string iconName) { }

	// RVA: 0x25F483C Offset: 0x25F483C VA: 0x25F483C
	private void LateUpdate() { }

	// RVA: 0x25F5498 Offset: 0x25F5498 VA: 0x25F5498 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x25F4A08 Offset: 0x25F4A08 VA: 0x25F4A08
	private void RefreshAirVortexMapIcons() { }

	// RVA: 0x25F5770 Offset: 0x25F5770 VA: 0x25F5770
	private void InsertNearestAirVortex(uint objectID, Vector3 position, float sqrDistance) { }

	// RVA: 0x25F59F0 Offset: 0x25F59F0 VA: 0x25F59F0
	private bool IsNearestAirVortex(uint objectID) { }

	// RVA: 0x25F5504 Offset: 0x25F5504 VA: 0x25F5504
	private void ClearAirVortexMapIcons() { }

	// RVA: 0x25F5ABC Offset: 0x25F5ABC VA: 0x25F5ABC
	public void .ctor() { }

	// RVA: 0x25F8DF4 Offset: 0x25F8DF4 VA: 0x25F8DF4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x25F8E6C Offset: 0x25F8E6C VA: 0x25F8E6C
	private void <OnShowCandyHotzoneOnMap>b__761_0() { }

	[CompilerGenerated]
	// RVA: 0x25F8F1C Offset: 0x25F8F1C VA: 0x25F8F1C
	private void <OnCreateNBGroundHole>b__782_0() { }

	[CompilerGenerated]
	// RVA: 0x25F8F48 Offset: 0x25F8F48 VA: 0x25F8F48
	private void <RefreshDetectiveEffect>b__964_0() { }

	[CompilerGenerated]
	// RVA: 0x25F8F74 Offset: 0x25F8F74 VA: 0x25F8F74
	private void <OnGlobalMissionKingChanged>b__1003_0(uint _tick, bool _succ, Object _inst) { }

	[CompilerGenerated]
	// RVA: 0x25F8F7C Offset: 0x25F8F7C VA: 0x25F8F7C
	private void <ShowVehicleScanRange>b__1011_0() { }

	// RVA: 0x25F906C Offset: 0x25F906C VA: 0x25F906C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x25F9074 Offset: 0x25F9074 VA: 0x25F9074
	public void <>iFixBaseProxy_OnRecyle() { }

	// RVA: 0x25F907C Offset: 0x25F907C VA: 0x25F907C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x25F9084 Offset: 0x25F9084 VA: 0x25F9084
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x25F908C Offset: 0x25F908C VA: 0x25F908C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x25F9094 Offset: 0x25F9094 VA: 0x25F9094
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x25F909C Offset: 0x25F909C VA: 0x25F909C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class TimelinePromptTarget // TypeDefIndex: 18033
{

	// Fields
	public EUIHudBigmapEventTimeNodeType EventType; // 0x10
	public uint ObjectID; // 0x14
	public bool IsSignalFlare; // 0x18
	public GameObject Icon; // 0x20
	public UIWidget[] Widgets; // 0x28

	// Methods

	// RVA: 0x2606888 Offset: 0x2606888 VA: 0x2606888
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EnermyPointObject // TypeDefIndex: 18034
{

	// Fields
	public GameObject PointObject; // 0x10
	public HMGPJFPFGNN EnermyID; // 0x18
	public int ServerEndTime; // 0x30

	// Methods

	// RVA: 0x2606890 Offset: 0x2606890 VA: 0x2606890
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EIconType // TypeDefIndex: 18035
{

	// Fields
	public int value__; // 0x0
	public const UIMapContentController.EIconType EIconType_InGameShop = 0;
	public const UIMapContentController.EIconType EIconType_RevivePoint = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DeliveryEnermyPointObject // TypeDefIndex: 18036
{

	// Fields
	public GameObject PointObject; // 0x10
	public HMGPJFPFGNN EnermyID; // 0x18
	public int ServerEndTime; // 0x30
	public bool Marked; // 0x34

	// Methods

	// RVA: 0x2606898 Offset: 0x2606898 VA: 0x2606898
	public void Reset() { }

	// RVA: 0x26069E8 Offset: 0x26069E8 VA: 0x26069E8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FateRandomRevivePositionObject // TypeDefIndex: 18037
{

	// Fields
	public UISprite PointSprite; // 0x10
	private GameObject m_PointObject; // 0x18

	// Properties
	public GameObject PointObject { get; set; }

	// Methods

	// RVA: 0x26069F0 Offset: 0x26069F0 VA: 0x26069F0
	public GameObject get_PointObject() { }

	// RVA: 0x2606A48 Offset: 0x2606A48 VA: 0x2606A48
	public void set_PointObject(GameObject value) { }

	// RVA: 0x2606B6C Offset: 0x2606B6C VA: 0x2606B6C
	public void Reset() { }

	// RVA: 0x2606D10 Offset: 0x2606D10 VA: 0x2606D10
	public void SetColor(bool isTeammate) { }

	// RVA: 0x2606E24 Offset: 0x2606E24 VA: 0x2606E24
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class JumpSuggestResult // TypeDefIndex: 18038
{

	// Fields
	public bool IsReachable; // 0x10
	public Vector3 SuggestWorldPos; // 0x14
	public Vector3 MaxReachableWorldPos; // 0x20

	// Methods

	// RVA: 0x2606E2C Offset: 0x2606E2C VA: 0x2606E2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum JumpSuggestViewMode // TypeDefIndex: 18039
{

	// Fields
	public int value__; // 0x0
	public const UIMapContentController.JumpSuggestViewMode LocalMark = 0;
	public const UIMapContentController.JumpSuggestViewMode FollowingLeaderMark = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RevivePointIconState // TypeDefIndex: 18040
{

	// Fields
	public Vector3 Pos; // 0x10
	public bool IsPreview; // 0x1C

	// Methods

	// RVA: 0x2606ECC Offset: 0x2606ECC VA: 0x2606ECC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScanLevelObjIcon // TypeDefIndex: 18041
{

	// Fields
	public GameObject icon; // 0x10
	public uint delayCallID; // 0x18

	// Methods

	// RVA: 0x2606ED4 Offset: 0x2606ED4 VA: 0x2606ED4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScanVehicleIcon // TypeDefIndex: 18042
{

	// Fields
	public GameObject icon; // 0x10
	public uint delayCallID; // 0x18
	public uint vehicleID; // 0x1C

	// Methods

	// RVA: 0x2606EDC Offset: 0x2606EDC VA: 0x2606EDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class WLGP25_DebugIslandMoveLine // TypeDefIndex: 18043
{

	// Fields
	public List<GameObject> safeZoneObjs; // 0x10
	public List<GameObject> pointObjs; // 0x18
	public List<GameObject> lineObjs; // 0x20

	// Methods

	// RVA: 0x2606EE4 Offset: 0x2606EE4 VA: 0x2606EE4
	public void Clear() { }

	// RVA: 0x26072C8 Offset: 0x26072C8 VA: 0x26072C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18044
{

	// Fields
	public static readonly UIMapContentController.<>c <>9; // 0x0
	public static Action <>9__953_0; // 0x8
	public static Comparison<string> <>9__1082_0; // 0x10

	// Methods

	// RVA: 0x260739C Offset: 0x260739C VA: 0x260739C
	private static void .cctor() { }

	// RVA: 0x2607400 Offset: 0x2607400 VA: 0x2607400
	public void .ctor() { }

	// RVA: 0x2607408 Offset: 0x2607408 VA: 0x2607408
	internal void <OnDetectiveMarkEnemy>b__953_0() { }

	// RVA: 0x26074A4 Offset: 0x26074A4 VA: 0x26074A4
	internal int <GetMapLegendData>b__1082_0(string x, string y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass1009_0 // TypeDefIndex: 18045
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public UIMapContentController.ScanVehicleIcon iconData; // 0x18

	// Methods

	// RVA: 0x2607540 Offset: 0x2607540 VA: 0x2607540
	public void .ctor() { }

	// RVA: 0x2607548 Offset: 0x2607548 VA: 0x2607548
	internal void <ShowVehiclChipScanPos>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass363_0 // TypeDefIndex: 18046
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public UISprite s; // 0x18

	// Methods

	// RVA: 0x260767C Offset: 0x260767C VA: 0x260767C
	public void .ctor() { }

	// RVA: 0x2607684 Offset: 0x2607684 VA: 0x2607684
	internal void <OnChangeIconSprite>b__0(UIAtlas atlasRes, string spriteName) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass470_0 // TypeDefIndex: 18047
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public uint playerIDCopy; // 0x18

	// Methods

	// RVA: 0x260784C Offset: 0x260784C VA: 0x260784C
	public void .ctor() { }

	// RVA: 0x2607854 Offset: 0x2607854 VA: 0x2607854
	internal void <OnTeamRallyCooldownSync>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass540_0 // TypeDefIndex: 18048
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public HMGPJFPFGNN playerID; // 0x18
	public TeammateGameObject deadIcon; // 0x30

	// Methods

	// RVA: 0x2607878 Offset: 0x2607878 VA: 0x2607878
	public void .ctor() { }

	// RVA: 0x2607880 Offset: 0x2607880 VA: 0x2607880
	internal void <ScheduleHideDeadTeammateIcon>b__0() { }

	// RVA: 0x26079E8 Offset: 0x26079E8 VA: 0x26079E8
	internal void <ScheduleHideDeadTeammateIcon>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass652_0 // TypeDefIndex: 18049
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public Vector3 worldPos; // 0x18

	// Methods

	// RVA: 0x2607C18 Offset: 0x2607C18 VA: 0x2607C18
	public void .ctor() { }

	// RVA: 0x2607C20 Offset: 0x2607C20 VA: 0x2607C20
	internal void <PlayPickupProbePlaceUIFX>b__0(uint id, ResourceID resID, GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass740_0 // TypeDefIndex: 18050
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public uint id; // 0x18

	// Methods

	// RVA: 0x2607C4C Offset: 0x2607C4C VA: 0x2607C4C
	public void .ctor() { }

	// RVA: 0x2607C54 Offset: 0x2607C54 VA: 0x2607C54
	internal void <OnUpdateOniBoss>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass748_0 // TypeDefIndex: 18051
{

	// Fields
	public uint uid; // 0x10

	// Methods

	// RVA: 0x2607D38 Offset: 0x2607D38 VA: 0x2607D38
	public void .ctor() { }

	// RVA: 0x2607D40 Offset: 0x2607D40 VA: 0x2607D40
	internal bool <OnTeleportDoorStateChanged>b__0(TeleportDoorHintInfo e) { }

	// RVA: 0x2607D64 Offset: 0x2607D64 VA: 0x2607D64
	internal bool <OnTeleportDoorStateChanged>b__1(TeleportDoorHintInfo e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass752_0 // TypeDefIndex: 18052
{

	// Fields
	public MaxHypePlayerHint hint; // 0x10

	// Methods

	// RVA: 0x2607D88 Offset: 0x2607D88 VA: 0x2607D88
	public void .ctor() { }

	// RVA: 0x2607D90 Offset: 0x2607D90 VA: 0x2607D90
	internal void <ShowMaxHypePlayerShooting>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass812_0 // TypeDefIndex: 18053
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public uint reqId; // 0x18
	public Vector3 reqPos; // 0x1C

	// Methods

	// RVA: 0x2607DC8 Offset: 0x2607DC8 VA: 0x2607DC8
	public void .ctor() { }

	// RVA: 0x2607DD0 Offset: 0x2607DD0 VA: 0x2607DD0
	internal void <OnShowBTTeleportOnMap>b__0(uint t, bool ok, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass815_0 // TypeDefIndex: 18054
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public uint reqId; // 0x18
	public Vector3 reqPos; // 0x1C

	// Methods

	// RVA: 0x2607E08 Offset: 0x2607E08 VA: 0x2607E08
	public void .ctor() { }

	// RVA: 0x2607E10 Offset: 0x2607E10 VA: 0x2607E10
	internal void <OnShowBTIslandEntryOnMap>b__0(uint t, bool ok, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass866_0 // TypeDefIndex: 18055
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public BCNBOEBAODE marker; // 0x18

	// Methods

	// RVA: 0x2607E48 Offset: 0x2607E48 VA: 0x2607E48
	public void .ctor() { }

	// RVA: 0x2607E50 Offset: 0x2607E50 VA: 0x2607E50
	internal void <OnShowCSMark>b__0() { }

	// RVA: 0x2607E6C Offset: 0x2607E6C VA: 0x2607E6C
	internal void <OnShowCSMark>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass951_0 // TypeDefIndex: 18056
{

	// Fields
	public UIMapContentController <>4__this; // 0x10
	public HMGPJFPFGNN markedByPlayerID; // 0x18

	// Methods

	// RVA: 0x2607E90 Offset: 0x2607E90 VA: 0x2607E90
	public void .ctor() { }

	// RVA: 0x2607E98 Offset: 0x2607E98 VA: 0x2607E98
	internal void <OnShowLevelObjScan>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass972_0 // TypeDefIndex: 18057
{

	// Fields
	public UIHudMapBuffECAExposurePosController ctrl; // 0x10
	public UIMapContentController <>4__this; // 0x18
	public HMGPJFPFGNN id; // 0x20

	// Methods

	// RVA: 0x2608074 Offset: 0x2608074 VA: 0x2608074
	public void .ctor() { }

	// RVA: 0x260807C Offset: 0x260807C VA: 0x260807C
	internal void <ShowBuffECAExposurePos>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateItemGenerator>d__731 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18058
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<LevelObjectItemGenerator> data; // 0x20
	public UIMapContentController <>4__this; // 0x28
	private int <i>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x260819C Offset: 0x260819C VA: 0x260819C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x26081C8 Offset: 0x26081C8 VA: 0x26081C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x26081CC Offset: 0x26081CC VA: 0x26081CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2608908 Offset: 0x2608908 VA: 0x2608908 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2608910 Offset: 0x2608910 VA: 0x2608910 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2608950 Offset: 0x2608950 VA: 0x2608950 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitToUpdateSafeZoneCircleShow>d__888 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18059
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMapContentController <>4__this; // 0x20
	public bool show; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2608958 Offset: 0x2608958 VA: 0x2608958
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2608984 Offset: 0x2608984 VA: 0x2608984 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2608988 Offset: 0x2608988 VA: 0x2608988 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2608B1C Offset: 0x2608B1C VA: 0x2608B1C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2608B24 Offset: 0x2608B24 VA: 0x2608B24 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2608B64 Offset: 0x2608B64 VA: 0x2608B64 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
