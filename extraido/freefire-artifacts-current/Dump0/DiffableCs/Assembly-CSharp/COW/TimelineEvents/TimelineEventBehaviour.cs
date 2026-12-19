// Dll : Assembly-CSharp.dll
// Namespace: COW.TimelineEvents
[Serializable]
public class TimelineEventBehaviour : PlayableBehaviour // TypeDefIndex: 32501
{

	// Fields
	public string HandlerKey; // 0x10
	public bool IsMethodWithParam; // 0x18
	public bool InvokeEventsInEditMode; // 0x19
	public GameObject TargetObject; // 0x20
	public string ArgValue; // 0x28
	public EAnimAudioBusType AudioBus; // 0x30
	public string AudioSource; // 0x38
	private EventInvocationInfo invocationInfo; // 0x40
	public string DirectorName; // 0x48
	public bool EvaluateInvokeFunc; // 0x50

	// Methods

	// RVA: 0x5628D28 Offset: 0x5628D28 VA: 0x5628D28 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x5628E34 Offset: 0x5628E34 VA: 0x5628E34
	private void UpdateDelegates() { }

	// RVA: 0x5628F10 Offset: 0x5628F10 VA: 0x5628F10
	private EventInvocationInfo GetInvocationInfo(bool isEnabled, string methodKey, EventInvocationInfo currentInfo, bool methodWitharg) { }

	// RVA: 0x56291F0 Offset: 0x56291F0 VA: 0x56291F0
	private void GetBehaviourAndMethod(bool isEnabled, string key, ref Behaviour targetBehaviour, ref string methodName) { }

	// RVA: 0x5629600 Offset: 0x5629600 VA: 0x5629600
	public void .ctor() { }

	// RVA: 0x562966C Offset: 0x562966C VA: 0x562966C
	public void <>iFixBaseProxy_OnBehaviourPlay(Playable P0, FrameData P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 32500
{

	// Fields
	public string methodName; // 0x10
	public bool methodWitharg; // 0x18

	// Methods

	// RVA: 0x56291E8 Offset: 0x56291E8 VA: 0x56291E8
	public void .ctor() { }

	// RVA: 0x56296A0 Offset: 0x56296A0 VA: 0x56296A0
	internal bool <GetInvocationInfo>b__0(MethodInfo m) { }
}
