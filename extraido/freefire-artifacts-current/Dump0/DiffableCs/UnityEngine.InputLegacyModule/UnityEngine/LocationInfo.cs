// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine
public struct LocationInfo // TypeDefIndex: 44381
{

	// Fields
	internal double m_Timestamp; // 0x0
	internal float m_Latitude; // 0x8
	internal float m_Longitude; // 0xC
	internal float m_Altitude; // 0x10
	internal float m_HorizontalAccuracy; // 0x14
	internal float m_VerticalAccuracy; // 0x18

	// Properties
	public float latitude { get; }
	public float longitude { get; }
	public float horizontalAccuracy { get; }
	public double timestamp { get; }

	// Methods

	// RVA: 0x8DE8C28 Offset: 0x8DE8C28 VA: 0x8DE8C28
	public float get_latitude() { }

	// RVA: 0x8DE8C38 Offset: 0x8DE8C38 VA: 0x8DE8C38
	public float get_longitude() { }

	// RVA: 0x8DE8C48 Offset: 0x8DE8C48 VA: 0x8DE8C48
	public float get_horizontalAccuracy() { }

	// RVA: 0x8DE8C58 Offset: 0x8DE8C58 VA: 0x8DE8C58
	public double get_timestamp() { }
}
