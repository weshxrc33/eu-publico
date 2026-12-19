// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[RequireComponent]
[HelpURL("")]
public class SkeletonMecanim : SkeletonRenderer, ISkeletonAnimation // TypeDefIndex: 41964
{

	// Fields
	[SerializeField]
	protected SkeletonMecanim.MecanimTranslator translator; // 0xE8
	private bool wasUpdatedAfterInit; // 0xF0
	[CompilerGenerated]
	private UpdateBonesDelegate _BeforeApply; // 0xF8
	[CompilerGenerated]
	private UpdateBonesDelegate _UpdateLocal; // 0x100
	[CompilerGenerated]
	private UpdateBonesDelegate _UpdateWorld; // 0x108
	[CompilerGenerated]
	private UpdateBonesDelegate _UpdateComplete; // 0x110

	// Properties
	public SkeletonMecanim.MecanimTranslator Translator { get; }

	// Methods

	// RVA: 0x1446C74 Offset: 0x1446C74 VA: 0x1446C74
	public SkeletonMecanim.MecanimTranslator get_Translator() { }

	[CompilerGenerated]
	// RVA: 0x1446C7C Offset: 0x1446C7C VA: 0x1446C7C
	protected void add__BeforeApply(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1446D20 Offset: 0x1446D20 VA: 0x1446D20
	protected void remove__BeforeApply(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1446DC4 Offset: 0x1446DC4 VA: 0x1446DC4
	protected void add__UpdateLocal(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1446E68 Offset: 0x1446E68 VA: 0x1446E68
	protected void remove__UpdateLocal(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1446F0C Offset: 0x1446F0C VA: 0x1446F0C
	protected void add__UpdateWorld(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1446FB0 Offset: 0x1446FB0 VA: 0x1446FB0
	protected void remove__UpdateWorld(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1447054 Offset: 0x1447054 VA: 0x1447054
	protected void add__UpdateComplete(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x14470F8 Offset: 0x14470F8 VA: 0x14470F8
	protected void remove__UpdateComplete(UpdateBonesDelegate value) { }

	// RVA: 0x144719C Offset: 0x144719C VA: 0x144719C
	public void add_BeforeApply(UpdateBonesDelegate value) { }

	// RVA: 0x1447240 Offset: 0x1447240 VA: 0x1447240
	public void remove_BeforeApply(UpdateBonesDelegate value) { }

	// RVA: 0x14472E4 Offset: 0x14472E4 VA: 0x14472E4 Slot: 11
	public void add_UpdateLocal(UpdateBonesDelegate value) { }

	// RVA: 0x1447388 Offset: 0x1447388 VA: 0x1447388 Slot: 12
	public void remove_UpdateLocal(UpdateBonesDelegate value) { }

	// RVA: 0x144742C Offset: 0x144742C VA: 0x144742C Slot: 13
	public void add_UpdateWorld(UpdateBonesDelegate value) { }

	// RVA: 0x14474D0 Offset: 0x14474D0 VA: 0x14474D0 Slot: 14
	public void remove_UpdateWorld(UpdateBonesDelegate value) { }

	// RVA: 0x1447574 Offset: 0x1447574 VA: 0x1447574 Slot: 15
	public void add_UpdateComplete(UpdateBonesDelegate value) { }

	// RVA: 0x1447618 Offset: 0x1447618 VA: 0x1447618 Slot: 16
	public void remove_UpdateComplete(UpdateBonesDelegate value) { }

	// RVA: 0x14476BC Offset: 0x14476BC VA: 0x14476BC Slot: 9
	public override void Initialize(bool overwrite, bool quiet = false) { }

	// RVA: 0x1447C50 Offset: 0x1447C50 VA: 0x1447C50
	public void Update() { }

	// RVA: 0x1447C74 Offset: 0x1447C74 VA: 0x1447C74
	protected void ApplyAnimation() { }

	// RVA: 0x1448E74 Offset: 0x1448E74 VA: 0x1448E74 Slot: 10
	public override void LateUpdate() { }

	// RVA: 0x1448EBC Offset: 0x1448EBC VA: 0x1448EBC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class MecanimTranslator // TypeDefIndex: 41963
{

	// Fields
	private const float WeightEpsilon = 0.0001;
	public bool autoReset; // 0x10
	public bool useCustomMixMode; // 0x11
	public int[] layerMixModes; // 0x18
	public int[] layerBlendModes; // 0x20
	[CompilerGenerated]
	private SkeletonMecanim.MecanimTranslator.OnClipAppliedDelegate _OnClipApplied; // 0x28
	private readonly Dictionary<int, Animation> animationTable; // 0x30
	private readonly Dictionary<AnimationClip, int> clipNameHashCodeTable; // 0x38
	private readonly List<Animation> previousAnimations; // 0x40
	protected SkeletonMecanim.MecanimTranslator.ClipInfos[] layerClipInfos; // 0x48
	private Animator animator; // 0x50

	// Properties
	public Animator Animator { get; }
	public int MecanimLayerCount { get; }
	public string[] MecanimLayerNames { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1448F4C Offset: 0x1448F4C VA: 0x1448F4C
	protected void add__OnClipApplied(SkeletonMecanim.MecanimTranslator.OnClipAppliedDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1448FF0 Offset: 0x1448FF0 VA: 0x1448FF0
	protected void remove__OnClipApplied(SkeletonMecanim.MecanimTranslator.OnClipAppliedDelegate value) { }

	// RVA: 0x1442D2C Offset: 0x1442D2C VA: 0x1442D2C
	public void add_OnClipApplied(SkeletonMecanim.MecanimTranslator.OnClipAppliedDelegate value) { }

	// RVA: 0x1442C88 Offset: 0x1442C88 VA: 0x1442C88
	public void remove_OnClipApplied(SkeletonMecanim.MecanimTranslator.OnClipAppliedDelegate value) { }

	// RVA: 0x1449094 Offset: 0x1449094 VA: 0x1449094
	public Animator get_Animator() { }

	// RVA: 0x144909C Offset: 0x144909C VA: 0x144909C
	public int get_MecanimLayerCount() { }

	// RVA: 0x144914C Offset: 0x144914C VA: 0x144914C
	public string[] get_MecanimLayerNames() { }

	// RVA: 0x14479E4 Offset: 0x14479E4 VA: 0x14479E4
	public void Initialize(Animator animator, SkeletonDataAsset skeletonDataAsset) { }

	// RVA: 0x1449480 Offset: 0x1449480 VA: 0x1449480
	private bool ApplyAnimation(Skeleton skeleton, AnimatorClipInfo info, AnimatorStateInfo stateInfo, int layerIndex, float layerWeight, MixBlend layerBlendMode, bool useClipWeight1 = false) { }

	// RVA: 0x1449968 Offset: 0x1449968 VA: 0x1449968
	private bool ApplyInterruptionAnimation(Skeleton skeleton, bool interpolateWeightTo1, AnimatorClipInfo info, AnimatorStateInfo stateInfo, int layerIndex, float layerWeight, MixBlend layerBlendMode, float interruptingClipTimeAddition, bool useClipWeight1 = false) { }

	// RVA: 0x1449874 Offset: 0x1449874 VA: 0x1449874
	private void OnClipAppliedCallback(Animation clip, AnimatorStateInfo stateInfo, int layerIndex, float time, bool isLooping, float weight) { }

	// RVA: 0x1447D3C Offset: 0x1447D3C VA: 0x1447D3C
	public void Apply(Skeleton skeleton) { }

	// RVA: 0x144A20C Offset: 0x144A20C VA: 0x144A20C
	public KeyValuePair<Animation, float> GetActiveAnimationAndTime(int layer) { }

	// RVA: 0x1449820 Offset: 0x1449820 VA: 0x1449820
	private static float AnimationTime(float normalizedTime, float clipLength, bool loop, bool reversed) { }

	// RVA: 0x1449BEC Offset: 0x1449BEC VA: 0x1449BEC
	private static float AnimationTime(float normalizedTime, float clipLength, bool reversed) { }

	// RVA: 0x1449C20 Offset: 0x1449C20 VA: 0x1449C20
	private void InitClipInfosForLayers() { }

	// RVA: 0x144931C Offset: 0x144931C VA: 0x144931C
	private void ClearClipInfosForLayers() { }

	// RVA: 0x144A1A4 Offset: 0x144A1A4 VA: 0x144A1A4
	private SkeletonMecanim.MecanimTranslator.MixMode GetMixMode(int layer, MixBlend layerBlendMode) { }

	// RVA: 0x1449D84 Offset: 0x1449D84 VA: 0x1449D84
	private void GetStateUpdatesFromAnimator(int layer) { }

	// RVA: 0x144A050 Offset: 0x144A050 VA: 0x144A050
	private void GetAnimatorClipInfos(int layer, out bool isInterruptionActive, out int clipInfoCount, out int nextClipInfoCount, out int interruptingClipInfoCount, out IList<AnimatorClipInfo> clipInfo, out IList<AnimatorClipInfo> nextClipInfo, out IList<AnimatorClipInfo> interruptingClipInfo, out bool shallInterpolateWeightTo1) { }

	// RVA: 0x144A114 Offset: 0x144A114 VA: 0x144A114
	private void GetAnimatorStateInfos(int layer, out bool isInterruptionActive, out AnimatorStateInfo stateInfo, out AnimatorStateInfo nextStateInfo, out AnimatorStateInfo interruptingStateInfo, out float interruptingClipTimeAddition) { }

	// RVA: 0x144970C Offset: 0x144970C VA: 0x144970C
	private Animation GetAnimation(AnimationClip clip) { }

	// RVA: 0x14477BC Offset: 0x14477BC VA: 0x14477BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnClipAppliedDelegate : MulticastDelegate // TypeDefIndex: 41958
{

	// Methods

	// RVA: 0x1442B74 Offset: 0x1442B74 VA: 0x1442B74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x144A874 Offset: 0x144A874 VA: 0x144A874 Slot: 13
	public virtual void Invoke(Animation clip, int layerIndex, float weight, float time, float lastTime, bool playsBackward);

	// RVA: 0x144A888 Offset: 0x144A888 VA: 0x144A888 Slot: 14
	public virtual IAsyncResult BeginInvoke(Animation clip, int layerIndex, float weight, float time, float lastTime, bool playsBackward, AsyncCallback callback, object object);

	// RVA: 0x144A9C8 Offset: 0x144A9C8 VA: 0x144A9C8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum MixMode // TypeDefIndex: 41959
{

	// Fields
	public int value__; // 0x0
	public const SkeletonMecanim.MecanimTranslator.MixMode AlwaysMix = 0;
	public const SkeletonMecanim.MecanimTranslator.MixMode MixNext = 1;
	public const SkeletonMecanim.MecanimTranslator.MixMode Hard = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
protected class ClipInfos // TypeDefIndex: 41960
{

	// Fields
	public bool isInterruptionActive; // 0x10
	public bool isLastFrameOfInterruption; // 0x11
	public int clipInfoCount; // 0x14
	public int nextClipInfoCount; // 0x18
	public int interruptingClipInfoCount; // 0x1C
	public readonly List<AnimatorClipInfo> clipInfos; // 0x20
	public readonly List<AnimatorClipInfo> nextClipInfos; // 0x28
	public readonly List<AnimatorClipInfo> interruptingClipInfos; // 0x30
	public AnimatorStateInfo stateInfo; // 0x38
	public AnimatorStateInfo nextStateInfo; // 0x5C
	public AnimatorStateInfo interruptingStateInfo; // 0x80
	public float interruptingClipTimeAddition; // 0xA4

	// Methods

	// RVA: 0x144A3EC Offset: 0x144A3EC VA: 0x144A3EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class AnimationClipEqualityComparer : IEqualityComparer<AnimationClip> // TypeDefIndex: 41961
{

	// Fields
	internal static readonly IEqualityComparer<AnimationClip> Instance; // 0x0

	// Methods

	// RVA: 0x144A9D4 Offset: 0x144A9D4 VA: 0x144A9D4 Slot: 4
	public bool Equals(AnimationClip x, AnimationClip y) { }

	// RVA: 0x144AA20 Offset: 0x144AA20 VA: 0x144AA20 Slot: 5
	public int GetHashCode(AnimationClip o) { }

	// RVA: 0x144AA3C Offset: 0x144AA3C VA: 0x144AA3C
	public void .ctor() { }

	// RVA: 0x144AA44 Offset: 0x144AA44 VA: 0x144AA44
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
private class IntEqualityComparer : IEqualityComparer<int> // TypeDefIndex: 41962
{

	// Fields
	internal static readonly IEqualityComparer<int> Instance; // 0x0

	// Methods

	// RVA: 0x144AAA8 Offset: 0x144AAA8 VA: 0x144AAA8 Slot: 4
	public bool Equals(int x, int y) { }

	// RVA: 0x144AAB4 Offset: 0x144AAB4 VA: 0x144AAB4 Slot: 5
	public int GetHashCode(int o) { }

	// RVA: 0x144AABC Offset: 0x144AABC VA: 0x144AABC
	public void .ctor() { }

	// RVA: 0x144AAC4 Offset: 0x144AAC4 VA: 0x144AAC4
	private static void .cctor() { }
}
