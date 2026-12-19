// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public class RawTaggedData : ITaggedData // TypeDefIndex: 1211
{

	// Fields
	private short _tag; // 0x10
	private byte[] _data; // 0x18

	// Properties
	public short TagID { get; set; }
	public byte[] Data { get; set; }

	// Methods

	// RVA: 0x1CCA118 Offset: 0x1CCA118 VA: 0x1CCA118
	public void .ctor(short tag) { }

	// RVA: 0x1CCA144 Offset: 0x1CCA144 VA: 0x1CCA144 Slot: 4
	public short get_TagID() { }

	// RVA: 0x1CCA14C Offset: 0x1CCA14C VA: 0x1CCA14C
	public void set_TagID(short value) { }

	// RVA: 0x1CCA154 Offset: 0x1CCA154 VA: 0x1CCA154 Slot: 5
	public void SetData(byte[] data, int offset, int count) { }

	// RVA: 0x1CCA234 Offset: 0x1CCA234 VA: 0x1CCA234 Slot: 6
	public byte[] GetData() { }

	// RVA: 0x1CCA23C Offset: 0x1CCA23C VA: 0x1CCA23C
	public byte[] get_Data() { }

	// RVA: 0x1CCA244 Offset: 0x1CCA244 VA: 0x1CCA244
	public void set_Data(byte[] value) { }
}
