// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AccountBindPhoneData : CSVBaseData, IGetId // TypeDefIndex: 11207
{

	// Fields
	public uint ID; // 0x10
	public string Region; // 0x18
	public string Country; // 0x20
	public string[] AreaCode; // 0x28
	public int NumDown; // 0x30
	public int NumUp; // 0x34
	public int FrontShow; // 0x38
	public int EndShow; // 0x3C
	public int DailyLimitOTP; // 0x40
	public int SendOTPCD; // 0x44
	public int DailyLimitVertify; // 0x48

	// Methods

	// RVA: 0x42E251C Offset: 0x42E251C VA: 0x42E251C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E2578 Offset: 0x42E2578 VA: 0x42E2578 Slot: 14
	public uint GetId() { }

	// RVA: 0x42E25D0 Offset: 0x42E25D0 VA: 0x42E25D0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x42E2628 Offset: 0x42E2628 VA: 0x42E2628 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x42E2680 Offset: 0x42E2680 VA: 0x42E2680 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E2858 Offset: 0x42E2858 VA: 0x42E2858
	public void .ctor() { }

	// RVA: 0x42E28E0 Offset: 0x42E28E0 VA: 0x42E28E0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E292C Offset: 0x42E292C VA: 0x42E292C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x42E2934 Offset: 0x42E2934 VA: 0x42E2934
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x42E293C Offset: 0x42E293C VA: 0x42E293C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
