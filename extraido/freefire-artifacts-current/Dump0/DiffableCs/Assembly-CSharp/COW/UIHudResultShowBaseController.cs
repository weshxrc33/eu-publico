// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UIHudResultShowBaseController : UIHudMatchResultBaseShareController // TypeDefIndex: 18449
{

	// Fields
	protected GameObject ResultShowInfo; // 0x158
	protected Transform result_Show_pos; // 0x160
	protected Camera camera_ob_result; // 0x168
	protected List<UIMaleAvatar> m_AvatarList; // 0x170
	protected int EMOTE_WAIT_TIME; // 0x178
	protected int CLOSE_UI_UNLOCK_TIME; // 0x17C
	protected int scene_id_test; // 0x180
	protected bool uiCloseLock; // 0x184
	private GameObject m_TeamFormatGO; // 0x188
	private GameObject m_NewMatchEndActivityItem; // 0x190
	private GameObject m_FullScreenVFX; // 0x198
	private CameraAnimationManager m_HonorChallengeCameraAnimationManager; // 0x1A0
	private Transform m_HonorChallengeMatchEndContainer; // 0x1A8
	private Transform m_ResultShowAvatarCameraTransform; // 0x1B0
	private HashSet<Shader> m_AvatarUsedShaders; // 0x1B8
	private Light m_MainLight; // 0x1C0
	private Transform m_FillLightTrans; // 0x1C8
	private float m_ShadowDistance; // 0x1D0
	private UIHonorChallengeShadow m_HonorChallengeShadow; // 0x1D8

	// Methods

	// RVA: 0x2782968 Offset: 0x2782968 VA: 0x2782968 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2782A94 Offset: 0x2782A94 VA: 0x2782A94
	private void ShowAvatar() { }

	// RVA: 0x2782B7C Offset: 0x2782B7C VA: 0x2782B7C
	private void ShowAvatarNewMatchEndPose() { }

	// RVA: 0x2782EA4 Offset: 0x2782EA4 VA: 0x2782EA4
	private ResourceID[] ParseNewMatchEndPoseAnims(string animConfig) { }

	// RVA: 0x2783010 Offset: 0x2783010 VA: 0x2783010
	private ResourceID GetNewMatchEndPoseAnim(UIMaleAvatar avatar, int index, ResourceID[] maleAnims, ResourceID[] femaleAnims) { }

	// RVA: 0x27831B0 Offset: 0x27831B0 VA: 0x27831B0
	private ResourceID GetNewMatchEndPoseAnimRes(string animName) { }

	// RVA: 0x2783334 Offset: 0x2783334 VA: 0x2783334
	protected void InitResultPosition() { }

	// RVA: 0x27836FC Offset: 0x27836FC VA: 0x27836FC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2783FFC Offset: 0x2783FFC VA: 0x2783FFC
	protected void CreateCamera() { }

	// RVA: 0x27842E0 Offset: 0x27842E0 VA: 0x27842E0
	protected ResourceID GetTeamFormatByCount(int player_count, bool use2DBG = false) { }

	// RVA: 0x2784554 Offset: 0x2784554 VA: 0x2784554
	protected void CreateAvatarInMatchResult(List<PlayerData> players, bool win) { }

	// RVA: 0x2785594 Offset: 0x2785594 VA: 0x2785594
	private MatchEndShowTeamTransformHelper EnsureNewMatchEndFormat() { }

	// RVA: 0x27862BC Offset: 0x27862BC VA: 0x27862BC
	protected void PrepareNewMatchEndActivityItem() { }

	// RVA: 0x2785934 Offset: 0x2785934 VA: 0x2785934
	private Transform GetNewMatchEndFormationPosition(MatchEndShowTeamTransformHelper helper, int playerCount, int playerIndex) { }

	// RVA: 0x2786604 Offset: 0x2786604 VA: 0x2786604
	protected bool IsHonorChallengeMatchResult() { }

	// RVA: 0x2785344 Offset: 0x2785344 VA: 0x2785344
	private bool TryCreateHonorChallengeAvatarInMatchResult(List<PlayerData> players) { }

	// RVA: 0x2786694 Offset: 0x2786694 VA: 0x2786694
	private void PrepareHonorChallengeCamera() { }

	// RVA: 0x2786D0C Offset: 0x2786D0C VA: 0x2786D0C
	private void CreateHonorChallengeAvatarInMatchResult(List<PlayerData> players) { }

	// RVA: 0x2787680 Offset: 0x2787680 VA: 0x2787680
	private ResourceID GetHonorChallengeCameraAnimation() { }

	// RVA: 0x2787618 Offset: 0x2787618 VA: 0x2787618
	private bool IsHonorChallengeLocalPlayerWin() { }

	// RVA: 0x27878D8 Offset: 0x27878D8 VA: 0x27878D8
	private void CreateHonorChallengeAvatar(PlayerData playerData, Transform formatParent, UIAnimedAvatar.GunType gunType, bool isWinner) { }

	[IteratorStateMachine]
	// RVA: 0x2787EE4 Offset: 0x2787EE4 VA: 0x2787EE4
	private IEnumerator DelayInitHonorChallengeAvatarAnim(UIMaleAvatar avatar, bool isWinner, bool hasWeapon, UIAnimedAvatar.GunType gunType) { }

	// RVA: 0x27870EC Offset: 0x27870EC VA: 0x27870EC
	private void SetHonorChallengeMainLightShadow() { }

	// RVA: 0x2788004 Offset: 0x2788004 VA: 0x2788004
	private void SetHonorChallengeLight(Transform lightTrans, string eulerAnglesConfig) { }

	[IDTag(1)]
	// RVA: 0x2787494 Offset: 0x2787494 VA: 0x2787494
	private void SetHonorChallengeShadowVisible(List<PlayerData> players) { }

	[IDTag(0)]
	// RVA: 0x27881D4 Offset: 0x27881D4 VA: 0x27881D4
	private void SetHonorChallengeShadowVisible(UIHonorChallengeShadow honorChallengeShadow, List<PlayerData> players) { }

	// RVA: 0x2787504 Offset: 0x2787504 VA: 0x2787504
	private void SetHonorChallengeCameraAvatarHideVisible(List<PlayerData> players) { }

	// RVA: 0x27884A8 Offset: 0x27884A8 VA: 0x27884A8
	private void UpdateAvatarAnimatorInMatchResult(UIStatedAvatar avatar) { }

	// RVA: 0x278870C Offset: 0x278870C VA: 0x278870C
	protected void UISPHudCreateAvatarAndCallSign(List<PlayerData> players) { }

	// RVA: 0x2785A4C Offset: 0x2785A4C VA: 0x2785A4C
	protected UIMaleAvatar CreateMaleAvatar(PlayerData playerData, Transform parent, bool isMatchResult = false) { }

	//  Slot: 89
	public abstract void CreateProfileCallSign(UIHudResultShowBaseController.AvatarProfileInfo data, int index);

	// RVA: 0x27861E4 Offset: 0x27861E4 VA: 0x27861E4
	protected bool IsDoubleWeild(WeaponSkinData data) { }

	// RVA: 0x2789028 Offset: 0x2789028 VA: 0x2789028
	protected Vector3 ScreenToLocalPosition(UIBaseView view, Vector3 pos) { }

	// RVA: 0x2789118 Offset: 0x2789118 VA: 0x2789118 Slot: 90
	protected virtual void PlayAvatarsEmote() { }

	[IteratorStateMachine]
	// RVA: 0x27894A0 Offset: 0x27894A0 VA: 0x27894A0
	private IEnumerator CoPlayEmotionAnimationd(uint id) { }

	[IteratorStateMachine]
	// RVA: 0x2789568 Offset: 0x2789568 VA: 0x2789568
	private IEnumerator StartUIUnlock() { }

	[IDTag(1)]
	// RVA: 0x2789670 Offset: 0x2789670 VA: 0x2789670
	protected void CreateResultShow2DWindow(bool spectator, out Camera bgCamera, out Camera avatarCamera) { }

	[IDTag(0)]
	// RVA: 0x2789718 Offset: 0x2789718 VA: 0x2789718
	protected void CreateResultShow2DWindow(bool spectator, out Camera bgCamera, out Camera avatarCamera, out UIHudShowcaseBGRoot bgRoot) { }

	// RVA: 0x278ABEC Offset: 0x278ABEC VA: 0x278ABEC Slot: 91
	protected virtual bool NeedUseNewMatchEndProcess() { }

	// RVA: 0x278AC48 Offset: 0x278AC48 VA: 0x278AC48 Slot: 84
	protected override bool NeedAdjustMatchResultPosterCameraDepth() { }

	// RVA: 0x278A828 Offset: 0x278A828 VA: 0x278A828
	private Vector3 GetNewMatchEndContainerPosition() { }

	// RVA: 0x278ACE8 Offset: 0x278ACE8 VA: 0x278ACE8 Slot: 92
	protected virtual void PrepareShowAvatarData(out List<PlayerData> avatarData, out List<UIHudResultShowBaseController.AvatarProfileInfo> profileData) { }

	// RVA: 0x2783BD8 Offset: 0x2783BD8 VA: 0x2783BD8
	protected void SetAvatarShaderLod(int lod) { }

	// RVA: 0x278AEC0 Offset: 0x278AEC0 VA: 0x278AEC0
	protected void SetLightAndShadow() { }

	// RVA: 0x278B3D8 Offset: 0x278B3D8 VA: 0x278B3D8
	protected void .ctor() { }

	// RVA: 0x278B47C Offset: 0x278B47C VA: 0x278B47C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x278B484 Offset: 0x278B484 VA: 0x278B484
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x278B48C Offset: 0x278B48C VA: 0x278B48C
	public bool <>iFixBaseProxy_NeedAdjustMatchResultPosterCameraDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal class AvatarProfileInfo // TypeDefIndex: 18444
{

	// Fields
	internal string nickName; // 0x10
	internal ulong userId; // 0x18
	internal uint role; // 0x20
	internal string firstKey; // 0x28
	internal string firstValue; // 0x30
	internal string secondKey; // 0x38
	internal string secondValue; // 0x40
	internal int teamIndex; // 0x48
	internal int rank; // 0x4C
	internal uint[] match_event_achievements; // 0x50
	internal uint title_id; // 0x58
	internal uint peak_rank_pos; // 0x5C
	internal string region; // 0x60
	internal BadgeInfoInGame badgeInfoInGame; // 0x68
	internal float BRRaing; // 0x70
	internal float CSRaing; // 0x74

	// Methods

	// RVA: 0x2788DCC Offset: 0x2788DCC VA: 0x2788DCC
	internal void .ctor(PlayerData playerData) { }

	// RVA: 0x278B494 Offset: 0x278B494 VA: 0x278B494
	internal void .ctor(PlayerData playerData, string firstKey, string firstValue, string secondKey, string secondValue) { }

	// RVA: 0x278B63C Offset: 0x278B63C VA: 0x278B63C
	internal void .ctor(UGCPlayerStats playerStats, int[] scoreTypes, int ugcGameMode) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18445
{

	// Fields
	public static readonly UIHudResultShowBaseController.<>c <>9; // 0x0
	public static Func<PlayerData, UIHudResultShowBaseController.AvatarProfileInfo> <>9__61_0; // 0x8

	// Methods

	// RVA: 0x278B88C Offset: 0x278B88C VA: 0x278B88C
	private static void .cctor() { }

	// RVA: 0x278B8F0 Offset: 0x278B8F0 VA: 0x278B8F0
	public void .ctor() { }

	// RVA: 0x278B8F8 Offset: 0x278B8F8 VA: 0x278B8F8
	internal UIHudResultShowBaseController.AvatarProfileInfo <PrepareShowAvatarData>b__61_0(PlayerData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoPlayEmotionAnimationd>d__54 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18446
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudResultShowBaseController <>4__this; // 0x20
	public uint id; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2789618 Offset: 0x2789618 VA: 0x2789618
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x278B95C Offset: 0x278B95C VA: 0x278B95C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x278B960 Offset: 0x278B960 VA: 0x278B960 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x278BBD4 Offset: 0x278BBD4 VA: 0x278BBD4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x278BBDC Offset: 0x278BBDC VA: 0x278BBDC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x278BC1C Offset: 0x278BC1C VA: 0x278BC1C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayInitHonorChallengeAvatarAnim>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18447
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMaleAvatar avatar; // 0x20
	public bool isWinner; // 0x28
	public bool hasWeapon; // 0x29
	public UIAnimedAvatar.GunType gunType; // 0x2C
	private int <waitFrame>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2787FD8 Offset: 0x2787FD8 VA: 0x2787FD8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x278BC24 Offset: 0x278BC24 VA: 0x278BC24 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x278BC28 Offset: 0x278BC28 VA: 0x278BC28 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x278BE54 Offset: 0x278BE54 VA: 0x278BE54 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x278BE5C Offset: 0x278BE5C VA: 0x278BE5C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x278BE9C Offset: 0x278BE9C VA: 0x278BE9C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartUIUnlock>d__55 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18448
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudResultShowBaseController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2789644 Offset: 0x2789644 VA: 0x2789644
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x278BEA4 Offset: 0x278BEA4 VA: 0x278BEA4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x278BEA8 Offset: 0x278BEA8 VA: 0x278BEA8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x278BF70 Offset: 0x278BF70 VA: 0x278BF70 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x278BF78 Offset: 0x278BF78 VA: 0x278BF78 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x278BFB8 Offset: 0x278BFB8 VA: 0x278BFB8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
