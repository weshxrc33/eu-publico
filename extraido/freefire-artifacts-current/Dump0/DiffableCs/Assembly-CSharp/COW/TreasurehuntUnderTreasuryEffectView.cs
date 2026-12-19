// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TreasurehuntUnderTreasuryEffectView : MonoBehaviour // TypeDefIndex: 13665
{

	// Fields
	[Header("Channel info")]
	public Renderer Channel; // 0x20
	public List<float> ChannelIntensity; // 0x28
	public List<float> ChannelIntensityTime; // 0x30
	public List<GameObject> ChannelFireVFX; // 0x38
	[Header("Treasury info")]
	public Renderer Treasury; // 0x40
	public float TreasuryIntensityStart; // 0x48
	public float TreasuryIntensityTime; // 0x4C
	public List<GameObject> TreasuryFireVFX; // 0x50
	[Header("TopLight info")]
	public GameObject TopLightContainer; // 0x58
	[Header("ItemLight info")]
	public GameObject ItemLightContainer; // 0x60
	private Coroutine m_ChannelRoutine; // 0x68
	private Coroutine m_TreasuryIntensityRoutine; // 0x70

	// Methods

	// RVA: 0x65D7CDC Offset: 0x65D7CDC VA: 0x65D7CDC
	private void Awake() { }

	// RVA: 0x65D7E2C Offset: 0x65D7E2C VA: 0x65D7E2C
	private void OnDestroy() { }

	// RVA: 0x65D7ED8 Offset: 0x65D7ED8 VA: 0x65D7ED8
	private void Update() { }

	// RVA: 0x65D806C Offset: 0x65D806C VA: 0x65D806C
	public void PlayChannelEffect() { }

	[IteratorStateMachine]
	// RVA: 0x65D80FC Offset: 0x65D80FC VA: 0x65D80FC
	private IEnumerator ChannelEffectCoroutine() { }

	// RVA: 0x65D81D0 Offset: 0x65D81D0 VA: 0x65D81D0
	public void PlayTreasuryIntensityEffect() { }

	[IteratorStateMachine]
	// RVA: 0x65D8260 Offset: 0x65D8260 VA: 0x65D8260
	private IEnumerator TreasuryIntensityEffectCoroutine() { }

	// RVA: 0x65D8334 Offset: 0x65D8334 VA: 0x65D8334
	public void SetMaterialIntensity(Renderer renderer, float value) { }

	// RVA: 0x65D84F4 Offset: 0x65D84F4 VA: 0x65D84F4
	public void SetChannelFireVFXState(bool show) { }

	// RVA: 0x65D86C8 Offset: 0x65D86C8 VA: 0x65D86C8
	public void SetTreasuryFireVFXState(bool show) { }

	// RVA: 0x65D889C Offset: 0x65D889C VA: 0x65D889C
	public void SetItemLightContainerState(bool show) { }

	// RVA: 0x65D7D34 Offset: 0x65D7D34 VA: 0x65D7D34
	public void ReSetState() { }

	// RVA: 0x65D8988 Offset: 0x65D8988 VA: 0x65D8988
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ChannelEffectCoroutine>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13663
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TreasurehuntUnderTreasuryEffectView <>4__this; // 0x20
	private int <intensityCount>5__2; // 0x28
	private int <segmentCount>5__3; // 0x2C
	private int <i>5__4; // 0x30
	private float <startValue>5__5; // 0x34
	private float <endValue>5__6; // 0x38
	private float <duration>5__7; // 0x3C
	private float <elapsed>5__8; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x65D81A4 Offset: 0x65D81A4 VA: 0x65D81A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x65D8990 Offset: 0x65D8990 VA: 0x65D8990 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x65D8994 Offset: 0x65D8994 VA: 0x65D8994 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x65D8D64 Offset: 0x65D8D64 VA: 0x65D8D64 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x65D8D6C Offset: 0x65D8D6C VA: 0x65D8D6C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x65D8DAC Offset: 0x65D8DAC VA: 0x65D8DAC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TreasuryIntensityEffectCoroutine>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13664
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TreasurehuntUnderTreasuryEffectView <>4__this; // 0x20
	private float <elapsed>5__2; // 0x28
	private float <startValue>5__3; // 0x2C
	private float <endValue>5__4; // 0x30
	private float <duration>5__5; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x65D8308 Offset: 0x65D8308 VA: 0x65D8308
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x65D8DB4 Offset: 0x65D8DB4 VA: 0x65D8DB4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x65D8DB8 Offset: 0x65D8DB8 VA: 0x65D8DB8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x65D8EF4 Offset: 0x65D8EF4 VA: 0x65D8EF4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x65D8EFC Offset: 0x65D8EFC VA: 0x65D8EFC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x65D8F3C Offset: 0x65D8F3C VA: 0x65D8F3C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
