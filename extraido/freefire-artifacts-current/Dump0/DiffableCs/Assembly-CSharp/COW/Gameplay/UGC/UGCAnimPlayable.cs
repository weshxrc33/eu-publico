// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCAnimPlayable : MonoBehaviour // TypeDefIndex: 32876
{

	// Fields
	public Animator animator; // 0x20
	private bool m_isCreated; // 0x28
	public UGCAnimPlayable_Simple m_simpleAnim; // 0x30
	private UGCAnimPlayableUnityWrap m_untiyWrap; // 0x38
	private int m_animatorControllerDirtyCount; // 0x40
	private Animator newAnimator; // 0x48

	// Properties
	public UGCAnimPlayableUnityWrap UnityPlayableWrap { get; }

	// Methods

	// RVA: 0x5783A14 Offset: 0x5783A14 VA: 0x5783A14
	public UGCAnimPlayableUnityWrap get_UnityPlayableWrap() { }

	// RVA: 0x5783A74 Offset: 0x5783A74 VA: 0x5783A74
	public void StopAll() { }

	// RVA: 0x5783C6C Offset: 0x5783C6C VA: 0x5783C6C
	private void attachAnimator() { }

	// RVA: 0x57801EC Offset: 0x57801EC VA: 0x57801EC
	public void Init() { }

	// RVA: 0x578477C Offset: 0x578477C VA: 0x578477C
	public void RefreshOriginAnimatorController(Animator anim) { }

	// RVA: 0x5784854 Offset: 0x5784854 VA: 0x5784854
	public void RefreshOriginAnimatorControllerImpl(Animator anim) { }

	// RVA: 0x5784BEC Offset: 0x5784BEC VA: 0x5784BEC
	private void OnEnable() { }

	// RVA: 0x5784C50 Offset: 0x5784C50 VA: 0x5784C50
	private void Update() { }

	// RVA: 0x5784E58 Offset: 0x5784E58 VA: 0x5784E58
	private void OnDestroy() { }

	// RVA: 0x5784FB8 Offset: 0x5784FB8 VA: 0x5784FB8
	public void .ctor() { }
}
