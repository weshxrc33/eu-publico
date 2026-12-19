// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AnimationSystemComponent : MonoBehaviour, ABCHLAEHAJN // TypeDefIndex: 38781
{

	// Fields
	private const uint MAX_ANIM_LAYER_NB = 8;
	protected Animator m_defaultAnimator; // 0x20
	protected Animator m_Animator; // 0x28
	protected RuntimeAnimatorController m_runtimeController; // 0x30
	protected AnimatorOverrideController m_CurrentOverrideController; // 0x38
	protected uint m_delayCall; // 0x40
	protected AnimationRuntimeHandle[] m_CurrentHandles; // 0x48
	protected AnimationID[] m_DefaultAnims; // 0x50
	protected AnimatorCullingMode m_defaultCullingMode; // 0x58
	private int m_SwitchAnimationControllTickCount; // 0x5C
	protected bool m_OptSwitchAnimatorController; // 0x60
	private static uint uniqueIndex; // 0x0
	public AnimationSystemComponent.AnimationComponentPlay OnAnimationComponentPlayCall; // 0x68
	private float mfReplaySpeed; // 0x70
	[CompilerGenerated]
	private int <ReplaySpeedKey>k__BackingField; // 0x74

	// Properties
	public float ReplaySpeed { get; set; }
	public int ReplaySpeedKey { get; set; }
	public int SwitchAnimationControllTickCount { get; }

	// Methods

	// RVA: 0x714C390 Offset: 0x714C390 VA: 0x714C390 Slot: 9
	protected virtual uint GetMaxLayerUsed() { }

	// RVA: 0x714C398 Offset: 0x714C398 VA: 0x714C398 Slot: 6
	public float get_ReplaySpeed() { }

	// RVA: 0x714C3A0 Offset: 0x714C3A0 VA: 0x714C3A0
	protected void set_ReplaySpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x714C3A8 Offset: 0x714C3A8 VA: 0x714C3A8 Slot: 4
	public int get_ReplaySpeedKey() { }

	[CompilerGenerated]
	// RVA: 0x714C3B0 Offset: 0x714C3B0 VA: 0x714C3B0 Slot: 5
	public void set_ReplaySpeedKey(int value) { }

	// RVA: 0x714C3B8 Offset: 0x714C3B8 VA: 0x714C3B8
	public int get_SwitchAnimationControllTickCount() { }

	// RVA: 0x714C3C0 Offset: 0x714C3C0 VA: 0x714C3C0 Slot: 10
	public virtual AnimationRuntimeHandle PlayAnim(AnimationID animID, bool canTransitionToSelf = false, float noramlized_time = 0, bool useInstantSwitch = false, bool loop = false) { }

	// RVA: -1 Offset: -1
	public AnimationRuntimeHandle PlayAnim<T>(AnimationID animID, bool canTransitionToSelf = false, float noramlized_time = 0, bool useInstantSwitch = false, bool loop = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7879D80 Offset: 0x7879D80 VA: 0x7879D80
	|-AnimationSystemComponent.PlayAnim<object>
	*/

	// RVA: 0x714BC94 Offset: 0x714BC94 VA: 0x714BC94
	public bool IsPlaying(AnimationID animID) { }

	// RVA: 0x714C490 Offset: 0x714C490 VA: 0x714C490
	public AnimationRuntimeHandle GetCurrentRunningHandlerByAnimId(AnimationID animID) { }

	// RVA: 0x714C540 Offset: 0x714C540 VA: 0x714C540
	public AnimationID GetCurrentAnimID(int layerIndex) { }

	// RVA: 0x714C68C Offset: 0x714C68C VA: 0x714C68C
	public bool CanInterrupted() { }

	// RVA: 0x714C760 Offset: 0x714C760 VA: 0x714C760
	public bool CanInterrupted(int layerIndex) { }

	// RVA: 0x714C7C4 Offset: 0x714C7C4 VA: 0x714C7C4
	public void TransitionAllLayerToDefaultState() { }

	// RVA: 0x714C85C Offset: 0x714C85C VA: 0x714C85C
	public void TransitionToDefaultState(int layerIndex, bool useInstantSwitch = false, bool notNeedRefreshUpbodyLayer = false) { }

	// RVA: 0x714C8B0 Offset: 0x714C8B0 VA: 0x714C8B0
	public void PauseAnimation() { }

	// RVA: 0x714C9D8 Offset: 0x714C9D8 VA: 0x714C9D8
	public static void ReportAnimError(RuntimeAnimatorController runCtrl, string msg) { }

	// RVA: 0x714CB48 Offset: 0x714CB48 VA: 0x714CB48 Slot: 11
	public virtual void OnAnimControllerSwitched() { }

	// RVA: 0x714CB4C Offset: 0x714CB4C VA: 0x714CB4C
	private void SwitchAnimControllerImpl(AnimatorOverrideController runCtrl) { }

	// RVA: 0x714CE74 Offset: 0x714CE74 VA: 0x714CE74 Slot: 12
	public virtual void SwitchAnimController(AnimatorOverrideController runCtrl) { }

	// RVA: 0x714CF10 Offset: 0x714CF10 VA: 0x714CF10
	protected void SwitchDynamicAnimController(AnimatorOverrideController runCtrl) { }

	// RVA: 0x714BDD8 Offset: 0x714BDD8 VA: 0x714BDD8
	internal void SetAnimationFinished(AnimationID animID, bool autoTransitionToDefaultState) { }

	// RVA: 0x714CF14 Offset: 0x714CF14 VA: 0x714CF14 Slot: 13
	protected virtual void OnHandleAnimationFinished(AnimationID animID) { }

	// RVA: 0x714CF18 Offset: 0x714CF18 VA: 0x714CF18 Slot: 14
	protected virtual void BeforeTransitionToDefaultStateAfterFinish() { }

	// RVA: 0x714CF1C Offset: 0x714CF1C VA: 0x714CF1C Slot: 15
	protected virtual void OnTransitionToDefaultState(int layerIndex, bool immediately = false, bool notNeedRefreshUpbodyLayer = false) { }

	// RVA: 0x714C458 Offset: 0x714C458 VA: 0x714C458
	public AnimationRuntimeHandle GetCurrentRunningHandler(int layerIndex) { }

	// RVA: 0x714C96C Offset: 0x714C96C VA: 0x714C96C
	public bool HasAnimator() { }

	// RVA: -1 Offset: -1 Slot: 16
	protected virtual T PlayAnimInternal<T>(AnimationConfigData data, bool useInstantSwitch, float normalized_time = 0, bool loop = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x787A01C Offset: 0x787A01C VA: 0x787A01C
	|-AnimationSystemComponent.PlayAnimInternal<object>
	*/

	// RVA: 0x714CFA4 Offset: 0x714CFA4 VA: 0x714CFA4 Slot: 17
	protected virtual void CrossFadeAnim(AnimationID animInPlaying, bool usingFixedTime, int stateHashName, float transitionDuration, int layer, float timeOffset) { }

	// RVA: 0x714CFE8 Offset: 0x714CFE8 VA: 0x714CFE8 Slot: 18
	protected virtual void Awake() { }

	// RVA: 0x714BC18 Offset: 0x714BC18 VA: 0x714BC18
	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layer) { }

	// RVA: 0x714D27C Offset: 0x714D27C VA: 0x714D27C
	protected bool UpdateCheckEnding() { }

	// RVA: 0x714D450 Offset: 0x714D450 VA: 0x714D450
	protected void CancelDelayCall() { }

	// RVA: 0x714D4E8 Offset: 0x714D4E8 VA: 0x714D4E8
	private void OnDestroy() { }

	// RVA: 0x714D61C Offset: 0x714D61C VA: 0x714D61C Slot: 19
	public virtual void EnableAnimator(bool enabled) { }

	// RVA: 0x714D638 Offset: 0x714D638 VA: 0x714D638 Slot: 8
	public void SetReplaySpeed(float speed) { }

	// RVA: 0x714D728 Offset: 0x714D728 VA: 0x714D728 Slot: 20
	public virtual float GetRealSpeed() { }

	// RVA: 0x714D730 Offset: 0x714D730 VA: 0x714D730
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AnimationComponentPlay : MulticastDelegate // TypeDefIndex: 38780
{

	// Methods

	// RVA: 0x714D7B0 Offset: 0x714D7B0 VA: 0x714D7B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x714D854 Offset: 0x714D854 VA: 0x714D854 Slot: 13
	public virtual void Invoke(AnimationID animID);

	// RVA: 0x714D86C Offset: 0x714D86C VA: 0x714D86C Slot: 14
	public virtual IAsyncResult BeginInvoke(AnimationID animID, AsyncCallback callback, object object);

	// RVA: 0x714D928 Offset: 0x714D928 VA: 0x714D928 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
