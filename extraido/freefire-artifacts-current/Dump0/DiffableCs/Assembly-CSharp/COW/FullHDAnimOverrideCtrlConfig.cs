// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(fileName = "FullHDAnimOverrideCtrlConfig", menuName = "ScriptableObjects/FullHDAnimOverrideCtrlConfig")]
[Serializable]
public class FullHDAnimOverrideCtrlConfig : ScriptableObject // TypeDefIndex: 11491
{

	// Fields
	public string CtrlName; // 0x18
	public string baseControllerRes; // 0x20
	public List<string> names; // 0x28
	public List<AnimationClip> clips; // 0x30
	private Dictionary<string, AnimationClip> Name2ClipDic; // 0x38
	private AnimatorOverrideController ctrlCache; // 0x40
	private static Dictionary<string, FullHDAnimOverrideCtrlConfig.BaseControllerOverridesCacheEntry> s_CachedBaseClips; // 0x0
	private static List<KeyValuePair<AnimationClip, AnimationClip>> s_TmpClips; // 0x8

	// Methods

	// RVA: 0x49B33C8 Offset: 0x49B33C8 VA: 0x49B33C8
	public static void ReleaseStaticResources() { }

	// RVA: 0x49B34B0 Offset: 0x49B34B0 VA: 0x49B34B0
	public AnimatorOverrideController GetAnimatorOverrideCtrl() { }

	// RVA: 0x49B4004 Offset: 0x49B4004 VA: 0x49B4004
	private List<KeyValuePair<AnimationClip, AnimationClip>> GetClipsToOverride(AnimatorOverrideController overrideCtrl) { }

	// RVA: 0x49B3A80 Offset: 0x49B3A80 VA: 0x49B3A80
	private void GetClipsToOverrideCached(AnimatorOverrideController overrideCtrl, List<KeyValuePair<AnimationClip, AnimationClip>> overrides) { }

	// RVA: 0x49B4240 Offset: 0x49B4240 VA: 0x49B4240
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class BaseControllerOverridesCacheEntry // TypeDefIndex: 11490
{

	// Fields
	public List<KeyValuePair<AnimationClip, AnimationClip>> Pairs; // 0x10
	public List<string> BaseClipNames; // 0x18

	// Methods

	// RVA: 0x49B4238 Offset: 0x49B4238 VA: 0x49B4238
	public void .ctor() { }
}
