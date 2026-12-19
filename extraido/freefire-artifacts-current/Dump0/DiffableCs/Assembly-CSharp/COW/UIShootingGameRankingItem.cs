// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIShootingGameRankingItem : MonoBehaviour // TypeDefIndex: 23474
{

	// Fields
	public UILabel Rank; // 0x20
	public UILabel PlayerName; // 0x28
	public UILabel Score; // 0x30
	public UILabel Timelabel; // 0x38
	public UISprite BG; // 0x40
	public float CreateTime; // 0x48

	// Methods

	// RVA: 0x3FDB360 Offset: 0x3FDB360 VA: 0x3FDB360
	public void SetData(int rank, string nickName, uint score, float createTime, float delTime, bool needFormatTime) { }

	// RVA: 0x3FDB500 Offset: 0x3FDB500 VA: 0x3FDB500
	private void FormatTime(uint score) { }

	// RVA: 0x3FDB648 Offset: 0x3FDB648 VA: 0x3FDB648
	public void SetTimeTxt(float time) { }

	// RVA: 0x3FDB814 Offset: 0x3FDB814 VA: 0x3FDB814
	public void .ctor() { }
}
