// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public struct Ray : IFormattable // TypeDefIndex: 42249
{

	// Fields
	private Vector3 m_Origin; // 0x0
	private Vector3 m_Direction; // 0xC

	// Properties
	public Vector3 origin { get; set; }
	public Vector3 direction { get; set; }

	// Methods

	// RVA: 0x8D4D3F4 Offset: 0x8D4D3F4 VA: 0x8D4D3F4
	public void .ctor(Vector3 origin, Vector3 direction) { }

	// RVA: 0x8D4D604 Offset: 0x8D4D604 VA: 0x8D4D604
	public Vector3 get_origin() { }

	// RVA: 0x8D4D61C Offset: 0x8D4D61C VA: 0x8D4D61C
	public void set_origin(Vector3 value) { }

	// RVA: 0x8D4D634 Offset: 0x8D4D634 VA: 0x8D4D634
	public Vector3 get_direction() { }

	// RVA: 0x8D4D64C Offset: 0x8D4D64C VA: 0x8D4D64C
	public void set_direction(Vector3 value) { }

	// RVA: 0x8D4D84C Offset: 0x8D4D84C VA: 0x8D4D84C
	public Vector3 GetPoint(float distance) { }

	// RVA: 0x8D4D89C Offset: 0x8D4D89C VA: 0x8D4D89C Slot: 3
	public override string ToString() { }

	// RVA: 0x8D4DA80 Offset: 0x8D4DA80 VA: 0x8D4DA80 Slot: 4
	public string ToString(string format, IFormatProvider formatProvider) { }
}
