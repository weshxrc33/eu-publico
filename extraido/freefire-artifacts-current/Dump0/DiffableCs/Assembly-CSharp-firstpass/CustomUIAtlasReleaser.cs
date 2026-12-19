// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class CustomUIAtlasReleaser // TypeDefIndex: 41488
{

	// Fields
	public bool ReleaseNeverVisible; // 0x10
	public bool ReleaseOnce; // 0x11
	private HashSet<int> m_ReleasedAtlas; // 0x18
	private static HashSet<int> m_IngameWhitelist; // 0x0
	private bool m_IsValid; // 0x20
	private int m_PendingCount; // 0x24
	private static CustomUIAtlasReleaser m_instance; // 0x8
	private static readonly int k_MainTexID; // 0x10
	private static readonly int k_AlphaTexID; // 0x14
	private Dictionary<UIAtlas, int> m_FrameLookUpTable; // 0x28
	private Dictionary<UIAtlas, int> m_RefLookUpTable; // 0x30
	private HashSet<UIAtlas> m_ReleasePending; // 0x38
	private Queue<UIAtlas> m_ReleasePendingQueue; // 0x40
	private List<UIAtlas> m_RemovingKeys; // 0x48
	private int m_ContinuousFrameNum; // 0x50
	private int m_ContinuousAtlasNum; // 0x54
	private WaitForEndOfFrame m_WaitForEndOfFrame; // 0x58

	// Properties
	public static CustomUIAtlasReleaser instance { get; }

	// Methods

	// RVA: 0x13B4C14 Offset: 0x13B4C14 VA: 0x13B4C14
	public static CustomUIAtlasReleaser get_instance() { }

	// RVA: 0x13B4EC4 Offset: 0x13B4EC4 VA: 0x13B4EC4
	public void InitWithConfig(string configContent) { }

	// RVA: 0x13B523C Offset: 0x13B523C VA: 0x13B523C
	public void InitializeAtlas(UIAtlas atlas) { }

	// RVA: 0x13B53B4 Offset: 0x13B53B4 VA: 0x13B53B4
	public void Add(UIAtlas atlas) { }

	// RVA: 0x13B55CC Offset: 0x13B55CC VA: 0x13B55CC
	public void Remove(UIAtlas atlas) { }

	// RVA: 0x13B5794 Offset: 0x13B5794 VA: 0x13B5794
	public void SetValid(bool isValid, bool releaseNeverVisible = false, bool releaseOnce = false) { }

	[IteratorStateMachine]
	// RVA: 0x13B6484 Offset: 0x13B6484 VA: 0x13B6484
	public IEnumerator IEProcess() { }

	// RVA: 0x13B6528 Offset: 0x13B6528 VA: 0x13B6528
	private void IncreaseRefCount(UIAtlas atlas, int deltaCount) { }

	// RVA: 0x13B6798 Offset: 0x13B6798 VA: 0x13B6798
	private void DecreaseRefCount(UIAtlas atlas, int deltaCount) { }

	// RVA: 0x13B606C Offset: 0x13B606C VA: 0x13B606C
	private void Release(UIAtlas atlas) { }

	// RVA: 0x13B4CF4 Offset: 0x13B4CF4 VA: 0x13B4CF4
	public void .ctor() { }

	// RVA: 0x13B698C Offset: 0x13B698C VA: 0x13B698C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IEProcess>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 41487
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CustomUIAtlasReleaser <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x13B64FC Offset: 0x13B64FC VA: 0x13B64FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x13B6A2C Offset: 0x13B6A2C VA: 0x13B6A2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x13B6A30 Offset: 0x13B6A30 VA: 0x13B6A30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x13B6EB4 Offset: 0x13B6EB4 VA: 0x13B6EB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x13B6EBC Offset: 0x13B6EBC VA: 0x13B6EBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x13B6EFC Offset: 0x13B6EFC VA: 0x13B6EFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
