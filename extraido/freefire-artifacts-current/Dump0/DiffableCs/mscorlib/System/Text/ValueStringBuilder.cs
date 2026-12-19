// Dll : mscorlib.dll
// Namespace: System.Text
[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
internal struct ValueStringBuilder // TypeDefIndex: 40440
{

	// Fields
	private char[] _arrayToReturnToPool; // 0x0
	private Span<char> _chars; // 0x8
	private int _pos; // 0x18

	// Properties
	public int Length { get; }
	public char Item { get; }

	// Methods

	// RVA: 0x89C214C Offset: 0x89C214C VA: 0x89C214C
	public void .ctor(Span<char> initialBuffer) { }

	// RVA: 0x89C215C Offset: 0x89C215C VA: 0x89C215C
	public int get_Length() { }

	// RVA: 0x89C2164 Offset: 0x89C2164 VA: 0x89C2164
	public ref char get_Item(int index) { }

	// RVA: 0x89C2188 Offset: 0x89C2188 VA: 0x89C2188 Slot: 3
	public override string ToString() { }

	// RVA: 0x89C2338 Offset: 0x89C2338 VA: 0x89C2338
	public bool TryCopyTo(Span<char> destination, out int charsWritten) { }

	// RVA: 0x89C256C Offset: 0x89C256C VA: 0x89C256C
	public void Append(char c) { }

	// RVA: 0x89C2690 Offset: 0x89C2690 VA: 0x89C2690
	public void Append(string s) { }

	// RVA: 0x89C2748 Offset: 0x89C2748 VA: 0x89C2748
	private void AppendSlow(string s) { }

	// RVA: 0x89C2A80 Offset: 0x89C2A80 VA: 0x89C2A80
	public void Append(char c, int count) { }

	// RVA: 0x89C2C38 Offset: 0x89C2C38 VA: 0x89C2C38
	public void Append(char* value, int length) { }

	// RVA: 0x89C2D74 Offset: 0x89C2D74 VA: 0x89C2D74
	public Span<char> AppendSpan(int length) { }

	// RVA: 0x89C25FC Offset: 0x89C25FC VA: 0x89C25FC
	private void GrowAndAppend(char c) { }

	// RVA: 0x89C28BC Offset: 0x89C28BC VA: 0x89C28BC
	private void Grow(int requiredAdditionalCapacity) { }

	// RVA: 0x89C2E98 Offset: 0x89C2E98 VA: 0x89C2E98
	public void Dispose() { }
}
