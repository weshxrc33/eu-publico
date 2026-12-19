// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskCSUnlockMatchReward : AutoPopupTask // TypeDefIndex: 14551
{

	// Fields
	private bool m_IsCSDone; // 0x10
	private UnlockMatchRewardWndCfg m_CurrentCfg; // 0x18

	// Methods

	// RVA: 0x1652DBC Offset: 0x1652DBC VA: 0x1652DBC Slot: 5
	public override bool Do() { }

	// RVA: 0x1653234 Offset: 0x1653234 VA: 0x1653234 Slot: 6
	public override bool IsDone() { }

	// RVA: 0x165339C Offset: 0x165339C VA: 0x165339C Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x165343C Offset: 0x165343C VA: 0x165343C
	private void OnUnlockRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x16534B8 Offset: 0x16534B8 VA: 0x16534B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14550
{

	// Fields
	public static readonly AutoTaskCSUnlockMatchReward.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x16534C0 Offset: 0x16534C0 VA: 0x16534C0
	private static void .cctor() { }

	// RVA: 0x1653524 Offset: 0x1653524 VA: 0x1653524
	public void .ctor() { }

	// RVA: 0x165352C Offset: 0x165352C VA: 0x165352C
	internal CommonRewardItemInfo <Do>b__2_0(BaseItemInfo item) { }
}
