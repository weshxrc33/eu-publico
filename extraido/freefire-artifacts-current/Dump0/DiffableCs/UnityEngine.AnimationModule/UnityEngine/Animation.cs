// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[DefaultMember("Item")]
[NativeHeader("Modules/Animation/Animation.h")]
public sealed class Animation : Behaviour, IEnumerable // TypeDefIndex: 43793
{

	// Properties
	public AnimationClip clip { get; set; }
	public bool playAutomatically { get; set; }
	public WrapMode wrapMode { get; set; }
	public int ticksPerSecond { get; set; }
	public bool isPlaying { get; }
	public AnimationState Item { get; }
	public bool animatePhysics { get; set; }
	[Obsolete("Use cullingType instead")]
	public bool animateOnlyIfVisible { get; set; }
	public AnimationCullingType cullingType { get; set; }
	public Bounds localBounds { get; set; }

	// Methods

	// RVA: 0x8D1921C Offset: 0x8D1921C VA: 0x8D1921C
	public AnimationClip get_clip() { }

	// RVA: 0x8D1926C Offset: 0x8D1926C VA: 0x8D1926C
	public void set_clip(AnimationClip value) { }

	// RVA: 0x8D192D0 Offset: 0x8D192D0 VA: 0x8D192D0
	public bool get_playAutomatically() { }

	// RVA: 0x8D19320 Offset: 0x8D19320 VA: 0x8D19320
	public void set_playAutomatically(bool value) { }

	// RVA: 0x8D19384 Offset: 0x8D19384 VA: 0x8D19384
	public WrapMode get_wrapMode() { }

	// RVA: 0x8D193D4 Offset: 0x8D193D4 VA: 0x8D193D4
	public void set_wrapMode(WrapMode value) { }

	// RVA: 0x8D19438 Offset: 0x8D19438 VA: 0x8D19438
	public int get_ticksPerSecond() { }

	// RVA: 0x8D19488 Offset: 0x8D19488 VA: 0x8D19488
	public void set_ticksPerSecond(int value) { }

	// RVA: 0x8D194EC Offset: 0x8D194EC VA: 0x8D194EC
	public void Stop() { }

	// RVA: 0x8D1953C Offset: 0x8D1953C VA: 0x8D1953C
	public void Stop(string name) { }

	[NativeName("Stop")]
	// RVA: 0x8D195A0 Offset: 0x8D195A0 VA: 0x8D195A0
	private void StopNamed(string name) { }

	// RVA: 0x8D19604 Offset: 0x8D19604 VA: 0x8D19604
	public void Rewind() { }

	// RVA: 0x8D19654 Offset: 0x8D19654 VA: 0x8D19654
	public void Rewind(string name) { }

	[NativeName("Rewind")]
	// RVA: 0x8D196B8 Offset: 0x8D196B8 VA: 0x8D196B8
	private void RewindNamed(string name) { }

	// RVA: 0x8D1971C Offset: 0x8D1971C VA: 0x8D1971C
	public void Sample() { }

	[NativeName("IsPlaying")]
	// RVA: 0x8D1976C Offset: 0x8D1976C VA: 0x8D1976C
	public bool get_isPlaying() { }

	// RVA: 0x8D197BC Offset: 0x8D197BC VA: 0x8D197BC
	public bool IsPlaying(string name) { }

	// RVA: 0x8D19820 Offset: 0x8D19820 VA: 0x8D19820
	public AnimationState get_Item(string name) { }

	[ExcludeFromDocs]
	// RVA: 0x8D198E8 Offset: 0x8D198E8 VA: 0x8D198E8
	public bool Play() { }

	// RVA: 0x8D19940 Offset: 0x8D19940 VA: 0x8D19940
	public bool Play(PlayMode mode) { }

