// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICarouselTickManager : MonoBehaviour // TypeDefIndex: 19953
{

	// Fields
	public UIProgressBar ProgressBar; // 0x20
	private List<UICarouselTickData> m_ListDatas; // 0x28
	private List<float> m_TimePreSum; // 0x30
	private int m_CurIndex; // 0x38
	private int m_CurCycles; // 0x3C
	private float m_TickTime; // 0x40
	private bool m_Start; // 0x44
	private bool m_Inited; // 0x45

	// Methods

	// RVA: 0x2E6D89C Offset: 0x2E6D89C VA: 0x2E6D89C
	public void SetCarouselData(List<UICarouselTickData> datas) { }

	// RVA: 0x2E6DBC4 Offset: 0x2E6DBC4 VA: 0x2E6DBC4
	public void TickPause() { }

	[IDTag(0)]
	// RVA: 0x2E6DC30 Offset: 0x2E6DC30 VA: 0x2E6DC30
	public void TickStart() { }

	[IDTag(1)]
	// RVA: 0x2E6DC9C Offset: 0x2E6DC9C VA: 0x2E6DC9C
	public void TickStart(int index, bool needInvokeCallBack = true) { }

	// RVA: 0x2E6DE08 Offset: 0x2E6DE08 VA: 0x2E6DE08
	public void SysnTickIndex(int index) { }

	// RVA: 0x2E6D9C8 Offset: 0x2E6D9C8 VA: 0x2E6D9C8
	private void CalculateTimePreSumFromDatas() { }

	// RVA: 0x2E6DF04 Offset: 0x2E6DF04 VA: 0x2E6DF04
	private void Tick() { }

	// RVA: 0x2E6E1D8 Offset: 0x2E6E1D8 VA: 0x2E6E1D8
	private void Update() { }

	// RVA: 0x2E6E25C Offset: 0x2E6E25C VA: 0x2E6E25C
	public void .ctor() { }
}
