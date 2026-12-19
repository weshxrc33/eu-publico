// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class BaseHeap // TypeDefIndex: 14256
{

	// Fields
	protected int nodesCount; // 0x10
	protected int maxSize; // 0x14
	protected float[] heap; // 0x18
	protected float tempHeap; // 0x20

	// Properties
	public int Count { get; }
	public float HeadValue { get; }

	// Methods

	// RVA: 0x77DB908 Offset: 0x77DB908 VA: 0x77DB908
	protected void .ctor(int initialSize) { }

	// RVA: 0x77DB980 Offset: 0x77DB980 VA: 0x77DB980
	public int get_Count() { }

	// RVA: 0x77DB9D8 Offset: 0x77DB9D8 VA: 0x77DB9D8
	public float get_HeadValue() { }

	// RVA: 0x77DBA48 Offset: 0x77DBA48 VA: 0x77DBA48
	public void Clear() { }

	// RVA: 0x77DBAA0 Offset: 0x77DBAA0 VA: 0x77DBAA0
	protected int Parent(int index) { }

	// RVA: 0x77DBB00 Offset: 0x77DBB00 VA: 0x77DBB00
	protected int Left(int index) { }

	// RVA: 0x77DBB60 Offset: 0x77DBB60 VA: 0x77DBB60
	protected int Right(int index) { }

	// RVA: 0x77DBBC4 Offset: 0x77DBBC4 VA: 0x77DBBC4
	protected void BubbleDownMax(int index) { }

	// RVA: 0x77DBF34 Offset: 0x77DBF34 VA: 0x77DBF34
	protected void BubbleUpMax(int index) { }

	// RVA: 0x77DC094 Offset: 0x77DC094 VA: 0x77DC094
	protected void BubbleDownMin(int index) { }

	// RVA: 0x77DC404 Offset: 0x77DC404 VA: 0x77DC404
	protected void BubbleUpMin(int index) { }

	// RVA: 0x77DC564 Offset: 0x77DC564 VA: 0x77DC564 Slot: 4
	protected virtual void Swap(int A, int B) { }

	// RVA: 0x77DC614 Offset: 0x77DC614 VA: 0x77DC614 Slot: 5
	protected virtual void UpsizeHeap() { }

	// RVA: 0x77DC6AC Offset: 0x77DC6AC VA: 0x77DC6AC Slot: 6
	public virtual void PushValue(float h) { }

	// RVA: 0x77DC738 Offset: 0x77DC738 VA: 0x77DC738 Slot: 7
	public virtual float PopValue() { }
}
