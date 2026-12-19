// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class SceneGraphics : MonoSingleton<SceneGraphics> // TypeDefIndex: 32616
{

	// Fields
	public Texture2D m_terrainShadowTex; // 0x20
	public List<GameObject> m_waterGO; // 0x28
	private List<Material> m_waterMat; // 0x30
	private int m_dynamicOverrideVersion; // 0x38
	public Vector3 m_lightDirection; // 0x3C
	public Vector4 m_waterPosition; // 0x48
	public float m_mapWidth; // 0x58
	public float m_mapHeight; // 0x5C
	public float m_mapStartPosX; // 0x60
	public float m_mapStartPosZ; // 0x64
	public float m_mapCenterX; // 0x68
	public float m_mapCenterZ; // 0x6C
	public float m_shadowSizeX; // 0x70
	public float m_shadowSizeZ; // 0x74
	private bool m_hasProperties; // 0x78
	[Header("Fog Setting")]
	public bool m_forceOffFogSwitch; // 0x79
	public float m_landFogStartDensity; // 0x7C
	public float m_landFogEndDensity; // 0x80
	public float m_landFogSwitchHeight; // 0x84
	public float m_landFogSwitchSpeed; // 0x88
	private int m_switchDensInc; // 0x8C
	private float m_curDensity; // 0x90
	public bool m_fogDistantSwitch; // 0x94
	public float m_fogDistantSwitchSpeed; // 0x98
	public float m_skyFogDistantStart; // 0x9C
	public float m_skyFogDistantEnd; // 0xA0
	public float m_landFogDistantStart; // 0xA4
	public float m_landFogDistantEnd; // 0xA8
	private int m_switchStartDistInc; // 0xAC
	private int m_switchEndDistInc; // 0xB0
	private float m_curStartDistant; // 0xB4
	private float m_curEndDistant; // 0xB8
	private bool m_switchFog; // 0xBC
	public float m_vegPreviewHeight; // 0xC0
	public int m_treeGroupPSNum; // 0xC4
	public bool m_isInVegPreview; // 0xC8
	[Header("LUT Setting")]
	public Texture2D lutTexture; // 0xD0
	public Color skyboxColor; // 0xD8
	public float charaLightIntensityOff; // 0xE8
	public float charaLightIntensityOn; // 0xEC
	private GameObject _EnvLight; // 0xF0
	[Header("Dynamic Generator")]
	public List<DynamicGeneratorGroup> m_dynamicGenGroupList; // 0xF8
	private Camera m_camera; // 0x100
	private float m_switchWaterTrans; // 0x108
	private float m_switchWaterTransSpeed; // 0x10C
	public float m_waterTransThres; // 0x110
	private bool m_isWaterTransDone; // 0x114
	private PostEffectManager m_posteffect; // 0x118
	public GameObject m_farWaterGO; // 0x120
	public Color m_farWaterColor; // 0x128
	private Material m_farWaterMat; // 0x138
	public float m_farWaterFadeSpeed; // 0x140
	private float m_farWaterFadeCoeff; // 0x144
	private bool m_isFarWaterFadeDone; // 0x148
	private GameObject m_nearWaterGO; // 0x150
	private Color skyboxOriginalColor; // 0x158
	private DynamicGeneratorManager m_dynamicGeneratorMan; // 0x168
	private KDDNKHOINLM m_Spectator; // 0x170
	[CompilerGenerated]
	private bool <SwitchCameraPerspective>k__BackingField; // 0x178
	[CompilerGenerated]
	private bool <SwitchCameraPerspectiveColor>k__BackingField; // 0x179
	private GIEBCJDKJJF m_graphQuality; // 0x17C
	public GameObject m_treeOrnamentGO; // 0x180
	private Material m_nightSkyMat; // 0x188
	private Transform m_camTransform; // 0x190
	private GameObject m_snowFlakeGO; // 0x198
	private ParticleSystem m_snowFlakeParticle; // 0x1A0
	private bool m_snowFlakeEnable; // 0x1A8
	[HideInInspector]
	public bool m_isNightMode; // 0x1A9
	public bool m_forceOffNightMode; // 0x1AA
	[HideInInspector]
	public bool m_isDawnMode; // 0x1AB
	public bool m_forceOffDawnMode; // 0x1AC
	[HideInInspector]
	public bool m_isSnowMode; // 0x1AD
	public bool m_forceOffSnowMode; // 0x1AE
	public Material m_treeShadowMat; // 0x1B0
	private bool m_backLightEnabled; // 0x1B8
	public Vector4 m_backLightDir; // 0x1BC
	public Vector4 m_backLightColor; // 0x1CC
	public GameObject m_terrainGO; // 0x1E0
	private Renderer[] m_terrainRenderers; // 0x1E8
	public GameObject m_terrainGOPreview; // 0x1F0
	public GameObject m_cloudGOPreview; // 0x1F8
	public GameObject m_buildingGOPreview; // 0x200
	public float m_switchTerrainHeightStart; // 0x208
	public float m_switchTerrainHeightEnd; // 0x20C
	private Dictionary<Material, Texture> m_terrainMatDict; // 0x210
	private Dictionary<string, Texture> m_previewTerrainLMDict; // 0x218
	private List<Material> m_terrainMatList; // 0x220
	public Material m_terrainMatPreview; // 0x228
	public Material m_terrainMatPreviewOpaque; // 0x230
	private List<GameObject> m_terrainExchangeGO; // 0x238
	private List<Renderer> m_terrainExchangeRenderers; // 0x240
	private List<GameObject> m_terrainExchangeGOPreview; // 0x248
	private List<GameObject> m_buildingExchangeGOPreview; // 0x250
	private List<Material> m_terrainExchangeMatPreview; // 0x258
	private List<Material> m_terrainExchangeMatPreviewOpaque; // 0x260
	private List<Material> m_terrainExchangeMatList; // 0x268
	private Dictionary<Material, Texture> m_terrainExchangeMatDict; // 0x270
	private Dictionary<string, Texture> m_previewTerrainExchangeLMDict; // 0x278
	private List<Material> m_buildingExchangeMatPreviewArray; // 0x280
	public float m_blendingInnerRadius; // 0x288
	public float m_blendingOuterRadius; // 0x28C
	private List<Material> m_cloudMatPreview; // 0x290
	private List<GameObject> m_cloudPreviewGOs; // 0x298
	private Material[] m_buildingMatPreviewArray; // 0x2A0
	private bool m_buildMatNeedUnload; // 0x2A8
	private bool m_isHDMode; // 0x2A9
	private bool m_switchTerrainDone; // 0x2AA
	private bool m_unloadPreivewData; // 0x2AB
	public GameObject m_sandStormGO; // 0x2B0
	private ParticleSystem m_sandStormParticle; // 0x2B8
	private bool m_sandStormEnable; // 0x2C0
	[HideInInspector]
	public float m_lowestFogDensity; // 0x2C4
	public bool m_IsDesertMap; // 0x2C8
	public bool m_IsNeoParadiseMap; // 0x2C9
	public bool m_IsWereWolvesMap; // 0x2CA
	public bool m_skyBoxSwitch; // 0x2CB
	private Material m_sapSkyMat; // 0x2D0
	private Material m_AvatarTraceMat; // 0x2D8
	private Material m_TeammateMat; // 0x2E0
	private Material m_AvatarTraceSpecialMat; // 0x2E8
	private Material m_TeammateSpecialMat; // 0x2F0
	public Material m_StencilMat; // 0x2F8
	private int m_AvatarTraceColorPropertyToID; // 0x300
	private int m_AvatarTraceMaxMinPropertyToID; // 0x304
	private int m_AvatarTraceMaxWidthPropertyToID; // 0x308
	private int m_AvatarTraceMinWidthPropertyToID; // 0x30C
	private int m_AvatarTraceDepthlOpPropertyToID; // 0x310
	private int m_AvatarTraceStencilOpPropertyToID; // 0x314
	private static uint CDNCONFIG_PONY_CDNID; // 0x0
	private Dictionary<string, TextureOverride> m_NeedOverridedTextures; // 0x318
	private HashSet<DynamicGeneratorManager.DynamicPrefabMesh> m_RegistedDynamicMesh; // 0x320
	private string m_CurrentCDNUrl; // 0x328
	private HashSet<NetworkMaterialInfo> m_NetworkMaterials; // 0x330
	private Dictionary<int, HashSet<NetworkMaterialInfo>> m_NetMatMap; // 0x338
	private bool m_IsRunningDownload; // 0x340
	private ENetworkMaterialGroup m_CurrentDownloadingGroup; // 0x344
	private Dictionary<uint, HashSet<NetworkMaterialInfo>> m_CDNNetMatMap; // 0x348
	private Dictionary<uint, HashSet<NetworkMaterialInfo>> m_RegisteredCDNNetMatMap; // 0x350
	private Dictionary<int, HashSet<NetworkMaterialInfo>> m_ActivityTypeMatMap; // 0x358
	private Dictionary<string, int> m_CDNUrlStyleAndTypeMap; // 0x360
	private List<Texture> m_AirTransPorterTextures; // 0x368
	private Dictionary<string, uint> m_CDNNetIdMap; // 0x370
	public SceneGraphics.OnTerrainPreviewProc InitTerrainPreviewProc; // 0x378
	public SceneGraphics.OnTerrainPreviewProc PrepareTerrainPreviewOpaqueMatProc; // 0x380
	public SceneGraphics.OnTerrainPreviewProc TerrainPreviewBlendMatProc; // 0x388
	public SceneGraphics.OnTerrainPreviewProc ResumeTerrainMatProc; // 0x390
	public SceneGraphics.OnTerrainPreviewProc NoPreviewInitTerrainProc; // 0x398
	private bool m_EnableUpdateNearWaterForLowQuality; // 0x3A0
	private bool m_TriggerUpdateNearWaterForLowQuality; // 0x3A1
	private int m_PlayerHeight; // 0x3A4
	private List<Material> m_UpdateNearWaterForLowQualityMats; // 0x3A8
	public List<Material> EnvWeatherWaterMaterialsForABMap; // 0x3B0
	public TreeSystem CurTreeSystem; // 0x3B8
	public GrassSystem CurGrassSystem; // 0x3C0
	public VegetationManager CurVegetationManager; // 0x3C8
	private int m_NumStreamerCollider; // 0x3D0
	private int m_FogColor; // 0x3D4
	private int m_FadeCoeff; // 0x3D8
	private int m_MapPos; // 0x3DC
	private int m_NeedFade; // 0x3E0
	private int m_TimeOverride; // 0x3E4
	private int m_FadeFactor; // 0x3E8
	private int m_ZWrite; // 0x3EC
	private int m_WholeDiffuse; // 0x3F0
	private bool m_Inited; // 0x3F4
	private SceneGraphics.LightSettings m_backupSetting; // 0x3F8
	private SceneGraphics.LightSettings m_overrideSetting; // 0x400

	// Properties
	public float LandFogEndDensity { get; }
	public bool SwitchCameraPerspective { get; set; }
	public bool SwitchCameraPerspectiveColor { get; set; }

	// Methods

	// RVA: 0x567A278 Offset: 0x567A278 VA: 0x567A278
	public float get_LandFogEndDensity() { }

	[CompilerGenerated]
	// RVA: 0x567A2D8 Offset: 0x567A2D8 VA: 0x567A2D8
	public bool get_SwitchCameraPerspective() { }

	[CompilerGenerated]
	// RVA: 0x567A2E0 Offset: 0x567A2E0 VA: 0x567A2E0
	private void set_SwitchCameraPerspective(bool value) { }

	[CompilerGenerated]
	// RVA: 0x567A2E8 Offset: 0x567A2E8 VA: 0x567A2E8
	public bool get_SwitchCameraPerspectiveColor() { }

	[CompilerGenerated]
	// RVA: 0x567A2F0 Offset: 0x567A2F0 VA: 0x567A2F0
	private void set_SwitchCameraPerspectiveColor(bool value) { }

	// RVA: 0x567A2F8 Offset: 0x567A2F8 VA: 0x567A2F8
	public static bool IsProcValid(SceneGraphics.OnTerrainPreviewProc proc) { }

	// RVA: 0x567A390 Offset: 0x567A390 VA: 0x567A390
	private void Start() { }

	// RVA: 0x567EAB8 Offset: 0x567EAB8 VA: 0x567EAB8
	private void WarmUpPonyShader() { }

	// RVA: 0x567D520 Offset: 0x567D520 VA: 0x567D520
	private void CheckCameraStatus() { }

	// RVA: 0x567A704 Offset: 0x567A704 VA: 0x567A704
	private void InitShaderPropertyVals() { }

	// RVA: 0x567A8E8 Offset: 0x567A8E8 VA: 0x567A8E8
	private void InitWater() { }

	// RVA: 0x567ED48 Offset: 0x567ED48 VA: 0x567ED48
	public void RefreshRuntimeWaterMaterials() { }

	// RVA: 0x567F134 Offset: 0x567F134 VA: 0x567F134
	private void RefreshLowQualityWaterMaterials() { }

	// RVA: 0x567F3C4 Offset: 0x567F3C4 VA: 0x567F3C4
	private void CheckTerrainRenderersForSafeZoneSeam() { }

	// RVA: 0x567C43C Offset: 0x567C43C VA: 0x567C43C
	private void InitTerrain() { }

	// RVA: 0x5680024 Offset: 0x5680024 VA: 0x5680024
	private void InitTerrainExchange() { }

	// RVA: 0x567D5DC Offset: 0x567D5DC VA: 0x567D5DC
	private void InitDynGenData() { }

	// RVA: 0x567B808 Offset: 0x567B808 VA: 0x567B808
	private void InitDaytimeMode() { }

	// RVA: 0x568180C Offset: 0x568180C VA: 0x568180C
	private GameObject GetEnvLight() { }

	// RVA: 0x5681554 Offset: 0x5681554 VA: 0x5681554
	private void InitNightMode() { }

	// RVA: 0x56819A8 Offset: 0x56819A8 VA: 0x56819A8
	private void InitDawnMode() { }

	// RVA: 0x567B868 Offset: 0x567B868 VA: 0x567B868
	private void InitSnowMode() { }

	// RVA: 0x567DBCC Offset: 0x567DBCC VA: 0x567DBCC
	private void InitEnvWeather() { }

	// RVA: 0x567E044 Offset: 0x567E044 VA: 0x567E044
	private void InitEnvWeatherWaterInfo() { }

	// RVA: 0x5681B7C Offset: 0x5681B7C VA: 0x5681B7C
	private void RegisterWaterMats(Transform waterObj) { }

	// RVA: 0x567BBD8 Offset: 0x567BBD8 VA: 0x567BBD8
	private void InitLowConfigFog() { }

	// RVA: 0x567BC34 Offset: 0x567BC34 VA: 0x567BC34
	private void InitRTShadow() { }

	// RVA: 0x5681E54 Offset: 0x5681E54 VA: 0x5681E54
	private void InitRTShadowExchange() { }

	// RVA: 0x567C340 Offset: 0x567C340 VA: 0x567C340
	private void InitHDMode() { }

	// RVA: 0x567D398 Offset: 0x567D398 VA: 0x567D398
	private void InitFog() { }

	// RVA: 0x567D1C8 Offset: 0x567D1C8 VA: 0x567D1C8
	public void InitDesertEffect() { }

	// RVA: 0x567D73C Offset: 0x567D73C VA: 0x567D73C
	public void EnableCharacterBackLight() { }

	// RVA: 0x568274C Offset: 0x568274C VA: 0x568274C
	public void DisableCharacterBackLight() { }

	// RVA: 0x567D654 Offset: 0x567D654 VA: 0x567D654
	public void InitItemOutline() { }

	// RVA: 0x567D860 Offset: 0x567D860 VA: 0x567D860
	public void InitSceneLensFlares() { }

	// RVA: 0x567D9FC Offset: 0x567D9FC VA: 0x567D9FC
	private void ProcessSceneGraphicConfig() { }

	// RVA: 0x56814A4 Offset: 0x56814A4 VA: 0x56814A4
	public void CreateDynamicManager() { }

	// RVA: 0x5682840 Offset: 0x5682840 VA: 0x5682840
	public void InitRegionActDynamicList(string[] activityParams) { }

	// RVA: 0x5682C48 Offset: 0x5682C48 VA: 0x5682C48 Slot: 6
	protected override void OnDestroy() { }

	// RVA: 0x5683840 Offset: 0x5683840 VA: 0x5683840
	private void LateUpdate() { }

	// RVA: 0x56851E4 Offset: 0x56851E4 VA: 0x56851E4
	public void SwitchSpecialWaitingLand(bool isWaiting) { }

	// RVA: 0x567B030 Offset: 0x567B030 VA: 0x567B030
	public void SetLUTEffect(EInGameFilterSetting filter, Camera camera) { }

	// RVA: 0x5683210 Offset: 0x5683210 VA: 0x5683210
	public void ResetCharaLightIntensity() { }

	// RVA: 0x56856D0 Offset: 0x56856D0 VA: 0x56856D0
	public void SetBloomEnable(bool isEnable) { }

	// RVA: 0x5685880 Offset: 0x5685880 VA: 0x5685880
	public void SetBloomValue(float ultraIntensity, float ultraThreshold, float ultraSoftKnee, float ultraDiffusion, Color BloomColor) { }

	// RVA: 0x5685AE0 Offset: 0x5685AE0 VA: 0x5685AE0
	public void SetBloomMask() { }

	// RVA: 0x5683DE8 Offset: 0x5683DE8 VA: 0x5683DE8
	private void UpdateWater() { }

	// RVA: 0x5685E50 Offset: 0x5685E50 VA: 0x5685E50
	private void UpdateCloudPreview(float fadeFactor) { }

	// RVA: 0x567FE88 Offset: 0x567FE88 VA: 0x567FE88
	private void RegisterCloudPreview(GameObject previewGO) { }

	// RVA: 0x5686074 Offset: 0x5686074 VA: 0x5686074
	private void ReleaseCloudPreviews() { }

	// RVA: 0x56867FC Offset: 0x56867FC VA: 0x56867FC
	private void UpdateBuildingsPreview(float fadeFactor) { }

	// RVA: 0x5686AB0 Offset: 0x5686AB0 VA: 0x5686AB0
	private void UpdateExchangeBuildingsPreview(float fadeFactor) { }

	// RVA: 0x5686E40 Offset: 0x5686E40 VA: 0x5686E40
	private void UpdateTerrainPreviewAll(float fadeFactor) { }

	// RVA: 0x5686EC4 Offset: 0x5686EC4 VA: 0x5686EC4
	private void UpdateTerrainPreview(float fadeFactor) { }

	// RVA: 0x5687234 Offset: 0x5687234 VA: 0x5687234
	private void UpdateTerrainExchangePreview(float fadeFactor) { }

	// RVA: 0x5688A90 Offset: 0x5688A90 VA: 0x5688A90
	private void UpdateTerrainLod() { }

	// RVA: 0x5684360 Offset: 0x5684360 VA: 0x5684360
	private void UpdateTerrain() { }

	// RVA: 0x5683AEC Offset: 0x5683AEC VA: 0x5683AEC
	private void UpdateFog() { }

	// RVA: 0x5684ACC Offset: 0x5684ACC VA: 0x5684ACC
	private void UpateDaytimeMode() { }

	// RVA: 0x5689148 Offset: 0x5689148 VA: 0x5689148
	private void UpdateNightMode() { }

	// RVA: 0x5688E60 Offset: 0x5688E60 VA: 0x5688E60
	private void UpdateSkyBox() { }

	// RVA: 0x56891A4 Offset: 0x56891A4 VA: 0x56891A4
	private void UpdateDawnMode() { }

	// RVA: 0x5689200 Offset: 0x5689200 VA: 0x5689200
	private void UpdateSnowMode() { }

	// RVA: 0x5684B58 Offset: 0x5684B58 VA: 0x5684B58
	private void UpdateHDMode() { }

	// RVA: 0x5684BB4 Offset: 0x5684BB4 VA: 0x5684BB4
	private void UpdateDesertEffect() { }

	// RVA: 0x56876DC Offset: 0x56876DC VA: 0x56876DC
	private void ReleaseTerrainPreviewRes() { }

	// RVA: 0x5687EC8 Offset: 0x5687EC8 VA: 0x5687EC8
	private void ReleaseTerrainExchangePreviewRes() { }

	// RVA: 0x56895B0 Offset: 0x56895B0 VA: 0x56895B0
	private void CheckAndUnloadPreviewTex() { }

	// RVA: 0x5689870 Offset: 0x5689870 VA: 0x5689870
	private void CheckAndUnloadPreviewExchangeTex() { }

	// RVA: 0x5685CCC Offset: 0x5685CCC VA: 0x5685CCC
	private void ReleaseSeaPreviewRes() { }

	// RVA: 0x56811CC Offset: 0x56811CC VA: 0x56811CC
	private bool HasDynGenData() { }

	// RVA: 0x5689F80 Offset: 0x5689F80 VA: 0x5689F80
	public void UpdateSpectator() { }

	// RVA: 0x5684E18 Offset: 0x5684E18 VA: 0x5684E18
	private void UpdateNearWaterForLowQuality() { }

	// RVA: 0x568A07C Offset: 0x568A07C VA: 0x568A07C
	public void TriggerUpdateNearWaterForLowQuality() { }

	// RVA: 0x568302C Offset: 0x568302C VA: 0x568302C
	public void SetCameraPerspective(bool enabled) { }

	// RVA: 0x568A2EC Offset: 0x568A2EC VA: 0x568A2EC
	public void SetCameraPerspectiveColor(bool stuffed) { }

	// RVA: 0x568A3B0 Offset: 0x568A3B0 VA: 0x568A3B0
	public void RegistTextureOverride(string name, TextureOverride texture_override) { }

	// RVA: 0x568A4A0 Offset: 0x568A4A0 VA: 0x568A4A0
	public void RegistDynamicPrefabMesh(DynamicGeneratorManager.DynamicPrefabMesh prefab_mesh) { }

	// RVA: 0x568A584 Offset: 0x568A584 VA: 0x568A584
	public Material CreateAndGetAvatarTraceMaterial(bool creatEnemy = true, SceneGraphics.MaterialType type = 0) { }

	// RVA: 0x568AC1C Offset: 0x568AC1C VA: 0x568AC1C
	public void SetTraceColor(Color color, bool creatEnemy = true) { }

	// RVA: 0x568ADA0 Offset: 0x568ADA0 VA: 0x568ADA0
	public void SetTraceMaxAndMinDistance(Vector4 maxMin, bool creatEnemy = true) { }

	// RVA: 0x568AF4C Offset: 0x568AF4C VA: 0x568AF4C
	public void SetTraceWidth(float maxWidth, float minWidth, bool creatEnemy = true) { }

	// RVA: 0x568B0D8 Offset: 0x568B0D8 VA: 0x568B0D8
	public Material CreateAndGetAvatarTraceSpecialMaterial(bool isEnemy, float magnificationRate) { }

	// RVA: 0x568B340 Offset: 0x568B340 VA: 0x568B340
	public void SetTraceDepth(int depthOp, bool creatEnemy = true) { }

	// RVA: 0x568B488 Offset: 0x568B488 VA: 0x568B488
	public void SetRenderqueue(int renderQueue, bool creatEnemy = true) { }

	// RVA: 0x568B5CC Offset: 0x568B5CC VA: 0x568B5CC
	public void RegistNetworkMaterials(HashSet<NetworkMaterialInfo> network_mats, ENetworkMaterialGroup matType) { }

	// RVA: 0x568B9BC Offset: 0x568B9BC VA: 0x568B9BC
	public void OnRegionActiveTypeChanged() { }

	// RVA: 0x568BDB4 Offset: 0x568BDB4 VA: 0x568BDB4
	public void ApplyTextureOverrideType() { }

	// RVA: 0x568BAB0 Offset: 0x568BAB0 VA: 0x568BAB0
	public void RefreshDynamicPrefabMeshVisible() { }

	// RVA: 0x568C458 Offset: 0x568C458 VA: 0x568C458
	public void ApplyTrainingBillBoard() { }

	// RVA: 0x568C670 Offset: 0x568C670 VA: 0x568C670
	public void OnTriningBillBoardCDNFinish(ResultTextureInfo tex) { }

	// RVA: 0x568C094 Offset: 0x568C094 VA: 0x568C094
	public void ApplyBillboardCDNUrl() { }

	// RVA: 0x568BC9C Offset: 0x568BC9C VA: 0x568BC9C
	public void PreDownloadActivityCDNUrl(List<string> CDNUrls) { }

	// RVA: 0x568CA88 Offset: 0x568CA88 VA: 0x568CA88
	public void ApplyArenaScreenCDNUrl() { }

	// RVA: 0x568C244 Offset: 0x568C244 VA: 0x568C244
	public void ApplyDownloadAllIngameCDNForNetworkMaterials() { }

	// RVA: 0x568D17C Offset: 0x568D17C VA: 0x568D17C
	public void RegistIngameCDNNetworkMaterials(uint id, HashSet<NetworkMaterialInfo> network_mats, string defaultResourceID) { }

	// RVA: 0x568CC18 Offset: 0x568CC18 VA: 0x568CC18
	public void DownloadIngameCDNForNetworkMaterials(uint id, HashSet<NetworkMaterialInfo> network_mats) { }

	// RVA: 0x568DBD8 Offset: 0x568DBD8 VA: 0x568DBD8
	public void DownloadTextureForActivityNetworkMaterials(int activityType, HashSet<NetworkMaterialInfo> network_mats) { }

	// RVA: 0x568D4F0 Offset: 0x568D4F0 VA: 0x568D4F0
	private void HandleDefaultTextureForIngameCDN(HashSet<NetworkMaterialInfo> network_mats, string defaultResourceID) { }

	// RVA: 0x568D990 Offset: 0x568D990 VA: 0x568D990
	private void StartDownloadTextureByIdAndUrl(uint id, string url) { }

	// RVA: 0x568E1AC Offset: 0x568E1AC VA: 0x568E1AC
	private void SetActivityDownloadTexture(int activityType, string url) { }

	// RVA: 0x568C880 Offset: 0x568C880 VA: 0x568C880
	public void StartDownloadTexture() { }

	// RVA: 0x56832A0 Offset: 0x56832A0 VA: 0x56832A0
	public void CancelDownloadTexture() { }

	// RVA: 0x568E47C Offset: 0x568E47C VA: 0x568E47C
	public void OnDownloadedTextureByCDNId(ResultTextureInfo resultInfo) { }

	// RVA: 0x568E68C Offset: 0x568E68C VA: 0x568E68C
	private void AddAirTransPorterCdn(Texture tex) { }

	// RVA: 0x568E830 Offset: 0x568E830 VA: 0x568E830
	public void UnLoadAirTransPorterCdn() { }

	// RVA: 0x568EA40 Offset: 0x568EA40 VA: 0x568EA40
	public void OnDownloadedTextureByStyleAndType(ResultTextureInfo resultInfo) { }

	// RVA: 0x568F078 Offset: 0x568F078 VA: 0x568F078
	public void OnDownloadedTexture(ResultTextureInfo resultInfo) { }

	// RVA: 0x568F284 Offset: 0x568F284 VA: 0x568F284
	public static void ChangeToPreZShader(ref Material target_mat) { }

	// RVA: 0x568F428 Offset: 0x568F428 VA: 0x568F428
	public static void ChangeToPreZV2Shader(ref Material target_mat, out Material depth_mat) { }

	// RVA: 0x568F6BC Offset: 0x568F6BC VA: 0x568F6BC
	public void OnCameraChanged(Camera target_cam) { }

	// RVA: 0x568F84C Offset: 0x568F84C VA: 0x568F84C
	public void OnCameraUpdated() { }

	// RVA: 0x568F8A8 Offset: 0x568F8A8 VA: 0x568F8A8
	public void OnScreenShotRendering() { }

	// RVA: 0x568F9E4 Offset: 0x568F9E4 VA: 0x568F9E4
	public void OnSceneLoaded() { }

	// RVA: 0x568FAB4 Offset: 0x568FAB4 VA: 0x568FAB4
	public void RecordStreamerCollider() { }

	// RVA: 0x568FB1C Offset: 0x568FB1C VA: 0x568FB1C
	public void DeRecordStreamerCollider() { }

	// RVA: 0x568FB88 Offset: 0x568FB88 VA: 0x568FB88
	public int GetStreamerColliderCount() { }

	// RVA: 0x568FBE8 Offset: 0x568FBE8 VA: 0x568FBE8
	public bool IsSwitchingTerrain() { }

	// RVA: 0x568FCD4 Offset: 0x568FCD4 VA: 0x568FCD4
	public void OnDownloadFailed(CDNDownloadFailedInfo info) { }

	// RVA: 0x568FDB4 Offset: 0x568FDB4 VA: 0x568FDB4
	public bool OverrideLightSettings(SceneGraphics.LightSettings s) { }

	// RVA: 0x5690404 Offset: 0x5690404 VA: 0x5690404
	public bool RestoreLightSettings() { }

	// RVA: 0x5690494 Offset: 0x5690494 VA: 0x5690494
	public bool IsLightSettingsOverrided() { }

	// RVA: 0x56904FC Offset: 0x56904FC VA: 0x56904FC
	public SceneGraphics.LightSettings BackupLightSettingsRef() { }

	// RVA: 0x567EA28 Offset: 0x567EA28 VA: 0x567EA28
	private void OverridePendingLightSettingsInNeed() { }

	// RVA: 0x568FEFC Offset: 0x568FEFC VA: 0x568FEFC
	private void BackupLightSettings() { }

	// RVA: 0x5690154 Offset: 0x5690154 VA: 0x5690154
	private void ApplyLightSettings(SceneGraphics.LightSettings s) { }

	// RVA: 0x569055C Offset: 0x569055C VA: 0x569055C
	private static void UpdateSkyboxBlenderDefault() { }

	// RVA: 0x5690638 Offset: 0x5690638 VA: 0x5690638
	public void UpdateExchangeTerrain(GameObject terrainPreviewGO, GameObject housePreviewGO, GameObject terrainGO, GameObject cloudPreviewGO) { }

	// RVA: 0x5690B10 Offset: 0x5690B10 VA: 0x5690B10
	public void UpdateExchangeWater(GameObject farSeaWaterGO, GameObject nearSeaWaterGO, List<GameObject> nearRvierWaterGO) { }

	// RVA: 0x5690E70 Offset: 0x5690E70 VA: 0x5690E70
	public void UpdateExchangeEnvParameters(SceneGraphicsParameters para) { }

	// RVA: 0x5690F10 Offset: 0x5690F10 VA: 0x5690F10
	public void .ctor() { }

	// RVA: 0x569140C Offset: 0x569140C VA: 0x569140C
	private static void .cctor() { }

	// RVA: 0x569145C Offset: 0x569145C VA: 0x569145C
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class LightSettings // TypeDefIndex: 32611
{

	// Fields
	public float charaLightIntensityOff; // 0x10
	public float charaLightIntensityOn; // 0x14
	public Vector4 m_backLightDir; // 0x18
	public Vector4 m_backLightColor; // 0x28
	public Vector3 lightRot; // 0x38
	public Color lightColor; // 0x44
	public float lightIntensity; // 0x54
	public float shadowStrength; // 0x58
	public Color ambientColor; // 0x5C
	public Color fogColor; // 0x6C
	public float fogStartDistance; // 0x7C
	public float fogEndDistance; // 0x80

	// Methods

	// RVA: 0x56AC364 Offset: 0x56AC364 VA: 0x56AC364
	public SceneGraphics.LightSettings Clone() { }

	// RVA: 0x56AC434 Offset: 0x56AC434 VA: 0x56AC434
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MaterialType // TypeDefIndex: 32612
{

	// Fields
	public int value__; // 0x0
	public const SceneGraphics.MaterialType DepthCull = 0;
	public const SceneGraphics.MaterialType StencilCull = 1;
	public const SceneGraphics.MaterialType StencilWrite = 2;
	public const SceneGraphics.MaterialType NDotV = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnTerrainPreviewProc : MulticastDelegate // TypeDefIndex: 32613
{

	// Methods

	// RVA: 0x56AC70C Offset: 0x56AC70C VA: 0x56AC70C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x56AC830 Offset: 0x56AC830 VA: 0x56AC830 Slot: 13
	public virtual void Invoke(Material mat);

	// RVA: 0x56AC844 Offset: 0x56AC844 VA: 0x56AC844 Slot: 14
	public virtual IAsyncResult BeginInvoke(Material mat, AsyncCallback callback, object object);

	// RVA: 0x56AC894 Offset: 0x56AC894 VA: 0x56AC894 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32614
{

	// Fields
	public static readonly SceneGraphics.<>c <>9; // 0x0
	public static Predicate<GameObject> <>9__301_0; // 0x8

	// Methods

	// RVA: 0x56AC8A0 Offset: 0x56AC8A0 VA: 0x56AC8A0
	private static void .cctor() { }

	// RVA: 0x56AC904 Offset: 0x56AC904 VA: 0x56AC904
	public void .ctor() { }

	// RVA: 0x56AC90C Offset: 0x56AC90C VA: 0x56AC90C
	internal bool <UpdateExchangeWater>b__301_0(GameObject water) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass271_0 // TypeDefIndex: 32615
{

	// Fields
	public HashSet<NetworkMaterialInfo> network_mats; // 0x10

	// Methods

	// RVA: 0x56AC974 Offset: 0x56AC974 VA: 0x56AC974
	public void .ctor() { }

	// RVA: 0x56AC97C Offset: 0x56AC97C VA: 0x56AC97C
	internal void <HandleDefaultTextureForIngameCDN>b__0(uint tid, bool ret, Object res) { }
}
