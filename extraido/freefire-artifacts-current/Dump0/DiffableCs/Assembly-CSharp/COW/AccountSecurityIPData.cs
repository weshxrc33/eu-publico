// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AccountSecurityIPData : CSVBaseData, IGetId // TypeDefIndex: 11209
{

	// Fields
	public string Country; // 0x10
	public string CDN2; // 0x18
	public string CDN1; // 0x20
	public string[] Language; // 0x28
	public uint ID; // 0x30

	// Methods

	// RVA: 0x42E2DE0 Offset: 0x42E2DE0 VA: 0x42E2DE0 Slot: 14
	public uint GetId() { }

	// RVA: 0x42E2E38 Offset: 0x42E2E38 VA: 0x42E2E38 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x42E2E90 Offset: 0x42E2E90 VA: 0x42E2E90 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x42E2EE8 Offset: 0x42E2EE8 VA: 0x42E2EE8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x42E3008 Offset: 0x42E3008 VA: 0x42E3008
	public void .ctor() { }

	// RVA: 0x42E3090 Offset: 0x42E3090 VA: 0x42E3090
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x42E3098 Offset: 0x42E3098 VA: 0x42E3098
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x42E30A0 Offset: 0x42E30A0 VA: 0x42E30A0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
