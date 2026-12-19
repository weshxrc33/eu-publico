// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[NativeHeader("Runtime/Math/Rect.h")]
[NativeClass("Rectf", "template<typename T> class RectT; typedef RectT<float> Rectf;")]
public struct Rect : IEquatable<Rect>, IFormattable // TypeDefIndex: 42250
{

	// Fields
	[NativeName("x")]
	private float m_XMin; // 0x0
	[NativeName("y")]
	private float m_YMin; // 0x4
	[NativeName("width")]
	private float m_Width; // 0x8
	[NativeName("height")]
	private float m_Height; // 0xC

	// Properties
	public static Rect zero { get; }
	public float x { get; set; }
	public float y { get; set; }
	public Vector2 position { get; set; }
	public Vector2 center { get; set; }
	public Vector2 min { get; }
	public Vector2 max { get; }
	public float width { get; set; }
	public float height { get; set; }
	public Vector2 size { get; set; }
	public float xMin { get; set; }
	public float yMin { get; set; }
	public float xMax { get; set; }
	public float yMax { get; set; }

	// Methods

	// RVA: 0x8D4DC48 Offset: 0x8D4DC48 VA: 0x8D4DC48
	public void .ctor(float x, float y, float width, float height) { }

	// RVA: 0x8D4DC60 Offset: 0x8D4DC60 VA: 0x8D4DC60
	public void .ctor(Vector2 position, Vector2 size) { }

	// RVA: 0x8D4DC78 Offset: 0x8D4DC78 VA: 0x8D4DC78
	public void .ctor(Rect source) { }

	// RVA: 0x8D4DC90 Offset: 0x8D4DC90 VA: 0x8D4DC90
	public static Rect get_zero() { }

	// RVA: 0x8D4DCA4 Offset: 0x8D4DCA4 VA: 0x8D4DCA4
	public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax) { }

	// RVA: 0x8D4DCB0 Offset: 0x8D4DCB0 VA: 0x8D4DCB0
	public void Set(float x, float y, float width, float height) { }

	// RVA: 0x8D4DCC8 Offset: 0x8D4DCC8 VA: 0x8D4DCC8
	public float get_x() { }

	// RVA: 0x8D4DCD8 Offset: 0x8D4DCD8 VA: 0x8D4DCD8
	public void set_x(float value) { }

	// RVA: 0x8D4DCE8 Offset: 0x8D4DCE8 VA: 0x8D4DCE8
	public float get_y() { }

	// RVA: 0x8D4DCF8 Offset: 0x8D4DCF8 VA: 0x8D4DCF8
	public void set_y(float value) { }

	// RVA: 0x8D4DD08 Offset: 0x8D4DD08 VA: 0x8D4DD08
	public Vector2 get_position() { }

	// RVA: 0x8D4DD18 Offset: 0x8D4DD18 VA: 0x8D4DD18
	public void set_position(Vector2 value) { }

	// RVA: 0x8D4DD28 Offset: 0x8D4DD28 VA: 0x8D4DD28
	public Vector2 get_center() { }

	// RVA: 0x8D4DD58 Offset: 0x8D4DD58 VA: 0x8D4DD58
	public void set_center(Vector2 value) { }

	// RVA: 0x8D4DD90 Offset: 0x8D4DD90 VA: 0x8D4DD90
	public Vector2 get_min() { }

	// RVA: 0x8D4DDA0 Offset: 0x8D4DDA0 VA: 0x8D4DDA0
	public Vector2 get_max() { }

	// RVA: 0x8D4DDC0 Offset: 0x8D4DDC0 VA: 0x8D4DDC0
	public float get_width() { }

	// RVA: 0x8D4DDD0 Offset: 0x8D4DDD0 VA: 0x8D4DDD0
	public void set_width(float value) { }

	// RVA: 0x8D4DDE0 Offset: 0x8D4DDE0 VA: 0x8D4DDE0
	public float get_height() { }

	// RVA: 0x8D4DDF0 Offset: 0x8D4DDF0 VA: 0x8D4DDF0
	public void set_height(float value) { }

	// RVA: 0x8D4DE00 Offset: 0x8D4DE00 VA: 0x8D4DE00
	public Vector2 get_size() { }

	// RVA: 0x8D4DE10 Offset: 0x8D4DE10 VA: 0x8D4DE10
	public void set_size(Vector2 value) { }

	// RVA: 0x8D4DE20 Offset: 0x8D4DE20 VA: 0x8D4DE20
	public float get_xMin() { }

	// RVA: 0x8D4DE30 Offset: 0x8D4DE30 VA: 0x8D4DE30
	public void set_xMin(float value) { }

	// RVA: 0x8D4DE68 Offset: 0x8D4DE68 VA: 0x8D4DE68
	public float get_yMin() { }

	// RVA: 0x8D4DE78 Offset: 0x8D4DE78 VA: 0x8D4DE78
	public void set_yMin(float value) { }

	// RVA: 0x8D4DEB0 Offset: 0x8D4DEB0 VA: 0x8D4DEB0
	public float get_xMax() { }

	// RVA: 0x8D4DED0 Offset: 0x8D4DED0 VA: 0x8D4DED0
	public void set_xMax(float value) { }

	// RVA: 0x8D4DEF0 Offset: 0x8D4DEF0 VA: 0x8D4DEF0
	public float get_yMax() { }

	// RVA: 0x8D4DF10 Offset: 0x8D4DF10 VA: 0x8D4DF10
	public void set_yMax(float value) { }

	// RVA: 0x8D4DF30 Offset: 0x8D4DF30 VA: 0x8D4DF30
	public bool Contains(Vector2 point) { }

	// RVA: 0x8D4DFB8 Offset: 0x8D4DFB8 VA: 0x8D4DFB8
	public bool Contains(Vector3 point) { }

	// RVA: 0x8D4E040 Offset: 0x8D4E040 VA: 0x8D4E040
	public bool Overlaps(Rect other) { }

	// RVA: 0x8D4E0D8 Offset: 0x8D4E0D8 VA: 0x8D4E0D8
	public static bool op_Inequality(Rect lhs, Rect rhs) { }

	// RVA: 0x8D4E0FC Offset: 0x8D4E0FC VA: 0x8D4E0FC
	public static bool op_Equality(Rect lhs, Rect rhs) { }

	// RVA: 0x8D4E120 Offset: 0x8D4E120 VA: 0x8D4E120 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D4E248 Offset: 0x8D4E248 VA: 0x8D4E248 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D4E360 Offset: 0x8D4E360 VA: 0x8D4E360 Slot: 4
	public bool Equals(Rect other) { }

	// RVA: 0x8D4E4B0 Offset: 0x8D4E4B0 VA: 0x8D4E4B0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D4E4BC Offset: 0x8D4E4BC VA: 0x8D4E4BC Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }
}
