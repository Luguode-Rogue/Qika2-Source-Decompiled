using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000B5 RID: 181
	public class MultiplayerArmoryCosmeticsSectionWidget : Widget
	{
		// Token: 0x06000973 RID: 2419 RVA: 0x0001ABEA File Offset: 0x00018DEA
		public MultiplayerArmoryCosmeticsSectionWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0001ABF4 File Offset: 0x00018DF4
		private void AnimateTauntAssignmentStates(float dt)
		{
			this._tauntAssignmentStateTimer += dt;
			float amount;
			if (this._tauntAssignmentStateTimer < this.TauntAssignmentStateAnimationDuration)
			{
				amount = this._tauntAssignmentStateTimer / this.TauntAssignmentStateAnimationDuration;
				base.EventManager.AddLateUpdateAction(this, new Action<float>(this.AnimateTauntAssignmentStates), 1);
			}
			else
			{
				amount = 1f;
			}
			float valueFrom = this.IsTauntAssignmentActive ? 1f : this.TauntAssignmentStateAlpha;
			float valueTo = this.IsTauntAssignmentActive ? this.TauntAssignmentStateAlpha : 1f;
			float alpha = MathF.Lerp(valueFrom, valueTo, amount, 1E-05f);
			this.SetWidgetAlpha(this.TopSectionParent, alpha);
			this.SetWidgetAlpha(this.BottomSectionParent, alpha);
			this.SetWidgetAlpha(this.SortControlsParent, alpha);
			this.SetWidgetAlpha(this.CategorySeparatorWidget, alpha);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0001ACB8 File Offset: 0x00018EB8
		private void SetWidgetAlpha(Widget widget, float alpha)
		{
			if (widget != null)
			{
				widget.IsVisible = (alpha != 0f);
				widget.SetGlobalAlphaRecursively(alpha);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0001ACD5 File Offset: 0x00018ED5
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0001ACE0 File Offset: 0x00018EE0
		public bool IsTauntAssignmentActive
		{
			get
			{
				return this._isTauntAssignmentActive;
			}
			set
			{
				if (value != this._isTauntAssignmentActive)
				{
					this._isTauntAssignmentActive = value;
					base.OnPropertyChanged(value, "IsTauntAssignmentActive");
					this._tauntAssignmentStateTimer = 0f;
					base.EventManager.AddLateUpdateAction(this, new Action<float>(this.AnimateTauntAssignmentStates), 1);
				}
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0001AD2D File Offset: 0x00018F2D
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0001AD35 File Offset: 0x00018F35
		public float TauntAssignmentStateAnimationDuration
		{
			get
			{
				return this._tauntAssignmentStateAnimationDuration;
			}
			set
			{
				if (value != this._tauntAssignmentStateAnimationDuration)
				{
					this._tauntAssignmentStateAnimationDuration = value;
					base.OnPropertyChanged(value, "TauntAssignmentStateAnimationDuration");
				}
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0001AD53 File Offset: 0x00018F53
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0001AD5B File Offset: 0x00018F5B
		public float TauntAssignmentStateAlpha
		{
			get
			{
				return this._tauntAssignmentStateAlpha;
			}
			set
			{
				if (value != this._tauntAssignmentStateAlpha)
				{
					this._tauntAssignmentStateAlpha = value;
					base.OnPropertyChanged(value, "TauntAssignmentStateAlpha");
				}
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0001AD79 File Offset: 0x00018F79
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x0001AD81 File Offset: 0x00018F81
		public Widget TopSectionParent
		{
			get
			{
				return this._topSectionParent;
			}
			set
			{
				if (value != this._topSectionParent)
				{
					this._topSectionParent = value;
					base.OnPropertyChanged<Widget>(value, "TopSectionParent");
				}
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0001AD9F File Offset: 0x00018F9F
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0001ADA7 File Offset: 0x00018FA7
		public Widget BottomSectionParent
		{
			get
			{
				return this._bottomSectionParent;
			}
			set
			{
				if (value != this._bottomSectionParent)
				{
					this._bottomSectionParent = value;
					base.OnPropertyChanged<Widget>(value, "BottomSectionParent");
				}
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0001ADC5 File Offset: 0x00018FC5
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x0001ADCD File Offset: 0x00018FCD
		public Widget SortControlsParent
		{
			get
			{
				return this._sortControlsParent;
			}
			set
			{
				if (value != this._sortControlsParent)
				{
					this._sortControlsParent = value;
					base.OnPropertyChanged<Widget>(value, "SortControlsParent");
				}
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x0001ADEB File Offset: 0x00018FEB
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x0001ADF3 File Offset: 0x00018FF3
		public Widget CategorySeparatorWidget
		{
			get
			{
				return this._categorySeparatorWidget;
			}
			set
			{
				if (value != this._categorySeparatorWidget)
				{
					this._categorySeparatorWidget = value;
					base.OnPropertyChanged<Widget>(value, "CategorySeparatorWidget");
				}
			}
		}

		// Token: 0x04000441 RID: 1089
		private float _tauntAssignmentStateTimer;

		// Token: 0x04000442 RID: 1090
		private bool _isTauntAssignmentActive;

		// Token: 0x04000443 RID: 1091
		private float _tauntAssignmentStateAnimationDuration;

		// Token: 0x04000444 RID: 1092
		private float _tauntAssignmentStateAlpha;

		// Token: 0x04000445 RID: 1093
		private Widget _topSectionParent;

		// Token: 0x04000446 RID: 1094
		private Widget _bottomSectionParent;

		// Token: 0x04000447 RID: 1095
		private Widget _sortControlsParent;

		// Token: 0x04000448 RID: 1096
		private Widget _categorySeparatorWidget;
	}
}
