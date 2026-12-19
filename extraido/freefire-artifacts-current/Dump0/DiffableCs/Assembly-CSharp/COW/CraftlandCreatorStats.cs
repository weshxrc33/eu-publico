// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CraftlandCreatorStats // TypeDefIndex: 25726
{

	// Fields
	public ulong CreatorId; // 0x10
	public ulong FollowerCount; // 0x18
	public ulong Exp; // 0x20
	public readonly List<CraftlandCreatorLevelInfo> LevelInfos; // 0x28
	public readonly HashSet<uint> AwardedLevels; // 0x30
	public string Bio; // 0x38
	public readonly List<string> PinnedMaps; // 0x40
	public long LatestUpdateAt; // 0x48

	// Methods

	// RVA: 0x47A76AC Offset: 0x47A76AC VA: 0x47A76AC
	public uint GetCurLv() { }

	// RVA: 0x47A7768 Offset: 0x47A7768 VA: 0x47A7768
	public bool IsLevelUnLock(uint level) { }

	// RVA: 0x47A7860 Offset: 0x47A7860 VA: 0x47A7860
	public long GetLevelUnlockTime(uint level) { }

	// RVA: 0x47A79BC Offset: 0x47A79BC VA: 0x47A79BC
	public void .ctor() { }

	// RVA: 0x47A7AFC Offset: 0x47A7AFC VA: 0x47A7AFC
	public void .ctor(WorkshopCreatorStats stats) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25724
{

	// Fields
	public static readonly CraftlandCreatorStats.<>c <>9; // 0x0
	public static Comparison<CraftlandCreatorLevelInfo> <>9__12_0; // 0x8

	// Methods

	// RVA: 0x47A7F7C Offset: 0x47A7F7C VA: 0x47A7F7C
	private static void .cctor() { }

	// RVA: 0x47A7FE0 Offset: 0x47A7FE0 VA: 0x47A7FE0
	public void .ctor() { }

	// RVA: 0x47A7FE8 Offset: 0x47A7FE8 VA: 0x47A7FE8
	internal int <.ctor>b__12_0(CraftlandCreatorLevelInfo a, CraftlandCreatorLevelInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 25725
{

	// Fields
	public uint level; // 0x10

	// Methods

	// RVA: 0x47A79B4 Offset: 0x47A79B4 VA: 0x47A79B4
	public void .ctor() { }

	// RVA: 0x47A8014 Offset: 0x47A8014 VA: 0x47A8014
	internal bool <GetLevelUnlockTime>b__0(CraftlandCreatorLevelInfo info) { }
}
