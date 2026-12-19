// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AccountSecurityData : CSVBaseData, IGetId // TypeDefIndex: 11208
{

	// Fields
	public uint ID; // 0x10
	public string Region; // 0x18
	public string Country; // 0x20
	public uint SupportVerifyAccess; // 0x28
	public uint RecommendVerifyAccess; // 0x2C
	public bool Reminder; // 0x30
	public int BindCooldown; // 0x34
	public int RebindCooldown; // 0x38
	public string[] Language; // 0x40
	public string SecurityCDN; // 0x48
	public string AccountSwapCDN; // 0x50
	public uint Level; // 0x58
	public uint SupportPhoneVerifyAccess; // 0x5C
	public uint RecommendPhoneVerifyAccess; // 0x60
	public bool IsDefaultFromIpData; // 0x64

	// Methods

	// RVA: 0x42E2944 Offset: 0x42E2944 VA: 0x42E2944 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x42E29A0 Offset: 0x42E29A0 VA: 0x42E29A0 Slot: 14
	public uint GetId() { }

	// RVA: 0x42E29F8 Offset: 0x42E29F8 VA: 0x42E29F8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x42E2A50 Offset: 0x42E2A50 VA: 0x42E2A50 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x42E2AA8 Offset: 0x42E2AA8 VA: 0x42E2AA8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E2CF4 Offset: 0x42E2CF4 VA: 0x42E2CF4
	public void .ctor() { }

	// RVA: 0x42E2D7C Offset: 0x42E2D7C VA: 0x42E2D7C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x42E2DC8 Offset: 0x42E2DC8 VA: 0x42E2DC8
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x42E2DD0 Offset: 0x42E2DD0 VA: 0x42E2DD0
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x42E2DD8 Offset: 0x42E2DD8 VA: 0x42E2DD8
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
