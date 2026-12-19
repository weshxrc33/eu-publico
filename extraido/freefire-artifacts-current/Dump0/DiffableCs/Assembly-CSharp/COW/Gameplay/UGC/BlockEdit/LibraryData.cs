// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class LibraryData // TypeDefIndex: 33693
{

	// Fields
	[CompilerGenerated]
	private string <BlockCategory>k__BackingField; // 0x10
	[CompilerGenerated]
	private string <BlockSubType>k__BackingField; // 0x18
	public readonly List<BlockData> BlockDataList; // 0x20

	// Properties
	public string BlockCategory { get; set; }
	public string BlockSubType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x5A29058 Offset: 0x5A29058 VA: 0x5A29058
	public string get_BlockCategory() { }

	[CompilerGenerated]
	// RVA: 0x5A29060 Offset: 0x5A29060 VA: 0x5A29060
	private void set_BlockCategory(string value) { }

	[CompilerGenerated]
	// RVA: 0x5A29068 Offset: 0x5A29068 VA: 0x5A29068
	public string get_BlockSubType() { }

	[CompilerGenerated]
	// RVA: 0x5A29070 Offset: 0x5A29070 VA: 0x5A29070
	private void set_BlockSubType(string value) { }

	// RVA: 0x5A29078 Offset: 0x5A29078 VA: 0x5A29078
	public void .ctor(string blockCategory, string blockSubType) { }

	// RVA: 0x5A29134 Offset: 0x5A29134 VA: 0x5A29134
	public void AddItem(BlockData blockData) { }

	// RVA: 0x5A29244 Offset: 0x5A29244 VA: 0x5A29244
	public void Sort() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33692
{

	// Fields
	public static readonly LibraryData.<>c <>9; // 0x0
	public static Comparison<BlockData> <>9__11_0; // 0x8

	// Methods

	// RVA: 0x5A2939C Offset: 0x5A2939C VA: 0x5A2939C
	private static void .cctor() { }

	// RVA: 0x5A29400 Offset: 0x5A29400 VA: 0x5A29400
	public void .ctor() { }

	// RVA: 0x5A29408 Offset: 0x5A29408 VA: 0x5A29408
	internal int <Sort>b__11_0(BlockData a, BlockData b) { }
}
