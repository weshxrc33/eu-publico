// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CollectionQuickChatData : CSVBaseData, IGetId // TypeDefIndex: 11370
{

	// Fields
	public string m_DefaultResID; // 0x10
	public string m_MessageKey; // 0x18
	public string[] m_ResIDStrs; // 0x20
	public uint m_ItemID; // 0x28
	public ResourceID m_ResID; // 0x2C

	// Methods

	// RVA: 0x463A198 Offset: 0x463A198 VA: 0x463A198 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x463A28C Offset: 0x463A28C VA: 0x463A28C Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x463A308 Offset: 0x463A308 VA: 0x463A308
	private ResourceID ResolveResID() { }

	// RVA: 0x463A64C Offset: 0x463A64C VA: 0x463A64C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x463A6A8 Offset: 0x463A6A8 VA: 0x463A6A8 Slot: 14
	public uint GetId() { }

	// RVA: 0x463A700 Offset: 0x463A700 VA: 0x463A700
	public void .ctor() { }

	// RVA: 0x463A7DC Offset: 0x463A7DC VA: 0x463A7DC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x463A7E4 Offset: 0x463A7E4 VA: 0x463A7E4
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x463A7EC Offset: 0x463A7EC VA: 0x463A7EC
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
