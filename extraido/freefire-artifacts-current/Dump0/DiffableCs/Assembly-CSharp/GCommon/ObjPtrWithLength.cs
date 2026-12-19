// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ObjPtrWithLength : ObjPtr // TypeDefIndex: 39017
{

	// Fields
	protected int m_Capacity; // 0x28
	protected bool m_LengthIsLong; // 0x2C
	protected byte m_LengthOffset; // 0x2D

	// Properties
	public int Length { get; set; }
	public int ElementOffset { get; }
	public byte* ElementPtr { get; }

	// Methods

	// RVA: 0x71B1280 Offset: 0x71B1280 VA: 0x71B1280
	public void .ctor(object obj) { }

	// RVA: 0x71B1334 Offset: 0x71B1334 VA: 0x71B1334
	protected void Init(int cap, bool lenIsLong, byte lenOffset) { }

	// RVA: 0x71B1344 Offset: 0x71B1344 VA: 0x71B1344
	public int get_Length() { }

	// RVA: 0x71B1368 Offset: 0x71B1368 VA: 0x71B1368
	public void set_Length(int value) { }

	// RVA: 0x71B1490 Offset: 0x71B1490 VA: 0x71B1490
	public int get_ElementOffset() { }

	// RVA: 0x71AE83C Offset: 0x71AE83C VA: 0x71AE83C
	public byte* get_ElementPtr() { }

	// RVA: 0x71B13C0 Offset: 0x71B13C0 VA: 0x71B13C0
	protected void ThrowIfOutofBounds(int offset, bool forLength) { }
}
