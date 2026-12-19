// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkPetEffect : MonoBehaviour // TypeDefIndex: 15931
{

	// Fields
	private Dictionary<int, List<GameObject>> m_Effects; // 0x20
	private Dictionary<int, List<string>> m_EffectNames; // 0x28
	private List<uint> m_AsyncLoadingTickets; // 0x30
	private Transform m_CachedTransform; // 0x38
	public bool enableAsyncLoad; // 0x40
	public bool enableDebugLog; // 0x41

	// Methods

	// RVA: 0x1B4D67C Offset: 0x1B4D67C VA: 0x1B4D67C
	private void Awake() { }

	// RVA: 0x1B4D6E8 Offset: 0x1B4D6E8 VA: 0x1B4D6E8
	private void OnDestroy() { }

	// RVA: 0x1B4DD38 Offset: 0x1B4DD38 VA: 0x1B4DD38
	public void SetCacheTransform(Transform transform) { }

	[SkipRename]
	// RVA: 0x1B4DDA0 Offset: 0x1B4DDA0 VA: 0x1B4DDA0
	public void PlayEffect(AnimationEvent evt) { }

	[IDTag(1)]
	[SkipRename]
	// RVA: 0x1B4E824 Offset: 0x1B4E824 VA: 0x1B4E824
	public void PlayEffectByName(string resourceName) { }

	[IDTag(0)]
	// RVA: 0x1B4E530 Offset: 0x1B4E530 VA: 0x1B4E530
	public void PlayEffectByName(string resourceName, SparkPetEffect.EEffectGroup group = 0) { }

	// RVA: 0x1B4EAF0 Offset: 0x1B4EAF0 VA: 0x1B4EAF0
	private void LoadEffectSync(ResourceID resId, SparkPetEffect.EEffectGroup group, string effectName) { }

	// RVA: 0x1B4E88C Offset: 0x1B4E88C VA: 0x1B4E88C
	private void LoadEffectAsync(ResourceID resId, SparkPetEffect.EEffectGroup group, string effectName) { }

	// RVA: 0x1B4E0AC Offset: 0x1B4E0AC VA: 0x1B4E0AC
	private void PlayEffectInternal(GameObject prefab, SparkPetEffect.EEffectGroup group, string customName) { }

	// RVA: 0x1B4F240 Offset: 0x1B4F240 VA: 0x1B4F240
	private Transform FindMountPoint(GameObject prefab) { }

	// RVA: 0x1B4F8C4 Offset: 0x1B4F8C4 VA: 0x1B4F8C4
	private Transform FindTransformRecursive(Transform parent, string name) { }

	// RVA: 0x1B4F51C Offset: 0x1B4F51C VA: 0x1B4F51C
	private void AddEffectToGroup(GameObject effectGO, SparkPetEffect.EEffectGroup group, string effectName) { }

	// RVA: 0x1B4ED5C Offset: 0x1B4ED5C VA: 0x1B4ED5C
	public bool HasEffect(string effectName, SparkPetEffect.EEffectGroup group = 0) { }

	// RVA: 0x1B4EE64 Offset: 0x1B4EE64 VA: 0x1B4EE64
	public void ClearEffects(SparkPetEffect.EEffectGroup group) { }

	// RVA: 0x1B4D748 Offset: 0x1B4D748 VA: 0x1B4D748
	public void ClearAllEffects() { }

	// RVA: 0x1B4DB70 Offset: 0x1B4DB70 VA: 0x1B4DB70
	private void CancelAllAsyncLoading() { }

	// RVA: 0x1B4F854 Offset: 0x1B4F854 VA: 0x1B4F854
	private void Log(string format, object[] args) { }

	// RVA: 0x1B4E03C Offset: 0x1B4E03C VA: 0x1B4E03C
	private void LogWarning(string format, object[] args) { }

	// RVA: 0x1B4FC6C Offset: 0x1B4FC6C VA: 0x1B4FC6C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEffectGroup // TypeDefIndex: 15929
{

	// Fields
	public int value__; // 0x0
	public const SparkPetEffect.EEffectGroup Default = 0;
	public const SparkPetEffect.EEffectGroup Persistent = 1;
	public const SparkPetEffect.EEffectGroup Temporary = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 15930
{

	// Fields
	public SparkPetEffect <>4__this; // 0x10
	public string effectName; // 0x18
	public SparkPetEffect.EEffectGroup group; // 0x20

	// Methods

	// RVA: 0x1B4ED54 Offset: 0x1B4ED54 VA: 0x1B4ED54
	public void .ctor() { }

	// RVA: 0x1B4FDA8 Offset: 0x1B4FDA8 VA: 0x1B4FDA8
	internal void <LoadEffectAsync>b__0(uint tid, bool succeeded, Object res) { }
}
