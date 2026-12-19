// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomOBEventData : CSVBaseData // TypeDefIndex: 25026
{

	// Fields
	public byte ID; // 0x10
	public RoomOBEventData.ERoomOBEventType EventType; // 0x14
	public string EventTypeName; // 0x18
	public string EventName; // 0x20
	public string SpriteName; // 0x28
	public float Param; // 0x30
	public string EventActiveDesc; // 0x38
	public int[] GroupModeBan; // 0x40

	// Methods

	// RVA: 0x4584E08 Offset: 0x4584E08 VA: 0x4584E08 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x45852E8 Offset: 0x45852E8 VA: 0x45852E8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x458534C Offset: 0x458534C VA: 0x458534C
	public void .ctor() { }

	// RVA: 0x45853D4 Offset: 0x45853D4 VA: 0x45853D4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x45853DC Offset: 0x45853DC VA: 0x45853DC
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERoomOBEventType // TypeDefIndex: 25025
{

	// Fields
	public int value__; // 0x0
	public const RoomOBEventData.ERoomOBEventType None = 0;
	public const RoomOBEventData.ERoomOBEventType Local = 1;
	public const RoomOBEventData.ERoomOBEventType Global = 2;
}
