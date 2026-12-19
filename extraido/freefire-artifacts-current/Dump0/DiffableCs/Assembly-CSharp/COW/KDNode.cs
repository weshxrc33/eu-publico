// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KDNode // TypeDefIndex: 14262
{

	// Fields
	public float partitionCoordinate; // 0x10
	public int partitionAxis; // 0x14
	public KDNode negativeChild; // 0x18
	public KDNode positiveChild; // 0x20
	public int start; // 0x28
	public int end; // 0x2C
	public KDBounds bounds; // 0x30

	// Properties
	public int Count { get; }
	public bool Leaf { get; }

	// Methods

	// RVA: 0x77DD580 Offset: 0x77DD580 VA: 0x77DD580
	public int get_Count() { }

	// RVA: 0x77DD5DC Offset: 0x77DD5DC VA: 0x77DD5DC
	public bool get_Leaf() { }

	// RVA: 0x77DD63C Offset: 0x77DD63C VA: 0x77DD63C
	public void .ctor() { }
}
