// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BadgeInfoInGame // TypeDefIndex: 26964
{

	// Fields
	public BadgeType BadgeType; // 0x10
	public uint SubType; // 0x14
	public uint Role; // 0x18
	public uint PrimeLevel; // 0x1C
	public readonly List<uint> PrimePrivilegeIdList; // 0x20

	// Methods

	// RVA: 0x4CC360C Offset: 0x4CC360C VA: 0x4CC360C
	public void .ctor() { }

	// RVA: 0x4CC3614 Offset: 0x4CC3614 VA: 0x4CC3614
	public void .ctor(BadgeType badgeType, uint subType, uint role, uint primeLevel, List<uint> privilegeIdList) { }

	// RVA: 0x4CC3720 Offset: 0x4CC3720 VA: 0x4CC3720
	public void .ctor(BadgeType badgeType, uint subType, uint role, uint primeLevel, List<EPrime.PrivilegeID> privilegeIdList) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26963
{

	// Fields
	public static readonly BadgeInfoInGame.<>c <>9; // 0x0
	public static Converter<EPrime.PrivilegeID, uint> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x4CC3948 Offset: 0x4CC3948 VA: 0x4CC3948
	private static void .cctor() { }

	// RVA: 0x4CC39AC Offset: 0x4CC39AC VA: 0x4CC39AC
	public void .ctor() { }

	// RVA: 0x4CC39B4 Offset: 0x4CC39B4 VA: 0x4CC39B4
	internal uint <.ctor>b__7_0(EPrime.PrivilegeID x) { }
}
