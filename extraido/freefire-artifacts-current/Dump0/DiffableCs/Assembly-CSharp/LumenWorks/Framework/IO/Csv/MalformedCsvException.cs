// Dll : Assembly-CSharp.dll
// Namespace: LumenWorks.Framework.IO.Csv
[Serializable]
public class MalformedCsvException : Exception // TypeDefIndex: 1303
{

	// Fields
	private string _message; // 0x90
	private string _rawData; // 0x98
	private int _currentFieldIndex; // 0xA0
	private long _currentRecordIndex; // 0xA8
	private int _currentPosition; // 0xB0

	// Properties
	public string RawData { get; }
	public int CurrentPosition { get; }
	public long CurrentRecordIndex { get; }
	public int CurrentFieldIndex { get; }
	public override string Message { get; }

	// Methods

	// RVA: 0x1DD7740 Offset: 0x1DD7740 VA: 0x1DD7740
	public void .ctor() { }

	// RVA: 0x1DD7874 Offset: 0x1DD7874 VA: 0x1DD7874
	public void .ctor(string message) { }

	// RVA: 0x1DD774C Offset: 0x1DD774C VA: 0x1DD774C
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1DD5D80 Offset: 0x1DD5D80 VA: 0x1DD5D80
	public void .ctor(string rawData, int currentPosition, long currentRecordIndex, int currentFieldIndex, string csvParseType) { }

	// RVA: 0x1DD787C Offset: 0x1DD787C VA: 0x1DD787C
	public void .ctor(string rawData, int currentPosition, long currentRecordIndex, int currentFieldIndex, Exception innerException, string csvParseType) { }

	// RVA: 0x1DD7BF0 Offset: 0x1DD7BF0 VA: 0x1DD7BF0
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1DD7D60 Offset: 0x1DD7D60 VA: 0x1DD7D60
	public string get_RawData() { }

	// RVA: 0x1DD7D68 Offset: 0x1DD7D68 VA: 0x1DD7D68
	public int get_CurrentPosition() { }

	// RVA: 0x1DD7D70 Offset: 0x1DD7D70 VA: 0x1DD7D70
	public long get_CurrentRecordIndex() { }

	// RVA: 0x1DD7D78 Offset: 0x1DD7D78 VA: 0x1DD7D78
	public int get_CurrentFieldIndex() { }

	// RVA: 0x1DD7D80 Offset: 0x1DD7D80 VA: 0x1DD7D80 Slot: 5
	public override string get_Message() { }

	// RVA: 0x1DD7D88 Offset: 0x1DD7D88 VA: 0x1DD7D88 Slot: 13
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}
