// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RebateCardNotifyData : CSVBaseData // TypeDefIndex: 11823
{

	// Fields
	public string Region; // 0x10
	public string TimeOfDay; // 0x18
	public int TimeOfDay_Seconds; // 0x20
	private static Dictionary<string, RebateCardNotifyData> _Data; // 0x0
	private const string REGION_DEFAULT = "default";

	// Methods

	// RVA: 0x4F32FA8 Offset: 0x4F32FA8 VA: 0x4F32FA8
	public static RebateCardNotifyData Get(string region) { }

	// RVA: 0x4F33144 Offset: 0x4F33144 VA: 0x4F33144 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F3319C Offset: 0x4F3319C VA: 0x4F3319C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F33340 Offset: 0x4F33340 VA: 0x4F33340
	private static int ParseTimeOfDayToSeconds(string timeOfDay) { }

	// RVA: 0x4F33528 Offset: 0x4F33528 VA: 0x4F33528
	public void .ctor() { }

	// RVA: 0x4F335B0 Offset: 0x4F335B0 VA: 0x4F335B0
	private static void .cctor() { }

	// RVA: 0x4F33644 Offset: 0x4F33644 VA: 0x4F33644
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F33690 Offset: 0x4F33690 VA: 0x4F33690
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
