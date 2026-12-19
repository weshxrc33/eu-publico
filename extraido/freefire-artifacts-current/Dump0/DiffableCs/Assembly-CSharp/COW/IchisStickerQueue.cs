// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class IchisStickerQueue // TypeDefIndex: 17094
{

	// Fields
	public const int Capacity = 3;
	private readonly List<IchisStickerData> m_Pending; // 0x10

	// Properties
	public int Count { get; }

	// Methods

	// RVA: 0x209B218 Offset: 0x209B218 VA: 0x209B218
	public int get_Count() { }

	// RVA: 0x209AD88 Offset: 0x209AD88 VA: 0x209AD88
	public bool Enqueue(IchisStickerData data) { }

	// RVA: 0x209B324 Offset: 0x209B324 VA: 0x209B324
	public IchisStickerData Dequeue() { }

	// RVA: 0x209B414 Offset: 0x209B414 VA: 0x209B414
	public void Clear() { }

	// RVA: 0x209B738 Offset: 0x209B738 VA: 0x209B738
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17093
{

	// Fields
	public static readonly IchisStickerQueue.<>c <>9; // 0x0
	public static Predicate<IchisStickerData> <>9__4_1; // 0x8
	public static Predicate<IchisStickerData> <>9__4_0; // 0x10

	// Methods

	// RVA: 0x209B8A0 Offset: 0x209B8A0 VA: 0x209B8A0
	private static void .cctor() { }

	// RVA: 0x209B904 Offset: 0x209B904 VA: 0x209B904
	public void .ctor() { }

	// RVA: 0x209B90C Offset: 0x209B90C VA: 0x209B90C
	internal bool <Enqueue>b__4_1(IchisStickerData item) { }

	// RVA: 0x209B92C Offset: 0x209B92C VA: 0x209B92C
	internal bool <Enqueue>b__4_0(IchisStickerData item) { }
}