	[NativeName("Play")]
	// RVA: 0x8D199A4 Offset: 0x8D199A4 VA: 0x8D199A4
	private bool PlayDefaultAnimation(PlayMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19A08 Offset: 0x8D19A08 VA: 0x8D19A08
	public bool Play(string animation) { }

	// RVA: 0x8D19A74 Offset: 0x8D19A74 VA: 0x8D19A74
	public bool Play(string animation, PlayMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19AE0 Offset: 0x8D19AE0 VA: 0x8D19AE0
	public void CrossFade(string animation) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19B44 Offset: 0x8D19B44 VA: 0x8D19B44
	public void CrossFade(string animation, float fadeLength) { }

	// RVA: 0x8D19BC4 Offset: 0x8D19BC4 VA: 0x8D19BC4
	public void CrossFade(string animation, float fadeLength, PlayMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19C44 Offset: 0x8D19C44 VA: 0x8D19C44
	public void Blend(string animation) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19CA8 Offset: 0x8D19CA8 VA: 0x8D19CA8
	public void Blend(string animation, float targetWeight) { }

	// RVA: 0x8D19D18 Offset: 0x8D19D18 VA: 0x8D19D18
	public void Blend(string animation, float targetWeight, float fadeLength) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19D98 Offset: 0x8D19D98 VA: 0x8D19D98
	public AnimationState CrossFadeQueued(string animation) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19E00 Offset: 0x8D19E00 VA: 0x8D19E00
	public AnimationState CrossFadeQueued(string animation, float fadeLength) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19E6C Offset: 0x8D19E6C VA: 0x8D19E6C
	public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue) { }

	[FreeFunction("AnimationBindings::CrossFadeQueuedImpl", HasExplicitThis = true)]
	// RVA: 0x8D19EF4 Offset: 0x8D19EF4 VA: 0x8D19EF4
	public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue, PlayMode mode) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19F88 Offset: 0x8D19F88 VA: 0x8D19F88
	public AnimationState PlayQueued(string animation) { }

	[ExcludeFromDocs]
	// RVA: 0x8D19FFC Offset: 0x8D19FFC VA: 0x8D19FFC
	public AnimationState PlayQueued(string animation, QueueMode queue) { }

	[FreeFunction("AnimationBindings::PlayQueuedImpl", HasExplicitThis = true)]
	// RVA: 0x8D1A070 Offset: 0x8D1A070 VA: 0x8D1A070
	public AnimationState PlayQueued(string animation, QueueMode queue, PlayMode mode) { }

	// RVA: 0x8D1A0F0 Offset: 0x8D1A0F0 VA: 0x8D1A0F0
	public void AddClip(AnimationClip clip, string newName) { }

	[ExcludeFromDocs]
	// RVA: 0x8D1A158 Offset: 0x8D1A158 VA: 0x8D1A158
	public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame) { }

