// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCGameObjectManager // TypeDefIndex: 38375
{

	// Fields
	public static readonly UGCGameObjectManager Empty; // 0x0
	private UGCRuntime m_Runtime; // 0x10
	private UGCTransformModule m_TransformModule; // 0x18
	private bool m_TransformModuleBound; // 0x20
	private Dictionary<string, GameObject> m_AllGameObject; // 0x28
	private Dictionary<string, Action<GameObject>> m_OnGameObjectAddEvent; // 0x30
	private Dictionary<string, Action<GameObject>> m_OnGameObjectRemoveEvent; // 0x38
	[TupleElementNames]
	private readonly Dictionary<Renderer, List<ValueTuple<Material, string, float>>> m_OriginalMaterialProperties; // 0x40

	// Properties
	private UGCTransformModule TransformModule { get; }

	// Methods

	// RVA: 0x6F93410 Offset: 0x6F93410 VA: 0x6F93410
	private UGCTransformModule get_TransformModule() { }

	// RVA: 0x6F93758 Offset: 0x6F93758 VA: 0x6F93758
	public UGCGameObjectManager Create(UGCRuntime runtime) { }

	// RVA: 0x6F937E4 Offset: 0x6F937E4 VA: 0x6F937E4
	public void Destroy() { }

	[IteratorStateMachine]
	// RVA: 0x6F93C94 Offset: 0x6F93C94 VA: 0x6F93C94
	public IEnumerable<GameObject> IterateAllGameObjects() { }

	// RVA: 0x6F93D84 Offset: 0x6F93D84 VA: 0x6F93D84
	public GameObject TryGetEntityGameObject(string entityID) { }

	// RVA: 0x6F93F20 Offset: 0x6F93F20 VA: 0x6F93F20
	public IUGCPlayer TryGetPlayerByEntityID(string entityID) { }

	// RVA: 0x6F94094 Offset: 0x6F94094 VA: 0x6F94094
	public void RegisterEntityGameObject(string entityID, GameObject obj) { }

	// RVA: 0x6F941E4 Offset: 0x6F941E4 VA: 0x6F941E4
	public GameObject UnRegisterEntityGameObject(string entityID) { }

	// RVA: 0x6F944D4 Offset: 0x6F944D4 VA: 0x6F944D4
	public void RecordMaterialProperty(Renderer renderer, Material material, string propertyName) { }

	[IDTag(0)]
	// RVA: 0x6F93A44 Offset: 0x6F93A44 VA: 0x6F93A44
	public void RestoreMaterialProperties(Renderer renderer) { }

	[IDTag(1)]
	// RVA: 0x6F94380 Offset: 0x6F94380 VA: 0x6F94380
	public void RestoreMaterialProperties(GameObject gameObject) { }

	// RVA: 0x6F9484C Offset: 0x6F9484C VA: 0x6F9484C
	public void RegisterGameObjectAddEvent(string entityID, Action<GameObject> handler) { }

	// RVA: 0x6F949B4 Offset: 0x6F949B4 VA: 0x6F949B4
	public void UnRegisterGameObjectAddEvent(string entityID, Action<GameObject> handler) { }

	// RVA: 0x6F94B08 Offset: 0x6F94B08 VA: 0x6F94B08
	public void RegisterGameObjectRemoveEvent(string entityID, Action<GameObject> handler) { }

	// RVA: 0x6F94C70 Offset: 0x6F94C70 VA: 0x6F94C70
	public void UnRegisterGameObjectRemoveEvent(string entityID, Action<GameObject> handler) { }

	// RVA: 0x6F9369C Offset: 0x6F9369C VA: 0x6F9369C
	private void AddTransformNode(string entityID, GameObject obj) { }

	// RVA: 0x6F94DC4 Offset: 0x6F94DC4 VA: 0x6F94DC4
	public void .ctor() { }

	// RVA: 0x6F94F1C Offset: 0x6F94F1C VA: 0x6F94F1C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 38373
{

	// Fields
	public Material material; // 0x10
	public string propertyName; // 0x18

	// Methods

	// RVA: 0x6F94804 Offset: 0x6F94804 VA: 0x6F94804
	public void .ctor() { }

	// RVA: 0x6F94F7C Offset: 0x6F94F7C VA: 0x6F94F7C
	internal bool <RecordMaterialProperty>b__0(ValueTuple<Material, string, float> item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <IterateAllGameObjects>d__12 : IEnumerable<GameObject>, IEnumerable, IEnumerator<GameObject>, IEnumerator, IDisposable // TypeDefIndex: 38374
{

	// Fields
	private int <>1__state; // 0x10
	private GameObject <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20
	public UGCGameObjectManager <>4__this; // 0x28
	private Dictionary.Enumerator<string, GameObject> <>7__wrap1; // 0x30

	// Properties
	private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x6F93D4C Offset: 0x6F93D4C VA: 0x6F93D4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x6F95048 Offset: 0x6F95048 VA: 0x6F95048 Slot: 7
	private void System.IDisposable.Dispose() { }

	// RVA: 0x6F950C0 Offset: 0x6F950C0 VA: 0x6F950C0 Slot: 8
	private bool MoveNext() { }

	// RVA: 0x6F952B8 Offset: 0x6F952B8 VA: 0x6F952B8
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x6F95348 Offset: 0x6F95348 VA: 0x6F95348 Slot: 6
	private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6F95350 Offset: 0x6F95350 VA: 0x6F95350 Slot: 10
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x6F95390 Offset: 0x6F95390 VA: 0x6F95390 Slot: 9
	private object System.Collections.IEnumerator.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x6F95398 Offset: 0x6F95398 VA: 0x6F95398 Slot: 4
	private IEnumerator<GameObject> System.Collections.Generic.IEnumerable<UnityEngine.GameObject>.GetEnumerator() { }

	[DebuggerHidden]
	// RVA: 0x6F9544C Offset: 0x6F9544C VA: 0x6F9544C Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}
