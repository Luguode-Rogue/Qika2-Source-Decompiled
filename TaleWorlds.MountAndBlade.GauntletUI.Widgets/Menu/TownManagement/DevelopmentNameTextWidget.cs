using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x0200010A RID: 266
	public class DevelopmentNameTextWidget : TextWidget
	{
		// Token: 0x06000E3B RID: 3643 RVA: 0x000275C0 File Offset: 0x000257C0
		public DevelopmentNameTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000275DB File Offset: 0x000257DB
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this.IsInQueue)
			{
				this.SetState(base.ParentWidget.CurrentState);
			}
			else
			{
				this.SetState("Selected");
			}
			this.HandleAnim(dt);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00027614 File Offset: 0x00025814
		private void HandleAnim(float dt)
		{
			switch (this._currentState)
			{
			case DevelopmentNameTextWidget.AnimState.Start:
				this._currentAlphaTarget = 0f;
				this._currentState = DevelopmentNameTextWidget.AnimState.DownName;
				break;
			case DevelopmentNameTextWidget.AnimState.DownName:
				if ((double)base.ReadOnlyBrush.TextAlphaFactor < 0.01)
				{
					this._currentAlphaTarget = 1f;
					base.Text = this.MaxText;
					this._currentState = DevelopmentNameTextWidget.AnimState.UpMax;
				}
				break;
			case DevelopmentNameTextWidget.AnimState.UpMax:
				if ((double)base.ReadOnlyBrush.TextAlphaFactor > 0.99)
				{
					this._currentAlphaTarget = 0f;
					this._currentState = DevelopmentNameTextWidget.AnimState.StayMax;
					this._stayMaxTotalTime = 0f;
				}
				break;
			case DevelopmentNameTextWidget.AnimState.StayMax:
				this._stayMaxTotalTime += dt;
				if (this._stayMaxTotalTime >= this.MaxTextStayTime)
				{
					this._currentAlphaTarget = 0f;
					this._currentState = DevelopmentNameTextWidget.AnimState.DownMax;
				}
				break;
			case DevelopmentNameTextWidget.AnimState.DownMax:
				if ((double)base.ReadOnlyBrush.TextAlphaFactor < 0.01)
				{
					this._currentAlphaTarget = 1f;
					this._currentState = DevelopmentNameTextWidget.AnimState.UpName;
					base.Text = this.NameText;
				}
				break;
			case DevelopmentNameTextWidget.AnimState.UpName:
				if ((double)base.ReadOnlyBrush.TextAlphaFactor > 0.99)
				{
					this._currentState = DevelopmentNameTextWidget.AnimState.Idle;
					base.Text = this.NameText;
				}
				break;
			}
			if (this._currentState != DevelopmentNameTextWidget.AnimState.Idle && this._currentState != DevelopmentNameTextWidget.AnimState.StayMax)
			{
				base.Brush.TextAlphaFactor = Mathf.Lerp(base.ReadOnlyBrush.TextAlphaFactor, this._currentAlphaTarget, dt * 15f);
			}
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x000277AC File Offset: 0x000259AC
		public void StartMaxTextAnimation()
		{
			DevelopmentNameTextWidget.AnimState currentState = this._currentState;
			if (currentState > DevelopmentNameTextWidget.AnimState.StayMax)
			{
				int num = currentState - DevelopmentNameTextWidget.AnimState.DownMax;
				this._currentState = DevelopmentNameTextWidget.AnimState.Start;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x000277D1 File Offset: 0x000259D1
		// (set) Token: 0x06000E40 RID: 3648 RVA: 0x000277D9 File Offset: 0x000259D9
		[Editor(false)]
		public string MaxText
		{
			get
			{
				return this._maxText;
			}
			set
			{
				if (this._maxText != value)
				{
					this._maxText = value;
					base.OnPropertyChanged<string>(value, "MaxText");
				}
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x000277FC File Offset: 0x000259FC
		// (set) Token: 0x06000E42 RID: 3650 RVA: 0x00027804 File Offset: 0x00025A04
		[Editor(false)]
		public float MaxTextStayTime
		{
			get
			{
				return this._maxTextStayTime;
			}
			set
			{
				if (this._maxTextStayTime != value)
				{
					this._maxTextStayTime = value;
					base.OnPropertyChanged(value, "MaxTextStayTime");
				}
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00027822 File Offset: 0x00025A22
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x0002782A File Offset: 0x00025A2A
		[Editor(false)]
		public string NameText
		{
			get
			{
				return this._nameText;
			}
			set
			{
				if (this._nameText != value)
				{
					this._nameText = value;
					base.OnPropertyChanged<string>(value, "NameText");
					base.Text = this.NameText;
				}
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x00027859 File Offset: 0x00025A59
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x00027861 File Offset: 0x00025A61
		[Editor(false)]
		public bool IsInQueue
		{
			get
			{
				return this._isInQueue;
			}
			set
			{
				if (this._isInQueue != value)
				{
					this._isInQueue = value;
					base.OnPropertyChanged(value, "IsInQueue");
				}
			}
		}

		// Token: 0x04000672 RID: 1650
		private float _currentAlphaTarget;

		// Token: 0x04000673 RID: 1651
		private float _stayMaxTotalTime;

		// Token: 0x04000674 RID: 1652
		private DevelopmentNameTextWidget.AnimState _currentState = DevelopmentNameTextWidget.AnimState.Idle;

		// Token: 0x04000675 RID: 1653
		private float _maxTextStayTime = 1f;

		// Token: 0x04000676 RID: 1654
		private bool _isInQueue;

		// Token: 0x04000677 RID: 1655
		private string _maxText;

		// Token: 0x04000678 RID: 1656
		private string _nameText;

		// Token: 0x020001C5 RID: 453
		public enum AnimState
		{
			// Token: 0x04000A1E RID: 2590
			Start,
			// Token: 0x04000A1F RID: 2591
			DownName,
			// Token: 0x04000A20 RID: 2592
			UpMax,
			// Token: 0x04000A21 RID: 2593
			StayMax,
			// Token: 0x04000A22 RID: 2594
			DownMax,
			// Token: 0x04000A23 RID: 2595
			UpName,
			// Token: 0x04000A24 RID: 2596
			Idle
		}
	}
}
