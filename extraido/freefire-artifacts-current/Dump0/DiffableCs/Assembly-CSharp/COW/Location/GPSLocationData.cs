// Dll : Assembly-CSharp.dll
// Namespace: COW.Location
[Serializable]
public class GPSLocationData // TypeDefIndex: 32488
{

	// Fields
	public double latitude; // 0x10
	public double longitude; // 0x18
	public float accuracy; // 0x20
	public double timestamp; // 0x28

	// Methods

	// RVA: 0x5623C58 Offset: 0x5623C58 VA: 0x5623C58
	public static GPSLocationData FromLatLon(double lat, double lon, double time, float acc) { }

	// RVA: 0x5623D3C Offset: 0x5623D3C VA: 0x5623D3C
	public static GPSLocationData FromLocationInfo(LocationInfo locationInfo) { }

	// RVA: 0x5623E34 Offset: 0x5623E34 VA: 0x5623E34
	public bool IsValid() { }

	// RVA: 0x5623F00 Offset: 0x5623F00 VA: 0x5623F00 Slot: 3
	public override string ToString() { }

	// RVA: 0x5623D34 Offset: 0x5623D34 VA: 0x5623D34
	public void .ctor() { }

	// RVA: 0x5624138 Offset: 0x5624138 VA: 0x5624138
	public string <>iFixBaseProxy_ToString() { }
}
