// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DateFormatByDiffRegionDataManager : SingletonModule<DateFormatByDiffRegionDataManager> // TypeDefIndex: 24795
{

	// Fields
	private string m_DateFormatWithYear; // 0x18
	private string m_DateFormatNoYear; // 0x20
	private bool m_HasReverse; // 0x28
	private const string DATE_FORMAT_HMS = " HH:mm:ss";
	private const string DATE_FORMAT_HM = "HH:mm";

	// Properties
	public string LocalDateFormatWithYear { get; }
	public string LocalDateFormatNoYear { get; }
	public bool ReserveMonthAndDay { get; }

	// Methods

	// RVA: 0x44F7AFC Offset: 0x44F7AFC VA: 0x44F7AFC
	public string get_LocalDateFormatWithYear() { }

	// RVA: 0x44F7B5C Offset: 0x44F7B5C VA: 0x44F7B5C
	public string get_LocalDateFormatNoYear() { }

	// RVA: 0x44F7BBC Offset: 0x44F7BBC VA: 0x44F7BBC
	public bool get_ReserveMonthAndDay() { }

	// RVA: 0x44F7C14 Offset: 0x44F7C14 VA: 0x44F7C14 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44F80F8 Offset: 0x44F80F8 VA: 0x44F80F8
	public DateTime GetDateTimeByTimeSpan(double timeSpan) { }

	// RVA: 0x44F81E4 Offset: 0x44F81E4 VA: 0x44F81E4
	public string GetDateStringByTimeSpan(double timeSpan, DateFormatByDiffRegionDataManager.DateFormataType dateType) { }

	// RVA: 0x44F8498 Offset: 0x44F8498 VA: 0x44F8498
	public string GetDateStringByOriginalStr(string originalStr, DateFormatByDiffRegionDataManager.DateFormataType dateType) { }

	// RVA: 0x44F8304 Offset: 0x44F8304 VA: 0x44F8304
	public string GetDateFormat(DateFormatByDiffRegionDataManager.DateFormataType dateType) { }

	// RVA: 0x44F8568 Offset: 0x44F8568 VA: 0x44F8568 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44F85C4 Offset: 0x44F85C4 VA: 0x44F85C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DateFormataType // TypeDefIndex: 24794
{

	// Fields
	public int value__; // 0x0
	public const DateFormatByDiffRegionDataManager.DateFormataType YMD = 0;
	public const DateFormatByDiffRegionDataManager.DateFormataType MD = 1;
	public const DateFormatByDiffRegionDataManager.DateFormataType YMDHMS = 2;
	public const DateFormatByDiffRegionDataManager.DateFormataType MDHMS = 3;
	public const DateFormatByDiffRegionDataManager.DateFormataType HM = 4;
	public const DateFormatByDiffRegionDataManager.DateFormataType MDHM = 5;
	public const DateFormatByDiffRegionDataManager.DateFormataType YMDHM = 6;
}
