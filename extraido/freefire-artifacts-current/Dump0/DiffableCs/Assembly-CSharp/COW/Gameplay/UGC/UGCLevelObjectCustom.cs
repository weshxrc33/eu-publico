// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLevelObjectCustom : BaseAutoGenIDLevelObject, BNCMMHBANMH, AJFNBOLNFHD // TypeDefIndex: 32770
{

	// Fields
	private IUGCModuleArchTypeMgr m_ArchTypeMgr; // 0x138
	private string m_ArchTypeID; // 0x140
	private GameObject m_ImplGameObject; // 0x148
	private MeshFilter m_ImplMeshFilter; // 0x150
	private MeshRenderer m_ImplMeshRenderer; // 0x158
	protected string m_AnimationControllerEntityID; // 0x160
	private UGCAnimationControllerEntity m_AnimationController; // 0x168
	private UGCSkeletonAvatarSystem m_avatarSystem; // 0x170
	[CompilerGenerated]
	private Action OnAvatarVisualChanged; // 0x178
	private UGCGameObject m_resGameObject; // 0x180
	private UGCResCombineMeshRenderer m_resCombineMeshRenderer; // 0x188
	private UGCResourceCollider m_resCollider; // 0x190
	private bool m_isCacheAvatarPartVisableMask1; // 0x198
	private bool m_isCacheAvatarPartVisableMask2; // 0x199
	private bool m_isCacheAvatarPartVisableMask3; // 0x19A
	private bool m_isCacheAvatarPartVisableMask4; // 0x19B
	private int m_cacheAvatarPartVisableMask1; // 0x19C
	private int m_cacheAvatarPartVisableMask2; // 0x1A0
	private int m_cacheAvatarPartVisableMask3; // 0x1A4
	private int m_cacheAvatarPartVisableMask4; // 0x1A8
	private bool m_isCacheFFAvatarID; // 0x1AC
	private int m_cacheFFAvatarID; // 0x1B0
	private UGCParticles m_Particles; // 0x1B8
	private bool m_lateVisualTickRegistered; // 0x1C0
	private UGCEntityDataStore m_DataStore; // 0x1C8
	private int m_ForceLayer; // 0x1D0
	private UGCTransformClothInfoEntity m_transformClothEntity; // 0x1D8
	private string m_curResCombineBatchUUID; // 0x1E0
	private bool m_isMeshLoaded; // 0x1E8
	private UGCMesh m_resMeshRendererMesh; // 0x1F0
	private string m_loadingMeshUUID; // 0x1F8
	private bool m_isMaterialLoaded; // 0x200
	private UGCMaterial[] m_cacheUgcMaterials; // 0x208
	private Material[] m_cacheMaterials; // 0x210
	[CompilerGenerated]
	private bool <UsePhysicalCharacterController>k__BackingField; // 0x218
	[CompilerGenerated]
	private PhysicalCCT <PhysicalCCT>k__BackingField; // 0x220
	[CompilerGenerated]
	private Vector3 <InputVelocity>k__BackingField; // 0x228
	private Vector3 m_InputForward; // 0x234
	private bool m_NeedSetForward; // 0x240

	// Properties
	private bool IsDestroyed { get; }
	public bool UsePhysicalCharacterController { get; set; }
	public PhysicalCCT PhysicalCCT { get; set; }
	public Vector3 InputVelocity { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x570A390 Offset: 0x570A390 VA: 0x570A390
	public void add_OnAvatarVisualChanged(Action value) { }

	[CompilerGenerated]
	// RVA: 0x570A434 Offset: 0x570A434 VA: 0x570A434
	public void remove_OnAvatarVisualChanged(Action value) { }

	// RVA: 0x570A4D8 Offset: 0x570A4D8 VA: 0x570A4D8 Slot: 74
	protected override void PreRegister() { }

	// RVA: 0x570A534 Offset: 0x570A534 VA: 0x570A534 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x570A5AC Offset: 0x570A5AC VA: 0x570A5AC Slot: 57
	public override void OnUGCEntityCreated(string entityID, string archTypeID) { }

	// RVA: 0x570AD4C Offset: 0x570AD4C VA: 0x570AD4C Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x570B0A8 Offset: 0x570B0A8 VA: 0x570B0A8
	private void ReleaseUGCResourceRefs() { }

	// RVA: 0x570B3D8 Offset: 0x570B3D8 VA: 0x570B3D8 Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x570D7E4 Offset: 0x570D7E4 VA: 0x570D7E4
	private bool get_IsDestroyed() { }

	// RVA: 0x570C22C Offset: 0x570C22C VA: 0x570C22C
	private void SetCombineBatchResUUID(string resUUID) { }

	// RVA: 0x570C000 Offset: 0x570C000 VA: 0x570C000
	private void SetResUUID(string resUUID) { }

	// RVA: 0x570D89C Offset: 0x570D89C VA: 0x570D89C
	private void ValidateMeshRendererObject() { }

	// RVA: 0x570DED4 Offset: 0x570DED4 VA: 0x570DED4 Slot: 60
	public override void OnExtraRenderLayerChanged() { }

	// RVA: 0x570CD50 Offset: 0x570CD50 VA: 0x570CD50
	private void SetColliderResID(string resUUID) { }

	// RVA: 0x570C554 Offset: 0x570C554 VA: 0x570C554
	private void SetMeshID(string resUUID) { }

	// RVA: 0x570C860 Offset: 0x570C860 VA: 0x570C860
	private void SetMaterialIDs(List<object> resUUIDs) { }

	// RVA: 0x570E100 Offset: 0x570E100 VA: 0x570E100
	private void OnAvatarSkeletonBuilt(GameObject skeletonRoot, bool success) { }

	// RVA: 0x570E1DC Offset: 0x570E1DC VA: 0x570E1DC
	private void OnAvatarPartCreated(string group, string part, Renderer renderer) { }

	// RVA: 0x570D06C Offset: 0x570D06C VA: 0x570D06C
	private void RaiseAvatarVisualChanged() { }

	// RVA: 0x570D0E8 Offset: 0x570D0E8 VA: 0x570D0E8
	private void RefreshSelfState() { }

	// RVA: 0x570E2D4 Offset: 0x570E2D4 VA: 0x570E2D4
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x570E5C8 Offset: 0x570E5C8 VA: 0x570E5C8
	private void OnTriggerExit(Collider other) { }

	// RVA: 0x570E8BC Offset: 0x570E8BC VA: 0x570E8BC
	private void OnEnable() { }

	// RVA: 0x570EC14 Offset: 0x570EC14 VA: 0x570EC14
	private void OnDisable() { }

	// RVA: 0x570EC80 Offset: 0x570EC80 VA: 0x570EC80
	private void RefreshDynamicCombineRenderer() { }

	// RVA: 0x570ED38 Offset: 0x570ED38 VA: 0x570ED38 Slot: 59
	public override void SetUGCStatic(bool isStatic) { }

	// RVA: 0x570EDB0 Offset: 0x570EDB0 VA: 0x570EDB0
	private void InitAnimationController() { }

	// RVA: 0x570C4C0 Offset: 0x570C4C0 VA: 0x570C4C0
	private bool NeedLateVisualTick() { }

	// RVA: 0x570C444 Offset: 0x570C444 VA: 0x570C444
	internal void RequestLateVisualTick() { }

	// RVA: 0x570EB24 Offset: 0x570EB24 VA: 0x570EB24
	private void RegisterLateVisualTick() { }

	// RVA: 0x570B2E8 Offset: 0x570B2E8 VA: 0x570B2E8
	private void UnregisterLateVisualTick() { }

	// RVA: 0x570EE78 Offset: 0x570EE78 VA: 0x570EE78
	private UGCLateVisualObjectDriver GetLateVisualObjectDriver() { }

	// RVA: 0x570EFD0 Offset: 0x570EFD0 VA: 0x570EFD0
	private void OnDrivenLateVisualTick() { }

	// RVA: 0x570F128 Offset: 0x570F128 VA: 0x570F128
	private void UpdateAnimation() { }

	// RVA: 0x570F274 Offset: 0x570F274 VA: 0x570F274
	public void PlayEmoteOrClip(string emoteOrClipUUID, bool isLoop) { }

	// RVA: 0x570F318 Offset: 0x570F318 VA: 0x570F318
	public void StopCharacterAnimationClip() { }

	// RVA: 0x570F38C Offset: 0x570F38C VA: 0x570F38C
	public void PauseCharacterAnimationClip() { }

	// RVA: 0x570F400 Offset: 0x570F400 VA: 0x570F400
	public void ResumeCharacterAnimationClip() { }

	// RVA: 0x570F474 Offset: 0x570F474 VA: 0x570F474
	public void ResetCharacterAnimationClip() { }

	// RVA: 0x570F4E8 Offset: 0x570F4E8 VA: 0x570F4E8
	public void PauseCurrentAnimation(bool isPause) { }

	// RVA: 0x570F588 Offset: 0x570F588 VA: 0x570F588
	private void OnMeshChanged(UGCResource res) { }

	// RVA: 0x570F750 Offset: 0x570F750 VA: 0x570F750
	private void OnMaterialChanged(UGCResource res) { }

	// RVA: 0x570F8E4 Offset: 0x570F8E4 VA: 0x570F8E4 Slot: 90
	public float GetMoverMass() { }

	// RVA: 0x570FA08 Offset: 0x570FA08 VA: 0x570FA08 Slot: 91
	public Vector3 GetMoverCenterOfRotation() { }

	// RVA: 0x570FA6C Offset: 0x570FA6C VA: 0x570FA6C Slot: 92
	public Vector3 GetMoverVelocity() { }

	// RVA: 0x570FBC4 Offset: 0x570FBC4 VA: 0x570FBC4 Slot: 93
	public Vector3 GetMoverAngularVelocity() { }

	// RVA: 0x570FD34 Offset: 0x570FD34 VA: 0x570FD34 Slot: 94
	public void AddForceAtPosition(Vector3 value, ForceMode mode, Vector3 hitPoint) { }

	[CompilerGenerated]
	// RVA: 0x570FDEC Offset: 0x570FDEC VA: 0x570FDEC Slot: 95
	public bool get_UsePhysicalCharacterController() { }

	[CompilerGenerated]
	// RVA: 0x570FDF4 Offset: 0x570FDF4 VA: 0x570FDF4 Slot: 96
	public void set_UsePhysicalCharacterController(bool value) { }

	[CompilerGenerated]
	// RVA: 0x570FDFC Offset: 0x570FDFC VA: 0x570FDFC Slot: 97
	public PhysicalCCT get_PhysicalCCT() { }

	[CompilerGenerated]
	// RVA: 0x570FE04 Offset: 0x570FE04 VA: 0x570FE04
	protected void set_PhysicalCCT(PhysicalCCT value) { }

	[CompilerGenerated]
	// RVA: 0x570FE10 Offset: 0x570FE10 VA: 0x570FE10
	public Vector3 get_InputVelocity() { }

	[CompilerGenerated]
	// RVA: 0x570FE20 Offset: 0x570FE20 VA: 0x570FE20
	public void set_InputVelocity(Vector3 value) { }

	// RVA: 0x570A874 Offset: 0x570A874 VA: 0x570A874
	public void InitPhysicalCCT() { }

	// RVA: 0x570FE30 Offset: 0x570FE30 VA: 0x570FE30
	public void OnFixedUpdateCCT() { }

	// RVA: 0x570FFB0 Offset: 0x570FFB0 VA: 0x570FFB0
	private bool Is3PCustomPlayer() { }

	// RVA: 0x57101C0 Offset: 0x57101C0 VA: 0x57101C0
	private bool IsLocalCustomPlayer() { }

	// RVA: 0x57103D0 Offset: 0x57103D0 VA: 0x57103D0 Slot: 101
	private void COW.GamePlay.IPhysicalCharacter.BeforeCCTUpdate() { }

	// RVA: 0x571042C Offset: 0x571042C VA: 0x571042C Slot: 104
	private Quaternion COW.GamePlay.IPhysicalCharacter.UpdateRotation(Quaternion BaseRotation, float gameTime, float deltaTime) { }

	// RVA: 0x57107B8 Offset: 0x57107B8 VA: 0x57107B8 Slot: 105
	private Vector3 COW.GamePlay.IPhysicalCharacter.UpdateVelocity(Vector3 BaseVelocity, float gameTime, float deltaTime) { }

	// RVA: 0x5710B38 Offset: 0x5710B38 VA: 0x5710B38
	private Vector3 UpdateVelocity_CustomObj(Vector3 BaseVelocity, Vector3 inputVelocity) { }

	// RVA: 0x571098C Offset: 0x571098C VA: 0x571098C
	private Vector3 UpdateVelocity_CustomPlayer(Vector3 BaseVelocity, Vector3 inputVelocity) { }

	// RVA: 0x5710CF8 Offset: 0x5710CF8 VA: 0x5710CF8 Slot: 102
	private void COW.GamePlay.IPhysicalCharacter.AfterCCTUpdate() { }

	// RVA: 0x5710D6C Offset: 0x5710D6C VA: 0x5710D6C Slot: 103
	private void COW.GamePlay.IPhysicalCharacter.AfterUpdateGroundState() { }

	// RVA: 0x5710DC8 Offset: 0x5710DC8 VA: 0x5710DC8 Slot: 108
	private void COW.GamePlay.IPhysicalCharacter.OnControllerColliderHit(ControllerColliderHit hit) { }

	// RVA: 0x5711004 Offset: 0x5711004 VA: 0x5711004 Slot: 106
	private void COW.GamePlay.IPhysicalCharacter.OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint) { }

	// RVA: 0x57110BC Offset: 0x57110BC VA: 0x57110BC Slot: 107
	private void COW.GamePlay.IPhysicalCharacter.OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint) { }

	// RVA: 0x5711174 Offset: 0x5711174 VA: 0x5711174 Slot: 98
	public void APICCTMove(Vector3 movement) { }

	// RVA: 0x57112C8 Offset: 0x57112C8 VA: 0x57112C8 Slot: 99
	public void APICCTTeleport(Vector3 position) { }

	// RVA: 0x5711460 Offset: 0x5711460 VA: 0x5711460 Slot: 100
	private void COW.GamePlay.IPhysicalCharacter.APICCTForward(Vector3 forward) { }

	// RVA: 0x5711634 Offset: 0x5711634 VA: 0x5711634
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x57116E8 Offset: 0x57116E8 VA: 0x57116E8
	private void <SetCombineBatchResUUID>b__38_0(bool succ, UGCResCombineMeshRenderer resObj) { }

	[CompilerGenerated]
	// RVA: 0x5711C6C Offset: 0x5711C6C VA: 0x5711C6C
	private void <SetResUUID>b__39_0(bool succ, UGCGameObject resObj) { }

	[CompilerGenerated]
	// RVA: 0x57121E4 Offset: 0x57121E4 VA: 0x57121E4
	private void <SetColliderResID>b__42_0(bool succ, UGCResourceCollider resObj) { }

	// RVA: 0x5712474 Offset: 0x5712474 VA: 0x5712474
	public void <>iFixBaseProxy_PreRegister() { }

	// RVA: 0x571247C Offset: 0x571247C VA: 0x571247C
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x5712484 Offset: 0x5712484 VA: 0x5712484
	public void <>iFixBaseProxy_OnUGCEntityCreated(string P0, string P1) { }

	// RVA: 0x571248C Offset: 0x571248C VA: 0x571248C
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x5712494 Offset: 0x5712494 VA: 0x5712494
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }

	// RVA: 0x571249C Offset: 0x571249C VA: 0x571249C
	public void <>iFixBaseProxy_OnExtraRenderLayerChanged() { }

	// RVA: 0x57124A4 Offset: 0x57124A4 VA: 0x57124A4
	public void <>iFixBaseProxy_SetUGCStatic(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 32768
{

	// Fields
	public UGCLevelObjectCustom <>4__this; // 0x10
	public string resUUID; // 0x18

	// Methods

	// RVA: 0x570E0F0 Offset: 0x570E0F0 VA: 0x570E0F0
	public void .ctor() { }

	// RVA: 0x57124AC Offset: 0x57124AC VA: 0x57124AC
	internal void <SetMeshID>b__0(bool succ, UGCMesh resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 32769
{

	// Fields
	public int cacheIndex; // 0x10
	public UGCLevelObjectCustom <>4__this; // 0x18

	// Methods

	// RVA: 0x570E0F8 Offset: 0x570E0F8 VA: 0x570E0F8
	public void .ctor() { }

	// RVA: 0x5712718 Offset: 0x5712718 VA: 0x5712718
	internal void <SetMaterialIDs>b__0(bool succ, UGCMaterial resObj) { }
}
