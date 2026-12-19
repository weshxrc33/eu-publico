// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ChatBox3D : MonoBehaviour // TypeDefIndex: 19310
{

	// Fields
	private const float kGiveMeFiveFlightEndFallbackDuration = 1.33;
	[SerializeField]
	private UILabel m_Label; // 0x20
	[SerializeField]
	private UISprite m_Sticker; // 0x28
	[SerializeField]
	private Transform m_3DObjectParent; // 0x30
	private HMGPJFPFGNN m_TargetPlayerID; // 0x38
	private Player m_Player; // 0x50
	private uint m_DelayCallID; // 0x58
	private GameObject m_GiveMeFiveStickerObject; // 0x60
	private Coroutine m_GiveMeFiveMoveCoroutine; // 0x68
	private Coroutine m_GiveMeFiveFailAnimCoroutine; // 0x70
	private bool m_IsGiveMeFiveSpecialSticker; // 0x78

	// Methods

	// RVA: 0x2B3FD00 Offset: 0x2B3FD00 VA: 0x2B3FD00
	private void Awake() { }

	// RVA: 0x2B3FE14 Offset: 0x2B3FE14 VA: 0x2B3FE14
	private void OnDestroy() { }

	// RVA: 0x2B4015C Offset: 0x2B4015C VA: 0x2B4015C
	private void LateUpdate() { }

	// RVA: 0x2B401BC Offset: 0x2B401BC VA: 0x2B401BC
	private void UpdateFollowTransform() { }

	// RVA: 0x2B40644 Offset: 0x2B40644 VA: 0x2B40644
	private Vector3 GetMainCameraPositionByChatBoxFollowNode(Transform followNode) { }

	// RVA: 0x2B40440 Offset: 0x2B40440 VA: 0x2B40440
	private Transform GetTeammateChatBoxFollowNode() { }

	// RVA: 0x2B40974 Offset: 0x2B40974 VA: 0x2B40974
	public void BindPlayer(HMGPJFPFGNN player_id, string msg) { }

	// RVA: 0x2B41068 Offset: 0x2B41068 VA: 0x2B41068
	public void UnBindPlayer() { }

	// RVA: 0x2B41148 Offset: 0x2B41148 VA: 0x2B41148
	public bool IsValid() { }

	// RVA: 0x2B41238 Offset: 0x2B41238 VA: 0x2B41238
	public bool CanHandleGiveMeFiveResult(HMGPJFPFGNN playerID) { }

	// RVA: 0x2B40E58 Offset: 0x2B40E58 VA: 0x2B40E58
	public bool HandleStickerIngameSpecial(ChatStickerData stickerData, StickerIngameSpecial specialConfig) { }

	// RVA: 0x2B413A8 Offset: 0x2B413A8 VA: 0x2B413A8
	private void ApplyStickerIngameSpecialByConfig(ChatStickerData stickerData, StickerIngameSpecial cfg) { }

	// RVA: 0x2B41790 Offset: 0x2B41790 VA: 0x2B41790
	public bool HandleGiveMeFiveResultFailed() { }

	// RVA: 0x2B41EEC Offset: 0x2B41EEC VA: 0x2B41EEC
	public bool HandleGiveMeFiveResultSuccess(Vector3 startPosition, Vector3 centerPosition, HMGPJFPFGNN centerFollowPlayerID, bool playSuccessEffect, bool playSuccessSound) { }

	// RVA: 0x2B42378 Offset: 0x2B42378 VA: 0x2B42378
	private ChatBox3D.GiveMeFiveCenterPositionContext CreateGiveMeFiveCenterPositionContext(Vector3 centerPosition, HMGPJFPFGNN centerFollowPlayerID) { }

	// RVA: 0x2B422C0 Offset: 0x2B422C0 VA: 0x2B422C0
	private ChatBox3D.GiveMeFiveCenterPositionContext CreateGiveMeFiveStartPositionContext(Vector3 startPosition) { }

	// RVA: 0x2B427DC Offset: 0x2B427DC VA: 0x2B427DC
	private ChatBox3D.GiveMeFiveCenterPositionContext CreateGiveMeFivePositionContext(Vector3 position, HMGPJFPFGNN followPlayerID) { }

	// RVA: 0x2B42B1C Offset: 0x2B42B1C VA: 0x2B42B1C
	private Transform GetGiveMeFiveCenterFollowTransform(Player player) { }

	// RVA: 0x2B40F40 Offset: 0x2B40F40 VA: 0x2B40F40
	private void BindDefaultStickerSprite(ChatStickerData stickerData) { }

	// RVA: 0x2B41464 Offset: 0x2B41464 VA: 0x2B41464
	private void CreateGiveMeFiveSpecialSticker() { }

	[IteratorStateMachine]
	// RVA: 0x2B426B0 Offset: 0x2B426B0 VA: 0x2B426B0
	private IEnumerator MoveGiveMeFiveStickerToCenter(ChatBox3D.GiveMeFiveCenterPositionContext startPositionContext, ChatBox3D.GiveMeFiveCenterPositionContext centerPositionContext, GiveMeFiveAnimController animController, bool playSuccessEffect, bool playSuccessSound) { }

	// RVA: 0x2B42CE4 Offset: 0x2B42CE4 VA: 0x2B42CE4
	private void PlayGiveMeFiveSuccessEffect(ChatBox3D.GiveMeFiveCenterPositionContext centerPositionContext, bool playSuccessSound) { }

	[IteratorStateMachine]
	// RVA: 0x2B430F8 Offset: 0x2B430F8 VA: 0x2B430F8
	private IEnumerator MoveGiveMeFiveSticker(ChatBox3D.GiveMeFiveCenterPositionContext startPositionContext, ChatBox3D.GiveMeFiveCenterPositionContext centerPositionContext, float stopDistance, float duration, bool useAcceleration) { }

	// RVA: 0x2B43244 Offset: 0x2B43244 VA: 0x2B43244
	private Vector3 GetGiveMeFiveStickerMoveEndPosition(Vector3 startPosition, Vector3 centerPosition, float stopDistance) { }

	// RVA: 0x2B42534 Offset: 0x2B42534 VA: 0x2B42534
	private void UpdateGiveMeFiveStickerLookAt(Vector3 centerPosition) { }

	[IteratorStateMachine]
	// RVA: 0x2B433C8 Offset: 0x2B433C8 VA: 0x2B433C8
	private IEnumerator WaitGiveMeFiveStickerMove(float duration, ChatBox3D.GiveMeFiveCenterPositionContext centerPositionContext, ChatBox3D.GiveMeFiveCenterPositionContext startPositionContext, float stopDistance = 0, bool keepEndPosition = false) { }

	[IteratorStateMachine]
	// RVA: 0x2B41E2C Offset: 0x2B41E2C VA: 0x2B41E2C
	private IEnumerator DestroyAfterGiveMeFiveFailAnim(float failAnimLength) { }

	// RVA: 0x2B41BA4 Offset: 0x2B41BA4 VA: 0x2B41BA4
	private void StopGiveMeFiveMoveCoroutine() { }

	// RVA: 0x2B41CE8 Offset: 0x2B41CE8 VA: 0x2B41CE8
	private void StopGiveMeFiveFailAnimCoroutine() { }

	// RVA: 0x2B3FFEC Offset: 0x2B3FFEC VA: 0x2B3FFEC
	private void ClearGiveMeFiveSpecialSticker() { }

	// RVA: 0x2B3FF38 Offset: 0x2B3FF38 VA: 0x2B3FF38
	private void CancelDestroyDelayCall() { }

	// RVA: 0x2B40DEC Offset: 0x2B40DEC VA: 0x2B40DEC
	private void Show() { }

	// RVA: 0x2B40FFC Offset: 0x2B40FFC VA: 0x2B40FFC
	private void Hide() { }

	// RVA: 0x2B43540 Offset: 0x2B43540 VA: 0x2B43540
	private void OnTrainingZoneChanged(int zone_type) { }

	// RVA: 0x2B436C4 Offset: 0x2B436C4 VA: 0x2B436C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2B43740 Offset: 0x2B43740 VA: 0x2B43740
	private void <BindPlayer>b__18_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GiveMeFiveCenterPositionContext // TypeDefIndex: 19305
{

	// Fields
	private readonly Vector3 m_StaticPosition; // 0x10
	private readonly Transform m_FollowTransform; // 0x20
	private readonly Vector3 m_FollowLocalPosition; // 0x28

	// Properties
	public bool IsFollowing { get; }
	public Transform FollowTransform { get; }
	public Vector3 FollowLocalPosition { get; }

	// Methods

	// RVA: 0x2B429E8 Offset: 0x2B429E8 VA: 0x2B429E8
	public void .ctor(Vector3 staticPosition, Transform followTransform) { }

	// RVA: 0x2B42FE4 Offset: 0x2B42FE4 VA: 0x2B42FE4
	public bool get_IsFollowing() { }

	// RVA: 0x2B42F8C Offset: 0x2B42F8C VA: 0x2B42F8C
	public Transform get_FollowTransform() { }

	// RVA: 0x2B43098 Offset: 0x2B43098 VA: 0x2B43098
	public Vector3 get_FollowLocalPosition() { }

	// RVA: 0x2B4244C Offset: 0x2B4244C VA: 0x2B4244C
	public Vector3 GetPosition() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DestroyAfterGiveMeFiveFailAnim>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19306
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float failAnimLength; // 0x20
	public ChatBox3D <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B43514 Offset: 0x2B43514 VA: 0x2B43514
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B437D8 Offset: 0x2B437D8 VA: 0x2B437D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B437DC Offset: 0x2B437DC VA: 0x2B437DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B438F0 Offset: 0x2B438F0 VA: 0x2B438F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B438F8 Offset: 0x2B438F8 VA: 0x2B438F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B43938 Offset: 0x2B43938 VA: 0x2B43938 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MoveGiveMeFiveSticker>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19307
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float duration; // 0x20
	public ChatBox3D <>4__this; // 0x28
	public ChatBox3D.GiveMeFiveCenterPositionContext startPositionContext; // 0x30
	public ChatBox3D.GiveMeFiveCenterPositionContext centerPositionContext; // 0x38
	public float stopDistance; // 0x40
	public bool useAcceleration; // 0x44
	private float <elapsed>5__2; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B43218 Offset: 0x2B43218 VA: 0x2B43218
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B43940 Offset: 0x2B43940 VA: 0x2B43940 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B43944 Offset: 0x2B43944 VA: 0x2B43944 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B43CF0 Offset: 0x2B43CF0 VA: 0x2B43CF0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B43CF8 Offset: 0x2B43CF8 VA: 0x2B43CF8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B43D38 Offset: 0x2B43D38 VA: 0x2B43D38 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MoveGiveMeFiveStickerToCenter>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19308
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ChatBox3D.GiveMeFiveCenterPositionContext startPositionContext; // 0x20
	public ChatBox3D.GiveMeFiveCenterPositionContext centerPositionContext; // 0x28
	public ChatBox3D <>4__this; // 0x30
	public GiveMeFiveAnimController animController; // 0x38
	public bool playSuccessEffect; // 0x40
	public bool playSuccessSound; // 0x41
	private float <stopDistance>5__2; // 0x44
	private bool <shouldKeepEndPosition>5__3; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B42CB8 Offset: 0x2B42CB8 VA: 0x2B42CB8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B43D40 Offset: 0x2B43D40 VA: 0x2B43D40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B43D44 Offset: 0x2B43D44 VA: 0x2B43D44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B4413C Offset: 0x2B4413C VA: 0x2B4413C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B44144 Offset: 0x2B44144 VA: 0x2B44144 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B44184 Offset: 0x2B44184 VA: 0x2B44184 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitGiveMeFiveStickerMove>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19309
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float duration; // 0x20
	public ChatBox3D <>4__this; // 0x28
	public ChatBox3D.GiveMeFiveCenterPositionContext centerPositionContext; // 0x30
	public ChatBox3D.GiveMeFiveCenterPositionContext startPositionContext; // 0x38
	public float stopDistance; // 0x40
	public bool keepEndPosition; // 0x44
	private float <elapsed>5__2; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2B434E8 Offset: 0x2B434E8 VA: 0x2B434E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2B4418C Offset: 0x2B4418C VA: 0x2B4418C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2B44190 Offset: 0x2B44190 VA: 0x2B44190 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2B44360 Offset: 0x2B44360 VA: 0x2B44360 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2B44368 Offset: 0x2B44368 VA: 0x2B44368 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2B443A8 Offset: 0x2B443A8 VA: 0x2B443A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
