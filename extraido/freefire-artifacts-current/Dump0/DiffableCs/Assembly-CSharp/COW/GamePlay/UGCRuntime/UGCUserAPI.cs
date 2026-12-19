// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public static class UGCUserAPI // TypeDefIndex: 38574
{

	// Fields
	private const int StatusCodeWardrobeResourceDownloadUnknown = 1013;
	private const int StatusCodeWardrobeResourceReadyForDownload = 1014;
	private const int StatusCodeWardrobeResourceDownloading = 1015;
	private const int StatusCodeWardrobeResourceDownloadPending = 1016;
	private const int StatusCodeWardrobeResourceDownloadPaused = 1017;
	private const int StatusCodeWardrobeResourceDownloadFinished = 1018;
	public const int C_SOUNDENTITY_PAUSE = 1;
	public const int C_SOUNDENTITY_REPLAY = 2;
	public const int C_SOUNDENTITY_UNPAUSE = 3;
	private static Random rnd; // 0x0
	private static readonly HashSet<string> s_materialProperties; // 0x8

	// Methods

	// RVA: 0x7034D4C Offset: 0x7034D4C VA: 0x7034D4C
	public static EUGCFuncState UGCAPIAbs(object value, StackContext stackContext) { }

	// RVA: 0x703507C Offset: 0x703507C VA: 0x703507C
	public static EUGCFuncState UGCAPIAcos(float degree, StackContext stackContext) { }

	// RVA: 0x7035230 Offset: 0x7035230 VA: 0x7035230
	public static EUGCFuncState UGCAPIAddComponent(UGCLogicEntity target, long typeID, string isSuc, StackContext stackContext) { }

	// RVA: 0x70353EC Offset: 0x70353EC VA: 0x70353EC
	public static EUGCFuncState UGCAPIAddForce(object physicalObject, Vector3 force, int forceMode, StackContext stackContext) { }

	// RVA: 0x70356D4 Offset: 0x70356D4 VA: 0x70356D4
	public static EUGCFuncState UGCAPIAddForceAtPosition(UGCLogicEntity rigidbodyObject, Vector3 force, Vector3 position, int forceMode, StackContext stackContext) { }

	// RVA: 0x70359A4 Offset: 0x70359A4 VA: 0x70359A4
	public static EUGCFuncState UGCAPIAddGameEventLogMapForClient(SimpleMap dictionary, StackContext stackContext) { }

	// RVA: 0x7035CAC Offset: 0x7035CAC VA: 0x7035CAC
	public static EUGCFuncState UGCAPIAddItem(int itemID, int count, string entityList, StackContext stackContext) { }

	// RVA: 0x7035E84 Offset: 0x7035E84 VA: 0x7035E84
	public static EUGCFuncState UGCAPIAddMovementEffect(UGCLogicEntity targetEntity, Vector3 velocity, Vector3 acceleration, float duration, float damping, int blendMode, int flags, StackContext stackContext) { }

	// RVA: 0x7036154 Offset: 0x7036154 VA: 0x7036154
	public static EUGCFuncState UGCAPIAddOrRemoveCustomCameraCullingMask(UGCLogicEntity basicCamera, int visibilityLayer, bool isInCullingMask, StackContext stackContext) { }

	// RVA: 0x7036290 Offset: 0x7036290 VA: 0x7036290
	public static EUGCFuncState UGCAPIAddScript(UGCLogicEntity entity, string scriptID, StackContext stackContext) { }

	// RVA: 0x703634C Offset: 0x703634C VA: 0x703634C
	public static EUGCFuncState UGCAPIAddTag(UGCLogicEntity targetEntity, string customTag, StackContext stackContext) { }

	// RVA: 0x70365F0 Offset: 0x70365F0 VA: 0x70365F0
	public static EUGCFuncState UGCAPIAddTorque(UGCLogicEntity rigidbodyObject, Vector3 torque, int forceMode, StackContext stackContext) { }

	// RVA: 0x7036890 Offset: 0x7036890 VA: 0x7036890
	public static EUGCFuncState UGCAPIAddUserEventLogMapForClient(SimpleMap dictionary, StackContext stackContext) { }

	// RVA: 0x7036B98 Offset: 0x7036B98 VA: 0x7036B98
	public static EUGCFuncState UGCAPIAllLevelObjs(long targetLevelObjectTypeID, StackContext stackContext) { }

	// RVA: 0x7036D34 Offset: 0x7036D34 VA: 0x7036D34
	public static EUGCFuncState UGCAPIAllPlayers(StackContext stackContext) { }

	// RVA: 0x7037160 Offset: 0x7037160 VA: 0x7037160
	public static EUGCFuncState UGCAPIAllTeams(StackContext stackContext) { }

	// RVA: 0x7037610 Offset: 0x7037610 VA: 0x7037610
	public static EUGCFuncState UGCAPIAsin(float degree, StackContext stackContext) { }

	// RVA: 0x70377C4 Offset: 0x70377C4 VA: 0x70377C4
	public static EUGCFuncState UGCAPIAssert(bool assert, string tips, StackContext stackContext) { }

	// RVA: 0x7037848 Offset: 0x7037848 VA: 0x7037848
	public static EUGCFuncState UGCAPIAtan(float degree, StackContext stackContext) { }

	// RVA: 0x7037928 Offset: 0x7037928 VA: 0x7037928
	public static EUGCFuncState UGCAPIAtan2(float y, float x, StackContext stackContext) { }

	// RVA: 0x7037A14 Offset: 0x7037A14 VA: 0x7037A14
	public static EUGCFuncState UGCAPIAxisAngleToQuaternion(Vector3 axis, float angle, StackContext stackContext) { }

	// RVA: 0x7037AD0 Offset: 0x7037AD0 VA: 0x7037AD0
	public static EUGCFuncState UGCAPIBitwiseCommon(int left, int right, int operation, StackContext stackContext) { }

	// RVA: 0x7037BA4 Offset: 0x7037BA4 VA: 0x7037BA4
	public static EUGCFuncState UGCAPIBitwiseIntToList(int value, StackContext stackContext) { }

	// RVA: 0x7037D34 Offset: 0x7037D34 VA: 0x7037D34
	public static EUGCFuncState UGCAPIBitwiseListToInt(List<object> bitArray, StackContext stackContext) { }

	// RVA: 0x7037E8C Offset: 0x7037E8C VA: 0x7037E8C
	public static EUGCFuncState UGCAPIBitwiseNot(int value, StackContext stackContext) { }

	// RVA: 0x7037F04 Offset: 0x7037F04 VA: 0x7037F04
	public static EUGCFuncState UGCAPIBoxCast(Vector3 halfExtents, Vector3 position, Vector3 rotation, Vector3 direction, float maxDistance, List<object> layerMaskList, bool includeTrigger, string hitEntitysName, StackContext stackContext) { }

	// RVA: 0x70387DC Offset: 0x70387DC VA: 0x70387DC
	public static EUGCFuncState UGCAPIBoxOverlap(Vector3 halfExtents, Vector3 position, Vector3 rotation, List<object> layerMaskList, bool includeTrigger, string hitEntitysName, StackContext stackContext) { }

	// RVA: 0x7038E54 Offset: 0x7038E54 VA: 0x7038E54
	public static EUGCFuncState UGCAPIBroadcastCustomEvent(long eventID, int targetSide, List<object> eventParams, StackContext stackContext) { }

	// RVA: 0x703929C Offset: 0x703929C VA: 0x703929C
	public static bool Dispatch2Server(UGCRuntime ugcRuntime, string entityID, long eventType, object[] args) { }

	// RVA: 0x7039354 Offset: 0x7039354 VA: 0x7039354
	public static EUGCFuncState UGCAPIBuyPremiumCommodity_Client(string itemCode, StackContext stackContext) { }

	// RVA: 0x703952C Offset: 0x703952C VA: 0x703952C
	public static EUGCFuncState UGCAPIBuyPremiumCommodity_ClientV2(string itemCode, int count, StackContext stackContext) { }

	// RVA: 0x703970C Offset: 0x703970C VA: 0x703970C
	public static EUGCFuncState UGCAPICameraMultiRaycast(Vector2 startPosition, float distance, List<object> layerMask, bool includeTrigger, string hitEntities, string hitPoints, string hitDistances, string hitNormals, StackContext stackContext) { }

	// RVA: 0x703A074 Offset: 0x703A074 VA: 0x703A074
	public static EUGCFuncState UGCAPICameraSingleRaycast(Vector2 startPosition, float distance, List<object> layerMask, bool includeTrigger, string hitEntity, string hitPosition, string hitDistance, string hitNormal, StackContext stackContext) { }

	// RVA: 0x703A684 Offset: 0x703A684 VA: 0x703A684
	public static EUGCFuncState UGCAPICameraTouchRay(Vector2 position, string worldPosition, string rayDirection, StackContext stackContext) { }

	// RVA: 0x703AA64 Offset: 0x703AA64 VA: 0x703AA64
	public static EUGCFuncState UGCAPICapsuleCast(float radius, float height, Vector3 position, Vector3 rotation, Vector3 direction, float maxDistance, List<object> layerMaskList, bool includeTrigger, string hitEntitysName, StackContext stackContext) { }

	// RVA: 0x703AE54 Offset: 0x703AE54 VA: 0x703AE54
	public static EUGCFuncState UGCAPICapsuleOverlap(float radius, float height, Vector3 position, Vector3 rotation, List<object> layerMaskList, bool includeTrigger, string hitEntitysName, StackContext stackContext) { }

	// RVA: 0x703B1DC Offset: 0x703B1DC VA: 0x703B1DC
	public static EUGCFuncState UGCAPICaptureScreenshot(string fileName, string statusCodeVarName, StackContext stackContext) { }

	// RVA: 0x703B3D4 Offset: 0x703B3D4 VA: 0x703B3D4
	public static EUGCFuncState UGCAPICCTMoveV2(UGCLogicEntity entity, Vector3 movement, StackContext stackContext) { }

	// RVA: 0x703B53C Offset: 0x703B53C VA: 0x703B53C
	public static EUGCFuncState UGCAPICCTTeleport(UGCLogicEntity entity, Vector3 targetPosition, StackContext stackContext) { }

	[IDTag(0)]
	// RVA: 0x703B6A4 Offset: 0x703B6A4 VA: 0x703B6A4
	public static EUGCFuncState UGCAPICeil(float value, StackContext stackContext) { }

	[IDTag(1)]
	// RVA: 0x703B7F0 Offset: 0x703B7F0 VA: 0x703B7F0
	public static EUGCFuncState UGCAPICeil(object value, StackContext stackContext) { }

	// RVA: 0x703B9A0 Offset: 0x703B9A0 VA: 0x703B9A0
	public static EUGCFuncState UGCAPIChangeAvatarPart(UGCLogicEntity avatarAbleEntity, string partName, StackContext stackContext) { }

	// RVA: 0x703BAE8 Offset: 0x703BAE8 VA: 0x703BAE8
	public static EUGCFuncState UGCAPICheckMapResourceDownloaded(string mapCode, string state, string progress, string errorCode, StackContext stackContext) { }

	// RVA: 0x703BDC8 Offset: 0x703BDC8 VA: 0x703BDC8
	public static EUGCFuncState UGCAPICheckUIHit(Vector2 position, bool includeNonColliderUI, StackContext stackContext) { }

	// RVA: 0x703C1F0 Offset: 0x703C1F0 VA: 0x703C1F0
	private static bool IsColliderUIHit(Vector3 screenPosition, Transform staticRoot, Transform dynamicRoot) { }

	// RVA: 0x703C35C Offset: 0x703C35C VA: 0x703C35C
	private static bool IsVisibleWidgetHit(Vector3 screenPosition, Camera uiCamera, Transform staticRoot, Transform dynamicRoot) { }

	// RVA: 0x703C810 Offset: 0x703C810 VA: 0x703C810
	private static bool IsUnderHudRoot(Transform panelTransform, Transform staticRoot, Transform dynamicRoot) { }

	// RVA: 0x703C9F4 Offset: 0x703C9F4 VA: 0x703C9F4
	private static bool TryGetPanelWorldPoint(Ray ray, UIPanel panel, out Vector3 worldPoint) { }

	// RVA: 0x703CCB0 Offset: 0x703CCB0 VA: 0x703CCB0
	private static bool IsVisibleInParentPanels(UIPanel panel, Vector3 worldPoint) { }

	// RVA: 0x703CE28 Offset: 0x703CE28 VA: 0x703CE28
	private static bool IsPointInWidgetGeometry(Vector3 worldPoint, UIWidget widget) { }

	// RVA: 0x703D0EC Offset: 0x703D0EC VA: 0x703D0EC
	private static bool IsPointInQuadBounds(Vector3 point, Vector3 bottomLeft, Vector3 topLeft, Vector3 topRight, Vector3 bottomRight) { }

	// RVA: 0x703D270 Offset: 0x703D270 VA: 0x703D270
	private static bool IsPointInTriangle(Vector3 point, Vector3 first, Vector3 second, Vector3 third) { }

	// RVA: 0x703D630 Offset: 0x703D630 VA: 0x703D630
	private static float Cross(Vector3 point, Vector3 first, Vector3 second) { }

	// RVA: 0x703D710 Offset: 0x703D710 VA: 0x703D710
	public static EUGCFuncState UGCAPICheckWardrobeResourceDownloadStatus(List<object> outfits, string errorCode, StackContext stackContext) { }

	// RVA: 0x703D8A4 Offset: 0x703D8A4 VA: 0x703D8A4
	private static EUGCFuncState CheckWardrobeResourceDownloadStatusByType(int type, List<object> outfits, string errorCode, StackContext stackContext) { }

	// RVA: 0x703DD70 Offset: 0x703DD70 VA: 0x703DD70
	private static bool AreValidWardrobeOutfitIDs(List<uint> outfitIDs, UIHUDUGC_WardrobeCollectionType type) { }

	// RVA: 0x703DE84 Offset: 0x703DE84 VA: 0x703DE84
	private static int GetWardrobeDownloadStatusCode(EDownloadContextState downloadState) { }

	// RVA: 0x703D7D0 Offset: 0x703D7D0 VA: 0x703D7D0
	public static EUGCFuncState UGCAPICheckWardrobeResourceDownloadStatus_V2(int type, List<object> outfits, string errorCode, StackContext stackContext) { }

	// RVA: 0x703DEF4 Offset: 0x703DEF4 VA: 0x703DEF4
	public static EUGCFuncState UGCAPIClamp(object value, object min, object max, StackContext stackContext) { }

	// RVA: 0x703E328 Offset: 0x703E328 VA: 0x703E328
	public static EUGCFuncState UGCAPIClearAllChildren(UGCLogicEntity parent, StackContext stackContext) { }

	// RVA: 0x703EF58 Offset: 0x703EF58 VA: 0x703EF58
	public static EUGCFuncState UGCAPIClearMaterialProperty(UGCLogicEntity target, StackContext stackContext) { }

	// RVA: 0x703F3E8 Offset: 0x703F3E8 VA: 0x703F3E8
	public static EUGCFuncState UGCAPIClearMemory(string errorCode, StackContext stackContext) { }

	// RVA: 0x703F824 Offset: 0x703F824 VA: 0x703F824
	public static EUGCFuncState UGCAPIClearSelection(UGCLogicEntity easyList, StackContext stackContext) { }

	// RVA: 0x703FB20 Offset: 0x703FB20 VA: 0x703FB20
	public static EUGCFuncState UGCAPICloneEntity(string entityVarName, UGCLogicEntity entityToClone, StackContext stackContext) { }

	// RVA: 0x70402BC Offset: 0x70402BC VA: 0x70402BC
	public static bool IsCloneableAndSupportTRS(UGCLogicEntity entityToClone) { }

	// RVA: 0x70403E4 Offset: 0x70403E4 VA: 0x70403E4
	private static UGCLogicEntity _UGCAPICloneEntityInternal(List<UGCEntityRepDataItem> refRedirectionRepItems, List<UGCLogicEntity> manualAwakeEntities, Dictionary<string, string> prefab2instanceMapping, UGCLogicEntity entityToClone, StackContext stackContext) { }

	// RVA: 0x7040BD0 Offset: 0x7040BD0 VA: 0x7040BD0
	private static void _FixEntityRefRedirection(List<UGCEntityRepDataItem> refRedirectionRepItems, Dictionary<string, string> prefab2instanceMapping, UGCRuntime ugcRuntime) { }

	// RVA: 0x7040EF4 Offset: 0x7040EF4 VA: 0x7040EF4
	private static void _ManualAwake(List<UGCLogicEntity> instances) { }

	// RVA: 0x7040FC8 Offset: 0x7040FC8 VA: 0x7040FC8
	public static EUGCFuncState UGCAPICloseChatHud(StackContext stackContext) { }

	// RVA: 0x70411E0 Offset: 0x70411E0 VA: 0x70411E0
	public static EUGCFuncState UGCAPICloseInGameWardrobe(string errorCode, StackContext stackContext) { }

	// RVA: 0x7041320 Offset: 0x7041320 VA: 0x7041320
	public static EUGCFuncState UGCAPICloseMapInteractionUI(bool hideOpenButtonWhenClosed, StackContext stackContext) { }

	// RVA: 0x70414E4 Offset: 0x70414E4 VA: 0x70414E4
	public static EUGCFuncState UGCAPIColorGet(int r, int g, int b, int a, StackContext stackContext) { }

	// RVA: 0x70415E4 Offset: 0x70415E4 VA: 0x70415E4
	public static EUGCFuncState UGCAPIColorGetChannel(int value, string colorR, string colorG, string colorB, string colorA, StackContext stackContext) { }

	// RVA: 0x704181C Offset: 0x704181C VA: 0x704181C
	public static EUGCFuncState UGCAPICos(float degree, StackContext stackContext) { }

	// RVA: 0x70418EC Offset: 0x70418EC VA: 0x70418EC
	public static EUGCFuncState UGCAPICreateAlongPathMotion(UGCLogicEntity targetEntity, UGCLogicEntity path, int style, float speed, bool tangentFacing, string entityVarName, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x7041ACC Offset: 0x7041ACC VA: 0x7041ACC
	public static EUGCFuncState UGCAPICreateBasicCamera(string entityVarName, StackContext stackContext) { }

	// RVA: 0x7041CF4 Offset: 0x7041CF4 VA: 0x7041CF4
	public static EUGCFuncState UGCAPICreateChatHud(StackContext stackContext) { }

	// RVA: 0x7041F9C Offset: 0x7041F9C VA: 0x7041F9C
	public static EUGCFuncState UGCAPICreateChatHud_V2(string createdEntity, StackContext stackContext) { }

	// RVA: 0x70421E0 Offset: 0x70421E0 VA: 0x70421E0
	public static bool CheckLocalPlayer(UGCLogicEntity ownerPlayer) { }

	// RVA: 0x7042240 Offset: 0x7042240 VA: 0x7042240
	public static EUGCFuncState UGCAPICreateCustomHudClient(string entityVarName, int hudID, StackContext stackContext) { }

	// RVA: 0x704259C Offset: 0x704259C VA: 0x704259C
	public static EUGCFuncState UGCAPICreateCustomHudClientV2(string entityVarName, string hudAssetID, StackContext stackContext) { }

	// RVA: 0x70429B0 Offset: 0x70429B0 VA: 0x70429B0
	public static EUGCFuncState UGCAPICreateCustomHudWidget(string entityVarName, int widgetType, UGCLogicEntity hudEntity, UGCLogicEntity parentWidget, StackContext stackContext) { }

	// RVA: 0x7042B58 Offset: 0x7042B58 VA: 0x7042B58
	public static EUGCFuncState UGCAPICreateEffectEntityClient(string entityVarName, string effectType, int loopType, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x7042CAC Offset: 0x7042CAC VA: 0x7042CAC
	public static EUGCFuncState UGCAPICreateEffectEntityNew(string entityVarName, UGCLogicEntity ownerPlayer, string effectType, StackContext stackContext) { }

	// RVA: 0x7042E68 Offset: 0x7042E68 VA: 0x7042E68
	public static EUGCFuncState UGCAPICreateEntity(string createdEntity, long typeID, UGCLogicEntity owner, int attribute, StackContext stackContext) { }

	// RVA: 0x704315C Offset: 0x704315C VA: 0x704315C
	public static EUGCFuncState UGCAPICreateEntityFromPrefab(string entityVarName, string targetPrefabID, StackContext stackContext) { }

	// RVA: 0x704339C Offset: 0x704339C VA: 0x704339C
	public static EUGCFuncState UGCAPICreateInternalHudClient(string entityVarName, long hudType, StackContext stackContext) { }

	// RVA: 0x7043718 Offset: 0x7043718 VA: 0x7043718
	private static UGCLogicEntity CreateInternalHudEntity(UGCRuntime runtime, long hudType) { }

	// RVA: 0x70439D8 Offset: 0x70439D8 VA: 0x70439D8
	public static EUGCFuncState UGCAPICreateLevelObject(string entityVarName, Vector3 spawnPostion, int itemID, StackContext stackContext) { }

	// RVA: 0x7043C10 Offset: 0x7043C10 VA: 0x7043C10
	public static EUGCFuncState UGCAPICreateLineRenderEntity(string entityVarName, List<object> points, string material, StackContext stackContext) { }

	// RVA: 0x7043F58 Offset: 0x7043F58 VA: 0x7043F58
	public static EUGCFuncState UGCAPICreateMapBitEntity(string entityVarName, UGCLogicEntity ownerPlayer, UGCLogicEntity targetEntity, StackContext stackContext) { }

	// RVA: 0x70442A8 Offset: 0x70442A8 VA: 0x70442A8
	public static EUGCFuncState UGCAPICreateMapIconEntity(string entityVarName, UGCLogicEntity ownerPlayer, string iconType, StackContext stackContext) { }

	// RVA: 0x70445F8 Offset: 0x70445F8 VA: 0x70445F8
	public static EUGCFuncState UGCAPICreatePlayableLookAt(UGCLogicEntity hostEntity, UGCLogicEntity targetEntity, Vector3 offset, int coordinateType, string entityVarName, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x70447E8 Offset: 0x70447E8 VA: 0x70447E8
	public static EUGCFuncState UGCAPICreatePlayablePosFollow(UGCLogicEntity hostEntity, UGCLogicEntity targetEntity, Vector3 offset, int coordinateType, string entityVarName, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x70449D8 Offset: 0x70449D8 VA: 0x70449D8
	public static EUGCFuncState UGCAPICreatePlayableTrajectory(UGCLogicEntity targetEntity, Vector3 initialVelocity, Vector3 acceleration, float maxDisplacement, string entityVarName, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x7044BE8 Offset: 0x7044BE8 VA: 0x7044BE8
	public static EUGCFuncState UGCAPICreateProjectileTrajectory(string entityVarName, Vector3 startPosition, Vector3 initialVelocity, string material, StackContext stackContext) { }

	// RVA: 0x7044FBC Offset: 0x7044FBC VA: 0x7044FBC
	public static EUGCFuncState UGCAPICreateRandomSeed(int seed, StackContext stackContext) { }

	// RVA: 0x7045080 Offset: 0x7045080 VA: 0x7045080
	public static EUGCFuncState UGCAPICreateSelfRelative(UGCLogicEntity targetEntity, long propID, object delta, List<object> controlPoints, int style, float duration, string entityVarName, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x70452A0 Offset: 0x70452A0 VA: 0x70452A0
	public static EUGCFuncState UGCAPICreateSelfRelativeFrame(UGCLogicEntity targetEntity, long propID, object delta, bool isSwitch, string entityVarName, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x7045488 Offset: 0x7045488 VA: 0x7045488
	public static EUGCFuncState UGCAPICreateSkeletonPartLookAtController(string entityVarName, UGCLogicEntity controlBone, UGCLogicEntity lookAt, StackContext stackContext) { }

	// RVA: 0x70455DC Offset: 0x70455DC VA: 0x70455DC
	public static EUGCFuncState UGCAPICreateSoundEntityClient(string entityVarName, string soundType, int loopType, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x70459B0 Offset: 0x70459B0 VA: 0x70459B0
	public static EUGCFuncState UGCAPICreateSoundEntityV2(string entityVarName, UGCLogicEntity ownerPlayer, string soundType, StackContext stackContext) { }

	// RVA: 0x7045D6C Offset: 0x7045D6C VA: 0x7045D6C
	public static EUGCFuncState UGCAPICreateSyncedAlongPathMotion(UGCLogicEntity targetEntity, UGCLogicEntity path, int style, List<object> curve, float duration, bool tangentFacing, bool autoPlay, string createdEntity, StackContext stackContext) { }

	// RVA: 0x7045F6C Offset: 0x7045F6C VA: 0x7045F6C
	public static EUGCFuncState UGCAPICreateTimeLine(string resID, bool autoPlay, string entityVarName, StackContext stackContext) { }

	// RVA: 0x70461A8 Offset: 0x70461A8 VA: 0x70461A8
	public static EUGCFuncState UGCAPICreateTimestampLocString(int timestamp, int style, StackContext stackContext) { }

	// RVA: 0x7046288 Offset: 0x7046288 VA: 0x7046288
	public static EUGCFuncState UGCAPICreateTrainingBot(string entityVarName, Vector3 position, int moveMode, Vector3 dir, StackContext stackContext) { }

	// RVA: 0x7046554 Offset: 0x7046554 VA: 0x7046554
	public static EUGCFuncState UGCAPICreateTweenV2(UGCLogicEntity targetEntity, long propID, object srcVal, object destVal, int style, List<object> controlPoints, float duration, string entityVarName, bool autoPlay, StackContext stackContext) { }

	// RVA: 0x7046778 Offset: 0x7046778 VA: 0x7046778
	public static EUGCFuncState UGCAPICreateUGCDamageNum(string value, int fontSize, int fontColor, int timeOfStay, UGCLogicEntity target, Vector3 offset, Vector2 randomRange, bool doTween, StackContext stackContext) { }

	// RVA: 0x7046940 Offset: 0x7046940 VA: 0x7046940
	public static EUGCFuncState UGCAPICreateUIWidgetFromPrefab(string entityVarName, string targetPrefabID, UGCLogicEntity hudEntity, UGCLogicEntity parentWidget, StackContext stackContext) { }

	// RVA: 0x7046BD8 Offset: 0x7046BD8 VA: 0x7046BD8
	public static EUGCFuncState UGCAPICurveEvaluate(List<object> curve, float time, StackContext stackContext) { }

	// RVA: 0x7046F08 Offset: 0x7046F08 VA: 0x7046F08
	public static EUGCFuncState UGCAPICustomUserEventLog(UGCLogicEntity player, List<object> keys, List<object> values, StackContext stackContext) { }

	// RVA: 0x70472B4 Offset: 0x70472B4 VA: 0x70472B4
	public static EUGCFuncState UGCAPIDeleteLocalDBSheetValue(string sheetName, string accountId, string key, string workshopCode, string errorCode, StackContext stackContext) { }

	// RVA: 0x70474AC Offset: 0x70474AC VA: 0x70474AC
	public static EUGCFuncState UGCAPIDestroyItem(int itemID, int count, StackContext stackContext) { }

	// RVA: 0x704764C Offset: 0x704764C VA: 0x704764C
	public static EUGCFuncState UGCAPIDisableAvatarPart(UGCLogicEntity avatarAbleEntity, string partName, StackContext stackContext) { }

	// RVA: 0x7047794 Offset: 0x7047794 VA: 0x7047794
	public static EUGCFuncState UGCAPIDispatchCustomEvent(long eventID, UGCLogicEntity targetEntity, List<object> eventParams, StackContext stackContext) { }

	// RVA: 0x7047A44 Offset: 0x7047A44 VA: 0x7047A44
	public static EUGCFuncState UGCAPIDispatchCustomEventV2(long eventID, UGCLogicEntity targetEntity, bool crossPlatform, List<object> eventParams, StackContext stackContext) { }

	// RVA: 0x7047D30 Offset: 0x7047D30 VA: 0x7047D30
	public static EUGCFuncState UGCAPIDispatchCustomEventV3(long eventID, UGCLogicEntity target, int targetSide, List<object> eventParams, StackContext stackContext) { }

	// RVA: 0x704813C Offset: 0x704813C VA: 0x704813C
	public static EUGCFuncState UGCAPIDispatchCustomEventV4(long eventID, UGCLogicEntity target, int targetSide, List<object> eventParams, StackContext stackContext) { }

	// RVA: 0x7048548 Offset: 0x7048548 VA: 0x7048548
	public static EUGCFuncState UGCAPIDispatchEventToPlayer(long eventID, UGCLogicEntity targetEntity, List<object> eventParams, UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x7048724 Offset: 0x7048724 VA: 0x7048724
	public static EUGCFuncState UGCAPIDownloadMapResource(string mapCode, string errorCode, StackContext stackContext) { }

	// RVA: 0x7048860 Offset: 0x7048860 VA: 0x7048860
	public static EUGCFuncState UGCAPIEmitParticles(UGCLogicEntity particleEmitter, int count, StackContext stackContext) { }

	// RVA: 0x7048AB0 Offset: 0x7048AB0 VA: 0x7048AB0
	public static EUGCFuncState UGCAPIEnableAvatarPart(UGCLogicEntity avatarAbleEntity, string partName, StackContext stackContext) { }

	// RVA: 0x7048BF8 Offset: 0x7048BF8 VA: 0x7048BF8
	public static EUGCFuncState UGCAPIEndCurrentPhase(StackContext stackContext) { }

	// RVA: 0x7048D28 Offset: 0x7048D28 VA: 0x7048D28
	public static EUGCFuncState UGCAPIEnterVehicle(UGCLogicEntity vehicle, StackContext stackContext) { }

	// RVA: 0x70490F0 Offset: 0x70490F0 VA: 0x70490F0
	public static EUGCFuncState UGCAPIEularAngleToVector3(Vector3 value, StackContext stackContext) { }

	// RVA: 0x7049218 Offset: 0x7049218 VA: 0x7049218
	public static EUGCFuncState UGCAPIEulerAngleToQuaternion(Vector3 value, StackContext stackContext) { }

	// RVA: 0x70492D4 Offset: 0x70492D4 VA: 0x70492D4
	public static EUGCFuncState UGCAPIExistScript(UGCLogicEntity entity, string scriptID, StackContext stackContext) { }

	// RVA: 0x70493A0 Offset: 0x70493A0 VA: 0x70493A0
	public static EUGCFuncState UGCAPIExitVehicle(StackContext stackContext) { }

	// RVA: 0x7049630 Offset: 0x7049630 VA: 0x7049630
	public static EUGCFuncState UGCAPIExponentiation(object leftValue, object rightValue, StackContext stackContext) { }

	// RVA: 0x70498C8 Offset: 0x70498C8 VA: 0x70498C8
	public static EUGCFuncState UGCAPIFeedbackToPersonaContent(string responseID, bool likeOrDislike, StackContext stackContext) { }

	// RVA: 0x70499F8 Offset: 0x70499F8 VA: 0x70499F8
	public static EUGCFuncState UGCAPIFilterEntities(object has, object not, object any, StackContext stackContext) { }

	// RVA: 0x7049B8C Offset: 0x7049B8C VA: 0x7049B8C
	private static void AddTypeOrListType(List<long> result, object value) { }

	// RVA: 0x7049F88 Offset: 0x7049F88 VA: 0x7049F88
	public static EUGCFuncState UGCAPIFindEntityByID(string entityID, StackContext stackContext) { }

	[IDTag(0)]
	// RVA: 0x704A034 Offset: 0x704A034 VA: 0x704A034
	public static EUGCFuncState UGCAPIFloor(float value, StackContext stackContext) { }

	[IDTag(1)]
	// RVA: 0x704A180 Offset: 0x704A180 VA: 0x704A180
	public static EUGCFuncState UGCAPIFloor(object value, StackContext stackContext) { }

	// RVA: 0x704A330 Offset: 0x704A330 VA: 0x704A330
	public static EUGCFuncState UGCAPIFormatStr(string content, List<object> paramArray, StackContext stackContext) { }

	// RVA: 0x704A4BC Offset: 0x704A4BC VA: 0x704A4BC
	private static string ConvertGoFormatToCSharp(string goFormat) { }

	// RVA: 0x704A5F8 Offset: 0x704A5F8 VA: 0x704A5F8
	public static EUGCFuncState UGCAPIGetAppearanceMaterial(UGCLogicEntity avatarAbleEntity, string group, string part, int slotOneBase, string outMaterial, string outSuccess, StackContext stackContext) { }

	// RVA: 0x704A9C0 Offset: 0x704A9C0 VA: 0x704A9C0
	public static EUGCFuncState UGCAPIGetBlackBoard(UGCLogicEntity bTree, string bBKey, string bBValue, StackContext stackContext) { }

	// RVA: 0x704AD44 Offset: 0x704AD44 VA: 0x704AD44
	public static EUGCFuncState UGCAPIGetBoundingBox(UGCLogicEntity target, string center, string size, StackContext stackContext) { }

	// RVA: 0x704B1E4 Offset: 0x704B1E4 VA: 0x704B1E4
	public static EUGCFuncState UGCAPIGetBTreeNodeParam(UGCLogicEntity node, string key, string value, StackContext stackContext) { }

	// RVA: 0x704B5AC Offset: 0x704B5AC VA: 0x704B5AC
	public static EUGCFuncState UGCAPIGetCameraPixelColor(Vector2 screenPosition, string color, StackContext stackContext) { }

	// RVA: 0x704BA94 Offset: 0x704BA94 VA: 0x704BA94
	private static int PackColor(Color32 color) { }

	// RVA: 0x704BAF4 Offset: 0x704BAF4 VA: 0x704BAF4
	public static EUGCFuncState UGCAPIGetCell(UGCLogicEntity easyList, int dataIndex, StackContext stackContext) { }

	// RVA: 0x704BCDC Offset: 0x704BCDC VA: 0x704BCDC
	public static EUGCFuncState UGCAPIGetChildByIndex(UGCLogicEntity parent, int index, StackContext stackContext) { }

	// RVA: 0x704C078 Offset: 0x704C078 VA: 0x704C078
	public static EUGCFuncState UGCAPIGetChildByName(UGCLogicEntity parent, string entityName, StackContext stackContext) { }

	// RVA: 0x704C4F0 Offset: 0x704C4F0 VA: 0x704C4F0
	public static EUGCFuncState UGCAPIGetChildren(UGCLogicEntity parent, StackContext stackContext) { }

	// RVA: 0x704CBA8 Offset: 0x704CBA8 VA: 0x704CBA8
	public static EUGCFuncState UGCAPIGetClientRegion(StackContext stackContext) { }

	// RVA: 0x704CC84 Offset: 0x704CC84 VA: 0x704CC84
	public static EUGCFuncState UGCAPIGetCurrentCamera(UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x704CD74 Offset: 0x704CD74 VA: 0x704CD74
	public static EUGCFuncState UGCAPIGetCurrentNewCameraForClinet(StackContext stackContext) { }

	// RVA: 0x704D0F0 Offset: 0x704D0F0 VA: 0x704D0F0
	public static EUGCFuncState UGCAPIGetCustomCameraCullingMask(UGCLogicEntity basicCamera, StackContext stackContext) { }

	// RVA: 0x704D2E8 Offset: 0x704D2E8 VA: 0x704D2E8
	public static EUGCFuncState UGCAPIGetCustomPlayerState(UGCLogicEntity customPlayerEntity, string isSuccessVarName, string stateVarName, StackContext stackContext) { }

	// RVA: 0x704D580 Offset: 0x704D580 VA: 0x704D580
	public static EUGCFuncState UGCAPIGetCustomUIWidget(UGCLogicEntity hudEntity, int widgetID, StackContext stackContext) { }

	// RVA: 0x704D914 Offset: 0x704D914 VA: 0x704D914
	public static EUGCFuncState UGCAPIGetDefaultUIPosition(int target, string enable, string position, string size, StackContext stackContext) { }

	[IDTag(0)]
	// RVA: 0x704DBE4 Offset: 0x704DBE4 VA: 0x704DBE4
	public static EUGCFuncState UGCAPIGetFriendInfo(string friendUUID, string status, string affinity, string lastOnline, string nickname, StackContext stackContext) { }

	[IDTag(1)]
	// RVA: 0x704DCA0 Offset: 0x704DCA0 VA: 0x704DCA0
	public static EUGCFuncState UGCAPIGetFriendInfo(string friendUUID, string status, string affinity, string lastOnline, StackContext stackContext) { }

	// RVA: 0x704DD54 Offset: 0x704DD54 VA: 0x704DD54
	public static EUGCFuncState UGCAPIGetFriendOutfit(string friendUUID, string status, string clothIDs, string avatarID, StackContext stackContext) { }

	// RVA: 0x704DE08 Offset: 0x704DE08 VA: 0x704DE08
	public static EUGCFuncState UGCAPIGetFriendOutfitBatch(IList list_FriendUUID, string status, string clothMap, string avataridMap, StackContext stackContext) { }

	// RVA: 0x704DEB4 Offset: 0x704DEB4 VA: 0x704DEB4
	public static EUGCFuncState UGCAPIGetFriends(StackContext stackContext) { }

	// RVA: 0x704E1F4 Offset: 0x704E1F4 VA: 0x704E1F4
	public static EUGCFuncState UGCAPIGetGlobalEntity(StackContext stackContext) { }

	// RVA: 0x704E374 Offset: 0x704E374 VA: 0x704E374
	public static EUGCFuncState UGCAPIGetGlobalSleepThreshold(StackContext stackContext) { }

	// RVA: 0x704E420 Offset: 0x704E420 VA: 0x704E420
	public static EUGCFuncState UGCAPIGetGyroscopeGravity(StackContext stackContext) { }

	// RVA: 0x704E530 Offset: 0x704E530 VA: 0x704E530
	public static EUGCFuncState UGCAPIGetGyroscopeOrientation(StackContext stackContext) { }

	// RVA: 0x704E640 Offset: 0x704E640 VA: 0x704E640
	public static EUGCFuncState UGCAPIGetGyroscopeRotationRate(StackContext stackContext) { }

	// RVA: 0x704E750 Offset: 0x704E750 VA: 0x704E750
	public static EUGCFuncState UGCAPIGetGyroscopeRotationUnbiased(StackContext stackContext) { }

	// RVA: 0x704E860 Offset: 0x704E860 VA: 0x704E860
	public static EUGCFuncState UGCAPIGetLoadedScenes(StackContext stackContext) { }

	// RVA: 0x704EBC0 Offset: 0x704EBC0 VA: 0x704EBC0
	public static EUGCFuncState UGCAPIGetLocalAimDirection(StackContext stackContext) { }

	// RVA: 0x704EDA8 Offset: 0x704EDA8 VA: 0x704EDA8
	public static EUGCFuncState UGCAPIGetLocalLanguage(StackContext stackContext) { }

	// RVA: 0x704EE58 Offset: 0x704EE58 VA: 0x704EE58
	public static EUGCFuncState UGCAPIGetLocalOwnedBackpackSkin(StackContext stackContext) { }

	// RVA: 0x704F230 Offset: 0x704F230 VA: 0x704F230
	public static EUGCFuncState UGCAPIGetLocalOwnedEmotes(StackContext stackContext) { }

	// RVA: 0x704F5C8 Offset: 0x704F5C8 VA: 0x704F5C8
	public static EUGCFuncState UGCAPIGetLocalOwnedOutfit(StackContext stackContext) { }

	// RVA: 0x704FAB4 Offset: 0x704FAB4 VA: 0x704FAB4
	public static EUGCFuncState UGCAPIGetLocalOwnedVehicleSkin(StackContext stackContext) { }

	// RVA: 0x704FE4C Offset: 0x704FE4C VA: 0x704FE4C
	public static EUGCFuncState UGCAPIGetLocalOwnedWeaponSkin(StackContext stackContext) { }

	// RVA: 0x70501E4 Offset: 0x70501E4 VA: 0x70501E4
	public static EUGCFuncState UGCAPIGetLocalTimestamp(StackContext stackContext) { }

	// RVA: 0x705031C Offset: 0x705031C VA: 0x705031C
	public static EUGCFuncState UGCAPIGetLocalTimestampMs(StackContext stackContext) { }

	// RVA: 0x7050454 Offset: 0x7050454 VA: 0x7050454
	public static EUGCFuncState UGCAPIGetMapInteractionUICommentState(StackContext stackContext) { }

	// RVA: 0x7050570 Offset: 0x7050570 VA: 0x7050570
	public static EUGCFuncState UGCAPIGetMapInteractionUILikeState(StackContext stackContext) { }

	// RVA: 0x705068C Offset: 0x705068C VA: 0x705068C
	public static EUGCFuncState UGCAPIGetMapInteractionUISubscribeState(StackContext stackContext) { }

	// RVA: 0x70507A8 Offset: 0x70507A8 VA: 0x70507A8
	public static EUGCFuncState UGCAPIGetMicrophoneVolume(string volume, string status, StackContext stackContext) { }

	// RVA: 0x7050998 Offset: 0x7050998 VA: 0x7050998
	public static EUGCFuncState UGCAPIGetMountPoint(UGCLogicEntity target, string name, StackContext stackContext) { }

	// RVA: 0x7050AC8 Offset: 0x7050AC8 VA: 0x7050AC8
	public static EUGCFuncState UGCAPIGetParent(UGCLogicEntity child, StackContext stackContext) { }

	// RVA: 0x7050E48 Offset: 0x7050E48 VA: 0x7050E48
	public static EUGCFuncState UGCAPIGetPlayerMiniMap(UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x7050FB0 Offset: 0x7050FB0 VA: 0x7050FB0
	public static EUGCFuncState UGCAPIGetPremiumExpireDate_Client(string result, string status, StackContext stackContext) { }

	// RVA: 0x705119C Offset: 0x705119C VA: 0x705119C
	public static EUGCFuncState UGCAPIGetRenderQuality(StackContext stackContext) { }

	// RVA: 0x7051270 Offset: 0x7051270 VA: 0x7051270
	public static EUGCFuncState UGCAPIGetRenderResolution(StackContext stackContext) { }

	// RVA: 0x70512F8 Offset: 0x70512F8 VA: 0x70512F8
	public static EUGCFuncState UGCAPIGetReplicationData(UGCLogicEntity targetEntity, long propertyIndex, StackContext stackContext) { }

	// RVA: 0x7051A4C Offset: 0x7051A4C VA: 0x7051A4C
	public static EUGCFuncState UGCAPIGetResultFromCurve(long propType, object srcValue, object destVal, List<object> curve, float time, StackContext stackContext) { }

	// RVA: 0x70526D8 Offset: 0x70526D8 VA: 0x70526D8
	public static EUGCFuncState UGCAPIGetScreenTouchCount(StackContext stackContext) { }

	// RVA: 0x7052944 Offset: 0x7052944 VA: 0x7052944
	public static EUGCFuncState UGCAPIGetSelectedDataIndexs(UGCLogicEntity easyList, StackContext stackContext) { }

	// RVA: 0x7052B38 Offset: 0x7052B38 VA: 0x7052B38
	public static EUGCFuncState UGCAPIGetSleepThreshold(UGCLogicEntity rigidbodyObject, StackContext stackContext) { }

	// RVA: 0x7052D9C Offset: 0x7052D9C VA: 0x7052D9C
	public static EUGCFuncState UGCAPIGetTotalMemory(StackContext stackContext) { }

	// RVA: 0x7052E24 Offset: 0x7052E24 VA: 0x7052E24
	public static EUGCFuncState UGCAPIGetTouchInfo(int index, string position, string delta, string duration, StackContext stackContext) { }

	// RVA: 0x7053224 Offset: 0x7053224 VA: 0x7053224
	public static EUGCFuncState UGCAPIGetType(object variable, StackContext stackContext) { }

	// RVA: 0x70532CC Offset: 0x70532CC VA: 0x70532CC
	public static EUGCFuncState UGCAPIGetTypeName(object variable, StackContext stackContext) { }

	// RVA: 0x7053444 Offset: 0x7053444 VA: 0x7053444
	public static EUGCFuncState UGCAPIGetUserAcceleration(StackContext stackContext) { }

	// RVA: 0x70534B8 Offset: 0x70534B8 VA: 0x70534B8
	public static EUGCFuncState UGCAPIGetVisibleDataRange(UGCLogicEntity easyList, StackContext stackContext) { }

	// RVA: 0x704D640 Offset: 0x704D640 VA: 0x704D640
	public static EUGCFuncState UGCAPIGetWidgetFromCustomHud(UGCLogicEntity ownerPlayer, UGCLogicEntity hudEntity, int widgetID, StackContext stackContext) { }

	// RVA: 0x7053630 Offset: 0x7053630 VA: 0x7053630
	public static EUGCFuncState UGCAPIGetWidgetFromCustomHudByString(UGCLogicEntity ownerPlayer, UGCLogicEntity hudEntity, string widgetPathOrName, StackContext stackContext) { }

	// RVA: 0x70538DC Offset: 0x70538DC VA: 0x70538DC
	public static EUGCFuncState UGCAPIHasComponent(UGCLogicEntity target, long typeID, StackContext stackContext) { }

	// RVA: 0x7053A68 Offset: 0x7053A68 VA: 0x7053A68
	public static EUGCFuncState UGCAPIHasTag(UGCLogicEntity targetEntity, string customTag, StackContext stackContext) { }

	// RVA: 0x7053B98 Offset: 0x7053B98 VA: 0x7053B98
	public static EUGCFuncState UGCAPIInstantiatePrefab(string entityVarName, string targetPrefabID, bool async, StackContext stackContext) { }

	// RVA: 0x7053E1C Offset: 0x7053E1C VA: 0x7053E1C
	public static EUGCFuncState UGCAPIIntToFloat(int value, StackContext stackContext) { }

	// RVA: 0x7053EE0 Offset: 0x7053EE0 VA: 0x7053EE0
	public static EUGCFuncState UGCAPIIsDataVisible(UGCLogicEntity easyList, int dataIndex, StackContext stackContext) { }

	// RVA: 0x705401C Offset: 0x705401C VA: 0x705401C
	public static EUGCFuncState UGCAPIIsEntityInsideBox(UGCLogicEntity entity, Vector3 centerPos, float length, float width, float height, Vector3 eulerAngles, StackContext stackContext) { }

	// RVA: 0x7054888 Offset: 0x7054888 VA: 0x7054888
	public static EUGCFuncState UGCAPIIsEntityInsideCylinder(UGCLogicEntity entity, Vector3 centerPos, float radius, float height, Vector3 eulerAngles, StackContext stackContext) { }

	// RVA: 0x70546B0 Offset: 0x70546B0 VA: 0x70546B0
	public static Tuple2<Vector3, bool> UGCAPIGetEntityPosition(UGCLogicEntity entity) { }

	// RVA: 0x7054F3C Offset: 0x7054F3C VA: 0x7054F3C
	public static EUGCFuncState UGCAPIIsEntityInsideSector(UGCLogicEntity entity, Vector3 centerPos, float radius, float cutRadius, float height, float angle, Vector3 eulerAngles, StackContext stackContext) { }

	// RVA: 0x705587C Offset: 0x705587C VA: 0x705587C
	public static Vector3 ProjectOnPlane(Vector3 vec, Vector3 planeNormal) { }

	// RVA: 0x70559EC Offset: 0x70559EC VA: 0x70559EC
	public static EUGCFuncState UGCAPIIsEntityInsideSphere(UGCLogicEntity entity, Vector3 centerPos, float radius, StackContext stackContext) { }

	// RVA: 0x7055DB0 Offset: 0x7055DB0 VA: 0x7055DB0
	public static EUGCFuncState UGCAPIIsFriend(UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x705602C Offset: 0x705602C VA: 0x705602C
	public static EUGCFuncState UGCAPIIsNil(object obj, StackContext stackContext) { }

	// RVA: 0x7056128 Offset: 0x7056128 VA: 0x7056128
	public static EUGCFuncState UGCAPIIsPremium_Client(string status, string result, StackContext stackContext) { }

	// RVA: 0x7056314 Offset: 0x7056314 VA: 0x7056314
	public static EUGCFuncState UGCAPIIsSleeping(UGCLogicEntity rigidbodyObject, StackContext stackContext) { }

	// RVA: 0x705657C Offset: 0x705657C VA: 0x705657C
	public static EUGCFuncState UGCAPIIsSubClassOf(object variable, long compareType, StackContext stackContext) { }

	// RVA: 0x705670C Offset: 0x705670C VA: 0x705670C
	public static EUGCFuncState UGCAPIJSONDecode(string json, string data, string status, StackContext stackContext) { }

	// RVA: 0x7056880 Offset: 0x7056880 VA: 0x7056880
	private static void WriteJsonOutput(StackContext context, string name, long type, object value) { }

	// RVA: 0x7056980 Offset: 0x7056980 VA: 0x7056980
	public static EUGCFuncState UGCAPIJSONEncode(object data, string json, string status, StackContext stackContext) { }

	// RVA: 0x7056AF4 Offset: 0x7056AF4 VA: 0x7056AF4
	public static EUGCFuncState UGCAPILerp(float valueA, float valueB, float valueT, StackContext stackContext) { }

	// RVA: 0x7056C00 Offset: 0x7056C00 VA: 0x7056C00
	public static EUGCFuncState UGCAPILerpVector3(Vector3 a, Vector3 b, float ratio, StackContext stackContext) { }

	// RVA: 0x7056D18 Offset: 0x7056D18 VA: 0x7056D18
	public static EUGCFuncState UGCAPIListAppend(List<object> listValue, object elementValue, StackContext stackContext) { }

	// RVA: 0x7056FEC Offset: 0x7056FEC VA: 0x7056FEC
	public static EUGCFuncState UGCAPIListAppendRange(List<object> listValue, List<object> contentList, StackContext stackContext) { }

	// RVA: 0x70570F8 Offset: 0x70570F8 VA: 0x70570F8
	public static EUGCFuncState UGCAPIListClear(List<object> listValue, StackContext stackContext) { }

	// RVA: 0x70572CC Offset: 0x70572CC VA: 0x70572CC
	public static EUGCFuncState UGCAPIListClone(List<object> listValue, StackContext stackContext) { }

	// RVA: 0x7057494 Offset: 0x7057494 VA: 0x7057494
	public static EUGCFuncState UGCAPIListContains(List<object> listValue, object elementValue, StackContext stackContext) { }

	// RVA: 0x7057580 Offset: 0x7057580 VA: 0x7057580
	public static EUGCFuncState UGCAPIListFindMax(List<object> value, string result, string resultValue, StackContext stackContext) { }

	// RVA: 0x705796C Offset: 0x705796C VA: 0x705796C
	public static EUGCFuncState UGCAPIListFindMin(List<object> value, string result, string resultValue, StackContext stackContext) { }

	// RVA: 0x7057D58 Offset: 0x7057D58 VA: 0x7057D58
	public static EUGCFuncState UGCAPIListGetElement(List<object> listValue, int index, StackContext stackContext) { }

	// RVA: 0x7057F20 Offset: 0x7057F20 VA: 0x7057F20
	public static EUGCFuncState UGCAPIListIndexOf(List<object> listValue, object elementValue, StackContext stackContext) { }

	// RVA: 0x705800C Offset: 0x705800C VA: 0x705800C
	public static EUGCFuncState UGCAPIListInsert(List<object> listValue, int index, object elementValue, StackContext stackContext) { }

	// RVA: 0x70581E4 Offset: 0x70581E4 VA: 0x70581E4
	public static EUGCFuncState UGCAPIListIsEqual(List<object> leftValue, List<object> rightValue, StackContext stackContext) { }

	// RVA: 0x70582EC Offset: 0x70582EC VA: 0x70582EC
	private static bool CompareArray(List<object> leftArray, List<object> rightArray) { }

	// RVA: 0x7058448 Offset: 0x7058448 VA: 0x7058448
	public static EUGCFuncState UGCAPIListLastIndexOf(List<object> listValue, object elementValue, StackContext stackContext) { }

	// RVA: 0x7058548 Offset: 0x7058548 VA: 0x7058548
	public static EUGCFuncState UGCAPIListLength(List<object> listValue, StackContext stackContext) { }

	// RVA: 0x7058614 Offset: 0x7058614 VA: 0x7058614
	public static EUGCFuncState UGCAPIListRemove(List<object> listValue, object elementValue, StackContext stackContext) { }

	// RVA: 0x7058708 Offset: 0x7058708 VA: 0x7058708
	public static EUGCFuncState UGCAPIListRemoveAt(List<object> listValue, int index, StackContext stackContext) { }

	// RVA: 0x70588DC Offset: 0x70588DC VA: 0x70588DC
	public static EUGCFuncState UGCAPIListReverse(List<object> listValue, StackContext stackContext) { }

	// RVA: 0x7056F40 Offset: 0x7056F40 VA: 0x7056F40
	private static void NotifyListChanged(IList listValue, StackContext stackContext) { }

	// RVA: 0x7058AA0 Offset: 0x7058AA0 VA: 0x7058AA0
	public static EUGCFuncState UGCAPIListSetElement(List<object> listValue, int index, object elementValue, StackContext stackContext) { }

	// RVA: 0x7058E30 Offset: 0x7058E30 VA: 0x7058E30
	public static EUGCFuncState UGCAPIListShuffle(List<object> listValue, StackContext stackContext) { }

	// RVA: 0x7058FDC Offset: 0x7058FDC VA: 0x7058FDC
	private static void ListShuffle(List<object> list) { }

	// RVA: 0x705915C Offset: 0x705915C VA: 0x705915C
	public static EUGCFuncState UGCAPILoadScene(string sceneGUID, StackContext stackContext) { }

	// RVA: 0x7059280 Offset: 0x7059280 VA: 0x7059280
	private static EFPAIPBFPCG GetOfflineSceneBuilder(StackContext stackContext, string apiName) { }

	// RVA: 0x7059434 Offset: 0x7059434 VA: 0x7059434
	public static EUGCFuncState UGCAPILocalObserver(StackContext stackContext) { }

	// RVA: 0x70595A0 Offset: 0x70595A0 VA: 0x70595A0
	public static EUGCFuncState UGCAPILocalPlayer(StackContext stackContext) { }

	// RVA: 0x70596FC Offset: 0x70596FC VA: 0x70596FC
	public static EUGCFuncState UGCAPILockPlayerUIDefault(StackContext stackContext) { }

	// RVA: 0x70598E4 Offset: 0x70598E4 VA: 0x70598E4
	public static EUGCFuncState UGCAPILog(object baseValue, object realNumber, StackContext stackContext) { }

	// RVA: 0x7059BA4 Offset: 0x7059BA4 VA: 0x7059BA4
	public static EUGCFuncState UGCAPILookRotation(Vector3 forward, Vector3 upward, StackContext stackContext) { }

	// RVA: 0x7059C84 Offset: 0x7059C84 VA: 0x7059C84
	public static EUGCFuncState UGCAPIMapClear(SimpleMap mapValue, StackContext stackContext) { }

	// RVA: 0x7059D04 Offset: 0x7059D04 VA: 0x7059D04
	public static EUGCFuncState UGCAPIMapContainKey(SimpleMap mapValue, object key, StackContext stackContext) { }

	// RVA: 0x7059DE4 Offset: 0x7059DE4 VA: 0x7059DE4
	public static EUGCFuncState UGCAPIMapGetAllKeys(SimpleMap mapValue, StackContext stackContext) { }

	// RVA: 0x7059F0C Offset: 0x7059F0C VA: 0x7059F0C
	public static EUGCFuncState UGCAPIMapGetLength(SimpleMap mapValue, StackContext stackContext) { }

	// RVA: 0x7059FB4 Offset: 0x7059FB4 VA: 0x7059FB4
	public static EUGCFuncState UGCAPIMapGetValue(SimpleMap mapValue, object key, StackContext stackContext) { }

	// RVA: 0x705A130 Offset: 0x705A130 VA: 0x705A130
	public static EUGCFuncState UGCAPIMapRemoveValue(SimpleMap mapValue, object key, StackContext stackContext) { }

	// RVA: 0x705A1C8 Offset: 0x705A1C8 VA: 0x705A1C8
	public static EUGCFuncState UGCAPIMapSetValue(SimpleMap mapValue, object key, object value, StackContext stackContext) { }

	// RVA: 0x705A340 Offset: 0x705A340 VA: 0x705A340
	public static EUGCFuncState UGCAPIMax(object value1, object value2, StackContext stackContext) { }

	// RVA: 0x705A724 Offset: 0x705A724 VA: 0x705A724
	public static EUGCFuncState UGCAPIMin(object value1, object value2, StackContext stackContext) { }

	// RVA: 0x705AB0C Offset: 0x705AB0C VA: 0x705AB0C
	public static EUGCFuncState UGCAPIModifyAdditionalWardrobeOutfit(List<object> outfits, int sortType, string errorCode, StackContext stackContext) { }

	// RVA: 0x705ACC4 Offset: 0x705ACC4 VA: 0x705ACC4
	private static EUGCFuncState ModifyAdditionalWardrobeOutfitByType(int type, List<object> outfits, int sortType, string errorCode, StackContext stackContext) { }

	// RVA: 0x703DB44 Offset: 0x703DB44 VA: 0x703DB44
	private static bool TryConvertWardrobeOutfits(List<object> outfits, out List<uint> outfitIDs) { }

	// RVA: 0x705B1BC Offset: 0x705B1BC VA: 0x705B1BC
	private static bool TryConvertWardrobeOutfitID(object outfit, out uint outfitID) { }

	// RVA: 0x705ABE4 Offset: 0x705ABE4 VA: 0x705ABE4
	public static EUGCFuncState UGCAPIModifyAdditionalWardrobeOutfit_V2(int type, List<object> outfits, int sortType, string errorCode, StackContext stackContext) { }

	// RVA: 0x705B4FC Offset: 0x705B4FC VA: 0x705B4FC
	public static EUGCFuncState UGCAPIMovePosition(UGCLogicEntity rigidbodyObject, Vector3 position, StackContext stackContext) { }

	// RVA: 0x705B774 Offset: 0x705B774 VA: 0x705B774
	public static EUGCFuncState UGCAPIMoveRotation(UGCLogicEntity rigidbodyObject, Quaternion rotation, StackContext stackContext) { }

	// RVA: 0x705B9F8 Offset: 0x705B9F8 VA: 0x705B9F8
	public static EUGCFuncState UGCAPIMultiplyQuaternion(Quaternion left, Quaternion right, StackContext stackContext) { }

	// RVA: 0x705BB44 Offset: 0x705BB44 VA: 0x705BB44
	public static EUGCFuncState UGCAPIMultiRaycast(Vector3 startPos, Vector3 direction, float distance, List<object> layerMaskList, bool includeTrigger, string hitEntityName, string hitPositionName, string hitDistanceName, string hitNormalName, StackContext stackContext) { }

	// RVA: 0x705C380 Offset: 0x705C380 VA: 0x705C380
	public static EUGCFuncState UGCAPINegate(object value, StackContext stackContext) { }

	// RVA: 0x705C584 Offset: 0x705C584 VA: 0x705C584
	public static EUGCFuncState UGCAPINewList(int length, int capacity, StackContext stackContext) { }

	// RVA: 0x705CA54 Offset: 0x705CA54 VA: 0x705CA54
	public static EUGCFuncState UGCAPINewMap(StackContext stackContext) { }

	// RVA: 0x705CB10 Offset: 0x705CB10 VA: 0x705CB10
	public static EUGCFuncState UGCAPINewTweenCurveV2(List<object> controlPoints, StackContext stackContext) { }

	// RVA: 0x705CB88 Offset: 0x705CB88 VA: 0x705CB88
	public static EUGCFuncState UGCAPINewVector(float x, float y, float z, StackContext stackContext) { }

	// RVA: 0x705CC30 Offset: 0x705CC30 VA: 0x705CC30
	public static EUGCFuncState UGCAPINewVector2(float x, float y, StackContext stackContext) { }

	// RVA: 0x705CCC0 Offset: 0x705CCC0 VA: 0x705CCC0
	public static EUGCFuncState UGCAPINext(object value, int min, int max, StackContext stackContext) { }

	// RVA: 0x705CDF4 Offset: 0x705CDF4 VA: 0x705CDF4
	public static EUGCFuncState UGCAPINot(bool value, StackContext stackContext) { }

	// RVA: 0x705CE6C Offset: 0x705CE6C VA: 0x705CE6C
	public static EUGCFuncState UGCAPINotifyIconAnimation(string icon, int color, Vector2 scale, Vector2 startPosition, Vector2 startRange, Vector2 endPosition, Vector2 endRange, float speed, StackContext stackContext) { }

	// RVA: 0x705D1A4 Offset: 0x705D1A4 VA: 0x705D1A4
	public static EUGCFuncState UGCAPINotifyPauseAnimation(object player, bool isPause, StackContext stackContext) { }

	// RVA: 0x705D298 Offset: 0x705D298 VA: 0x705D298
	public static EUGCFuncState UGCAPINotifyPlayEmote(object player, string emoteType, StackContext stackContext) { }

	// RVA: 0x705D3B0 Offset: 0x705D3B0 VA: 0x705D3B0
	public static EUGCFuncState UGCAPINotifyShowTips(UGCLogicEntity player, object text, int color, int duration, StackContext stackContext) { }

	// RVA: 0x705D6C0 Offset: 0x705D6C0 VA: 0x705D6C0
	public static EUGCFuncState UGCAPINumToString(object value, string format, StackContext stackContext) { }

	// RVA: 0x705D9F8 Offset: 0x705D9F8 VA: 0x705D9F8
	public static EUGCFuncState UGCAPIOpenInGameWardrobe(string errorCode, StackContext stackContext) { }

	// RVA: 0x705DB24 Offset: 0x705DB24 VA: 0x705DB24
	public static EUGCFuncState UGCAPIOpenMapInteractionUI(bool hideOpenButtonWhenClosed, StackContext stackContext) { }

	// RVA: 0x705DD2C Offset: 0x705DD2C VA: 0x705DD2C
	public static EUGCFuncState UGCAPIOpenPremiumCenter_Client(string status, StackContext stackContext) { }

	// RVA: 0x705DEA0 Offset: 0x705DEA0 VA: 0x705DEA0
	public static EUGCFuncState UGCAPIOpenPremiumStore_Client(StackContext stackContext) { }

	// RVA: 0x705DF98 Offset: 0x705DF98 VA: 0x705DF98
	public static EUGCFuncState UGCAPIPasteComponent(UGCLogicEntity source, UGCLogicEntity target, long componentType, string isSuc, StackContext stackContext) { }

	// RVA: 0x705E130 Offset: 0x705E130 VA: 0x705E130
	public static EUGCFuncState UGCAPIPauseAnimationByController(UGCLogicEntity animationControllerAble, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x705E868 Offset: 0x705E868 VA: 0x705E868
	public static EUGCFuncState UGCAPIPauseCharacterAnimationClip(UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x705EB34 Offset: 0x705EB34 VA: 0x705EB34
	public static EUGCFuncState UGCAPIPauseGame(StackContext stackContext) { }

	// RVA: 0x705EC2C Offset: 0x705EC2C VA: 0x705EC2C
	public static EUGCFuncState UGCAPIPausePlayable(object playableEntities, StackContext stackContext) { }

	// RVA: 0x705F09C Offset: 0x705F09C VA: 0x705F09C
	public static EUGCFuncState UGCAPIPausePlayerdataAnimationByController(UGCLogicEntity player, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x705F260 Offset: 0x705F260 VA: 0x705F260
	public static EUGCFuncState UGCAPIPauseSoundEntityV2(object soundEntity, StackContext stackContext) { }

	// RVA: 0x705F528 Offset: 0x705F528 VA: 0x705F528
	public static EUGCFuncState UGCAPIPlayAnimationByController(UGCLogicEntity animationControllerAble, string stateName, float playSpeed, int overrideLoopMode, StackContext stackContext) { }

	// RVA: 0x705F80C Offset: 0x705F80C VA: 0x705F80C
	public static EUGCFuncState UGCAPIPlayCharacterAnimationClip(UGCLogicEntity player, string clipID, bool isLooping, StackContext stackContext) { }

	// RVA: 0x705FA58 Offset: 0x705FA58 VA: 0x705FA58
	public static EUGCFuncState UGCAPIPlayCharacterAnimationClipOverride(UGCLogicEntity player, string clipID, bool isLooping, bool overrideGamePlayControl, StackContext stackContext) { }

	// RVA: 0x705FCAC Offset: 0x705FCAC VA: 0x705FCAC
	public static EUGCFuncState UGCAPIPlayCustomCameraShake(Vector3 axisOffset, float amplitude, float frequency, int fadeIn, int fadeOut, int durationMs, StackContext stackContext) { }

	// RVA: 0x705FEAC Offset: 0x705FEAC VA: 0x705FEAC
	public static EUGCFuncState UGCAPIPlayEmote(object player, int emoteID, StackContext stackContext) { }

	// RVA: 0x7060014 Offset: 0x7060014 VA: 0x7060014
	public static EUGCFuncState UGCAPIPlayOneShotSound(string resource, float volume, StackContext stackContext) { }

	// RVA: 0x70600C4 Offset: 0x70600C4 VA: 0x70600C4
	public static EUGCFuncState UGCAPIPlayOneShotSoundV2(string resource, float speed, StackContext stackContext) { }

	// RVA: 0x7060190 Offset: 0x7060190 VA: 0x7060190
	public static EUGCFuncState UGCAPIPlayPlayable(object playableEntities, bool reset, StackContext stackContext) { }

	// RVA: 0x70606B4 Offset: 0x70606B4 VA: 0x70606B4
	internal static void PlayPlayerdataAnimation(UGCPlayerBridge playerBridge, string stateName, float playSpeed, int overrideLoopMode) { }

	// RVA: 0x7060818 Offset: 0x7060818 VA: 0x7060818
	public static EUGCFuncState UGCAPIPlayPlayerdataAnimationByController(UGCLogicEntity player, string stateName, float playSpeed, int overrideLoopMode, StackContext stackContext) { }

	// RVA: 0x7060914 Offset: 0x7060914 VA: 0x7060914
	public static EUGCFuncState UGCAPIPlayStoredVoiceFromPersona(long chatID, StackContext stackContext) { }

	// RVA: 0x7060A28 Offset: 0x7060A28 VA: 0x7060A28
	public static EUGCFuncState UGCAPIPrintError(object context, StackContext stackContext) { }

	// RVA: 0x7060B6C Offset: 0x7060B6C VA: 0x7060B6C
	public static EUGCFuncState UGCAPIPrintString(object context, StackContext stackContext) { }

	// RVA: 0x7060C54 Offset: 0x7060C54 VA: 0x7060C54
	public static EUGCFuncState UGCAPIPrintWarning(object context, StackContext stackContext) { }

	// RVA: 0x7060D98 Offset: 0x7060D98 VA: 0x7060D98
	public static EUGCFuncState UGCAPIQuaternionAngle(Quaternion left, Quaternion right, StackContext stackContext) { }

	// RVA: 0x7060ED0 Offset: 0x7060ED0 VA: 0x7060ED0
	public static EUGCFuncState UGCAPIQuaternionDot(Quaternion left, Quaternion right, StackContext stackContext) { }

	// RVA: 0x7060FC8 Offset: 0x7060FC8 VA: 0x7060FC8
	public static EUGCFuncState UGCAPIQuaternionFromToRotation(Vector3 from, Vector3 to, StackContext stackContext) { }

	// RVA: 0x70610C8 Offset: 0x70610C8 VA: 0x70610C8
	public static EUGCFuncState UGCAPIQuaternionInverse(Quaternion value, StackContext stackContext) { }

	// RVA: 0x7061184 Offset: 0x7061184 VA: 0x7061184
	public static EUGCFuncState UGCAPIQuaternionRotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta, StackContext stackContext) { }

	// RVA: 0x7061338 Offset: 0x7061338 VA: 0x7061338
	public static EUGCFuncState UGCAPIQuaternionToAxisAngle(Quaternion value, string axis, string angle, StackContext stackContext) { }

	// RVA: 0x7061504 Offset: 0x7061504 VA: 0x7061504
	public static EUGCFuncState UGCAPIQuaternionToEulerAngle(Quaternion value, StackContext stackContext) { }

	// RVA: 0x70615E0 Offset: 0x70615E0 VA: 0x70615E0
	public static EUGCFuncState UGCAPIQuitGameClient(bool needConfirm, StackContext stackContext) { }

	// RVA: 0x7061790 Offset: 0x7061790 VA: 0x7061790
	public static EUGCFuncState UGCAPIRandomFloat(float minValue, float maxValue, StackContext stackContext) { }

	// RVA: 0x7061890 Offset: 0x7061890 VA: 0x7061890
	public static EUGCFuncState UGCAPIRandomInt(int minValue, int maxValue, StackContext stackContext) { }

	// RVA: 0x70619C4 Offset: 0x70619C4 VA: 0x70619C4
	public static EUGCFuncState UGCAPIReadCSVDataAll(string uUIDCSV, StackContext stackContext) { }

	// RVA: 0x7061B00 Offset: 0x7061B00 VA: 0x7061B00
	public static EUGCFuncState UGCAPIReadCSVDataCell(string uUIDCSV, int row, int col, StackContext stackContext) { }

	// RVA: 0x7061CB8 Offset: 0x7061CB8 VA: 0x7061CB8
	public static EUGCFuncState UGCAPIReadCSVDataCellByRowAndColName(string uUIDCSV, int row, string colName, StackContext stackContext) { }

	// RVA: 0x7061F10 Offset: 0x7061F10 VA: 0x7061F10
	public static EUGCFuncState UGCAPIReadCSVDataCol(string uUIDCSV, int col, StackContext stackContext) { }

	// RVA: 0x70622D8 Offset: 0x70622D8 VA: 0x70622D8
	public static EUGCFuncState UGCAPIReadCSVDataColIntByName(string uUIDCSV, string colName, StackContext stackContext) { }

	// RVA: 0x70624A4 Offset: 0x70624A4 VA: 0x70624A4
	public static EUGCFuncState UGCAPIReadCSVDataRow(string uUIDCSV, int row, StackContext stackContext) { }

	// RVA: 0x706263C Offset: 0x706263C VA: 0x706263C
	public static EUGCFuncState UGCAPIReadCSVDataRowByKey(string uUIDCSV, int col, object targetValue, StackContext stackContext) { }

	// RVA: 0x7062A60 Offset: 0x7062A60 VA: 0x7062A60
	public static EUGCFuncState UGCAPIReadJsonAsset(string jsonAssetID, string data, StackContext stackContext) { }

	// RVA: 0x7062D28 Offset: 0x7062D28 VA: 0x7062D28
	public static EUGCFuncState UGCAPIReadLocalDBSheetColumnValue(string sheetName, string accountId, string key, int columnIndex, string result, string workshopCode, string errorCode, StackContext stackContext) { }

	// RVA: 0x7063048 Offset: 0x7063048 VA: 0x7063048
	public static EUGCFuncState UGCAPIReadLocalDBSheetValue(string sheetName, string accountId, string key, string result, string workshopCode, string errorCode, StackContext stackContext) { }

	// RVA: 0x703F948 Offset: 0x703F948 VA: 0x703F948
	private static UGCHudEasyList GetHudEasyList(UGCLogicEntity easyList, StackContext stackContext) { }

	// RVA: 0x7063360 Offset: 0x7063360 VA: 0x7063360
	public static EUGCFuncState UGCAPIRefresh(UGCLogicEntity easyList, bool resetScroll, StackContext stackContext) { }

	// RVA: 0x7063490 Offset: 0x7063490 VA: 0x7063490
	public static EUGCFuncState UGCAPIRemoveComponent(UGCLogicEntity target, long typeID, string isSuc, StackContext stackContext) { }

	// RVA: 0x7063618 Offset: 0x7063618 VA: 0x7063618
	public static EUGCFuncState UGCAPIRemoveCustomHud(UGCLogicEntity hudEntity, StackContext stackContext) { }

	// RVA: 0x703E730 Offset: 0x703E730 VA: 0x703E730
	public static EUGCFuncState UGCAPIRemoveEntity(UGCLogicEntity entity, StackContext stackContext) { }

	// RVA: 0x7063794 Offset: 0x7063794 VA: 0x7063794
	public static EUGCFuncState UGCAPIRemoveInternalHud(UGCLogicEntity entity, StackContext stackContext) { }

	// RVA: 0x70638CC Offset: 0x70638CC VA: 0x70638CC
	public static EUGCFuncState UGCAPIRemoveScript(UGCLogicEntity entity, string scriptID, StackContext stackContext) { }

	// RVA: 0x7063988 Offset: 0x7063988 VA: 0x7063988
	public static EUGCFuncState UGCAPIRemoveTag(UGCLogicEntity targetEntity, string customTag, StackContext stackContext) { }

	// RVA: 0x7063B74 Offset: 0x7063B74 VA: 0x7063B74
	public static EUGCFuncState UGCAPIResetAnimationByController(UGCLogicEntity animationControllerAble, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x7063CCC Offset: 0x7063CCC VA: 0x7063CCC
	public static EUGCFuncState UGCAPIResetAppearanceMaterial(UGCLogicEntity avatarAbleEntity, string group, string part, int slotOneBase, string outSuccess, StackContext stackContext) { }

	// RVA: 0x7064058 Offset: 0x7064058 VA: 0x7064058
	public static EUGCFuncState UGCAPIResetAppearanceMaterialGroup(UGCLogicEntity avatarAbleEntity, string group, string outSuccess, StackContext stackContext) { }

	// RVA: 0x70643B0 Offset: 0x70643B0 VA: 0x70643B0
	public static EUGCFuncState UGCAPIResetCharacterAnimationClip(UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x70644F0 Offset: 0x70644F0 VA: 0x70644F0
	public static EUGCFuncState UGCAPIResetPlayable(object playableEntities, StackContext stackContext) { }

	// RVA: 0x7064918 Offset: 0x7064918 VA: 0x7064918
	public static EUGCFuncState UGCAPIResetPlayerdataAnimationController(UGCLogicEntity player, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x7064A18 Offset: 0x7064A18 VA: 0x7064A18
	public static EUGCFuncState UGCAPIResetScrollViewPosition(UGCLogicEntity hudScrollView, StackContext stackContext) { }

	// RVA: 0x7064BF0 Offset: 0x7064BF0 VA: 0x7064BF0
	public static EUGCFuncState UGCAPIResumeAnimationByController(UGCLogicEntity animationControllerAble, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x7064D48 Offset: 0x7064D48 VA: 0x7064D48
	public static EUGCFuncState UGCAPIResumeCharacterAnimationClip(UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x7064E88 Offset: 0x7064E88 VA: 0x7064E88
	public static EUGCFuncState UGCAPIResumeGame(StackContext stackContext) { }

	// RVA: 0x7064F80 Offset: 0x7064F80 VA: 0x7064F80
	public static EUGCFuncState UGCAPIResumePlayerdataAnimationByController(UGCLogicEntity player, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x7065080 Offset: 0x7065080 VA: 0x7065080
	public static EUGCFuncState UGCAPIResumeSoundEntityV2(object soundEntity, bool isReplay, StackContext stackContext) { }

	// RVA: 0x70652F4 Offset: 0x70652F4 VA: 0x70652F4
	public static EUGCFuncState UGCAPIRevive(StackContext stackContext) { }

	// RVA: 0x7065448 Offset: 0x7065448 VA: 0x7065448
	public static EUGCFuncState UGCAPIRollbackPersonaMemory(string chatID, StackContext stackContext) { }

	// RVA: 0x706556C Offset: 0x706556C VA: 0x706556C
	public static EUGCFuncState UGCAPIRotateVector(Vector3 value, Quaternion RotateVector, StackContext stackContext) { }

	[IDTag(1)]
	// RVA: 0x7065664 Offset: 0x7065664 VA: 0x7065664
	public static EUGCFuncState UGCAPIRound(object value, StackContext stackContext) { }

	[IDTag(0)]
	// RVA: 0x70657F8 Offset: 0x70657F8 VA: 0x70657F8
	public static EUGCFuncState UGCAPIRound(float value, StackContext stackContext) { }

	// RVA: 0x7065950 Offset: 0x7065950 VA: 0x7065950
	public static EUGCFuncState UGCAPISampleOnAlongPath(UGCLogicEntity alongPath, float ratio, string position, string rotation, StackContext stackContext) { }

	// RVA: 0x7065DBC Offset: 0x7065DBC VA: 0x7065DBC
	public static EUGCFuncState UGCAPIScreenToWorldPoint(Vector2 screenPosition, float depth, string worldPosition, StackContext stackContext) { }

	// RVA: 0x7066144 Offset: 0x7066144 VA: 0x7066144
	public static EUGCFuncState UGCAPIScrollToDataIndex(UGCLogicEntity easyList, int dataIndex, float offset, bool restrict, StackContext stackContext) { }

	// RVA: 0x70662A4 Offset: 0x70662A4 VA: 0x70662A4
	public static EUGCFuncState UGCAPISelectData(UGCLogicEntity easyList, int dataIndex, bool scrollToItem, StackContext stackContext) { }

	// RVA: 0x70663EC Offset: 0x70663EC VA: 0x70663EC
	public static EUGCFuncState UGCAPISetActive(UGCLogicEntity targetEntity, bool active, StackContext stackContext) { }

	// RVA: 0x7066480 Offset: 0x7066480 VA: 0x7066480
	public static EUGCFuncState UGCAPISetAppearanceMaterial(UGCLogicEntity avatarAbleEntity, string group, string part, int slotOneBase, string materialResUUID, string outSuccess, StackContext stackContext) { }

	// RVA: 0x7066800 Offset: 0x7066800 VA: 0x7066800
	public static EUGCFuncState UGCAPISetBlackBoard(UGCLogicEntity bTree, string bBKey, object bBValue, StackContext stackContext) { }

	// RVA: 0x7066978 Offset: 0x7066978 VA: 0x7066978
	public static EUGCFuncState UGCAPISetBodyPartTrackWeight(UGCLogicEntity animationControllerAble, string trackName, float weight, StackContext stackContext) { }

	// RVA: 0x7066B6C Offset: 0x7066B6C VA: 0x7066B6C
	public static EUGCFuncState UGCAPISetCCTForward(UGCLogicEntity entity, Vector3 forward, StackContext stackContext) { }

	// RVA: 0x7066CD4 Offset: 0x7066CD4 VA: 0x7066CD4
	public static EUGCFuncState UGCAPISetCustomCameraCullingMask(UGCLogicEntity basicCamera, List<object> cullingMask, StackContext stackContext) { }

	// RVA: 0x7066F84 Offset: 0x7066F84 VA: 0x7066F84
	public static EUGCFuncState UGCAPISetCustomPlayerState(UGCLogicEntity customPlayerEntity, int state, string isSuccessVarName, StackContext stackContext) { }

	// RVA: 0x7067224 Offset: 0x7067224 VA: 0x7067224
	public static EUGCFuncState UGCAPISetDistanceVolumes(List<object> distanceList, List<object> volumeList, StackContext stackContext) { }

	// RVA: 0x706775C Offset: 0x706775C VA: 0x706775C
	public static EUGCFuncState UGCAPISetFollowEntity(UGCLogicEntity targetEntity, UGCLogicEntity followEntity, Vector3 offset, int coordinateType, StackContext stackContext) { }

	// RVA: 0x7067950 Offset: 0x7067950 VA: 0x7067950
	public static EUGCFuncState UGCAPISetFSMNextPhase(int phaseIndex, StackContext stackContext) { }

	// RVA: 0x7067A98 Offset: 0x7067A98 VA: 0x7067A98
	public static EUGCFuncState UGCAPISetGlobalSleepThreshold(float threshold, StackContext stackContext) { }

	// RVA: 0x7067B58 Offset: 0x7067B58 VA: 0x7067B58
	public static EUGCFuncState UGCAPISetHudWidgetParent(object parent, UGCLogicEntity child, StackContext stackContext) { }

	// RVA: 0x7067D80 Offset: 0x7067D80 VA: 0x7067D80
	public static EUGCFuncState UGCAPISetInvincibility(int duration, StackContext stackContext) { }

	// RVA: 0x7067ED0 Offset: 0x7067ED0 VA: 0x7067ED0
	public static EUGCFuncState UGCAPISetLevelObjHighLight(UGCLogicEntity targetEntity, bool status, StackContext stackContext) { }

	// RVA: 0x706817C Offset: 0x706817C VA: 0x706817C
	public static EUGCFuncState UGCAPISetLevelObjOutlineEffect(UGCLogicEntity target, float width, int color, float alpha, bool status, StackContext stackContext) { }

	// RVA: 0x7068464 Offset: 0x7068464 VA: 0x7068464
	public static EUGCFuncState UGCAPISetLocalPlayerForward(Vector3 forward, StackContext stackContext) { }

	// RVA: 0x7068750 Offset: 0x7068750 VA: 0x7068750
	public static EUGCFuncState UGCAPISetLocalPlayerMoveStatus(bool status, StackContext stackContext) { }

	// RVA: 0x7068834 Offset: 0x7068834 VA: 0x7068834
	public static EUGCFuncState UGCAPISetLocalPlayerPositon(Vector3 position, StackContext stackContext) { }

	// RVA: 0x7068AD8 Offset: 0x7068AD8 VA: 0x7068AD8
	public static EUGCFuncState UGCAPISetMaterialProperty(UGCLogicEntity target, string propertyName, object propertyValue, string success, StackContext stackContext) { }

	// RVA: 0x7069650 Offset: 0x7069650 VA: 0x7069650
	private static bool SetMaterialPropertyValue(Renderer renderer, MaterialPropertyBlock propertyBlock, string propertyName, object propertyValue) { }

	// RVA: 0x70694F8 Offset: 0x70694F8 VA: 0x70694F8
	private static bool HasMaterialProperty(Renderer renderer, string propertyName) { }

	// RVA: 0x7069AB8 Offset: 0x7069AB8 VA: 0x7069AB8
	private static bool IsColorProperty(Renderer renderer, string propertyName) { }

	// RVA: 0x7069C94 Offset: 0x7069C94 VA: 0x7069C94
	public static EUGCFuncState UGCAPISetParentClient(object parent, UGCLogicEntity child, bool worldPositionStays, StackContext stackContext) { }

	// RVA: 0x7069DFC Offset: 0x7069DFC VA: 0x7069DFC
	public static bool UGCAPISetParentInternal(UGCLogicEntity child, UGCLogicEntity parent, bool keepWorldPosition, UGCRuntime ugcRuntime) { }

	// RVA: 0x706A200 Offset: 0x706A200 VA: 0x706A200
	public static EUGCFuncState UGCAPISetPersonaObserver(string target, List<object> observers, StackContext stackContext) { }

	// RVA: 0x706A420 Offset: 0x706A420 VA: 0x706A420
	private static string UGCAPIGetLocalPlayerBehaviorEntityID(StackContext stackContext, out Player localPlayer) { }

	// RVA: 0x706A7A8 Offset: 0x706A7A8 VA: 0x706A7A8
	public static EUGCFuncState UGCAPISetPlayerBehaviorStatus(UGCLogicEntity player, int playerBehaviorType, int playerBehaviorStatus, StackContext stackContext) { }

	// RVA: 0x706ABEC Offset: 0x706ABEC VA: 0x706ABEC
	public static EUGCFuncState UGCAPISetPlayerCanFreeQuit(UGCLogicEntity playerEntity, bool canFreeQuit, StackContext stackContext) { }

	// RVA: 0x706ACD8 Offset: 0x706ACD8 VA: 0x706ACD8
	public static EUGCFuncState UGCAPISetPlayerHubSwitch(UGCLogicEntity player, int playerHudSwitchType, int switchValue, StackContext stackContext) { }

	// RVA: 0x706B0B0 Offset: 0x706B0B0 VA: 0x706B0B0
	public static EUGCFuncState UGCAPISetReplicationData(UGCLogicEntity targetEntity, long propertyIndex, IUGCValue propertyValue, int arithmeticType, StackContext stackContext) { }

	// RVA: 0x706B82C Offset: 0x706B82C VA: 0x706B82C
	public static EUGCFuncState UGCAPISetScrollAmount(UGCLogicEntity hudScrollView, int direction, float value, StackContext stackContext) { }

	// RVA: 0x706BA34 Offset: 0x706BA34 VA: 0x706BA34
	public static EUGCFuncState UGCAPISetSleepThreshold(UGCLogicEntity rigidbodyObject, float threshold, StackContext stackContext) { }

	// RVA: 0x706BC88 Offset: 0x706BC88 VA: 0x706BC88
	public static EUGCFuncState UGCAPISetTimeLineTrackActor(UGCLogicEntity timeLineEntity, int trackId, UGCLogicEntity actorEntity, string errorCode, StackContext stackContext) { }

	// RVA: 0x706BEBC Offset: 0x706BEBC VA: 0x706BEBC
	public static EUGCFuncState UGCAPISetWatchEntity(UGCLogicEntity targetEntity, UGCLogicEntity watchEntity, Vector3 offset, int coordinateType, StackContext stackContext) { }

	// RVA: 0x706C0B0 Offset: 0x706C0B0 VA: 0x706C0B0
	public static EUGCFuncState UGCAPISin(float degree, StackContext stackContext) { }

	// RVA: 0x706C180 Offset: 0x706C180 VA: 0x706C180
	public static EUGCFuncState UGCAPISingleCapsuleCast(float radius, float height, Vector3 position, Vector3 rotation, Vector3 direction, float maxDistance, List<object> layerMaskList, bool includeTrigger, string hitEntityName, string hitPositionName, string hitDistanceName, string hitNormalName, StackContext stackContext) { }

	// RVA: 0x706C674 Offset: 0x706C674 VA: 0x706C674
	public static EUGCFuncState UGCAPISingleRaycast(Vector3 position, Vector3 forward, float distance, List<object> layerMaskList, bool includeTrigger, string hitEntityName, string hitPositionName, string hitDistanceName, string hitNormalName, StackContext stackContext) { }

	// RVA: 0x7038294 Offset: 0x7038294 VA: 0x7038294
	public static bool UGCAPIConvertListToLayerMask(List<object> layerMaskList, out int layerMask) { }

	[IDTag(1)]
	// RVA: 0x7038B6C Offset: 0x7038B6C VA: 0x7038B6C
	public static List<object> HitList2EntityList(Collider[] hitList, int hitCount, UGCRuntime runtime) { }

	[IDTag(0)]
	// RVA: 0x70384E8 Offset: 0x70384E8 VA: 0x70384E8
	public static List<object> HitList2EntityList(RaycastHit[] hitList, int hitCount, UGCRuntime runtime) { }

	// RVA: 0x706CACC Offset: 0x706CACC VA: 0x706CACC
	public static EUGCFuncState UGCAPISleep(UGCLogicEntity rigidbodyObject, StackContext stackContext) { }

	// RVA: 0x706CD08 Offset: 0x706CD08 VA: 0x706CD08
	public static EUGCFuncState UGCAPISlerpQuaternion(Quaternion a, Quaternion b, float ratio, StackContext stackContext) { }

	// RVA: 0x706CE24 Offset: 0x706CE24 VA: 0x706CE24
	public static EUGCFuncState UGCAPISlerpVector3(Vector3 a, Vector3 b, float ratio, StackContext stackContext) { }

	// RVA: 0x706CF30 Offset: 0x706CF30 VA: 0x706CF30
	public static EUGCFuncState UGCAPISphereCast(float radius, Vector3 position, Vector3 direction, float maxDistance, List<object> layerMaskList, bool includeTrigger, string hitEntitysName, StackContext stackContext) { }

	// RVA: 0x706D258 Offset: 0x706D258 VA: 0x706D258
	public static EUGCFuncState UGCAPISphereOverlap(float radius, Vector3 position, int layerMask, bool includeTrigger, string hitEntitysName, StackContext stackContext) { }

	// RVA: 0x706D4DC Offset: 0x706D4DC VA: 0x706D4DC
	public static EUGCFuncState UGCAPISplitString(string srcValue, string sepStr, StackContext stackContext) { }

	// RVA: 0x706D778 Offset: 0x706D778 VA: 0x706D778
	private static List<object> SplitByEmptyDelimiter(string input) { }

	// RVA: 0x706D9A8 Offset: 0x706D9A8 VA: 0x706D9A8
	public static EUGCFuncState UGCAPISqrt(float value, StackContext stackContext) { }

	// RVA: 0x705E324 Offset: 0x705E324 VA: 0x705E324
	private static UGCAnimationControllerEntity GetAnimationControllerEntity(UGCLogicEntity animationControllerAble, StackContext stackContext) { }

	// RVA: 0x705E498 Offset: 0x705E498 VA: 0x705E498
	private static List<int> ConvertAnimationBodyIndexes(object bodyIndexes) { }

	[IDTag(0)]
	// RVA: 0x706DA64 Offset: 0x706DA64 VA: 0x706DA64
	internal static UGCPlayerBridge GetActivePlayerdataAnimationBridge(string playerEntityID) { }

	[IDTag(1)]
	// RVA: 0x705F19C Offset: 0x705F19C VA: 0x705F19C
	private static UGCPlayerBridge GetActivePlayerdataAnimationBridge(UGCLogicEntity player) { }

	// RVA: 0x705E288 Offset: 0x705E288 VA: 0x705E288
	private static bool IsActivePlayerdataAnimationController(UGCLogicEntity animationControllerAble) { }

	// RVA: 0x706DD34 Offset: 0x706DD34 VA: 0x706DD34
	public static EUGCFuncState UGCAPIStopAnimationByController(UGCLogicEntity animationControllerAble, string stateName, StackContext stackContext) { }

	// RVA: 0x706DE6C Offset: 0x706DE6C VA: 0x706DE6C
	public static EUGCFuncState UGCAPIStopAnimationByControllerV2(UGCLogicEntity animationControllerAble, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x705E9A8 Offset: 0x705E9A8 VA: 0x705E9A8
	private static IUGCPlayer GetUGCPlayerFromEntity(UGCLogicEntity player) { }

	// RVA: 0x706DFC4 Offset: 0x706DFC4 VA: 0x706DFC4
	public static EUGCFuncState UGCAPIStopCharacterAnimationClip(UGCLogicEntity player, StackContext stackContext) { }

	// RVA: 0x706E104 Offset: 0x706E104 VA: 0x706E104
	public static EUGCFuncState UGCAPIStopPlayerdataAnimationByController(UGCLogicEntity player, List<object> bodyIndexes, StackContext stackContext) { }

	// RVA: 0x706E204 Offset: 0x706E204 VA: 0x706E204
	public static EUGCFuncState UGCAPIStrFind(string srcValue, string findValue, int startIndex, StackContext stackContext) { }

	// RVA: 0x706E480 Offset: 0x706E480 VA: 0x706E480
	public static EUGCFuncState UGCAPIString2Float(string value, string floatValue, string ok, StackContext stackContext) { }

	// RVA: 0x706E61C Offset: 0x706E61C VA: 0x706E61C
	public static EUGCFuncState UGCAPIString2Int(string value, string intValue, string ok, StackContext stackContext) { }

	// RVA: 0x706E7B8 Offset: 0x706E7B8 VA: 0x706E7B8
	public static EUGCFuncState UGCAPIStringFindAt(string srcValue, List<object> indexList, StackContext stackContext) { }

	// RVA: 0x706EA54 Offset: 0x706EA54 VA: 0x706EA54
	public static EUGCFuncState UGCAPIStringJoin(List<object> strElems, string sepStr, StackContext stackContext) { }

	// RVA: 0x706EC30 Offset: 0x706EC30 VA: 0x706EC30
	public static EUGCFuncState UGCAPIStringLower(string srcValue, StackContext stackContext) { }

	// RVA: 0x706ECE0 Offset: 0x706ECE0 VA: 0x706ECE0
	public static EUGCFuncState UGCAPIStringStrip(string srcValue, StackContext stackContext) { }

	// RVA: 0x706ED90 Offset: 0x706ED90 VA: 0x706ED90
	public static EUGCFuncState UGCAPIStringToBigFloat(string value, bool allowScientificNotation, bool allowSeparators, bool allowSuffix, StackContext stackContext) { }

	// RVA: 0x706EEDC Offset: 0x706EEDC VA: 0x706EEDC
	private static bool TryParseStringToBigFloat(string value, bool allowScientificNotation, bool allowSeparators, bool allowSuffix, out ExactNumber result) { }

	// RVA: 0x706F22C Offset: 0x706F22C VA: 0x706F22C
	private static bool TryApplySuffix(ref string value, bool allowSuffix, out int multiplier) { }

	// RVA: 0x706F190 Offset: 0x706F190 VA: 0x706F190
	private static bool ContainsScientificNotation(string value) { }

	// RVA: 0x706F47C Offset: 0x706F47C VA: 0x706F47C
	private static bool HasValidSeparators(string value) { }

	// RVA: 0x706F774 Offset: 0x706F774 VA: 0x706F774
	private static int IndexOfExponent(string value) { }

	// RVA: 0x706F870 Offset: 0x706F870 VA: 0x706F870
	public static EUGCFuncState UGCAPIStringUpper(string srcValue, StackContext stackContext) { }

	// RVA: 0x706F920 Offset: 0x706F920 VA: 0x706F920
	public static EUGCFuncState UGCAPIStrLen(string str, StackContext stackContext) { }

	// RVA: 0x706FA8C Offset: 0x706FA8C VA: 0x706FA8C
	public static EUGCFuncState UGCAPIStrReplace(string srcValue, string oldValue, string newValue, StackContext stackContext) { }

	// RVA: 0x706FC70 Offset: 0x706FC70 VA: 0x706FC70
	public static EUGCFuncState UGCAPIStrSub(string srcValue, int startIndex, int length, StackContext stackContext) { }

	// RVA: 0x706FEC4 Offset: 0x706FEC4 VA: 0x706FEC4
	public static EUGCFuncState UGCAPISwitchNewCameraForClinet(UGCLogicEntity basicCamera, int cameraTransitionType, float transitionTime, StackContext stackContext) { }

	// RVA: 0x707025C Offset: 0x707025C VA: 0x707025C
	public static EUGCFuncState UGCAPISwitchPresetCharacterType(UGCLogicEntity player, string dataID, StackContext stackContext) { }

	// RVA: 0x7070354 Offset: 0x7070354 VA: 0x7070354
	public static EUGCFuncState UGCAPISwitchScene(string sceneGUID, StackContext stackContext) { }

	// RVA: 0x7070478 Offset: 0x7070478 VA: 0x7070478
	public static EUGCFuncState UGCAPISwitchWeapon(int slot, StackContext stackContext) { }

	// RVA: 0x7070604 Offset: 0x7070604 VA: 0x7070604
	public static EUGCFuncState UGCAPISystemMessageToPersona(string target, string content, bool shouldReply, string chatIDVarName, StackContext stackContext) { }

	// RVA: 0x7070794 Offset: 0x7070794 VA: 0x7070794
	public static EUGCFuncState UGCAPISystemMessageToPersonaStream(string target, string content, bool shouldReply, string chatID, StackContext stackContext) { }

	// RVA: 0x707093C Offset: 0x707093C VA: 0x707093C
	public static EUGCFuncState UGCAPISystemMessageToPersonaVoice(string target, string content, bool autoPlay, string chatID, StackContext stackContext) { }

	// RVA: 0x7070AE4 Offset: 0x7070AE4 VA: 0x7070AE4
	public static EUGCFuncState UGCAPITakeDamage(UGCLogicEntity damageTaker, UGCLogicEntity damageMaker, int damageType, int damageValue, StackContext stackContext) { }

	// RVA: 0x7070DE8 Offset: 0x7070DE8 VA: 0x7070DE8
	public static EUGCFuncState UGCAPITan(float degree, StackContext stackContext) { }

	// RVA: 0x7070EB8 Offset: 0x7070EB8 VA: 0x7070EB8
	public static EUGCFuncState UGCAPITimestampMsToLocalString(long timestampMs, int style, StackContext stackContext) { }

	// RVA: 0x7070F98 Offset: 0x7070F98 VA: 0x7070F98
	public static EUGCFuncState UGCAPIToString(object targetValue, StackContext stackContext) { }

	// RVA: 0x7071020 Offset: 0x7071020 VA: 0x7071020
	public static EUGCFuncState UGCAPITypeIs(object variable, long compareType, StackContext stackContext) { }

	// RVA: 0x70710E4 Offset: 0x70710E4 VA: 0x70710E4
	public static EUGCFuncState UGCAPIUnloadScene(string sceneGUID, StackContext stackContext) { }

	// RVA: 0x7071208 Offset: 0x7071208 VA: 0x7071208
	public static EUGCFuncState UGCAPIUnselectData(UGCLogicEntity easyList, int dataIndex, StackContext stackContext) { }

	// RVA: 0x7071338 Offset: 0x7071338 VA: 0x7071338
	public static EUGCFuncState UGCAPIUpdateContextToPersona(string target, string context, string requestIDVarName, StackContext stackContext) { }

	// RVA: 0x70714B8 Offset: 0x70714B8 VA: 0x70714B8
	public static EUGCFuncState UGCAPIUserMessageToPersona(string target, string content, string chatIDVarName, StackContext stackContext) { }

	// RVA: 0x7071658 Offset: 0x7071658 VA: 0x7071658
	public static EUGCFuncState UGCAPIUserMessageToPersonaStream(string target, string content, string chatID, StackContext stackContext) { }

	// RVA: 0x70717F8 Offset: 0x70717F8 VA: 0x70717F8
	public static EUGCFuncState UGCAPIUserMessageToPersonaVoice(string target, string content, bool autoPlay, string chatID, StackContext stackContext) { }

	// RVA: 0x70719A0 Offset: 0x70719A0 VA: 0x70719A0
	public static EUGCFuncState UGCAPIVector2Add(Vector2 vector2Left, Vector2 vector2Right, StackContext stackContext) { }

	// RVA: 0x7071A4C Offset: 0x7071A4C VA: 0x7071A4C
	public static EUGCFuncState UGCAPIVector2Angle(Vector2 vector2Left, Vector2 vector2Right, StackContext stackContext) { }

	// RVA: 0x7071C68 Offset: 0x7071C68 VA: 0x7071C68
	public static EUGCFuncState UGCAPIVector2Distance(Vector2 vector2Left, Vector2 vector2Right, StackContext stackContext) { }

	// RVA: 0x7071D78 Offset: 0x7071D78 VA: 0x7071D78
	public static EUGCFuncState UGCAPIVector2Dot(Vector2 vector2Left, Vector2 vector2Right, StackContext stackContext) { }

	// RVA: 0x7071E28 Offset: 0x7071E28 VA: 0x7071E28
	public static EUGCFuncState UGCAPIVector2GetX(Vector2 vector2, StackContext stackContext) { }

	// RVA: 0x7071EB4 Offset: 0x7071EB4 VA: 0x7071EB4
	public static EUGCFuncState UGCAPIVector2GetY(Vector2 vector2, StackContext stackContext) { }

	// RVA: 0x7071F40 Offset: 0x7071F40 VA: 0x7071F40
	public static EUGCFuncState UGCAPIVector2Magnitude(Vector2 vector2, StackContext stackContext) { }

	// RVA: 0x707202C Offset: 0x707202C VA: 0x707202C
	public static EUGCFuncState UGCAPIVector2Normalize(Vector2 vector2, StackContext stackContext) { }

	// RVA: 0x707215C Offset: 0x707215C VA: 0x707215C
	public static EUGCFuncState UGCAPIVector2Reflect(Vector2 direction, Vector2 normal, StackContext stackContext) { }

	// RVA: 0x7072224 Offset: 0x7072224 VA: 0x7072224
	public static EUGCFuncState UGCAPIVector2Scale(Vector2 vector2Left, float scale, StackContext stackContext) { }

	// RVA: 0x70722C8 Offset: 0x70722C8 VA: 0x70722C8
	public static EUGCFuncState UGCAPIVector2SetXClient(Vector2 vector, float x, StackContext stackContext) { }

	// RVA: 0x707236C Offset: 0x707236C VA: 0x707236C
	public static EUGCFuncState UGCAPIVector2SetYClient(Vector2 vector, float y, StackContext stackContext) { }

	// RVA: 0x7072410 Offset: 0x7072410 VA: 0x7072410
	public static EUGCFuncState UGCAPIVector2Sub(Vector2 vector2Left, Vector2 vector2Right, StackContext stackContext) { }

	// RVA: 0x70724BC Offset: 0x70724BC VA: 0x70724BC
	public static EUGCFuncState UGCAPIVector2ToVector3(Vector2 vector2, StackContext stackContext) { }

	// RVA: 0x7072550 Offset: 0x7072550 VA: 0x7072550
	public static EUGCFuncState UGCAPIVector3Projection(Vector3 valueA, Vector3 valueB, StackContext stackContext) { }

	// RVA: 0x7072690 Offset: 0x7072690 VA: 0x7072690
	public static EUGCFuncState UGCAPIVector3Reflect(Vector3 direction, Vector3 normal, StackContext stackContext) { }

	// RVA: 0x7072784 Offset: 0x7072784 VA: 0x7072784
	public static EUGCFuncState UGCAPIVector3ToEulerAngles(Vector3 vector, StackContext stackContext) { }

	// RVA: 0x707285C Offset: 0x707285C VA: 0x707285C
	public static EUGCFuncState UGCAPIVector3ToVector2(Vector3 vector3, StackContext stackContext) { }

	// RVA: 0x7072900 Offset: 0x7072900 VA: 0x7072900
	public static EUGCFuncState UGCAPIVectorAdd(Vector3 vectorLeft, Vector3 vectorRight, StackContext stackContext) { }

	// RVA: 0x70729CC Offset: 0x70729CC VA: 0x70729CC
	public static EUGCFuncState UGCAPIVectorAngel(Vector3 vectorLeft, Vector3 vectorRight, StackContext stackContext) { }

	// RVA: 0x7072B80 Offset: 0x7072B80 VA: 0x7072B80
	public static EUGCFuncState UGCAPIVectorCross(Vector3 vectorLeft, Vector3 vectorRight, StackContext stackContext) { }

	// RVA: 0x7072C64 Offset: 0x7072C64 VA: 0x7072C64
	public static EUGCFuncState UGCAPIVectorDistance(Vector3 vectorLeft, Vector3 vectorRight, StackContext stackContext) { }

	// RVA: 0x7072D9C Offset: 0x7072D9C VA: 0x7072D9C
	public static EUGCFuncState UGCAPIVectorDot(Vector3 vectorLeft, Vector3 vectorRight, StackContext stackContext) { }

	// RVA: 0x7072E70 Offset: 0x7072E70 VA: 0x7072E70
	public static EUGCFuncState UGCAPIVectorGetX(Vector3 vector, StackContext stackContext) { }

	// RVA: 0x7072F10 Offset: 0x7072F10 VA: 0x7072F10
	public static EUGCFuncState UGCAPIVectorGetY(Vector3 vector, StackContext stackContext) { }

	// RVA: 0x7072FB0 Offset: 0x7072FB0 VA: 0x7072FB0
	public static EUGCFuncState UGCAPIVectorGetZ(Vector3 vector, StackContext stackContext) { }

	// RVA: 0x7073050 Offset: 0x7073050 VA: 0x7073050
	public static EUGCFuncState UGCAPIVectorMul(Vector3 vectorLeft, float scale, StackContext stackContext) { }

	// RVA: 0x7073100 Offset: 0x7073100 VA: 0x7073100
	public static EUGCFuncState UGCAPIVectorNormalize(Vector3 vector, StackContext stackContext) { }

	// RVA: 0x7073254 Offset: 0x7073254 VA: 0x7073254
	public static EUGCFuncState UGCAPIVectorSetXClient(Vector3 vector, float x, StackContext stackContext) { }

	// RVA: 0x7073304 Offset: 0x7073304 VA: 0x7073304
	public static EUGCFuncState UGCAPIVectorSetYClient(Vector3 vector, float y, StackContext stackContext) { }

	// RVA: 0x70733B4 Offset: 0x70733B4 VA: 0x70733B4
	public static EUGCFuncState UGCAPIVectorSetZClient(Vector3 vector, float z, StackContext stackContext) { }

	// RVA: 0x7073464 Offset: 0x7073464 VA: 0x7073464
	public static EUGCFuncState UGCAPIVectorSize(Vector3 vector, StackContext stackContext) { }

	// RVA: 0x707356C Offset: 0x707356C VA: 0x707356C
	public static EUGCFuncState UGCAPIVectorSub(Vector3 vectorLeft, Vector3 vectorRight, StackContext stackContext) { }

	// RVA: 0x7073638 Offset: 0x7073638 VA: 0x7073638
	public static EUGCFuncState UGCAPIVibrateDevice(StackContext stackContext) { }

	// RVA: 0x70736A8 Offset: 0x70736A8 VA: 0x70736A8
	public static EUGCFuncState UGCAPIWakeup(UGCLogicEntity rigidbodyObject, StackContext stackContext) { }

	// RVA: 0x70738E4 Offset: 0x70738E4 VA: 0x70738E4
	public static EUGCFuncState UGCAPIWorldToScreenPoint(Vector3 worldPosition, string inScreen, string inScreenPosition, StackContext stackContext) { }

	// RVA: 0x7073D58 Offset: 0x7073D58 VA: 0x7073D58
	public static EUGCFuncState UGCAPIWriteLocalDBSheetValue(string sheetName, string accountId, string key, object value, string workshopCode, string errorCode, StackContext stackContext) { }

	// RVA: 0x7073F6C Offset: 0x7073F6C VA: 0x7073F6C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PlayerBehaviorType // TypeDefIndex: 38561
{

	// Fields
	public int value__; // 0x0
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_Movement = 1;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_Sprint = 2;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_Attack = 3;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_Jump = 4;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_Climb = 5;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_GetOnAsDriver = 6;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_GetOnAsPassenger = 7;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_GetOffVehicle = 8;
	public const UGCUserAPI.PlayerBehaviorType PlayerBehaviorType_Driving = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38562
{

	// Fields
	public static readonly UGCUserAPI.<>c <>9; // 0x0
	public static Converter<object, string> <>9__116_0; // 0x8
	public static Converter<object, string> <>9__387_0; // 0x10
	public static Converter<object, string> <>9__426_0; // 0x18

	// Methods

	// RVA: 0x7087210 Offset: 0x7087210 VA: 0x7087210
	private static void .cctor() { }

	// RVA: 0x7087274 Offset: 0x7087274 VA: 0x7087274
	public void .ctor() { }

	// RVA: 0x708727C Offset: 0x708727C VA: 0x708727C
	internal string <UGCAPICustomUserEventLog>b__116_0(object obj) { }

	// RVA: 0x70872B4 Offset: 0x70872B4 VA: 0x70872B4
	internal string <UGCAPISetPersonaObserver>b__387_0(object personaID) { }

	// RVA: 0x7087318 Offset: 0x7087318 VA: 0x7087318
	internal string <UGCAPIStringJoin>b__426_0(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 38563
{

	// Fields
	public string[] cKeys; // 0x10
	public int i; // 0x18
	public object[] values; // 0x20

	// Methods

	// RVA: 0x7087350 Offset: 0x7087350 VA: 0x7087350
	public void .ctor() { }

	// RVA: 0x7087358 Offset: 0x7087358 VA: 0x7087358
	internal void <UGCAPIAddUserEventLogMapForClient>b__0(object key, object value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_0 // TypeDefIndex: 38564
{

	// Fields
	public int argIndex; // 0x10

	// Methods

	// RVA: 0x7087430 Offset: 0x7087430 VA: 0x7087430
	public void .ctor() { }

	// RVA: 0x7087438 Offset: 0x7087438 VA: 0x7087438
	internal string <ConvertGoFormatToCSharp>b__0(Match match) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass147_0 // TypeDefIndex: 38565
{

	// Fields
	public UGCGraphicsManager.CameraPixelRequest request; // 0x10
	public StackContext stackContext; // 0x18
	public string color; // 0x20

	// Methods

	// RVA: 0x7087670 Offset: 0x7087670 VA: 0x7087670
	public void .ctor() { }

	// RVA: 0x7087678 Offset: 0x7087678 VA: 0x7087678
	internal bool <UGCAPIGetCameraPixelColor>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass330_0 // TypeDefIndex: 38566
{

	// Fields
	public StackContext stackContext; // 0x10
	public string data; // 0x18
	public bool success; // 0x20

	// Methods

	// RVA: 0x708772C Offset: 0x708772C VA: 0x708772C
	public void .ctor() { }

	// RVA: 0x7087734 Offset: 0x7087734 VA: 0x7087734
	internal void <UGCAPIReadJsonAsset>b__0(bool loaded, UGCResourceJson resource) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass331_0 // TypeDefIndex: 38567
{

	// Fields
	public IUGCDatabaseModule databaseModule; // 0x10
	public UGCDatabaseOperationRequest req; // 0x18
	public StackContext stackContext; // 0x20
	public string errorCode; // 0x28
	public string result; // 0x30

	// Methods

	// RVA: 0x7087834 Offset: 0x7087834 VA: 0x7087834
	public void .ctor() { }

	// RVA: 0x708783C Offset: 0x708783C VA: 0x708783C
	internal bool <UGCAPIReadLocalDBSheetColumnValue>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass332_0 // TypeDefIndex: 38568
{

	// Fields
	public IUGCDatabaseModule databaseModule; // 0x10
	public UGCDatabaseOperationRequest req; // 0x18
	public StackContext stackContext; // 0x20
	public string errorCode; // 0x28
	public string result; // 0x30

	// Methods

	// RVA: 0x7087D74 Offset: 0x7087D74 VA: 0x7087D74
	public void .ctor() { }

	// RVA: 0x7087D7C Offset: 0x7087D7C VA: 0x7087D7C
	internal bool <UGCAPIReadLocalDBSheetValue>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass381_0 // TypeDefIndex: 38569
{

	// Fields
	public MaterialPropertyBlock propertyBlock; // 0x10
	public string propertyName; // 0x18

	// Methods

	// RVA: 0x70882B4 Offset: 0x70882B4 VA: 0x70882B4
	public void .ctor() { }

	// RVA: 0x70882BC Offset: 0x70882BC VA: 0x70882BC
	internal void <SetMaterialPropertyValue>b__0(bool succ, bool isReloaded, Texture2D tex) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 38570
{

	// Fields
	public StackContext stackContext; // 0x10
	public string state; // 0x18
	public string progress; // 0x20
	public string errorCode; // 0x28
	public bool finished; // 0x30

	// Methods

	// RVA: 0x70882E4 Offset: 0x70882E4 VA: 0x70882E4
	public void .ctor() { }

	// RVA: 0x70882EC Offset: 0x70882EC VA: 0x70882EC
	internal void <UGCAPICheckMapResourceDownloaded>b__0(int stateValue, int progressValue, int statusCodeValue) { }

	// RVA: 0x708836C Offset: 0x708836C VA: 0x708836C
	internal bool <UGCAPICheckMapResourceDownloaded>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 38571
{

	// Fields
	public string[] cKeys; // 0x10
	public int i; // 0x18
	public object[] values; // 0x20

	// Methods

	// RVA: 0x7088374 Offset: 0x7088374 VA: 0x7088374
	public void .ctor() { }

	// RVA: 0x708837C Offset: 0x708837C VA: 0x708837C
	internal void <UGCAPIAddGameEventLogMapForClient>b__0(object key, object value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass67_0 // TypeDefIndex: 38572
{

	// Fields
	public bool hasDone; // 0x10
	public StackContext stackContext; // 0x18
	public string errorCode; // 0x20

	// Methods

	// RVA: 0x7088454 Offset: 0x7088454 VA: 0x7088454
	public void .ctor() { }

	// RVA: 0x708845C Offset: 0x708845C VA: 0x708845C
	internal void <UGCAPIClearMemory>b__0(LLMResponse resp) { }

	// RVA: 0x7088504 Offset: 0x7088504 VA: 0x7088504
	internal bool <UGCAPIClearMemory>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 38573
{

	// Fields
	public Vector3 spawnPostion; // 0x10

	// Methods

	// RVA: 0x708850C Offset: 0x708850C VA: 0x708850C
	public void .ctor() { }

	// RVA: 0x7088514 Offset: 0x7088514 VA: 0x7088514
	internal bool <UGCAPICreateLevelObject>b__0(int id, string ugcEntityID, long ugcComponentTypeID, UGCEntityDataStore ds) { }
}
