// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCCustomPlayerAvatar : MonoBehaviour // TypeDefIndex: 32959
{

	// Fields
	private Dictionary<string, Transform> m_codeNeedBones; // 0x20
	private string ms_root_name; // 0x28
	private Player m_player; // 0x30
	private AvatarManager m_avatarManager; // 0x38
	private Dictionary<string, Dictionary<string, UGCResAnimationClip>> m_replaceAnimations; // 0x40
	private bool m_isUsingAvatar; // 0x48
	private UGCSkeletonAvatarSystem m_avatarSystem; // 0x50

	// Properties
	public UGCSkeletonAvatarSystem Avatar { get; }

	// Methods

	// RVA: 0x57B5D78 Offset: 0x57B5D78 VA: 0x57B5D78
	private void BuildAllCodeNeedBone(Transform parentObj) { }

	// RVA: 0x57B6264 Offset: 0x57B6264 VA: 0x57B6264
	private void SetStandardBoneToIdentity(Transform rootBone) { }

	// RVA: 0x57B63FC Offset: 0x57B63FC VA: 0x57B63FC
	private void SetTransformToIdentity(Transform t, Transform rootBone) { }

	// RVA: 0x57B60DC Offset: 0x57B60DC VA: 0x57B60DC
	private void AddCodeNeedBoneObj(string name, Transform parentObj) { }

	// RVA: 0x57B6688 Offset: 0x57B6688 VA: 0x57B6688
	public static UGCCustomPlayerAvatar SChangeToUGCPlayer(Player player, string ugcPlayerResUUID) { }

	// RVA: 0x57B6A58 Offset: 0x57B6A58 VA: 0x57B6A58
	private void tryCorrectBone(string bonename) { }

	// RVA: 0x57B6C14 Offset: 0x57B6C14 VA: 0x57B6C14
	public bool ChangeToFFPlayer() { }

	// RVA: 0x57B735C Offset: 0x57B735C VA: 0x57B735C
	private void RemoveAttachmentsForFFSwitch() { }

	// RVA: 0x57B6994 Offset: 0x57B6994 VA: 0x57B6994
	private void ChangeToUGCPlayer(Player player, string ugcPlayerResUUID) { }

	[IteratorStateMachine]
	// RVA: 0x57B745C Offset: 0x57B745C VA: 0x57B745C
	private IEnumerator Cor_ChangePlayerImpl(string ugcPlayerResUUID) { }

	// RVA: 0x57B755C Offset: 0x57B755C VA: 0x57B755C
	private void onSkeletonAndMeshLoaded() { }

	// RVA: 0x57B76AC Offset: 0x57B76AC VA: 0x57B76AC
	private void LoadPlayer(UGCResCustomPlayer resPlayer) { }

	// RVA: 0x57B8CF4 Offset: 0x57B8CF4 VA: 0x57B8CF4
	public void RegisterReplaceAnimation() { }

	// RVA: 0x57B8674 Offset: 0x57B8674 VA: 0x57B8674
	private void SetAllClipOverride(UGCResAnimationClip resClip) { }

	// RVA: 0x57B83C0 Offset: 0x57B83C0 VA: 0x57B83C0
	private void LoadAvatar(UGCResOneAvatar resAvatar) { }

	// RVA: 0x57B7258 Offset: 0x57B7258 VA: 0x57B7258
	private void NotifyAvatarSystemChanged(UGCSkeletonAvatarSystem avatarSystem) { }

	// RVA: 0x57B9460 Offset: 0x57B9460 VA: 0x57B9460
	private void OnDestroy() { }

	// RVA: 0x57B94C8 Offset: 0x57B94C8 VA: 0x57B94C8
	public UGCSkeletonAvatarSystem get_Avatar() { }

	// RVA: 0x57B92E8 Offset: 0x57B92E8 VA: 0x57B92E8
	private void OnAvatarLoaded() { }

	// RVA: 0x57B953C Offset: 0x57B953C VA: 0x57B953C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x57B95FC Offset: 0x57B95FC VA: 0x57B95FC
	private void <Cor_ChangePlayerImpl>b__14_0(bool succ, UGCResCustomPlayer resObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CorrectBoneScale : MonoBehaviour // TypeDefIndex: 32957
{

	// Fields
	public Transform bone; // 0x20

	// Methods

	// RVA: 0x57B9604 Offset: 0x57B9604 VA: 0x57B9604
	private void LateUpdate() { }

	// RVA: 0x57B96A8 Offset: 0x57B96A8 VA: 0x57B96A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <Cor_ChangePlayerImpl>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32958
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UGCCustomPlayerAvatar <>4__this; // 0x20
	public string ugcPlayerResUUID; // 0x28
	private AvatarManager <avatarManager>5__2; // 0x30
	private int <maxWaitCount>5__3; // 0x38
	private int <waitCount>5__4; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x57B7530 Offset: 0x57B7530 VA: 0x57B7530
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x57B96B0 Offset: 0x57B96B0 VA: 0x57B96B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x57B96B4 Offset: 0x57B96B4 VA: 0x57B96B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x57B9918 Offset: 0x57B9918 VA: 0x57B9918 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x57B9920 Offset: 0x57B9920 VA: 0x57B9920 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x57B9960 Offset: 0x57B9960 VA: 0x57B9960 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
