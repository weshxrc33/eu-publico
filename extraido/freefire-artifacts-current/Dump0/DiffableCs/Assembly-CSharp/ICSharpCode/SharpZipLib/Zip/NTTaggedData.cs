// Dll : Assembly-CSharp.dll
// Namespace: ICSharpCode.SharpZipLib.Zip
public class NTTaggedData : ITaggedData // TypeDefIndex: 1214
{

	// Fields
	private DateTime _lastAccessTime; // 0x10
	private DateTime _lastModificationTime; // 0x18
	private DateTime _createTime; // 0x20

	// Properties
	public short TagID { get; }
	public DateTime LastModificationTime { get; set; }
	public DateTime CreateTime { get; set; }
	public DateTime LastAccessTime { get; set; }

	// Methods

	// RVA: 0x1CCB300 Offset: 0x1CCB300 VA: 0x1CCB300 Slot: 4
	public short get_TagID() { }

	// RVA: 0x1CCB308 Offset: 0x1CCB308 VA: 0x1CCB308 Slot: 5
	public void SetData(byte[] data, int index, int count) { }

	// RVA: 0x1CCB930 Offset: 0x1CCB930 VA: 0x1CCB930 Slot: 6
	public byte[] GetData() { }

	// RVA: 0x1CCBE74 Offset: 0x1CCBE74 VA: 0x1CCBE74
	public static bool IsValidValue(DateTime value) { }

	// RVA: 0x1CCBF68 Offset: 0x1CCBF68 VA: 0x1CCBF68
	public DateTime get_LastModificationTime() { }

	// RVA: 0x1CCBF70 Offset: 0x1CCBF70 VA: 0x1CCBF70
	public void set_LastModificationTime(DateTime value) { }

	// RVA: 0x1CCBFE8 Offset: 0x1CCBFE8 VA: 0x1CCBFE8
	public DateTime get_CreateTime() { }

	// RVA: 0x1CCBFF0 Offset: 0x1CCBFF0 VA: 0x1CCBFF0
	public void set_CreateTime(DateTime value) { }

	// RVA: 0x1CCC068 Offset: 0x1CCC068 VA: 0x1CCC068
	public DateTime get_LastAccessTime() { }

	// RVA: 0x1CCC070 Offset: 0x1CCC070 VA: 0x1CCC070
	public void set_LastAccessTime(DateTime value) { }

	// RVA: 0x1CCC0E8 Offset: 0x1CCC0E8 VA: 0x1CCC0E8
	public void .ctor() { }
}
