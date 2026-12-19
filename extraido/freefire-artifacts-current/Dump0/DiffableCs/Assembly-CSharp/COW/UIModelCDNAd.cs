// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelCDNAd : UIBaseModel // TypeDefIndex: 25466
{

	// Fields
	private Dictionary<uint, List<AdvertDesc>> m_AdDic; // 0x20
	private Dictionary<uint, Dictionary<uint, List<AdvertDesc>>> m_AdSubTypeCacheDic; // 0x28

	// Methods

	// RVA: 0x46EC5C0 Offset: 0x46EC5C0 VA: 0x46EC5C0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x46EC620 Offset: 0x46EC620 VA: 0x46EC620
	public void ProcessCDNAd(CSGetAdvertRes adRes) { }

	// RVA: 0x46EC968 Offset: 0x46EC968 VA: 0x46EC968
	public List<AdvertDesc> GetAdList(AdType type) { }

	// RVA: 0x46ECA84 Offset: 0x46ECA84 VA: 0x46ECA84
	public List<AdvertDesc> GetAdListUintType(uint type) { }

	[IDTag(1)]
	// RVA: 0x46ECBA0 Offset: 0x46ECBA0 VA: 0x46ECBA0
	public string GetBGUrlByType(AdType type) { }

	[IDTag(0)]
	// RVA: 0x46ECC9C Offset: 0x46ECC9C VA: 0x46ECC9C
	public string GetBGUrlByType(AdType type, uint subType) { }

	// RVA: 0x46ECDA4 Offset: 0x46ECDA4 VA: 0x46ECDA4
	public List<AdvertDesc> GetAdListBySubType(AdType type, uint subType) { }

	// RVA: 0x46ECF4C Offset: 0x46ECF4C VA: 0x46ECF4C
	private void BuildSubTypeCacheForAdType(uint typeKey) { }

	// RVA: 0x46ED310 Offset: 0x46ED310 VA: 0x46ED310 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x46ED380 Offset: 0x46ED380 VA: 0x46ED380 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x46ED458 Offset: 0x46ED458 VA: 0x46ED458
	public void .ctor() { }

	// RVA: 0x46ED538 Offset: 0x46ED538 VA: 0x46ED538
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x46ED540 Offset: 0x46ED540 VA: 0x46ED540
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
