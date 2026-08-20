using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.ViewModelCollection.Missions.CaptureShip
{
	// Token: 0x0200002F RID: 47
	public class NavalMissionCaptureShipVM : ViewModel
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x000143DE File Offset: 0x000125DE
		public NavalMissionCaptureShipVM(float totalCaptureTime)
		{
			this.MaxTime = totalCaptureTime;
			this.IsCapturing = false;
			this.RefreshValues();
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000143FA File Offset: 0x000125FA
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CaptureShipText = new TextObject("{=5qSIhAfx}Transferring troops and control", null).ToString();
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00014418 File Offset: 0x00012618
		public void UpdateCaptureTimer(float timeLeftToCapture)
		{
			this.IsCapturing = (timeLeftToCapture >= 0f);
			if (this.IsCapturing)
			{
				this.CurrentTime = this.MaxTime - timeLeftToCapture;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00014441 File Offset: 0x00012641
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00014449 File Offset: 0x00012649
		[DataSourceProperty]
		public float MaxTime
		{
			get
			{
				return this._maxTime;
			}
			set
			{
				if (value != this._maxTime)
				{
					this._maxTime = value;
					base.OnPropertyChangedWithValue(value, "MaxTime");
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00014467 File Offset: 0x00012667
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0001446F File Offset: 0x0001266F
		[DataSourceProperty]
		public float CurrentTime
		{
			get
			{
				return this._currentTime;
			}
			set
			{
				if (value != this._currentTime)
				{
					this._currentTime = value;
					base.OnPropertyChangedWithValue(value, "CurrentTime");
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001448D File Offset: 0x0001268D
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x00014495 File Offset: 0x00012695
		[DataSourceProperty]
		public string CaptureShipText
		{
			get
			{
				return this._captureShipText;
			}
			set
			{
				if (value != this._captureShipText)
				{
					this._captureShipText = value;
					base.OnPropertyChangedWithValue<string>(value, "CaptureShipText");
				}
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x000144B8 File Offset: 0x000126B8
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x000144C0 File Offset: 0x000126C0
		[DataSourceProperty]
		public bool IsCapturing
		{
			get
			{
				return this._isCapturing;
			}
			set
			{
				if (value != this._isCapturing)
				{
					this._isCapturing = value;
					base.OnPropertyChangedWithValue(value, "IsCapturing");
				}
			}
		}

		// Token: 0x040001AC RID: 428
		private float _maxTime;

		// Token: 0x040001AD RID: 429
		private float _currentTime;

		// Token: 0x040001AE RID: 430
		private string _captureShipText;

		// Token: 0x040001AF RID: 431
		private bool _isCapturing;
	}
}
