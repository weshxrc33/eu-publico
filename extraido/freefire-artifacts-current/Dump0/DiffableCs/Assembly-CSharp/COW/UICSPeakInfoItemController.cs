// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakInfoItemController : MonoBehaviour // TypeDefIndex: 20323
{

	// Fields
	private UICSPeakInfoItemView m_View; // 0x20
	private const string NAME_ANIM_REFRESH = "FF_CSLoadinginfo_on";
	private uint m_DataType; // 0x28

	// Methods

	// RVA: 0x3032CB0 Offset: 0x3032CB0 VA: 0x3032CB0
	public void SetView(UICSPeakInfoItemView view) { }

	// RVA: 0x3032D28 Offset: 0x3032D28 VA: 0x3032D28
	public void SetViewData(ELoadingBattleType loadingBattleType, uint dataType, BattleStatsInfo statsInfo, bool showRefreshAnim = false) { }

	// RVA: 0x3032FB0 Offset: 0x3032FB0 VA: 0x3032FB0
	public void .ctor() { }
}
