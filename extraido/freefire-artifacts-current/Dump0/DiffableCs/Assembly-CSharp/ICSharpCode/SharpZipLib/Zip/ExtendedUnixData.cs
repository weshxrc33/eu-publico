// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public class ExtendedUnixData : ITaggedData // TypeDefIndex: 1213
{

	// Fields
	private ExtendedUnixData.Flags _flags; // 0x10
	private DateTime _modificationTime; // 0x18
	private DateTime _lastAccessTime; // 0x20
	private DateTime _createTime; // 0x28

	// Properties
	public short TagID { get; }
	public DateTime ModificationTime { get; set; }
	public DateTime AccessTime { get; set; }
	public DateTime CreateTime { get; set; }
	private ExtendedUnixData.Flags Include { get; set; }

	// Methods

	// RVA: 0x1CCA24C Offset: 0x1CCA24C VA: 0x1CCA24C Slot: 4
	public short get_TagID() { }

	// RVA: 0x1CCA254 Offset: 0x1CCA254 VA: 0x1CCA254 Slot: 5
	public void SetData(byte[] data, int index, int count) { }

	// RVA: 0x1CCA8CC Offset: 0x1CCA8CC VA: 0x1CCA8CC Slot: 6
	public byte[] GetData() { }

	// RVA: 0x1CCAF9C Offset: 0x1CCAF9C VA: 0x1CCAF9C
	public static bool IsValidValue(DateTime value) { }

	// RVA: 0x1CCB0B0 Offset: 0x1CCB0B0 VA: 0x1CCB0B0
	public DateTime get_ModificationTime() { }

	// RVA: 0x1CCB0B8 Offset: 0x1CCB0B8 VA: 0x1CCB0B8
	public void set_ModificationTime(DateTime value) { }

	// RVA: 0x1CCB13C Offset: 0x1CCB13C VA: 0x1CCB13C
	public DateTime get_AccessTime() { }

	// RVA: 0x1CCB144 Offset: 0x1CCB144 VA: 0x1CCB144
	public void set_AccessTime(DateTime value) { }

	// RVA: 0x1CCB1C8 Offset: 0x1CCB1C8 VA: 0x1CCB1C8
	public DateTime get_CreateTime() { }

	// RVA: 0x1CCB1D0 Offset: 0x1CCB1D0 VA: 0x1CCB1D0
	public void set_CreateTime(DateTime value) { }

	// RVA: 0x1CCB254 Offset: 0x1CCB254 VA: 0x1CCB254
	private ExtendedUnixData.Flags get_Include() { }

	// RVA: 0x1CCB25C Offset: 0x1CCB25C VA: 0x1CCB25C
	private void set_Include(ExtendedUnixData.Flags value) { }

	// RVA: 0x1CCB264 Offset: 0x1CCB264 VA: 0x1CCB264
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
public enum Flags // TypeDefIndex: 1212
{

	// Fields
	public byte value__; // 0x0
	public const ExtendedUnixData.Flags ModificationTime = 1;
	public const ExtendedUnixData.Flags AccessTime = 2;
	public const ExtendedUnixData.Flags CreateTime = 4;
}
