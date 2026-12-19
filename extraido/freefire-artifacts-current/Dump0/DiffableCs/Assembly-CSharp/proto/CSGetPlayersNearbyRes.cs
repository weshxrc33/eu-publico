// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPlayersNearbyRes // TypeDefIndex: 8153
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetPlayersNearbyRes.AccountWithDist> accounts; // 0x10

	// Methods

	// RVA: 0x3BA79CC Offset: 0x3BA79CC VA: 0x3BA79CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AccountWithDist // TypeDefIndex: 8152
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic basic_info; // 0x10
	[ProtoMember(2)]
	public double distance; // 0x18
	[ProtoMember(3)]
	public ELbs.HideDistance hide_distance; // 0x20

	// Methods

	// RVA: 0x3BA7A58 Offset: 0x3BA7A58 VA: 0x3BA7A58
	public void .ctor() { }
}
