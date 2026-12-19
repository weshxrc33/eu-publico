// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TransformAvatarEffect : MonoBehaviour // TypeDefIndex: 14491
{

	// Fields
	private GameObject m_OwnerAvatar; // 0x20
	private Transform m_CachedTransform; // 0x28
	private List<GameObject> m_Effects; // 0x30
	private string m_PlayingEffectName; // 0x38
	private Animator m_PlayingEffectAnimator; // 0x40
	private readonly List<ParticleSystem> m_PlayingEffectParticles; // 0x48

	// Methods

	// RVA: 0x1635190 Offset: 0x1635190 VA: 0x1635190
	public void Init(GameObject go) { }

	[IDTag(1)]
	[SkipRename]
	// RVA: 0x1635228 Offset: 0x1635228 VA: 0x1635228
	public void PlayTransformAvatarAnimEffect(AnimationEvent evt) { }

	[SkipRename]
	// RVA: 0x16354F0 Offset: 0x16354F0 VA: 0x16354F0
	public void PlayTransformAvatarIdleAnimEffect(AnimationEvent evt) { }

	// RVA: 0x1635290 Offset: 0x1635290 VA: 0x1635290
	private void PlayAnimEffectInternal(AnimationEvent evt, bool skipIfPlaying) { }

	// RVA: 0x1635B34 Offset: 0x1635B34 VA: 0x1635B34
	public void ClearEffect() { }

	// RVA: 0x1635920 Offset: 0x1635920 VA: 0x1635920
	private void PlayTransformAvatarEffect(uint id, bool skipIfPlaying = false) { }

	[IDTag(0)]
	// RVA: 0x1635558 Offset: 0x1635558 VA: 0x1635558
	private void PlayTransformAvatarAnimEffect(GameObject prefab, AvatarEffect.EEffectGroup group, int iID = 0, AvatarEffect.EEffectType type = 0, bool keepWorldPosition = false, Transform tr, bool skipIfPlaying = false) { }

	// RVA: 0x1635FEC Offset: 0x1635FEC VA: 0x1635FEC
	private void CachePlayingEffect(GameObject prefab, GameObject go) { }

	// RVA: 0x1635D64 Offset: 0x1635D64 VA: 0x1635D64
	private bool IsEffectStillPlaying(GameObject prefab) { }

	// RVA: 0x1636218 Offset: 0x1636218 VA: 0x1636218
	private void ProcessBoneNameRefs(GameObject go, AvatarEffect.EEffectGroup group, string prefabName, bool keepWorldPosition = false) { }

	// RVA: 0x1636864 Offset: 0x1636864 VA: 0x1636864
	public bool ScaleInLocalSpace(GameObject o) { }

	// RVA: 0x16369F0 Offset: 0x16369F0 VA: 0x16369F0
	public void .ctor() { }
}
