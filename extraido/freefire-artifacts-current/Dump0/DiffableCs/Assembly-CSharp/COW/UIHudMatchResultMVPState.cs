// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudMatchResultMVPState : UIHudMatchResultStateBase // TypeDefIndex: 17788
{

	// Fields
	public const float DefaultMvpAnimDuration = 3.5;
	private Animation m_CameraAnimation; // 0x28
	private float m_MVPAnimDuration; // 0x30
	private bool m_NeedShowDownload; // 0x34
	private float m_StateEnterTime; // 0x38
	private uint m_MVPAnimId; // 0x3C
	private GameObject m_AudioGo; // 0x40

	// Methods

	// RVA: 0x2444C38 Offset: 0x2444C38 VA: 0x2444C38
	public void .ctor(UIHudMatchResultStateMachine machine) { }

	// RVA: 0x2444C80 Offset: 0x2444C80 VA: 0x2444C80 Slot: 5
	protected override bool OnCheck() { }

	// RVA: 0x2444EF8 Offset: 0x2444EF8 VA: 0x2444EF8 Slot: 6
	protected override bool OnEnter() { }

	// RVA: 0x2446680 Offset: 0x2446680 VA: 0x2446680 Slot: 7
	protected override void OnFinish() { }

	// RVA: 0x2446720 Offset: 0x2446720 VA: 0x2446720 Slot: 8
	protected override void OnExit() { }

	// RVA: 0x24454B8 Offset: 0x24454B8 VA: 0x24454B8
	private bool CreateMVPRoom() { }

	// RVA: 0x2446FFC Offset: 0x2446FFC VA: 0x2446FFC
	private void PlayMvpAnim(bool isFemale, PlayerData data, GameObject mvpCameraOB, ResourceID playerAnimID, ResourceID soundAnimID, ResourceID freezzIdleAnimId) { }

	// RVA: 0x2446D18 Offset: 0x2446D18 VA: 0x2446D18
	private void ShowAvatarAndPlayMvpAnim(bool isFemale, PlayerData data, GameObject mvpCameraOB, ResourceID playerAnimID, ResourceID soundAnimID, ResourceID freezzIdleAnimId) { }

	[IteratorStateMachine]
	// RVA: 0x2447704 Offset: 0x2447704 VA: 0x2447704
	private IEnumerator DelayShowAvatar(bool isFemale, PlayerData data, GameObject mvpCameraOB, ResourceID playerAnimID, ResourceID soundAnimID, ResourceID freezzIdleAnimId) { }

	// RVA: 0x2447858 Offset: 0x2447858 VA: 0x2447858
	public bool <>iFixBaseProxy_OnCheck() { }

	// RVA: 0x24478B4 Offset: 0x24478B4 VA: 0x24478B4
	public bool <>iFixBaseProxy_OnEnter() { }

	// RVA: 0x2447910 Offset: 0x2447910 VA: 0x2447910
	public void <>iFixBaseProxy_OnFinish() { }

	// RVA: 0x244796C Offset: 0x244796C VA: 0x244796C
	public void <>iFixBaseProxy_OnExit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowAvatar>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17787
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMatchResultMVPState <>4__this; // 0x20
	public bool isFemale; // 0x28
	public PlayerData data; // 0x30
	public GameObject mvpCameraOB; // 0x38
	public ResourceID playerAnimID; // 0x40
	public ResourceID soundAnimID; // 0x44
	public ResourceID freezzIdleAnimId; // 0x48
	private int <currentFrame>5__2; // 0x4C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x244782C Offset: 0x244782C VA: 0x244782C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24479C8 Offset: 0x24479C8 VA: 0x24479C8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24479CC Offset: 0x24479CC VA: 0x24479CC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2447B64 Offset: 0x2447B64 VA: 0x2447B64 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2447B6C Offset: 0x2447B6C VA: 0x2447B6C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2447BAC Offset: 0x2447BAC VA: 0x2447BAC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
