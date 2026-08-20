using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.MainAgentControlMode
{
	// Token: 0x020000FA RID: 250
	public class MainAgentControlModeParentWidget : Widget
	{
		// Token: 0x06000D38 RID: 3384 RVA: 0x0002452A File Offset: 0x0002272A
		public MainAgentControlModeParentWidget(UIContext context) : base(context)
		{
			this._selectionItems = new List<ButtonWidget>();
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0002454C File Offset: 0x0002274C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isSelectionItemsDirty && this._selectionItems != null && !string.IsNullOrEmpty(this.ChildItemId))
			{
				this.UnregisterChildEvents();
				this._selectionItems = this._controlModesList.FindChildrenWithId<ButtonWidget>(this.ChildItemId, true);
				this.RegisterChildEvents();
				this._isSelectionItemsDirty = false;
			}
			this.AnimationTick(dt);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x000245AF File Offset: 0x000227AF
		private void OnControlModesListUpdated(Widget widget, string eventName, object[] args)
		{
			if (eventName == "ItemAdd" || eventName == "ItemRemove")
			{
				this._isSelectionItemsDirty = true;
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x000245D2 File Offset: 0x000227D2
		private void OnControlItemUpdated(PropertyOwnerObject widget, string propertyName, bool value)
		{
			if (propertyName == "IsSelected" && !this.IsActive)
			{
				this.StartIndicatorAnimation();
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x000245EF File Offset: 0x000227EF
		private void StartIndicatorAnimation()
		{
			this._animationTimer = 0f;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x000245FC File Offset: 0x000227FC
		private void AnimationTick(float dt)
		{
			if (this.SelectionIndicatorWidget == null)
			{
				return;
			}
			if (this._animationTimer < this.AnimationFirstStepDuration + this.AnimationSecondStepDuration)
			{
				float num = (this._animationTimer < this.AnimationFirstStepDuration) ? (this._animationTimer / this.AnimationFirstStepDuration) : ((this._animationTimer - this.AnimationFirstStepDuration) / this.AnimationSecondStepDuration);
				num = Mathf.Clamp(num, 0f, 1f);
				float end = (this._animationTimer < this.AnimationFirstStepDuration) ? 1f : 0f;
				float alphaFactor = Mathf.Lerp((this._animationTimer < this.AnimationFirstStepDuration) ? 0f : 1f, end, num);
				this.SelectionIndicatorWidget.SetGlobalAlphaRecursively(alphaFactor);
				this._animationTimer += dt;
				return;
			}
			if (this.SelectionIndicatorWidget.AlphaFactor > 0f)
			{
				this.SelectionIndicatorWidget.SetGlobalAlphaRecursively(0f);
			}
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x000246E8 File Offset: 0x000228E8
		private void RegisterChildEvents()
		{
			for (int i = 0; i < this._selectionItems.Count; i++)
			{
				this._selectionItems[i].boolPropertyChanged += this.OnControlItemUpdated;
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00024728 File Offset: 0x00022928
		private void UnregisterChildEvents()
		{
			for (int i = 0; i < this._selectionItems.Count; i++)
			{
				this._selectionItems[i].boolPropertyChanged -= this.OnControlItemUpdated;
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00024768 File Offset: 0x00022968
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x00024770 File Offset: 0x00022970
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (value != this._isActive)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
				}
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0002478E File Offset: 0x0002298E
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00024796 File Offset: 0x00022996
		public float AnimationFirstStepDuration
		{
			get
			{
				return this._animationFirstStepDuration;
			}
			set
			{
				if (value != this._animationFirstStepDuration)
				{
					this._animationFirstStepDuration = value;
					base.OnPropertyChanged(value, "AnimationFirstStepDuration");
				}
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x000247B4 File Offset: 0x000229B4
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x000247BC File Offset: 0x000229BC
		public float AnimationSecondStepDuration
		{
			get
			{
				return this._animationSecondStepDuration;
			}
			set
			{
				if (value != this._animationSecondStepDuration)
				{
					this._animationSecondStepDuration = value;
					base.OnPropertyChanged(value, "AnimationSecondStepDuration");
				}
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x000247DA File Offset: 0x000229DA
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x000247E2 File Offset: 0x000229E2
		public string ChildItemId
		{
			get
			{
				return this._childItemId;
			}
			set
			{
				if (value != this._childItemId)
				{
					this._childItemId = value;
					base.OnPropertyChanged<string>(value, "ChildItemId");
				}
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00024805 File Offset: 0x00022A05
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00024810 File Offset: 0x00022A10
		public ListPanel ControlModesList
		{
			get
			{
				return this._controlModesList;
			}
			set
			{
				if (value != this._controlModesList)
				{
					if (this._controlModesList != null)
					{
						this._controlModesList.EventFire -= this.OnControlModesListUpdated;
					}
					this._controlModesList = value;
					base.OnPropertyChanged<ListPanel>(value, "ControlModesList");
					if (this._controlModesList != null)
					{
						this._controlModesList.EventFire += this.OnControlModesListUpdated;
					}
					this._isSelectionItemsDirty = true;
				}
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0002487E File Offset: 0x00022A7E
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x00024886 File Offset: 0x00022A86
		public Widget SelectionIndicatorWidget
		{
			get
			{
				return this._selectionIndicatorWidget;
			}
			set
			{
				if (value != this._selectionIndicatorWidget)
				{
					this._selectionIndicatorWidget = value;
					base.OnPropertyChanged<Widget>(value, "SelectionIndicatorWidget");
				}
			}
		}

		// Token: 0x040005FA RID: 1530
		private List<ButtonWidget> _selectionItems;

		// Token: 0x040005FB RID: 1531
		private float _animationTimer = float.MaxValue;

		// Token: 0x040005FC RID: 1532
		private bool _isSelectionItemsDirty;

		// Token: 0x040005FD RID: 1533
		private bool _isActive;

		// Token: 0x040005FE RID: 1534
		private float _animationFirstStepDuration;

		// Token: 0x040005FF RID: 1535
		private float _animationSecondStepDuration;

		// Token: 0x04000600 RID: 1536
		private string _childItemId;

		// Token: 0x04000601 RID: 1537
		private ListPanel _controlModesList;

		// Token: 0x04000602 RID: 1538
		private Widget _selectionIndicatorWidget;
	}
}
