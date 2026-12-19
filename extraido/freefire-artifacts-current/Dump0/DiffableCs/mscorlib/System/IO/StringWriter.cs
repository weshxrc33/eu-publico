// Dll : mscorlib.dll
// Namespace: System.IO
[ComVisible(true)]
[Serializable]
public class StringWriter : TextWriter // TypeDefIndex: 41178
{

	// Fields
	private StringBuilder _sb; // 0x30
	private bool _isOpen; // 0x38

	// Methods

	// RVA: 0x8AB661C Offset: 0x8AB661C VA: 0x8AB661C
	public void .ctor() { }

	// RVA: 0x8AB67D0 Offset: 0x8AB67D0 VA: 0x8AB67D0
	public void .ctor(StringBuilder sb) { }

	// RVA: 0x8AB66B4 Offset: 0x8AB66B4 VA: 0x8AB66B4
	public void .ctor(StringBuilder sb, IFormatProvider formatProvider) { }

	// RVA: 0x8AB6844 Offset: 0x8AB6844 VA: 0x8AB6844 Slot: 8
	public override void Close() { }

	// RVA: 0x8AB6878 Offset: 0x8AB6878 VA: 0x8AB6878 Slot: 9
	protected override void Dispose(bool disposing) { }

	// RVA: 0x8AB6884 Offset: 0x8AB6884 VA: 0x8AB6884 Slot: 12
	public override void Write(char value) { }

	// RVA: 0x8AB6908 Offset: 0x8AB6908 VA: 0x8AB6908 Slot: 14
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x8AB6AF8 Offset: 0x8AB6AF8 VA: 0x8AB6AF8 Slot: 15
	public override void Write(string value) { }

	// RVA: 0x8AB6B8C Offset: 0x8AB6B8C VA: 0x8AB6B8C Slot: 3
	public override string ToString() { }
}
