// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AroundGameQuickChatDataManager : SingletonModule<AroundGameQuickChatDataManager> // TypeDefIndex: 14514
{

	// Fields
	private Dictionary<uint, AroundGameQuickChatData> m_Data; // 0x18
	private Dictionary<uint, List<AroundGameQuickChatData>> m_ClassifiedData; // 0x20

	// Methods

	// RVA: 0x1645294 Offset: 0x1645294 VA: 0x1645294 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x1645988 Offset: 0x1645988 VA: 0x1645988 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x1645A34 Offset: 0x1645A34 VA: 0x1645A34
	public AroundGameQuickChatData GetQucickChatDataById(uint id) { }

	// RVA: 0x1645AF0 Offset: 0x1645AF0 VA: 0x1645AF0
	public List<AroundGameQuickChatData> GetDataByCategory(EFastChatCategory category) { }

	// RVA: 0x16453B0 Offset: 0x16453B0 VA: 0x16453B0
	private void ProcessData() { }

	// RVA: 0x1645C2C Offset: 0x1645C2C VA: 0x1645C2C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14513
{

	// Fields
	public static readonly AroundGameQuickChatDataManager.<>c <>9; // 0x0
	public static Comparison<AroundGameQuickChatData> <>9__6_0; // 0x8

	// Methods

	// RVA: 0x1645D28 Offset: 0x1645D28 VA: 0x1645D28
	private static void .cctor() { }

	// RVA: 0x1645D8C Offset: 0x1645D8C VA: 0x1645D8C
	public void .ctor() { }

	// RVA: 0x1645D94 Offset: 0x1645D94 VA: 0x1645D94
	internal int <ProcessData>b__6_0(AroundGameQuickChatData x, AroundGameQuickChatData y) { }
}
