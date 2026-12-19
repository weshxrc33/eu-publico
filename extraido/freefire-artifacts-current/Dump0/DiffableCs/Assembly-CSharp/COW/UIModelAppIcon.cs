// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAppIcon : UIBaseModel // TypeDefIndex: 25326
{

	// Fields
	private List<AppIconRegionDesc> m_AppIconDescs; // 0x20
	private uint _AppIconDelayCallId; // 0x28

	// Methods

	// RVA: 0x465F4A8 Offset: 0x465F4A8 VA: 0x465F4A8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x465F508 Offset: 0x465F508 VA: 0x465F508 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x465F578 Offset: 0x465F578 VA: 0x465F578 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x465F650 Offset: 0x465F650 VA: 0x465F650
	public void ProcessAppIconDescs(List<AppIconRegionDesc> AppIconDescs) { }

	// RVA: 0x465FAD0 Offset: 0x465FAD0 VA: 0x465FAD0
	public void ChangeAppIconImmediately(string icon, Action callBack) { }

	// RVA: 0x465FB40 Offset: 0x465FB40 VA: 0x465FB40
	public void RecoverAppIconImmediately(Action callBack) { }

	// RVA: 0x465FB9C Offset: 0x465FB9C VA: 0x465FB9C
	public AppIconRegionDesc GetCurrentTimingAppIconDesc() { }

	// RVA: 0x465FDB4 Offset: 0x465FDB4 VA: 0x465FDB4
	private AppIconRegionDesc GetNextConfigAppIconDesc() { }

	// RVA: 0x465FFD0 Offset: 0x465FFD0 VA: 0x465FFD0
	public string GetCurrentOrToBeChangeAppIcon() { }

	// RVA: 0x465FA28 Offset: 0x465FA28 VA: 0x465FA28
	public void StartRecoverIconDelayCall() { }

	// RVA: 0x465FA7C Offset: 0x465FA7C VA: 0x465FA7C
	public void StartChangeAppIconAt() { }

	// RVA: 0x4660060 Offset: 0x4660060 VA: 0x4660060
	public void .ctor() { }

	// RVA: 0x46600EC Offset: 0x46600EC VA: 0x46600EC
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x46600F4 Offset: 0x46600F4 VA: 0x46600F4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
