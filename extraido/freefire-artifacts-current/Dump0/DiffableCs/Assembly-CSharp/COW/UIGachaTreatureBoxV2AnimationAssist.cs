// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaTreatureBoxV2AnimationAssist : MonoBehaviour // TypeDefIndex: 20810
{

	// Fields
	public Animator ChestAnimator; // 0x20
	public Animator CameraAnimator; // 0x28
	public Transform CameraTransform; // 0x30
	public Animator PanelAnimator; // 0x38
	public Animator VFXAnimator; // 0x40
	public GameObject VFXRoot; // 0x48
	public GameObject TrailRoot; // 0x50
	public List<GameObject> Corners; // 0x58
	private uint m_MaxQuality; // 0x60
	private bool m_PowerLoop; // 0x64

	// Methods

	// RVA: 0x3288508 Offset: 0x3288508 VA: 0x3288508
	public void InityChestAnime() { }

	[IteratorStateMachine]
	// RVA: 0x32887C0 Offset: 0x32887C0 VA: 0x32887C0
	private IEnumerator PlayIdelSound() { }

	// RVA: 0x328888C Offset: 0x328888C VA: 0x328888C
	public void PlayStartUnlockAnime() { }

	// RVA: 0x32889E8 Offset: 0x32889E8 VA: 0x32889E8
	public void PlayEndUnlockAnime() { }

	// RVA: 0x3288A90 Offset: 0x3288A90 VA: 0x3288A90
	internal void StartPowerLoop() { }

	// RVA: 0x3288B84 Offset: 0x3288B84 VA: 0x3288B84
	public void PlayEndUnlockVFX() { }

	// RVA: 0x3288CAC Offset: 0x3288CAC VA: 0x3288CAC
	public void PlayBrushVFX() { }

	// RVA: 0x3288D08 Offset: 0x3288D08 VA: 0x3288D08
	public void SetBoxQualitis(List<uint> Qualitis) { }

	// RVA: 0x3288FFC Offset: 0x3288FFC VA: 0x3288FFC
	private void SetVFXQuality(GameObject cornerRoot, uint quality) { }

	// RVA: 0x3289194 Offset: 0x3289194 VA: 0x3289194
	private void SetTrailQuality(GameObject cornerRoot, uint quality) { }

	// RVA: 0x328932C Offset: 0x328932C VA: 0x328932C
	private void SetCornerQuality(GameObject cornerRoot, uint quality) { }

	// RVA: 0x32894C4 Offset: 0x32894C4 VA: 0x32894C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayIdelSound>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20809
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3288860 Offset: 0x3288860 VA: 0x3288860
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32894CC Offset: 0x32894CC VA: 0x32894CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32894D0 Offset: 0x32894D0 VA: 0x32894D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32895D0 Offset: 0x32895D0 VA: 0x32895D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32895D8 Offset: 0x32895D8 VA: 0x32895D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3289618 Offset: 0x3289618 VA: 0x3289618 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
