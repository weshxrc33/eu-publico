// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class C2S_UDP_Ping_Req : UDPClientMessageBase // TypeDefIndex: 39137
{

	// Fields
	public int SendTickCount; // 0x14
	public short AveragePing; // 0x18
	public short PingA500; // 0x1A
	public short RudpResendRate; // 0x1C

	// Methods

	// RVA: 0x71F0EAC Offset: 0x71F0EAC VA: 0x71F0EAC Slot: 6
	public override void Serialize(FastBinaryWriter writer) { }

	// RVA: 0x71F0F1C Offset: 0x71F0F1C VA: 0x71F0F1C Slot: 7
	public override void UnSerialize(FastBinaryReader reader) { }

	// RVA: 0x71E2470 Offset: 0x71E2470 VA: 0x71E2470
	public void .ctor() { }
}
