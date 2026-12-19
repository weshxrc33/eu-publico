// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskBRUnlockMatchReward : AutoPopupTask // TypeDefIndex: 14626
{

	// Fields
	private bool m_IsBRDone; // 0x10
	private UnlockMatchRewardWndCfg m_CurrentCfg; // 0x18

	// Methods

	// RVA: 0x166B7E8 Offset: 0x166B7E8 VA: 0x166B7E8 Slot: 5
	public override bool Do() { }

	// RVA: 0x166BC60 Offset: 0x166BC60 VA: 0x166BC60 Slot: 6
	public override bool IsDone() { }

	// RVA: 0x166BDC8 Offset: 0x166BDC8 VA: 0x166BDC8 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x166BE68 Offset: 0x166BE68 VA: 0x166BE68
	private void OnUnlockRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x166BEE4 Offset: 0x166BEE4 VA: 0x166BEE4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14625
{

	// Fields
	public static readonly AutoTaskBRUnlockMatchReward.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x166BEEC Offset: 0x166BEEC VA: 0x166BEEC
	private static void .cctor() { }

	// RVA: 0x166BF50 Offset: 0x166BF50 VA: 0x166BF50
	public void .ctor() { }

	// RVA: 0x166BF58 Offset: 0x166BF58 VA: 0x166BF58
	internal CommonRewardItemInfo <Do>b__2_0(BaseItemInfo item) { }
}
