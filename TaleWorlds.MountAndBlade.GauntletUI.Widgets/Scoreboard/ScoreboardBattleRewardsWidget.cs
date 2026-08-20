using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Scoreboard
{
	// Token: 0x02000055 RID: 85
	public class ScoreboardBattleRewardsWidget : Widget
	{
		// Token: 0x060004A5 RID: 1189 RVA: 0x0000EA1D File Offset: 0x0000CC1D
		public ScoreboardBattleRewardsWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0000EA3C File Offset: 0x0000CC3C
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._isAnimationActive)
			{
				this.UpdateAnimation(dt);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000EA54 File Offset: 0x0000CC54
		public void StartAnimation()
		{
			this._isAnimationActive = true;
			this._animationTimePassed = 0f;
			this._animationLastItemIndex = -1;
			this.ItemContainer.SetState("Opened");
			for (int i = 0; i < this.ItemContainer.ChildCount; i++)
			{
				Widget child = this.ItemContainer.GetChild(i);
				child.IsVisible = false;
				child.AddState("Opened");
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0000EAC0 File Offset: 0x0000CCC0
		public void Reset()
		{
			for (int i = 0; i < this.ItemContainer.ChildCount; i++)
			{
				this.ItemContainer.GetChild(i).IsVisible = false;
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0000EAF8 File Offset: 0x0000CCF8
		private void UpdateAnimation(float dt)
		{
			if (this._animationTimePassed >= this.AnimationDelay + this.AnimationInterval * (float)this.ItemContainer.ChildCount)
			{
				return;
			}
			if (this._animationTimePassed >= this.AnimationDelay)
			{
				int num = MathF.Floor((this._animationTimePassed - this.AnimationDelay) / this.AnimationInterval);
				if (num != this._animationLastItemIndex && num < this.ItemContainer.ChildCount)
				{
					for (int i = this._animationLastItemIndex + 1; i <= num; i++)
					{
						Widget child = this.ItemContainer.GetChild(i);
						child.IsVisible = true;
						child.SetState("Opened");
					}
				}
			}
			this._animationTimePassed += dt;
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0000EBA5 File Offset: 0x0000CDA5
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0000EBAD File Offset: 0x0000CDAD
		[Editor(false)]
		public float AnimationDelay
		{
			get
			{
				return this._animationDelay;
			}
			set
			{
				if (this._animationDelay != value)
				{
					this._animationDelay = value;
					base.OnPropertyChanged(value, "AnimationDelay");
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000EBCB File Offset: 0x0000CDCB
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x0000EBD3 File Offset: 0x0000CDD3
		[Editor(false)]
		public float AnimationInterval
		{
			get
			{
				return this._animationInterval;
			}
			set
			{
				if (this._animationInterval != value)
				{
					this._animationInterval = value;
					base.OnPropertyChanged(value, "AnimationInterval");
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0000EBF1 File Offset: 0x0000CDF1
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x0000EBF9 File Offset: 0x0000CDF9
		[Editor(false)]
		public Widget ItemContainer
		{
			get
			{
				return this._itemContainer;
			}
			set
			{
				if (this._itemContainer != value)
				{
					this._itemContainer = value;
					base.OnPropertyChanged<Widget>(value, "ItemContainer");
				}
			}
		}

		// Token: 0x040001FA RID: 506
		private bool _isAnimationActive;

		// Token: 0x040001FB RID: 507
		private float _animationTimePassed;

		// Token: 0x040001FC RID: 508
		private int _animationLastItemIndex;

		// Token: 0x040001FD RID: 509
		private float _animationDelay = 1f;

		// Token: 0x040001FE RID: 510
		private float _animationInterval = 0.25f;

		// Token: 0x040001FF RID: 511
		private Widget _itemContainer;
	}
}
