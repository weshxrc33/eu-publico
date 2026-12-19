// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAdminAvatar : UIMaleAvatar // TypeDefIndex: 13540
{

	// Fields
	private bool m_UseHighQualityRecipes; // 0x4A8
	private bool m_ShowClothes; // 0x4A9
	[SerializeField]
	private AnimationClip m_AdminCustomClip; // 0x4B0
	private AnimatorOverrideController m_AdminAnimatorController; // 0x4B8

	// Properties
	protected override bool UseHighQualityRecipes { get; }
	protected override bool UseLobbyPresentation { get; }
	protected override bool UseLobbyHDRecipes { get; }
	protected override bool ListenForQualityChanges { get; }

	// Methods

	// RVA: 0x5F18754 Offset: 0x5F18754 VA: 0x5F18754 Slot: 35
	protected override bool get_UseHighQualityRecipes() { }

	// RVA: 0x5F187AC Offset: 0x5F187AC VA: 0x5F187AC Slot: 36
	protected override bool get_UseLobbyPresentation() { }

	// RVA: 0x5F18800 Offset: 0x5F18800 VA: 0x5F18800 Slot: 37
	protected override bool get_UseLobbyHDRecipes() { }

	// RVA: 0x5F18854 Offset: 0x5F18854 VA: 0x5F18854 Slot: 75
	protected override bool get_ListenForQualityChanges() { }

	// RVA: 0x5F188A8 Offset: 0x5F188A8 VA: 0x5F188A8
	public static UIAdminAvatar CreateAdminAvatar(bool female) { }

	// RVA: 0x5F18A20 Offset: 0x5F18A20 VA: 0x5F18A20 Slot: 34
	public override void InitAvatar(bool isLocal, bool isPreviewAvatar = false, int textureScale = 1, FrontEndPreviewComponent frontEndPreviewComponent, bool isTeammate = false) { }

	// RVA: 0x5F18C18 Offset: 0x5F18C18 VA: 0x5F18C18 Slot: 66
	public override void UpdateAnimator(CSSharedAvatarData aData, bool female) { }

	// RVA: 0x5F18E8C Offset: 0x5F18E8C VA: 0x5F18E8C
	public void PlayAdminCustomAnim(ResourceID resourceID) { }

	// RVA: 0x5F19004 Offset: 0x5F19004 VA: 0x5F19004 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x5F190BC Offset: 0x5F190BC VA: 0x5F190BC
	internal void SetAdminAppearance(AvatarManager.GPLKFKCPKLO appearance) { }

	// RVA: 0x5F191F0 Offset: 0x5F191F0 VA: 0x5F191F0 Slot: 74
	protected override void OnAvatarDisabled() { }

	// RVA: 0x5F19244 Offset: 0x5F19244 VA: 0x5F19244 Slot: 39
	protected override void ConfigureAvatarReferences() { }

	// RVA: 0x5F19298 Offset: 0x5F19298 VA: 0x5F19298 Slot: 38
	protected override void ConfigureAvatarRendering(bool isLocal, int textureScale) { }

	// RVA: 0x5F19C90 Offset: 0x5F19C90 VA: 0x5F19C90 Slot: 49
	protected override int GetClothRecipe(AvatarWardrobeData data, uint avatarId, bool female) { }

	// RVA: 0x5F19D60 Offset: 0x5F19D60 VA: 0x5F19D60 Slot: 50
	protected override int[] GetDefaultAvatarRecipes(CSSharedAvatarData data) { }

	// RVA: 0x5F19DF8 Offset: 0x5F19DF8 VA: 0x5F19DF8 Slot: 51
	protected override int GetDefaultAvatarRecipe(CSSharedAvatarData data, int index) { }

	// RVA: 0x5F19F74 Offset: 0x5F19F74 VA: 0x5F19F74 Slot: 52
	protected override bool AreAvatarResourcesReady(CSSharedAvatarData data, EAvatarResCheckPart part = 0) { }

	// RVA: 0x5F1A288 Offset: 0x5F1A288 VA: 0x5F1A288 Slot: 53
	protected override bool AreClothResourcesReady(uint clothId) { }

	// RVA: 0x5F1A3C4 Offset: 0x5F1A3C4 VA: 0x5F1A3C4 Slot: 68
	protected override bool ShouldShowClothEffects() { }

	// RVA: 0x5F1A458 Offset: 0x5F1A458 VA: 0x5F1A458 Slot: 73
	protected override void LoadClothEffect(AvatarWardrobeData data, bool needCheckUnlock, bool forceLoadAllTriggerEffect) { }

	// RVA: 0x5F1A59C Offset: 0x5F1A59C VA: 0x5F1A59C Slot: 69
	protected override ResourceID GetClothEffectResource(AvatarWardrobeData data, bool female) { }

	// RVA: 0x5F1A658 Offset: 0x5F1A658 VA: 0x5F1A658 Slot: 70
	protected override ResourceID GetSkeletonEffectResource(ClothesTriggerData data, bool female) { }

	// RVA: 0x5F1A79C Offset: 0x5F1A79C VA: 0x5F1A79C Slot: 71
	protected override ResourceID GetEventEffectResource(EventClothEffectsData data, bool female, bool inGame = false) { }

	// RVA: 0x5F1A838 Offset: 0x5F1A838 VA: 0x5F1A838 Slot: 72
	protected override bool HasLoopingEventEffect(EventClothEffectsData data, bool female) { }

	// RVA: 0x5F1A8A8 Offset: 0x5F1A8A8 VA: 0x5F1A8A8
	public void .ctor() { }

	// RVA: 0x5F1A940 Offset: 0x5F1A940 VA: 0x5F1A940
	public bool <>iFixBaseProxy_get_UseHighQualityRecipes() { }

	// RVA: 0x5F1A948 Offset: 0x5F1A948 VA: 0x5F1A948
	public bool <>iFixBaseProxy_get_UseLobbyPresentation() { }

	// RVA: 0x5F1A950 Offset: 0x5F1A950 VA: 0x5F1A950
	public bool <>iFixBaseProxy_get_UseLobbyHDRecipes() { }

	// RVA: 0x5F1A958 Offset: 0x5F1A958 VA: 0x5F1A958
	public bool <>iFixBaseProxy_get_ListenForQualityChanges() { }

	// RVA: 0x5F1A960 Offset: 0x5F1A960 VA: 0x5F1A960
	public void <>iFixBaseProxy_InitAvatar(bool P0, bool P1, int P2, FrontEndPreviewComponent P3, bool P4) { }

	// RVA: 0x5F1A968 Offset: 0x5F1A968 VA: 0x5F1A968
	public void <>iFixBaseProxy_UpdateAnimator(CSSharedAvatarData P0, bool P1) { }

	// RVA: 0x5F1A970 Offset: 0x5F1A970 VA: 0x5F1A970
	public void <>iFixBaseProxy_OnOnDestroy() { }

	// RVA: 0x5F1A978 Offset: 0x5F1A978 VA: 0x5F1A978
	public void <>iFixBaseProxy_OnAvatarDisabled() { }

	// RVA: 0x5F1A980 Offset: 0x5F1A980 VA: 0x5F1A980
	public void <>iFixBaseProxy_ConfigureAvatarReferences() { }

	// RVA: 0x5F1A988 Offset: 0x5F1A988 VA: 0x5F1A988
	public void <>iFixBaseProxy_ConfigureAvatarRendering(bool P0, int P1) { }

	// RVA: 0x5F1A990 Offset: 0x5F1A990 VA: 0x5F1A990
	public int <>iFixBaseProxy_GetClothRecipe(AvatarWardrobeData P0, uint P1, bool P2) { }

	// RVA: 0x5F1A998 Offset: 0x5F1A998 VA: 0x5F1A998
	public int[] <>iFixBaseProxy_GetDefaultAvatarRecipes(CSSharedAvatarData P0) { }

	// RVA: 0x5F1A9A0 Offset: 0x5F1A9A0 VA: 0x5F1A9A0
	public int <>iFixBaseProxy_GetDefaultAvatarRecipe(CSSharedAvatarData P0, int P1) { }

	// RVA: 0x5F1A9A8 Offset: 0x5F1A9A8 VA: 0x5F1A9A8
	public bool <>iFixBaseProxy_AreAvatarResourcesReady(CSSharedAvatarData P0, EAvatarResCheckPart P1) { }

	// RVA: 0x5F1A9B0 Offset: 0x5F1A9B0 VA: 0x5F1A9B0
	public bool <>iFixBaseProxy_AreClothResourcesReady(uint P0) { }

	// RVA: 0x5F1A9B8 Offset: 0x5F1A9B8 VA: 0x5F1A9B8
	public bool <>iFixBaseProxy_ShouldShowClothEffects() { }

	// RVA: 0x5F1A9C0 Offset: 0x5F1A9C0 VA: 0x5F1A9C0
	public void <>iFixBaseProxy_LoadClothEffect(AvatarWardrobeData P0, bool P1, bool P2) { }

	// RVA: 0x5F1A9C8 Offset: 0x5F1A9C8 VA: 0x5F1A9C8
	public ResourceID <>iFixBaseProxy_GetClothEffectResource(AvatarWardrobeData P0, bool P1) { }

	// RVA: 0x5F1A9D0 Offset: 0x5F1A9D0 VA: 0x5F1A9D0
	public ResourceID <>iFixBaseProxy_GetSkeletonEffectResource(ClothesTriggerData P0, bool P1) { }

	// RVA: 0x5F1A9D8 Offset: 0x5F1A9D8 VA: 0x5F1A9D8
	public ResourceID <>iFixBaseProxy_GetEventEffectResource(EventClothEffectsData P0, bool P1, bool P2) { }

	// RVA: 0x5F1A9E0 Offset: 0x5F1A9E0 VA: 0x5F1A9E0
	public bool <>iFixBaseProxy_HasLoopingEventEffect(EventClothEffectsData P0, bool P1) { }
}
