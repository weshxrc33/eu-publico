// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AdminAbusePlayerRewardData // TypeDefIndex: 25270
{

	// Fields
	public readonly ulong AccountId; // 0x10
	public readonly List<AwardDesc> Awards; // 0x18

	// Methods

	// RVA: 0x46127B0 Offset: 0x46127B0 VA: 0x46127B0
	public void .ctor(ulong accountId, IList<AwardDesc> awards) { }

	// RVA: 0x4612A74 Offset: 0x4612A74 VA: 0x4612A74
	public List<BaseItemInfo> CreateDisplayRewards() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25269
{

	// Fields
	public static readonly AdminAbusePlayerRewardData.<>c <>9; // 0x0
	public static Func<BaseItemInfo, bool> <>9__3_0; // 0x8
	public static Func<BaseItemInfo, uint> <>9__3_1; // 0x10

	// Methods

	// RVA: 0x4613240 Offset: 0x4613240 VA: 0x4613240
	private static void .cctor() { }

	// RVA: 0x46132A4 Offset: 0x46132A4 VA: 0x46132A4
	public void .ctor() { }

	// RVA: 0x46132AC Offset: 0x46132AC VA: 0x46132AC
	internal bool <CreateDisplayRewards>b__3_0(BaseItemInfo item) { }

	// RVA: 0x46132C8 Offset: 0x46132C8 VA: 0x46132C8
	internal uint <CreateDisplayRewards>b__3_1(BaseItemInfo item) { }
}
