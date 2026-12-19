// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public class WaitForSpineAnimation : IEnumerator // TypeDefIndex: 42019
{

	// Fields
	private bool m_WasFired; // 0x10

	// Properties
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: 0x145BB2C Offset: 0x145BB2C VA: 0x145BB2C
	public void .ctor(TrackEntry trackEntry, WaitForSpineAnimation.AnimationEventTypes eventsToWaitFor) { }

	// RVA: 0x145BD80 Offset: 0x145BD80 VA: 0x145BD80 Slot: 4
	private bool System.Collections.IEnumerator.MoveNext() { }

	// RVA: 0x145BE64 Offset: 0x145BE64 VA: 0x145BE64 Slot: 6
	private void System.Collections.IEnumerator.Reset() { }

	// RVA: 0x145BE6C Offset: 0x145BE6C VA: 0x145BE6C Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x145BB6C Offset: 0x145BB6C VA: 0x145BB6C
	protected void SafeSubscribe(TrackEntry trackEntry, WaitForSpineAnimation.AnimationEventTypes eventsToWaitFor) { }

	// RVA: 0x145BE74 Offset: 0x145BE74 VA: 0x145BE74
	private void HandleComplete(TrackEntry trackEntry) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Flags]
public enum AnimationEventTypes // TypeDefIndex: 42018
{

	// Fields
	public int value__; // 0x0
	public const WaitForSpineAnimation.AnimationEventTypes Start = 1;
	public const WaitForSpineAnimation.AnimationEventTypes Interrupt = 2;
	public const WaitForSpineAnimation.AnimationEventTypes End = 4;
	public const WaitForSpineAnimation.AnimationEventTypes Dispose = 8;
	public const WaitForSpineAnimation.AnimationEventTypes Complete = 16;
}
