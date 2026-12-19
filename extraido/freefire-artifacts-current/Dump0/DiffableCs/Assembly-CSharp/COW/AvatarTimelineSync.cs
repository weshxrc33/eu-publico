// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarTimelineSync : MonoBehaviour // TypeDefIndex: 11197
{

	// Fields
	private UIMaleAvatar m_LobbyAvatar; // 0x20
	private Player m_Owner; // 0x28
	private int m_PlayerAnimationLayer; // 0x30
	private PlayableDirector m_PlayAble; // 0x38
	private double m_PlayableUpdateTime; // 0x40
	private Animator[] m_Animators; // 0x48
	private readonly List<Animator> m_ResetAnimatorCache; // 0x50
	private Transform[] m_InitialActiveTransforms; // 0x58
	private bool[] m_InitialActiveStates; // 0x60
	private float m_AniUpdateTime; // 0x68
	public DirectorUpdateMode m_PlayUpdateMode; // 0x6C
	private bool m_EnableSync; // 0x70
	private bool m_SecondEnableSync; // 0x71
	public bool m_UseFraction; // 0x72
	public bool m_ApplyAnimatorSpeed; // 0x73
	public bool m_ApplyChangeWeaponSpeed; // 0x74
	public float secondstart; // 0x78
	public float secondend; // 0x7C
	public bool usemod1; // 0x80
	public bool isLoop; // 0x81
	private float m_FreezeemoteLength; // 0x84
	private int m_AnimatorStateInfoNameHash; // 0x88
	private float m_EmoteFreezeTime; // 0x8C

	// Methods

	// RVA: 0x42D8D20 Offset: 0x42D8D20 VA: 0x42D8D20
	private void Awake() { }

	// RVA: 0x42D8DE8 Offset: 0x42D8DE8 VA: 0x42D8DE8
	private void CacheInitialActiveStates() { }

	// RVA: 0x42D8F38 Offset: 0x42D8F38 VA: 0x42D8F38
	private void RestoreInitialActiveStates() { }

	// RVA: 0x42D915C Offset: 0x42D915C VA: 0x42D915C
	private void ResetAnimators() { }

	// RVA: 0x42D957C Offset: 0x42D957C VA: 0x42D957C
	private void ResetStatus() { }

	[IDTag(1)]
	// RVA: 0x42D9628 Offset: 0x42D9628 VA: 0x42D9628
	public void SetPlayer(HMGPJFPFGNN id) { }

	[IDTag(0)]
	// RVA: 0x42D9710 Offset: 0x42D9710 VA: 0x42D9710
	public void SetPlayer(HMGPJFPFGNN id, int animationLayer) { }

	// RVA: 0x42D98EC Offset: 0x42D98EC VA: 0x42D98EC
	public void SetTimelineTime(double time) { }

	// RVA: 0x42D99D8 Offset: 0x42D99D8 VA: 0x42D99D8
	public void SetMaleAvatar(UIMaleAvatar avatar) { }

	// RVA: 0x42D9B38 Offset: 0x42D9B38 VA: 0x42D9B38
	private void UpdateSecond() { }

	// RVA: 0x42D9E10 Offset: 0x42D9E10 VA: 0x42D9E10
	private void LateUpdate() { }

	// RVA: 0x42DA4E4 Offset: 0x42DA4E4 VA: 0x42DA4E4
	private void TrySyncPlayAble(float currentTime, float freezeDuration = 0) { }

	// RVA: 0x42DA784 Offset: 0x42DA784 VA: 0x42DA784
	private void TrySyncAnimator(float currentTime) { }

	// RVA: 0x42DA974 Offset: 0x42DA974 VA: 0x42DA974
	public void SetSyncState(bool enable) { }

	// RVA: 0x42DA9D4 Offset: 0x42DA9D4 VA: 0x42DA9D4
	public void SetSecondSyncState(bool enable) { }

	// RVA: 0x42DAA34 Offset: 0x42DAA34 VA: 0x42DAA34
	public void SetTimelineSkip() { }

	// RVA: 0x42DAB64 Offset: 0x42DAB64 VA: 0x42DAB64
	public void .ctor() { }
}
