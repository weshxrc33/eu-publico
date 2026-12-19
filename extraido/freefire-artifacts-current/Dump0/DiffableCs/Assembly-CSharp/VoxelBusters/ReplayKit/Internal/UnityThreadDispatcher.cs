// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Internal
public class UnityThreadDispatcher : SingletonPattern<UnityThreadDispatcher> // TypeDefIndex: 1035
{

	// Fields
	private Queue<Action> m_queue; // 0x38

	// Methods

	[RuntimeInitializeOnLoadMethod]
	// RVA: 0x17C9B6C Offset: 0x17C9B6C VA: 0x17C9B6C
	private static void OnBeforeSceneLoad() { }

	// RVA: 0x17C9BF8 Offset: 0x17C9BF8 VA: 0x17C9BF8
	private void Update() { }

	// RVA: 0x17C8080 Offset: 0x17C8080 VA: 0x17C8080
	public static void Enqueue(Action action) { }

	// RVA: 0x17C9C88 Offset: 0x17C9C88 VA: 0x17C9C88
	public void .ctor() { }
}
