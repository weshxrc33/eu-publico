// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPetAvatar : Entity // TypeDefIndex: 15988
{

	// Fields
	private uint m_PetID; // 0x68
	private uint m_SkinId; // 0x6C
	private Animation m_animator; // 0x70
	private UIItemInputHandler m_AvatarInput; // 0x78
	private BoxCollider m_boxCollider; // 0x80
	private bool m_CanClick; // 0x88
	private string keep_animation_loop; // 0x90
	private uint keep_animation_loop_id; // 0x98
	private bool start_random_play; // 0x9C
	private const float random_time = 8;
	private float time_conter; // 0xA0
	private static GameObject Effect_Upgrade; // 0x0
	private static GameObject Effect_Feed; // 0x8
	private static GameObject Effect_FeedMore; // 0x10
	private GameObject vfx_pet_lobby; // 0xA8
	private GameObject vfx_petfood; // 0xB0
	private GameObject vfx_petfood_multi; // 0xB8
	private Dictionary<string, List<GameObject>> effect_dic; // 0xC0
	private FeedType food_action_flag; // 0xC8
	private string current_action; // 0xD0
	public Action<bool> IsEmoteChange; // 0xD8
	private bool m_PlayPetLoopIdleSound; // 0xE0
	private AudioResource IdleAudioRes; // 0xE8
	private uint m_PetSoundPlayingID; // 0xF0
	private uint m_PetVoicePlayingID; // 0xF4
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xF8
	private float OffsetX; // 0x100
	private float OffsetY; // 0x104
	private bool m_PlayLoopIdle; // 0x108
	private float m_LoopIdleCount; // 0x10C
	private Vector3 pressPos; // 0x110
	private Vector3 releasePos; // 0x11C

	// Properties
	public Animation Animation { get; }

	// Methods

	// RVA: 0x1B92758 Offset: 0x1B92758 VA: 0x1B92758
	public Animation get_Animation() { }

	// RVA: 0x1B927B0 Offset: 0x1B927B0 VA: 0x1B927B0
	public static uint CreateAvatar(uint petId = 0, uint skinId = 0, FrontEndPreviewComponent frontEndPreviewComponent, bool playPetLoopIdleSound = false, bool needPlaneShadow = false, Action<uint, UIPetAvatar> petAvatarCreatedCallback) { }

	// RVA: 0x1B9304C Offset: 0x1B9304C VA: 0x1B9304C
	private static void OnAsyncLoadPetGameObjectFailed(Action<uint, UIPetAvatar> petAvatarCreatedCallback) { }

	// RVA: 0x1B930C4 Offset: 0x1B930C4 VA: 0x1B930C4
	private static void OnPetGameObjectCreated(uint ticket, GameObject petGo, uint petId, uint skinId, bool playPetLoopIdleSound, FrontEndPreviewComponent frontEndPreviewComponent, bool needPlaneShadow, Action<uint, UIPetAvatar> petAvatarCreatedCallback) { }

	// RVA: 0x1B93918 Offset: 0x1B93918 VA: 0x1B93918
	public BoxCollider GetPetCollider() { }

	// RVA: 0x1B93970 Offset: 0x1B93970 VA: 0x1B93970
	private void Awake() { }

	// RVA: 0x1B93450 Offset: 0x1B93450 VA: 0x1B93450
	private static void InitPetAnimClip(UIPetAvatar pet_avatar) { }

	// RVA: 0x1B93A24 Offset: 0x1B93A24 VA: 0x1B93A24
	public uint GetPetID() { }

	// RVA: 0x1B93A7C Offset: 0x1B93A7C VA: 0x1B93A7C
	public uint GetPetSkinId() { }

	// RVA: 0x1B93AD4 Offset: 0x1B93AD4 VA: 0x1B93AD4
	public void DisActiveLobbyEffect() { }

	// RVA: 0x1B93CC4 Offset: 0x1B93CC4 VA: 0x1B93CC4
	public void SetLobbyEffect(Vector3 position) { }

	// RVA: 0x1B94004 Offset: 0x1B94004 VA: 0x1B94004
	private void UnLoadLobbyEffect() { }

	// RVA: 0x1B9410C Offset: 0x1B9410C VA: 0x1B9410C
	public void SetInputEnable(bool inputEnable) { }

	// RVA: 0x1B941F4 Offset: 0x1B941F4 VA: 0x1B941F4
	public void SetClickenabled(bool enabled) { }

	// RVA: 0x1B94254 Offset: 0x1B94254 VA: 0x1B94254
	public void SetBoxColiderenabled() { }

	// RVA: 0x1B94328 Offset: 0x1B94328 VA: 0x1B94328
	public void SetCastShadow(bool castShadow, EFrontendPlannarShadowType ePlannarShadowType = 0) { }

	// RVA: 0x1B94448 Offset: 0x1B94448 VA: 0x1B94448
	private void Update() { }

	// RVA: 0x1B94E30 Offset: 0x1B94E30 VA: 0x1B94E30
	private void CheckPlayIdleSound() { }

	// RVA: 0x1B944C0 Offset: 0x1B944C0 VA: 0x1B944C0
	private void CheckPetOnClick() { }

	// RVA: 0x1B9528C Offset: 0x1B9528C VA: 0x1B9528C
	private Camera GetCameraByCurrentNavigation() { }

	// RVA: 0x1B95680 Offset: 0x1B95680 VA: 0x1B95680
	private void DoPetLobbyClick(Ray ray) { }

	// RVA: 0x1B95A84 Offset: 0x1B95A84 VA: 0x1B95A84
	private void DoPetViewClick(Ray ray) { }

	// RVA: 0x1B9492C Offset: 0x1B9492C VA: 0x1B9492C
	private void CheckAnimationPlayState() { }

	// RVA: 0x1B9485C Offset: 0x1B9485C VA: 0x1B9485C
	private void CheckNeedRandomPlayAction(float time) { }

	// RVA: 0x1B9674C Offset: 0x1B9674C VA: 0x1B9674C
	private uint GetRandomNameInLevelUnlock() { }

	// RVA: 0x1B967A0 Offset: 0x1B967A0 VA: 0x1B967A0
	private string GetActionNameByType(PetActionType acition) { }

	// RVA: 0x1B9690C Offset: 0x1B9690C VA: 0x1B9690C
	private ResourceID GetActionSound(PetActionType acition) { }

	// RVA: 0x1B96B78 Offset: 0x1B96B78 VA: 0x1B96B78
	public void PlayAnimationRandom() { }

	[IDTag(1)]
	// RVA: 0x1B96BE4 Offset: 0x1B96BE4 VA: 0x1B96BE4
	public void PlayAnimation(PetActionType action, bool loop = false) { }

	// RVA: 0x1B97044 Offset: 0x1B97044 VA: 0x1B97044
	private void GetFoodVFXAnimation(bool is_multi) { }

	// RVA: 0x1B95D44 Offset: 0x1B95D44 VA: 0x1B95D44
	public bool CheckPetActionReady() { }

	// RVA: 0x1B97AA8 Offset: 0x1B97AA8 VA: 0x1B97AA8
	public void UGCPlayAnimationLoop(string name) { }

	[IDTag(3)]
	// RVA: 0x1B964F4 Offset: 0x1B964F4 VA: 0x1B964F4
	public void PlayAnimation(uint id, bool loop = false) { }

	[IDTag(2)]
	// RVA: 0x1B980E4 Offset: 0x1B980E4 VA: 0x1B980E4
	private void PlayAnimation(PetActionData data) { }

	[IDTag(0)]
	// RVA: 0x1B97550 Offset: 0x1B97550 VA: 0x1B97550
	private void PlayAnimation(string actionName, PetActionType actionType) { }

	// RVA: 0x1B95FA8 Offset: 0x1B95FA8 VA: 0x1B95FA8
	public void PlayAnimationWithSound(PetActionData data) { }

	// RVA: 0x1B97B10 Offset: 0x1B97B10 VA: 0x1B97B10
	private void SetActionVFX(PetActionData data) { }

	// RVA: 0x1B9883C Offset: 0x1B9883C VA: 0x1B9883C
	public static void SetPetEffect(Vector3 position) { }

	// RVA: 0x1B983D8 Offset: 0x1B983D8 VA: 0x1B983D8
	private void ProcessBoneNameRefs(List<GameObject> effect_list) { }

	// RVA: 0x1B98CA0 Offset: 0x1B98CA0 VA: 0x1B98CA0
	private bool ScaleInLocalSpace(GameObject o) { }

	// RVA: 0x1B98E2C Offset: 0x1B98E2C VA: 0x1B98E2C
	public static void UnLoadPetEffect() { }

	// RVA: 0x1B99070 Offset: 0x1B99070 VA: 0x1B99070
	public static void ShowUpgradeEffect() { }

	// RVA: 0x1B96224 Offset: 0x1B96224 VA: 0x1B96224
	private static void ShowFeedEffect() { }

	// RVA: 0x1B9638C Offset: 0x1B9638C VA: 0x1B9638C
	private static void ShowFeedMoreEffect() { }

	// RVA: 0x1B991D8 Offset: 0x1B991D8 VA: 0x1B991D8 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x1B9929C Offset: 0x1B9929C VA: 0x1B9929C
	private void OnDisable() { }

	// RVA: 0x1B950B0 Offset: 0x1B950B0 VA: 0x1B950B0
	private uint PlayPetSound(ResourceID sound) { }

	// RVA: 0x1B94FE8 Offset: 0x1B94FE8 VA: 0x1B94FE8
	private void StopPetSound() { }

	// RVA: 0x1B966E8 Offset: 0x1B966E8 VA: 0x1B966E8
	private void ResetLoopIdleState(bool loopState) { }

	// RVA: 0x1B99340 Offset: 0x1B99340 VA: 0x1B99340
	public void SetRenderLayer(int layer) { }

	// RVA: 0x1B994B4 Offset: 0x1B994B4 VA: 0x1B994B4
	public void SetLightLayer(int layer) { }

	// RVA: 0x1B995F8 Offset: 0x1B995F8 VA: 0x1B995F8
	public void .ctor() { }

	// RVA: 0x1B996B8 Offset: 0x1B996B8 VA: 0x1B996B8
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 15986
{

	// Fields
	public Action<uint, UIPetAvatar> petAvatarCreatedCallback; // 0x10
	public uint petId; // 0x18
	public uint skinId; // 0x1C
	public bool playPetLoopIdleSound; // 0x20
	public FrontEndPreviewComponent frontEndPreviewComponent; // 0x28
	public bool needPlaneShadow; // 0x30

	// Methods

	// RVA: 0x1B93044 Offset: 0x1B93044 VA: 0x1B93044
	public void .ctor() { }

	// RVA: 0x1B996C0 Offset: 0x1B996C0 VA: 0x1B996C0
	internal void <CreateAvatar>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 15987
{

	// Fields
	public PetActionType acition; // 0x10

	// Methods

	// RVA: 0x1B96B70 Offset: 0x1B96B70 VA: 0x1B96B70
	public void .ctor() { }

	// RVA: 0x1B99A50 Offset: 0x1B99A50 VA: 0x1B99A50
	internal bool <GetActionSound>b__0(PetActionData temp) { }
}
