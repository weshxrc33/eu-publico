// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IDCNode // TypeDefIndex: 26430
{

	// Fields
	public string Address; // 0x10
	public string IDCName; // 0x18
	public int PingTime; // 0x20
	public int PingCount; // 0x24
	public int LossCount; // 0x28
	public bool IsProxy; // 0x2C
	public int UdpPort; // 0x30

	// Methods

	// RVA: 0x4A08A3C Offset: 0x4A08A3C VA: 0x4A08A3C
	public void .ctor(string IP, string iDCName, bool isProxy = false, int udpPort = 0) { }

	// RVA: 0x4A08AA8 Offset: 0x4A08AA8 VA: 0x4A08AA8
	public int GetPingTime() { }

	// RVA: 0x4A08B28 Offset: 0x4A08B28 VA: 0x4A08B28
	public void SetPingTime(int pingTime, bool isLoss) { }

	// RVA: 0x4A08BE4 Offset: 0x4A08BE4 VA: 0x4A08BE4
	public void ClearPingCount() { }
}
