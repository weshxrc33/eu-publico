// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LobbyAvatarClothEffectComponent : MonoBehaviour // TypeDefIndex: 15914
{

	// Fields
	private const uint AVATAREFFECTSHOWTIME = 6;
	private const uint AVATAREFFECTHIDETIME = 2;
	private const uint EFFECTINTERVAL = 4;
	private IUmaAvatar m_IAvatar; // 0x20
	private List<GameObject> m_AnimEffects; // 0x28
	private List<GameObject> m_AnimEffectsWithMandatoryDisplay; // 0x30
	private List<GameObject> m_WeaponAnimEffects; // 0x38
	private List<EffectObject> m_EventEffects; // 0x40
	private Dictionary<uint, EffectObject> m_ResidentEffects; // 0x48
	private List<EffectObject> m_MultiStateSkeletonEffects; // 0x50
	private List<EffectObject> m_ExtraForceShowEffects; // 0x58
	private List<EffectObject> m_NomralEventEffects; // 0x60
	private Dictionary<uint, TailorEffectObject> m_TailorEventEffects; // 0x68
	private Coroutine m_CoAutoShowTailorEventEffects; // 0x70
	private Coroutine m_CoAutoShowNormalEventEffects; // 0x78
	private Coroutine m_CoAutoShowSoloEventEffects; // 0x80
	private Coroutine m_CoAutoShowMultiEventEffects; // 0x88
	private UIModelTailor m_ModelTailor; // 0x90
	private bool m_NotShowClothEffect; // 0x98
	private bool m_CloseEffectFace; // 0x99
	private Dictionary<uint, SoloEffectObject> m_DicIdToSoloEffects; // 0xA0
	private Dictionary<uint, MultiEffectObject> m_DicIdToMultiEffects; // 0xA8
	private bool m_IsPlayingSpecialEmoteWithSpecialShader; // 0xB0

	// Methods

	// RVA: 0x1B3D430 Offset: 0x1B3D430 VA: 0x1B3D430
	private void Awake() { }

	// RVA: 0x1B3D4D0 Offset: 0x1B3D4D0 VA: 0x1B3D4D0
	public void Init() { }

	// RVA: 0x1B3D580 Offset: 0x1B3D580 VA: 0x1B3D580
	public void SetEffectsVisibilityForSpecialShader(bool v) { }

	// RVA: 0x1B3DAAC Offset: 0x1B3DAAC VA: 0x1B3DAAC
	public EffectObject GetResidentEffectObjectByClothId(uint id) { }

	// RVA: 0x1B3DB70 Offset: 0x1B3DB70 VA: 0x1B3DB70
	public GameObject PlayLobbyWeaponEffect(ResourceID effectID) { }

	// RVA: 0x1B3E56C Offset: 0x1B3E56C VA: 0x1B3E56C
	public void PlayLobbyAnimEffect(GameObject prefab, EffectObject eObject, EEffectType eEffectType) { }

	// RVA: 0x1B3DF5C Offset: 0x1B3DF5C VA: 0x1B3DF5C
	private void ProcessWeaponBoneNameRefs(GameObject go) { }

	// RVA: 0x1B3ED50 Offset: 0x1B3ED50 VA: 0x1B3ED50
	private void ProcessBoneNameRefs(GameObject go, EffectObject eObject) { }

	// RVA: 0x1B3F704 Offset: 0x1B3F704 VA: 0x1B3F704
	private void ProcessBoneNameRefsOnly(GameObject go, EffectObject eObject, bool needRecover, bool addToEffectLists) { }

	// RVA: 0x1B3FD70 Offset: 0x1B3FD70 VA: 0x1B3FD70
	private Transform ResolveBoneNameRefTransform(string boneName, bool allowAvatarNodeFallback) { }

	// RVA: 0x1B401D0 Offset: 0x1B401D0 VA: 0x1B401D0
	public void ReProcessMultiStateBoneNameRefsWhenVisibleChange(bool visible) { }

	// RVA: 0x1B409D8 Offset: 0x1B409D8 VA: 0x1B409D8
	public void ResetMultiStateSkeletonRuntimeStateBeforeInvisible() { }

	// RVA: 0x1B40C98 Offset: 0x1B40C98 VA: 0x1B40C98
	public void SetMultiStateSkeletonEffectsVisibilityForSpecialAnim(bool visible) { }

	// RVA: 0x1B40E28 Offset: 0x1B40E28 VA: 0x1B40E28
	private void SetMultiStateSkeletonEffectObjectVisible(EffectObject effect, bool visible) { }

	// RVA: 0x1B40480 Offset: 0x1B40480 VA: 0x1B40480
	private void RefreshMultiStateSkeletonRuntimeState(EffectObject effect) { }

	// RVA: 0x1B40B50 Offset: 0x1B40B50 VA: 0x1B40B50
	private void ResetMultiStateSkeletonRuntimeState(EffectObject effect) { }

	// RVA: 0x1B405C8 Offset: 0x1B405C8 VA: 0x1B405C8
	private void RecoverMultiStateBoneNameRefs(List<GameObject> gos) { }

	// RVA: 0x1B4109C Offset: 0x1B4109C VA: 0x1B4109C
	public void SetEventEffectsVisibility(bool isVisible, bool allEventEffects = true, bool takeEffectToTriggerEffects = true, bool disableByAvatarAnim = false) { }

	// RVA: 0x1B3F594 Offset: 0x1B3F594 VA: 0x1B3F594
	private static bool ScaleInLocalSpace(GameObject o) { }

	// RVA: 0x1B424A4 Offset: 0x1B424A4 VA: 0x1B424A4
	public void StopAnimEfects() { }

	// RVA: 0x1B42AC4 Offset: 0x1B42AC4 VA: 0x1B42AC4
	public void StopAnimEffectsWithoutMandatoryDisplay() { }

	// RVA: 0x1B42F10 Offset: 0x1B42F10 VA: 0x1B42F10
	public void StopWeaponAnimEffects() { }

	// RVA: 0x1B43118 Offset: 0x1B43118 VA: 0x1B43118
	public bool HasLoadedEventEffect() { }

	// RVA: 0x1B42038 Offset: 0x1B42038 VA: 0x1B42038
	private void StopAutoShowCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x1B421E0 Offset: 0x1B421E0 VA: 0x1B421E0
	private IEnumerator AutoShowSoloEventEffect() { }

	[IteratorStateMachine]
	// RVA: 0x1B4228C Offset: 0x1B4228C VA: 0x1B4228C
	private IEnumerator AutoShowMultiEventEffect() { }

	[IteratorStateMachine]
	// RVA: 0x1B42338 Offset: 0x1B42338 VA: 0x1B42338
	private IEnumerator AutoShowNormalEventEffect() { }

	[IteratorStateMachine]
	// RVA: 0x1B42134 Offset: 0x1B42134 VA: 0x1B42134
	private IEnumerator AutoShowTailorEventEffect() { }

	// RVA: 0x1B431A0 Offset: 0x1B431A0 VA: 0x1B431A0
	public List<EffectObject> GetExtraForceShowEffects() { }

	// RVA: 0x1B431F8 Offset: 0x1B431F8 VA: 0x1B431F8
	public void CollectFaceMaskRenderers(List<MeshRenderer> results) { }

	// RVA: 0x1B43268 Offset: 0x1B43268 VA: 0x1B43268
	public void SetNotShowClothEffect(bool notShow, bool closeEffectFace) { }

	// RVA: 0x1B432E0 Offset: 0x1B432E0 VA: 0x1B432E0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoShowMultiEventEffect>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15910
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LobbyAvatarClothEffectComponent <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B43590 Offset: 0x1B43590 VA: 0x1B43590
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B435BC Offset: 0x1B435BC VA: 0x1B435BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B435C0 Offset: 0x1B435C0 VA: 0x1B435C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B44358 Offset: 0x1B44358 VA: 0x1B44358 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B44360 Offset: 0x1B44360 VA: 0x1B44360 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B443A0 Offset: 0x1B443A0 VA: 0x1B443A0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoShowNormalEventEffect>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15911
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LobbyAvatarClothEffectComponent <>4__this; // 0x20
	private bool <showState>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B443A8 Offset: 0x1B443A8 VA: 0x1B443A8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B443D4 Offset: 0x1B443D4 VA: 0x1B443D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B443D8 Offset: 0x1B443D8 VA: 0x1B443D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B4494C Offset: 0x1B4494C VA: 0x1B4494C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B44954 Offset: 0x1B44954 VA: 0x1B44954 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B44994 Offset: 0x1B44994 VA: 0x1B44994 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoShowSoloEventEffect>d__47 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15912
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LobbyAvatarClothEffectComponent <>4__this; // 0x20
	private Dictionary<uint, bool> <isShowing>5__2; // 0x28
	private Dictionary<uint, float> <remainingTimes>5__3; // 0x30
	private float <waitTime>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B4499C Offset: 0x1B4499C VA: 0x1B4499C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B449C8 Offset: 0x1B449C8 VA: 0x1B449C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B449CC Offset: 0x1B449CC VA: 0x1B449CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B45C00 Offset: 0x1B45C00 VA: 0x1B45C00 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B45C08 Offset: 0x1B45C08 VA: 0x1B45C08 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B45C48 Offset: 0x1B45C48 VA: 0x1B45C48 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoShowTailorEventEffect>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15913
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LobbyAvatarClothEffectComponent <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B45C50 Offset: 0x1B45C50 VA: 0x1B45C50
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B45C7C Offset: 0x1B45C7C VA: 0x1B45C7C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B45C80 Offset: 0x1B45C80 VA: 0x1B45C80 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B46A24 Offset: 0x1B46A24 VA: 0x1B46A24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B46A2C Offset: 0x1B46A2C VA: 0x1B46A2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B46A6C Offset: 0x1B46A6C VA: 0x1B46A6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
