// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class S2C_C2S_RUDP_SPLITTED_DATAGRAM : UDPClientMessageBase // TypeDefIndex: 39139
{

	// Fields
	public uint ID; // 0x14
	public uint CMD; // 0x18
	public byte Total; // 0x1C
	public byte Number; // 0x1D
	public byte SendOption; // 0x1E
	public ushort PayloadLength; // 0x20
	public List<byte> Payload; // 0x28

	// Methods

	// RVA: 0x71F10C4 Offset: 0x71F10C4 VA: 0x71F10C4 Slot: 6
	public override void Serialize(FastBinaryWriter writer) { }

	// RVA: 0x71F12A4 Offset: 0x71F12A4 VA: 0x71F12A4 Slot: 7
	public override void UnSerialize(FastBinaryReader reader) { }

	// RVA: 0x71F14F4 Offset: 0x71F14F4 VA: 0x71F14F4 Slot: 9
	public override void Recycle() { }

	// RVA: 0x71F14F8 Offset: 0x71F14F8 VA: 0x71F14F8
	public void .ctor() { }
}
