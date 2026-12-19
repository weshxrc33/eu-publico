// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AutoTaskPeriodicUnlockMatchReward : AutoPopupTask // TypeDefIndex: 14591
{

	// Fields
	private bool m_IsPeriodicDone; // 0x10
	private UnlockMatchRewardWndCfg m_CurrentCfg; // 0x18

	// Methods

	// RVA: 0x1661088 Offset: 0x1661088 VA: 0x1661088 Slot: 5
	public override bool Do() { }

	// RVA: 0x166149C Offset: 0x166149C VA: 0x166149C Slot: 6
	public override bool IsDone() { }

	// RVA: 0x1661604 Offset: 0x1661604 VA: 0x1661604 Slot: 4
	public override int[] NeedHttpRequests() { }

	// RVA: 0x16616A4 Offset: 0x16616A4 VA: 0x16616A4
	private void OnUnlockRewardWndClose(RewardWndCfg cfg) { }

	// RVA: 0x1661720 Offset: 0x1661720 VA: 0x1661720
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14590
{

	// Fields
	public static readonly AutoTaskPeriodicUnlockMatchReward.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x1661728 Offset: 0x1661728 VA: 0x1661728
	private static void .cctor() { }

	// RVA: 0x166178C Offset: 0x166178C VA: 0x166178C
	public void .ctor() { }

	// RVA: 0x1661794 Offset: 0x1661794 VA: 0x1661794
	internal CommonRewardItemInfo <Do>b__2_0(BaseItemInfo item) { }
}
