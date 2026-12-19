// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRankYearChestGrandPrizeReveal_2027Setting : MonoBehaviour // TypeDefIndex: 17354
{

	// Fields
	[Header("Seconds to wait after the intro animation starts before the first round")]
	public float RevealStartDelay; // 0x20
	[Header("Seconds after each flash before the next step")]
	public List<float> FlashIntervals; // 0x28
	[Header("Seconds before the target reward is marked as owned")]
	public float TargetObtainedDelay; // 0x30
	[Header("Seconds to hold on the target reward")]
	public float TargetHoldTime; // 0x34
	[Header("Seconds to hold on the target reward of the last round")]
	public float LastTargetHoldTime; // 0x38

	// Methods

	// RVA: 0x22192D0 Offset: 0x22192D0 VA: 0x22192D0
	public void .ctor() { }
}
