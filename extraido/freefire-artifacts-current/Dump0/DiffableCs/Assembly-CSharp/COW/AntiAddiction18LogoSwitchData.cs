// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AntiAddiction18LogoSwitchData : CSVBaseData, IGetId // TypeDefIndex: 11238
{

	// Fields
	public string LockRegion; // 0x10
	public string EndMatchCDNUrl; // 0x18
	public string UGCOffLineLobbyCDNUrl; // 0x20
	public string IPRegion; // 0x28
	public string LobbyCDNUrl; // 0x30
	public string UGCOffLineInGameCDNUrl; // 0x38
	public string InGameCDNUrl; // 0x40
	public string LoginCDNUrl; // 0x48
	public uint ID; // 0x50
	public bool UGCOffLineLobbySwitch; // 0x54
	public bool LoginSwitch; // 0x55
	public bool UGCOffLineInGameSwitch; // 0x56
	public bool InGameSwitch; // 0x57
	public bool LobbySwitch; // 0x58
	public bool EndMatchSwitch; // 0x59

	// Methods

	// RVA: 0x43E39B0 Offset: 0x43E39B0 VA: 0x43E39B0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E3A0C Offset: 0x43E3A0C VA: 0x43E3A0C Slot: 14
	public uint GetId() { }

	// RVA: 0x43E3A64 Offset: 0x43E3A64 VA: 0x43E3A64 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E3ABC Offset: 0x43E3ABC VA: 0x43E3ABC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E3B14 Offset: 0x43E3B14 VA: 0x43E3B14 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E3D98 Offset: 0x43E3D98 VA: 0x43E3D98
	public void .ctor() { }

	// RVA: 0x43E3E20 Offset: 0x43E3E20 VA: 0x43E3E20
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E3E6C Offset: 0x43E3E6C VA: 0x43E3E6C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E3E74 Offset: 0x43E3E74 VA: 0x43E3E74
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E3E7C Offset: 0x43E3E7C VA: 0x43E3E7C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
