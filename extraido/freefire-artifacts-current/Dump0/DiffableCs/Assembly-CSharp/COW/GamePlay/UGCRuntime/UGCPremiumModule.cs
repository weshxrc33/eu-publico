// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCPremiumModule : IUGCModule // TypeDefIndex: 38525
{

	// Fields
	private UGCRuntime m_UGCRuntime; // 0x10
	private UIModelUGCPremium m_PremiumModel; // 0x18
	private int m_Config_ExpireCheckInterval; // 0x20
	private uint m_LastExpireCheckTimeMs; // 0x24
	private bool m_IsVip; // 0x28
	private object[] m_EventArgs; // 0x30

	// Methods

	// RVA: 0x70328A4 Offset: 0x70328A4 VA: 0x70328A4
	public UGCPremiumModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x7032A90 Offset: 0x7032A90 VA: 0x7032A90 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x7032BD4 Offset: 0x7032BD4 VA: 0x7032BD4 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x7032C38 Offset: 0x7032C38 VA: 0x7032C38
	public void OnTickEventHandle() { }

	// RVA: 0x7032E60 Offset: 0x7032E60 VA: 0x7032E60 Slot: 6
	public void Destroy() { }

	// RVA: 0x7032EBC Offset: 0x7032EBC VA: 0x7032EBC
	public bool IsPremium(out FDBLGEFGMIB status) { }

	// RVA: 0x7032F5C Offset: 0x7032F5C VA: 0x7032F5C
	public void OpenPremiumCenter(out FDBLGEFGMIB status) { }

	// RVA: 0x7033078 Offset: 0x7033078 VA: 0x7033078
	public long GetPremiumExpireDate(out FDBLGEFGMIB status) { }

	// RVA: 0x7033138 Offset: 0x7033138 VA: 0x7033138
	public void .ctor() { }
}
