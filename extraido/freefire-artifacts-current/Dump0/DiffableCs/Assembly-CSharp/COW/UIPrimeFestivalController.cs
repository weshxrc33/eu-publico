// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeFestivalController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 18277
{

	// Fields
	private UIPrimeFestivalView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private Dictionary<int, Transform> m_Dic4FestivalsPos; // 0xC0
	private Dictionary<int, Transform> m_Dic5FestivalsPos; // 0xC8
	private List<UIPrimeFestivalItemController> m_Ctrls; // 0xD0

	// Methods

	// RVA: 0x26DFF70 Offset: 0x26DFF70 VA: 0x26DFF70
	public static ResourceID GetResourceID() { }

	// RVA: 0x26E001C Offset: 0x26E001C VA: 0x26E001C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26E0C44 Offset: 0x26E0C44 VA: 0x26E0C44 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x26E03C4 Offset: 0x26E03C4 VA: 0x26E03C4
	private void InitFestival() { }

	// RVA: 0x26E0D60 Offset: 0x26E0D60 VA: 0x26E0D60 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26E0E2C Offset: 0x26E0E2C VA: 0x26E0E2C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26E0EB8 Offset: 0x26E0EB8 VA: 0x26E0EB8
	public void .ctor() { }

	// RVA: 0x26E0F70 Offset: 0x26E0F70 VA: 0x26E0F70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26E0F78 Offset: 0x26E0F78 VA: 0x26E0F78
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18276
{

	// Fields
	public static readonly UIPrimeFestivalController.<>c <>9; // 0x0
	public static Comparison<PrimeFestivalDesc> <>9__8_0; // 0x8

	// Methods

	// RVA: 0x26E0F80 Offset: 0x26E0F80 VA: 0x26E0F80
	private static void .cctor() { }

	// RVA: 0x26E0FE4 Offset: 0x26E0FE4 VA: 0x26E0FE4
	public void .ctor() { }

	// RVA: 0x26E0FEC Offset: 0x26E0FEC VA: 0x26E0FEC
	internal int <InitFestival>b__8_0(PrimeFestivalDesc x, PrimeFestivalDesc y) { }
}
