// Dll : Assembly-CSharp.dll
// Namespace: 
public class SetMatWorldPos : MonoBehaviour // TypeDefIndex: 249
{

	// Fields
	private static readonly int worldPosId; // 0x0
	private SetMatWorldPos.ReusableDoSet _doSet; // 0x20
	private Coroutine _doSetCoroutine; // 0x28
	public Material Mat; // 0x30
	protected Transform CachedTrans; // 0x38

	// Methods

	// RVA: 0x1566878 Offset: 0x1566878 VA: 0x1566878
	private void Awake() { }

	// RVA: 0x1566ADC Offset: 0x1566ADC VA: 0x1566ADC
	private void OnEnable() { }

	// RVA: 0x1566B24 Offset: 0x1566B24 VA: 0x1566B24
	private void OnDisable() { }

	// RVA: 0x15668FC Offset: 0x15668FC VA: 0x15668FC
	private void InitRefs() { }

	// RVA: 0x1566B6C Offset: 0x1566B6C VA: 0x1566B6C
	private void ApplyWorldPos() { }

	// RVA: 0x1566C98 Offset: 0x1566C98 VA: 0x1566C98
	public void .ctor() { }

	// RVA: 0x1566CA0 Offset: 0x1566CA0 VA: 0x1566CA0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ReusableDoSet : IEnumerator // TypeDefIndex: 248
{

	// Fields
	private readonly SetMatWorldPos _owner; // 0x10
	private int _state; // 0x18

	// Properties
	public object Current { get; }

	// Methods

	// RVA: 0x1566AA8 Offset: 0x1566AA8 VA: 0x1566AA8
	public void .ctor(SetMatWorldPos owner) { }

	// RVA: 0x1566D14 Offset: 0x1566D14 VA: 0x1566D14 Slot: 5
	public object get_Current() { }

	// RVA: 0x1566D1C Offset: 0x1566D1C VA: 0x1566D1C Slot: 4
	public bool MoveNext() { }

	// RVA: 0x1566B1C Offset: 0x1566B1C VA: 0x1566B1C Slot: 6
	public void Reset() { }
}
