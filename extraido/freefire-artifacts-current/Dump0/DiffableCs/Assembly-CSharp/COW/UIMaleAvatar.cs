// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMaleAvatar : UIStatedAvatar // TypeDefIndex: 15943
{

	// Fields
	public static UIMaleAvatar LocalAvatar; // 0x0
	public static uint WaitedFrames; // 0x8
	private GameObject m_PlaneGO; // 0x468
	private int m_LayerReplaceMask; // 0x470
	private Dictionary<Renderer, int> m_VFXRenderersWithLayer; // 0x478
	private LazyDictionary<int, UIMaleAvatar.EffectBundle> m_EffectBundleDic; // 0x480
	private List<MeshRenderer> m_FaceMaskRenderers; // 0x488
	private int m_LayerEntityValue; // 0x490
	private int m_LayerEntityOthers; // 0x494
	private int m_MaterialIndex; // 0x498
	private string playFlightAnimID; // 0x4A0

	// Properties
	public bool IsAvatarReady { get; }
	public ulong AccountId { get; set; }
	protected virtual bool ListenForQualityChanges { get; }

	// Methods

	// RVA: 0x1B55670 Offset: 0x1B55670 VA: 0x1B55670
	public bool get_IsAvatarReady() { }

	// RVA: 0x1B556C8 Offset: 0x1B556C8 VA: 0x1B556C8
	public ulong get_AccountId() { }

	// RVA: 0x1B55720 Offset: 0x1B55720 VA: 0x1B55720
	public void set_AccountId(ulong value) { }

	// RVA: 0x1B557EC Offset: 0x1B557EC VA: 0x1B557EC
	public static UIMaleAvatar GetLocalAvatar() { }

	// RVA: 0x1B55A40 Offset: 0x1B55A40 VA: 0x1B55A40
	private static void SetLocalAvatar(UIMaleAvatar s) { }

	// RVA: 0x1B55D38 Offset: 0x1B55D38 VA: 0x1B55D38
	public static UIMaleAvatar CreateAvatar(bool female) { }

	// RVA: 0x1B55EB0 Offset: 0x1B55EB0 VA: 0x1B55EB0 Slot: 40
	public override void RegisterPausableManager() { }

	// RVA: 0x1B55F40 Offset: 0x1B55F40 VA: 0x1B55F40 Slot: 34
	public override void InitAvatar(bool isLocal, bool isPreviewAvatar = false, int textureScale = 1, FrontEndPreviewComponent frontEndPreviewComponent, bool isTeammate = false) { }

	// RVA: 0x1B562DC Offset: 0x1B562DC VA: 0x1B562DC
	private void OnDisable() { }

	// RVA: 0x1B56450 Offset: 0x1B56450 VA: 0x1B56450 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x1B5690C Offset: 0x1B5690C VA: 0x1B5690C Slot: 74
	protected virtual void OnAvatarDisabled() { }

	// RVA: 0x1B569C4 Offset: 0x1B569C4 VA: 0x1B569C4 Slot: 75
	protected virtual bool get_ListenForQualityChanges() { }

	// RVA: 0x1B56A1C Offset: 0x1B56A1C VA: 0x1B56A1C Slot: 76
	protected virtual void OnQualityChanged() { }

	// RVA: 0x1B56A88 Offset: 0x1B56A88 VA: 0x1B56A88
	public void SetLightVisble(bool isVisble) { }

	// RVA: 0x1B56B74 Offset: 0x1B56B74 VA: 0x1B56B74
	public void SetLightLayer(int layer) { }

	// RVA: 0x1B56C64 Offset: 0x1B56C64 VA: 0x1B56C64 Slot: 44
	protected override void CharacterUpdateCallBack(UMAData umaData) { }

	// RVA: 0x1B56EE8 Offset: 0x1B56EE8 VA: 0x1B56EE8
	public void SetCastShadow(bool castShadow, EFrontendPlannarShadowType ePlannarShadowType = 0) { }

	// RVA: 0x1B57000 Offset: 0x1B57000 VA: 0x1B57000
	public void SetAvatarPlaneShow(bool isShow) { }

	// RVA: 0x1B561B8 Offset: 0x1B561B8 VA: 0x1B561B8
	private void InitPlaneGo() { }

	// RVA: 0x1B570EC Offset: 0x1B570EC VA: 0x1B570EC
	public void StartShowGachaPose() { }

	// RVA: 0x1B57140 Offset: 0x1B57140 VA: 0x1B57140
	public void SetAvatarData(UIModelAvatarBase.AvatarData aData, uint collectionid = 0, uint collectionLevel = 3) { }

	// RVA: 0x1B57274 Offset: 0x1B57274 VA: 0x1B57274
	public void OnClothUpdate(object[] data) { }

	// RVA: 0x1B5744C Offset: 0x1B5744C VA: 0x1B5744C
	public void SetForceChangeRace() { }

	// RVA: 0x1B574A0 Offset: 0x1B574A0 VA: 0x1B574A0
	public void ResetToModelCurrentAvatar(bool resetcollection = true) { }

	// RVA: 0x1B576DC Offset: 0x1B576DC VA: 0x1B576DC
	public void InitMatchResultTeammatesAnim(bool win, bool hasWeapon, bool isKnife, UIAnimedAvatar.GunType gunType, bool playAtEnd = false) { }

	// RVA: 0x1B5791C Offset: 0x1B5791C VA: 0x1B5791C
	public void InitMatchResultMVPAnim(bool win) { }

	// RVA: 0x1B5798C Offset: 0x1B5798C VA: 0x1B5798C
	public void PlayMVPAnim() { }

	// RVA: 0x1B57A14 Offset: 0x1B57A14 VA: 0x1B57A14
	public float PlayGroupAnimAsMVP(ResourceID resID) { }

	// RVA: 0x1B57BF8 Offset: 0x1B57BF8 VA: 0x1B57BF8
	public float PlayFreezeGroupAnimAsMvp(ResourceID groupAnimId, ResourceID freezeIdleAnimId) { }

	// RVA: 0x1B57EC4 Offset: 0x1B57EC4 VA: 0x1B57EC4 Slot: 61
	protected override void DoUpdate() { }

	// RVA: 0x1B57F20 Offset: 0x1B57F20 VA: 0x1B57F20
	public void SetAvatarForward(bool isForward, bool adaptBackpack) { }

	// RVA: 0x1B58070 Offset: 0x1B58070 VA: 0x1B58070
	public void SetAvatarPos(Vector3 localPos) { }

	// RVA: 0x1B58118 Offset: 0x1B58118 VA: 0x1B58118
	public void SetAvatarPosOffset(Vector3 localPos) { }

	// RVA: 0x1B581D0 Offset: 0x1B581D0 VA: 0x1B581D0
	public Vector3 GetAvatarWorldPos() { }

	// RVA: 0x1B5823C Offset: 0x1B5823C VA: 0x1B5823C
	public Transform GetAvatarTransform() { }

	// RVA: 0x1B5829C Offset: 0x1B5829C VA: 0x1B5829C
	public void SetAvatarPosByWorldPos(Vector3 worldPos) { }

	// RVA: 0x1B58344 Offset: 0x1B58344 VA: 0x1B58344
	public void SetAvatarRotate(float rotateY, bool offsetParentY = false) { }

	[SkipRename]
	// RVA: 0x1B5846C Offset: 0x1B5846C VA: 0x1B5846C
	public void AnimationHide(int hideEffect) { }

	[SkipRename]
	// RVA: 0x1B58870 Offset: 0x1B58870 VA: 0x1B58870
	public void AnimationShow(int showEffect) { }

	// RVA: 0x1B588F4 Offset: 0x1B588F4 VA: 0x1B588F4 Slot: 67
	public override void UpdateAnimationEvent(bool flag = true, bool effectFlag = true) { }

	[SkipRename]
	// RVA: 0x1B58BC8 Offset: 0x1B58BC8 VA: 0x1B58BC8
	public void VFXHide(int showEffect) { }

	[SkipRename]
	// RVA: 0x1B58C44 Offset: 0x1B58C44 VA: 0x1B58C44
	public void VFXShow(int showEffect) { }

	// RVA: 0x1B58D58 Offset: 0x1B58D58 VA: 0x1B58D58
	public bool GetVisibleState() { }

	// RVA: 0x1B58DB4 Offset: 0x1B58DB4 VA: 0x1B58DB4
	public void PreviewPermanentEffect(uint effectItemID) { }

	// RVA: 0x1B59314 Offset: 0x1B59314 VA: 0x1B59314
	public void LoadTailorClothTriggerEffect(uint effectItemID) { }

	[IDTag(0)]
	// RVA: 0x1B59CCC Offset: 0x1B59CCC VA: 0x1B59CCC
	public void PreviewEventTriggerEffect(uint effectItemID) { }

	// RVA: 0x1B59ECC Offset: 0x1B59ECC VA: 0x1B59ECC
	public void ShowPrivilegeTriggerEffect() { }

	[IDTag(1)]
	// RVA: 0x1B59F9C Offset: 0x1B59F9C VA: 0x1B59F9C
	public void PreviewEventTriggerEffect(ClothTriggerEffectPreviewData data) { }

	// RVA: 0x1B5A15C Offset: 0x1B5A15C VA: 0x1B5A15C
	public void PreviewMultipleTriggerEffectAnim(ClothTriggerEffectPreviewData data, ResourceID animId) { }

	// RVA: 0x1B5A2F0 Offset: 0x1B5A2F0 VA: 0x1B5A2F0
	public void PreviewTailorFootHalo() { }

	// RVA: 0x1B5A34C Offset: 0x1B5A34C VA: 0x1B5A34C
	public void PreviewTailorSpotLight() { }

	// RVA: 0x1B5A3B8 Offset: 0x1B5A3B8 VA: 0x1B5A3B8
	public void SetTailorLobbyEffectVisible(bool show) { }

	// RVA: 0x1B5A530 Offset: 0x1B5A530 VA: 0x1B5A530
	public void RefreshTailorEffect() { }

	// RVA: 0x1B5A5B4 Offset: 0x1B5A5B4 VA: 0x1B5A5B4
	public int SetAdditiveEffect(Material mat, Camera cam, CameraEvent cameraEvent = 17, bool enableLightingFix = false) { }

	// RVA: 0x1B5B250 Offset: 0x1B5B250 VA: 0x1B5B250
	public int SetAdditiveEffectForFlame25B(Material mat, Camera cam) { }

	// RVA: 0x1B5B634 Offset: 0x1B5B634 VA: 0x1B5B634
	private void AddCommandBufferForFlame25B(int index) { }

	// RVA: 0x1B5BD38 Offset: 0x1B5BD38 VA: 0x1B5BD38
	public void RemoveAdditiveEffect(int index) { }

	// RVA: 0x1B5BE28 Offset: 0x1B5BE28 VA: 0x1B5BE28
	private void RemoveCommand(int index) { }

	// RVA: 0x1B5BF20 Offset: 0x1B5BF20 VA: 0x1B5BF20
	private void RemoveDic(int index) { }

	// RVA: 0x1B56710 Offset: 0x1B56710 VA: 0x1B56710
	public void OnEffectDestory() { }

	// RVA: 0x1B5BFFC Offset: 0x1B5BFFC VA: 0x1B5BFFC
	private void RemoveCommandBuffer(int index) { }

	// RVA: 0x1B5C20C Offset: 0x1B5C20C VA: 0x1B5C20C
	private Light ResolveAdditiveMainLight() { }

	// RVA: 0x1B5C414 Offset: 0x1B5C414 VA: 0x1B5C414
	private void DrawRendererSubMeshes(CommandBuffer command, Renderer renderer, Mesh mesh, Material mat, int shaderPass) { }

	// RVA: 0x1B5A82C Offset: 0x1B5A82C VA: 0x1B5A82C
	private void AddCommandBuffer(int index) { }

	// RVA: 0x1B5C5F4 Offset: 0x1B5C5F4 VA: 0x1B5C5F4
	public static UIMaleAvatar GetUIMaleAvatarComponent(GameObject gameObject) { }

	// RVA: 0x1B5C808 Offset: 0x1B5C808 VA: 0x1B5C808
	public static TransformEmoteInfo GetTransformEmoteInfo() { }

	// RVA: 0x1B5C988 Offset: 0x1B5C988 VA: 0x1B5C988
	public void PlayAvatarAnimOnFlight(string animId) { }

	// RVA: 0x1B5CB94 Offset: 0x1B5CB94 VA: 0x1B5CB94
	private void UpdateAvatarAnimOnFlight(UIStatedAvatar s) { }

	// RVA: 0x1B5CB04 Offset: 0x1B5CB04 VA: 0x1B5CB04
	public void ResetFlightPreviewAnim() { }

	// RVA: 0x1B5CD04 Offset: 0x1B5CD04 VA: 0x1B5CD04
	public void .ctor() { }

	// RVA: 0x1B5CDF4 Offset: 0x1B5CDF4 VA: 0x1B5CDF4
	private static void .cctor() { }

	// RVA: 0x1B5CE44 Offset: 0x1B5CE44 VA: 0x1B5CE44
	public void <>iFixBaseProxy_InitAvatar(bool P0, bool P1, int P2, FrontEndPreviewComponent P3, bool P4) { }

	// RVA: 0x1B5CE4C Offset: 0x1B5CE4C VA: 0x1B5CE4C
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x1B5CE54 Offset: 0x1B5CE54 VA: 0x1B5CE54
	public void <>iFixBaseProxy_RegisterPausableManager() { }

	// RVA: 0x1B5CE5C Offset: 0x1B5CE5C VA: 0x1B5CE5C
	public void <>iFixBaseProxy_CharacterUpdateCallBack(UMAData P0) { }

	// RVA: 0x1B5CE64 Offset: 0x1B5CE64 VA: 0x1B5CE64
	public void <>iFixBaseProxy_DoUpdate() { }

	// RVA: 0x1B5CE6C Offset: 0x1B5CE6C VA: 0x1B5CE6C
	public void <>iFixBaseProxy_UpdateAnimationEvent(bool P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EffectBundle // TypeDefIndex: 15942
{

	// Fields
	public Material Mat; // 0x10
	public CommandBuffer Command; // 0x18
	public Camera Camera; // 0x20
	public CameraEvent CamEvent; // 0x28
	public bool EnableLightingFix; // 0x2C

	// Methods

	// RVA: 0x1B77BB4 Offset: 0x1B77BB4 VA: 0x1B77BB4
	public void .ctor() { }
}
