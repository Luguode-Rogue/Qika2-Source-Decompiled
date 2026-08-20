using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets.Hideout
{
	// Token: 0x0200003F RID: 63
	public class MissionStealthFailCounterVM : ViewModel
	{
		// Token: 0x06000432 RID: 1074 RVA: 0x0001178F File Offset: 0x0000F98F
		public MissionStealthFailCounterVM()
		{
			this._countDownTextObject = new TextObject("{=pY8lnL11}Mission will fail in: {SEC}", null);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x000117A8 File Offset: 0x0000F9A8
		public void UpdateFailCounter(float failCounterElapsedTime, float failCounterMaxTime, bool isStealthFailCounterMissionLogicActive)
		{
			this.IsCounterActive = (!BannerlordConfig.HideBattleUI && !MBCommon.IsPaused && isStealthFailCounterMissionLogicActive && failCounterElapsedTime > 0f);
			this.FailCounterMaxTime = failCounterMaxTime;
			if (this.IsCounterActive)
			{
				this.FailCounterElapsedTime = this.FailCounterMaxTime - failCounterElapsedTime;
				this._countDownTextObject.SetTextVariable("SEC", MathF.Ceiling(this.FailCounterElapsedTime));
				this.CountDownText = this._countDownTextObject.ToString();
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00011826 File Offset: 0x0000FA26
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x0001182E File Offset: 0x0000FA2E
		[DataSourceProperty]
		public string CountDownText
		{
			get
			{
				return this._countDownText;
			}
			set
			{
				if (value != this._countDownText)
				{
					this._countDownText = value;
					base.OnPropertyChangedWithValue<string>(value, "CountDownText");
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00011851 File Offset: 0x0000FA51
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00011859 File Offset: 0x0000FA59
		[DataSourceProperty]
		public float FailCounterElapsedTime
		{
			get
			{
				return this._failCounterElapsedTime;
			}
			set
			{
				if (value != this._failCounterElapsedTime)
				{
					this._failCounterElapsedTime = value;
					base.OnPropertyChangedWithValue(value, "FailCounterElapsedTime");
				}
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00011877 File Offset: 0x0000FA77
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x0001187F File Offset: 0x0000FA7F
		[DataSourceProperty]
		public float FailCounterMaxTime
		{
			get
			{
				return this._failCounterMaxTime;
			}
			set
			{
				if (value != this._failCounterMaxTime)
				{
					this._failCounterMaxTime = value;
					base.OnPropertyChangedWithValue(value, "FailCounterMaxTime");
				}
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0001189D File Offset: 0x0000FA9D
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x000118A5 File Offset: 0x0000FAA5
		[DataSourceProperty]
		public bool IsCounterActive
		{
			get
			{
				return this._isCounterActive;
			}
			set
			{
				if (value != this._isCounterActive)
				{
					this._isCounterActive = value;
					base.OnPropertyChangedWithValue(value, "IsCounterActive");
				}
			}
		}

		// Token: 0x04000228 RID: 552
		private TextObject _countDownTextObject;

		// Token: 0x04000229 RID: 553
		private float _failCounterElapsedTime;

		// Token: 0x0400022A RID: 554
		private string _countDownText;

		// Token: 0x0400022B RID: 555
		private float _failCounterMaxTime;

		// Token: 0x0400022C RID: 556
		private bool _isCounterActive;
	}
}
