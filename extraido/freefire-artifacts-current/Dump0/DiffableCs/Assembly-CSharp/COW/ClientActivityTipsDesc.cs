// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClientActivityTipsDesc // TypeDefIndex: 26882
{

	// Fields
	public uint ActivityId; // 0x10
	public uint OrderId; // 0x14
	public List<ActivityTipsDesc> TipsDescList; // 0x18

	// Methods

	// RVA: 0x4C1B5AC Offset: 0x4C1B5AC VA: 0x4C1B5AC
	public void .ctor(uint activityId, uint orderId) { }

	// RVA: 0x4C1B64C Offset: 0x4C1B64C VA: 0x4C1B64C
	public void AddTipsDesc(ActivityTipsDesc desc) { }

	// RVA: 0x4C1B778 Offset: 0x4C1B778 VA: 0x4C1B778
	public ActivityTipsDesc GetTipsDesc(ActivityTipsShowType showType) { }
}
