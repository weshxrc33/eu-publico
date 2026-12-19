// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class GameObjectRecycleBin // TypeDefIndex: 38770
{

	// Fields
	private Transform m_BinRoot; // 0x10
	private Dictionary<int, GameObjectRecycleInfo> m_Caches; // 0x18
	private ObjectPool<GameObjectRecycleInfo> m_InfoPool; // 0x20
	public Action<GameObject> onRestore; // 0x28
	public Action<GameObject> onRecycle; // 0x30

	// Methods

	// RVA: 0x7148668 Offset: 0x7148668 VA: 0x7148668
	public void .ctor(Transform binRoot) { }

	// RVA: 0x7148764 Offset: 0x7148764 VA: 0x7148764
	public void SetRecycleBinRoot(Transform binRoot) { }

	// RVA: 0x71489DC Offset: 0x71489DC VA: 0x71489DC
	public void Restore(GameObject item) { }

	// RVA: 0x7148C3C Offset: 0x7148C3C VA: 0x7148C3C
	public void Recycle(GameObject item) { }

	// RVA: 0x7148F68 Offset: 0x7148F68 VA: 0x7148F68
	public void Clear(GameObject item) { }

	// RVA: 0x7148838 Offset: 0x7148838 VA: 0x7148838
	public void ClearAll() { }
}
