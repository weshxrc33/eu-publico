// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AccountBindEmailData : CSVBaseData, IGetId // TypeDefIndex: 11206
{

	// Fields
	public uint ID; // 0x10
	public string Region; // 0x18
	public string Country; // 0x20
	public int NumDown; // 0x28
	public int NumUp; // 0x2C
	public string CountryCode; // 0x30
	public int DailyLimitOTP; // 0x38
	public int SendOTPCD; // 0x3C
	public int DailyLimitVertify; // 0x40

	// Methods

	// RVA: 0x42E2128 Offset: 0x42E2128 VA: 0x42E2128 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E2184 Offset: 0x42E2184 VA: 0x42E2184 Slot: 14
	public uint GetId() { }

	// RVA: 0x42E21DC Offset: 0x42E21DC VA: 0x42E21DC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x42E2234 Offset: 0x42E2234 VA: 0x42E2234 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x42E228C Offset: 0x42E228C VA: 0x42E228C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E2430 Offset: 0x42E2430 VA: 0x42E2430
	public void .ctor() { }

	// RVA: 0x42E24B8 Offset: 0x42E24B8 VA: 0x42E24B8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E2504 Offset: 0x42E2504 VA: 0x42E2504
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x42E250C Offset: 0x42E250C VA: 0x42E250C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x42E2514 Offset: 0x42E2514 VA: 0x42E2514
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
