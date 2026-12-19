// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BanReasonDataManager : SingletonModule<BanReasonDataManager> // TypeDefIndex: 11280
{

	// Fields
	public List<BanReasonData> m_BanReasonDataList; // 0x18
	public List<BanInfoUrlData> m_BanInfoUrlDataList; // 0x20
	public Dictionary<string, BanReasonDescData> m_BanReasonDescDataList; // 0x28

	// Methods

	// RVA: 0x450EAB4 Offset: 0x450EAB4 VA: 0x450EAB4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x450EC08 Offset: 0x450EC08 VA: 0x450EC08
	private void InitBanReasonDesc() { }

	// RVA: 0x450EEF0 Offset: 0x450EEF0 VA: 0x450EEF0 Slot: 8
	protected override void OnCleanup() { }

	[IDTag(0)]
	// RVA: 0x450F02C Offset: 0x450F02C VA: 0x450F02C
	public string GetBanReasonDesc(EAccount.BanReason reasonId, uint timeStamp) { }

	// RVA: 0x450F2E8 Offset: 0x450F2E8 VA: 0x450F2E8
	public string GetBanReasonUrl(EAccount.BanReason reasonId) { }

	// RVA: 0x450F5C0 Offset: 0x450F5C0 VA: 0x450F5C0
	public string GetDefaultUrl(EAccount.BanReason reasonId) { }

	// RVA: 0x450F280 Offset: 0x450F280 VA: 0x450F280
	private EAccount.BanReason ModifyBanReason(EAccount.BanReason banReason) { }

	[IDTag(1)]
	// RVA: 0x450F8D0 Offset: 0x450F8D0 VA: 0x450F8D0
	public string GetBanReasonDesc(string banType) { }

	// RVA: 0x450F9C4 Offset: 0x450F9C4 VA: 0x450F9C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11276
{

	// Fields
	public static readonly BanReasonDataManager.<>c <>9; // 0x0
	public static Predicate<BanInfoUrlData> <>9__8_1; // 0x8

	// Methods

	// RVA: 0x450FA1C Offset: 0x450FA1C VA: 0x450FA1C
	private static void .cctor() { }

	// RVA: 0x450FA80 Offset: 0x450FA80 VA: 0x450FA80
	public void .ctor() { }

	// RVA: 0x450FA88 Offset: 0x450FA88 VA: 0x450FA88
	internal bool <GetDefaultUrl>b__8_1(BanInfoUrlData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 11277
{

	// Fields
	public EAccount.BanReason reasonId; // 0x10
	public bool timeLimited; // 0x14

	// Methods

	// RVA: 0x450F278 Offset: 0x450F278 VA: 0x450F278
	public void .ctor() { }

	// RVA: 0x450FAA8 Offset: 0x450FAA8 VA: 0x450FAA8
	internal bool <GetBanReasonDesc>b__0(BanReasonData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 11278
{

	// Fields
	public EAccount.BanReason reasonId; // 0x10
	public string Country; // 0x18

	// Methods

	// RVA: 0x450F5B8 Offset: 0x450F5B8 VA: 0x450F5B8
	public void .ctor() { }

	// RVA: 0x450FAE4 Offset: 0x450FAE4 VA: 0x450FAE4
	internal bool <GetBanReasonUrl>b__0(BanInfoUrlData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 11279
{

	// Fields
	public EAccount.BanReason reasonId; // 0x10

	// Methods

	// RVA: 0x450F8C8 Offset: 0x450F8C8 VA: 0x450F8C8
	public void .ctor() { }

	// RVA: 0x450FB2C Offset: 0x450FB2C VA: 0x450FB2C
	internal bool <GetDefaultUrl>b__0(BanInfoUrlData x) { }
}
