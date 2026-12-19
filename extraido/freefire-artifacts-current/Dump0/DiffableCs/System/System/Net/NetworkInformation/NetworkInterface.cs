// Dll : System.dll
// Namespace: System.Net.NetworkInformation
public abstract class NetworkInterface // TypeDefIndex: 43344
{

	// Properties
	public virtual string Name { get; }

	// Methods

	// RVA: 0x8CC2D4C Offset: 0x8CC2D4C VA: 0x8CC2D4C
	public static NetworkInterface[] GetAllNetworkInterfaces() { }

	// RVA: 0x8CC2EC8 Offset: 0x8CC2EC8 VA: 0x8CC2EC8 Slot: 4
	public virtual string get_Name() { }

	// RVA: 0x8CC2F08 Offset: 0x8CC2F08 VA: 0x8CC2F08 Slot: 5
	public virtual IPInterfaceProperties GetIPProperties() { }

	// RVA: 0x8CC2F48 Offset: 0x8CC2F48 VA: 0x8CC2F48
	protected void .ctor() { }
}