	// RVA: 0x8D1A1E8 Offset: 0x8D1A1E8 VA: 0x8D1A1E8
	public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame, bool addLoopFrame) { }

	// RVA: 0x8D1A284 Offset: 0x8D1A284 VA: 0x8D1A284
	public void RemoveClip(AnimationClip clip) { }

	// RVA: 0x8D1A2E8 Offset: 0x8D1A2E8 VA: 0x8D1A2E8
	public void RemoveClip(string clipName) { }

	[NativeName("RemoveClip")]
	// RVA: 0x8D1A34C Offset: 0x8D1A34C VA: 0x8D1A34C
	private void RemoveClipNamed(string clipName) { }

	// RVA: 0x8D1A3B0 Offset: 0x8D1A3B0 VA: 0x8D1A3B0
	public int GetClipCount() { }

	[Obsolete("use PlayMode instead of AnimationPlayMode.")]
	// RVA: 0x8D1A400 Offset: 0x8D1A400 VA: 0x8D1A400
	public bool Play(AnimationPlayMode mode) { }

	[Obsolete("use PlayMode instead of AnimationPlayMode.")]
	// RVA: 0x8D1A464 Offset: 0x8D1A464 VA: 0x8D1A464
	public bool Play(string animation, AnimationPlayMode mode) { }

	// RVA: 0x8D1A4D0 Offset: 0x8D1A4D0 VA: 0x8D1A4D0
	public void SyncLayer(int layer) { }

	// RVA: 0x8D1A534 Offset: 0x8D1A534 VA: 0x8D1A534 Slot: 4
	public IEnumerator GetEnumerator() { }

	[FreeFunction("AnimationBindings::GetState", HasExplicitThis = true)]
	// RVA: 0x8D19884 Offset: 0x8D19884 VA: 0x8D19884
	internal AnimationState GetState(string name) { }

	[FreeFunction("AnimationBindings::GetStateAtIndex", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D1A5EC Offset: 0x8D1A5EC VA: 0x8D1A5EC
	internal AnimationState GetStateAtIndex(int index) { }

	[NativeName("GetAnimationStateCount")]
	// RVA: 0x8D1A650 Offset: 0x8D1A650 VA: 0x8D1A650
	internal int GetStateCount() { }

	// RVA: 0x8D1A6A0 Offset: 0x8D1A6A0 VA: 0x8D1A6A0
	public AnimationClip GetClip(string name) { }

	// RVA: 0x8D1A7C0 Offset: 0x8D1A7C0 VA: 0x8D1A7C0
	public bool get_animatePhysics() { }

	// RVA: 0x8D1A810 Offset: 0x8D1A810 VA: 0x8D1A810
	public void set_animatePhysics(bool value) { }

	[FreeFunction("AnimationBindings::GetAnimateOnlyIfVisible", HasExplicitThis = true)]
	// RVA: 0x8D1A874 Offset: 0x8D1A874 VA: 0x8D1A874
	public bool get_animateOnlyIfVisible() { }

	[FreeFunction("AnimationBindings::SetAnimateOnlyIfVisible", HasExplicitThis = true)]
	// RVA: 0x8D1A8C4 Offset: 0x8D1A8C4 VA: 0x8D1A8C4
	public void set_animateOnlyIfVisible(bool value) { }

	// RVA: 0x8D1A928 Offset: 0x8D1A928 VA: 0x8D1A928
	public AnimationCullingType get_cullingType() { }

	// RVA: 0x8D1A978 Offset: 0x8D1A978 VA: 0x8D1A978
	public void set_cullingType(AnimationCullingType value) { }

	[NativeName("GetLocalAABB")]
	// RVA: 0x8D1A9DC Offset: 0x8D1A9DC VA: 0x8D1A9DC
	public Bounds get_localBounds() { }

	[NativeName("SetLocalAABB")]
	// RVA: 0x8D1AAB8 Offset: 0x8D1AAB8 VA: 0x8D1AAB8
	public void set_localBounds(Bounds value) { }

	// RVA: 0x8D1AB80 Offset: 0x8D1AB80 VA: 0x8D1AB80
	public void .ctor() { }

	// RVA: 0x8D1AA54 Offset: 0x8D1AA54 VA: 0x8D1AA54
	private void get_localBounds_Injected(out Bounds ret) { }

	// RVA: 0x8D1AB1C Offset: 0x8D1AB1C VA: 0x8D1AB1C
	private void set_localBounds_Injected(ref Bounds value) { }
}

// Dll : UnityEngine.AnimationModule.dll
// Namespace: 
private sealed class Enumerator : IEnumerator // TypeDefIndex: 43792
{

	// Fields
	private Animation m_Outer; // 0x10
	private int m_CurrentIndex; // 0x18

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x8D1A5B0 Offset: 0x8D1A5B0 VA: 0x8D1A5B0
	internal void .ctor(Animation outer) { }

	// RVA: 0x8D1AB88 Offset: 0x8D1AB88 VA: 0x8D1AB88 Slot: 5
	public object get_Current() { }

	// RVA: 0x8D1ABF8 Offset: 0x8D1ABF8 VA: 0x8D1ABF8 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x8D1AC64 Offset: 0x8D1AC64 VA: 0x8D1AC64 Slot: 6
	public void Reset() { }
}
