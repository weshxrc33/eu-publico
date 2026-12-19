// Dll : Assembly-CSharp.dll
// Namespace: 
internal struct FCoroutine : IEquatable<FCoroutine> // TypeDefIndex: 892
{

	// Fields
	public IEnumerator Enu; // 0x0
	public FCoroutine.EStatus Status; // 0x8

	// Methods

	// RVA: 0x1580B34 Offset: 0x1580B34 VA: 0x1580B34 Slot: 4
	public bool Equals(FCoroutine other) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStatus // TypeDefIndex: 891
{

	// Fields
	public int value__; // 0x0
	public const FCoroutine.EStatus ES_Invalid = -1;
	public const FCoroutine.EStatus ES_WaitForStart = 0;
	public const FCoroutine.EStatus ES_Running = 1;
	public const FCoroutine.EStatus ES_WaitForStop = 2;
	public const FCoroutine.EStatus ES_Stopped = 3;
	public const FCoroutine.EStatus ES_Count = 4;
}
