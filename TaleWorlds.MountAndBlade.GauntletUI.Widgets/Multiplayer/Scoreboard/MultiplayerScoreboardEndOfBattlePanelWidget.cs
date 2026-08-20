using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Scoreboard
{
	// Token: 0x02000092 RID: 146
	public class MultiplayerScoreboardEndOfBattlePanelWidget : Widget
	{
		// Token: 0x06000801 RID: 2049 RVA: 0x00017668 File Offset: 0x00015868
		public MultiplayerScoreboardEndOfBattlePanelWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0001767C File Offset: 0x0001587C
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._isFinished || !this._isStarted)
			{
				return;
			}
			this._timePassed += dt;
			if (this._timePassed >= this.SecondDelay)
			{
				this._isFinished = true;
				this.SetState("Opened");
				base.Context.TwoDimensionContext.PlaySound(this._openedSoundEvent);
				return;
			}
			if (this._timePassed >= this.FirstDelay && !this._isPreStateFinished)
			{
				this._isPreStateFinished = true;
				this.SetState("PreOpened");
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0001770E File Offset: 0x0001590E
		public void StartAnimation()
		{
			this._isStarted = true;
			this._isFinished = false;
			this._isPreStateFinished = false;
			this._timePassed = 0f;
			base.AddState("PreOpened");
			base.AddState("Opened");
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00017746 File Offset: 0x00015946
		private void Reset()
		{
			this._isStarted = false;
			this._isPreStateFinished = false;
			this._isFinished = false;
			this.SetState("Default");
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00017768 File Offset: 0x00015968
		private void AvailableUpdated()
		{
			if (this.IsAvailable)
			{
				this.StartAnimation();
				return;
			}
			this.Reset();
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0001777F File Offset: 0x0001597F
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x00017787 File Offset: 0x00015987
		[Editor(false)]
		public bool IsAvailable
		{
			get
			{
				return this._isAvailable;
			}
			set
			{
				if (value != this._isAvailable)
				{
					this._isAvailable = value;
					base.OnPropertyChanged(value, "IsAvailable");
					this.AvailableUpdated();
				}
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x000177AB File Offset: 0x000159AB
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x000177B3 File Offset: 0x000159B3
		[Editor(false)]
		public float FirstDelay
		{
			get
			{
				return this._firstDelay;
			}
			set
			{
				if (value != this._firstDelay)
				{
					this._firstDelay = value;
					base.OnPropertyChanged(value, "FirstDelay");
				}
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x000177D1 File Offset: 0x000159D1
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x000177D9 File Offset: 0x000159D9
		[Editor(false)]
		public float SecondDelay
		{
			get
			{
				return this._secondDelay;
			}
			set
			{
				if (value != this._secondDelay)
				{
					this._secondDelay = value;
					base.OnPropertyChanged(value, "SecondDelay");
				}
			}
		}

		// Token: 0x0400038C RID: 908
		private bool _isStarted;

		// Token: 0x0400038D RID: 909
		private bool _isPreStateFinished;

		// Token: 0x0400038E RID: 910
		private bool _isFinished;

		// Token: 0x0400038F RID: 911
		private float _timePassed;

		// Token: 0x04000390 RID: 912
		private string _openedSoundEvent = "panels/scoreboard_flags";

		// Token: 0x04000391 RID: 913
		private bool _isAvailable;

		// Token: 0x04000392 RID: 914
		private float _firstDelay;

		// Token: 0x04000393 RID: 915
		private float _secondDelay;
	}
}
