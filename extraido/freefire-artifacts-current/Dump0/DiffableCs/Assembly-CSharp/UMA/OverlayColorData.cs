// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class OverlayColorData : IEquatable<OverlayColorData> // TypeDefIndex: 1089
{

	// Fields
	public const string UNSHARED = "-";
	public string name; // 0x10
	public Color[] channelMask; // 0x18
	public Color[] channelAdditiveMask; // 0x20

	// Properties
	public Color color { get; set; }
	public bool IsASharedColor { get; }

	// Methods

	// RVA: 0x18B4A54 Offset: 0x18B4A54 VA: 0x18B4A54
	public Color get_color() { }

	// RVA: 0x18B84F8 Offset: 0x18B84F8 VA: 0x18B84F8
	public void set_color(Color value) { }

	// RVA: 0x18B8528 Offset: 0x18B8528 VA: 0x18B8528
	public void .ctor() { }

	// RVA: 0x18B85B4 Offset: 0x18B85B4 VA: 0x18B85B4
	public void .ctor(int channels) { }

	// RVA: 0x18B8650 Offset: 0x18B8650 VA: 0x18B8650
	public void Reset(int channels) { }

	// RVA: 0x18B8774 Offset: 0x18B8774 VA: 0x18B8774
	public OverlayColorData Duplicate() { }

	// RVA: 0x18B8A48 Offset: 0x18B8A48 VA: 0x18B8A48
	public bool get_IsASharedColor() { }

	// RVA: 0x18B8AC4 Offset: 0x18B8AC4 VA: 0x18B8AC4
	public bool HasName() { }

	// RVA: 0x18B8AE4 Offset: 0x18B8AE4 VA: 0x18B8AE4
	public static bool SameColor(Color color1, Color color2) { }

	// RVA: 0x18B8C68 Offset: 0x18B8C68 VA: 0x18B8C68
	public static bool DifferentColor(Color color1, Color color2) { }

	// RVA: 0x18B8DEC Offset: 0x18B8DEC VA: 0x18B8DEC
	public static bool op_Implicit(OverlayColorData obj) { }

	// RVA: 0x18B8DF8 Offset: 0x18B8DF8 VA: 0x18B8DF8 Slot: 4
	public bool Equals(OverlayColorData other) { }

	// RVA: 0x18B8F38 Offset: 0x18B8F38 VA: 0x18B8F38 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x18B8DFC Offset: 0x18B8DFC VA: 0x18B8DFC
	public static bool op_Equality(OverlayColorData cd1, OverlayColorData cd2) { }

	// RVA: 0x18B4758 Offset: 0x18B4758 VA: 0x18B4758
	public static bool op_Inequality(OverlayColorData cd1, OverlayColorData cd2) { }

	// RVA: 0x18B8FD4 Offset: 0x18B8FD4 VA: 0x18B8FD4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x18B8FDC Offset: 0x18B8FDC VA: 0x18B8FDC
	public int GetChannels() { }

	// RVA: 0x18B8FF4 Offset: 0x18B8FF4 VA: 0x18B8FF4
	public void EnsureChannels(int channels) { }

	// RVA: 0x18B9288 Offset: 0x18B9288 VA: 0x18B9288
	public void AssignTo(OverlayColorData dest) { }

	// RVA: 0x18B94E4 Offset: 0x18B94E4 VA: 0x18B94E4
	public void AssignFrom(OverlayColorData src) { }
}
