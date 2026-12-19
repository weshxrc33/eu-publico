// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILoadingPlayerInfoItemController : MonoBehaviour // TypeDefIndex: 22524
{

	// Fields
	private UILoadingPlayerInfoItemView m_View; // 0x20
	private const string NAME_ANIM_REFRESH = "FF_CSLoadinginfo_on";
	private uint m_DataType; // 0x28

	// Methods

	// RVA: 0x3B44A0C Offset: 0x3B44A0C VA: 0x3B44A0C
	public void SetView(UILoadingPlayerInfoItemView view) { }

	// RVA: 0x3B446C4 Offset: 0x3B446C4 VA: 0x3B446C4
	public void SetViewData(ELoadingBattleType loadingBattleType, uint dataType, BattleStatsInfo statsInfo, bool showRefreshAnim = false) { }

	// RVA: 0x3B47354 Offset: 0x3B47354 VA: 0x3B47354
	public void .ctor() { }
}
