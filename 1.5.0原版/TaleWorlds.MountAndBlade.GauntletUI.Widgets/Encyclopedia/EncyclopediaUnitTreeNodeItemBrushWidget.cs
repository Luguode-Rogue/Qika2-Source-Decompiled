using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Encyclopedia
{
	// Token: 0x0200015D RID: 349
	public class EncyclopediaUnitTreeNodeItemBrushWidget : BrushWidget
	{
		// Token: 0x06001283 RID: 4739 RVA: 0x000330CE File Offset: 0x000312CE
		public EncyclopediaUnitTreeNodeItemBrushWidget(UIContext context) : base(context)
		{
			this._listItemAddedHandler = new Action<Widget, Widget>(this.OnListItemAdded);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000330EC File Offset: 0x000312EC
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isLinesDirty)
			{
				if (this.ChildContainer.ChildCount == this.LineContainer.ChildCount)
				{
					float num = base.GlobalPosition.X + base.Size.X * 0.5f;
					for (int i = 0; i < this.ChildContainer.ChildCount; i++)
					{
						Widget child = this.ChildContainer.GetChild(i);
						Widget child2 = this.LineContainer.GetChild(i);
						float num2 = child.GlobalPosition.X + child.Size.X * 0.5f;
						bool flag = num > num2;
						child2.SetState(flag ? "Left" : "Right");
						float num3 = MathF.Abs(num - num2);
						child2.ScaledSuggestedWidth = num3;
						child2.ScaledPositionXOffset = (num3 * 0.5f + 5f * base._scaleToUse) * (float)(flag ? -1 : 1);
					}
				}
				this._isLinesDirty = false;
			}
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x000331F8 File Offset: 0x000313F8
		public void OnListItemAdded(Widget parentWidget, Widget addedWidget)
		{
			Widget widget = this.CreateLineWidget();
			if (this.ChildContainer.ChildCount == 1)
			{
				widget.SetState("Straight");
				return;
			}
			this._isLinesDirty = true;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00033230 File Offset: 0x00031430
		private Widget CreateLineWidget()
		{
			BrushWidget brushWidget = new BrushWidget(base.Context)
			{
				WidthSizePolicy = SizePolicy.Fixed,
				HeightSizePolicy = SizePolicy.StretchToParent,
				Brush = this.LineBrush
			};
			brushWidget.SuggestedWidth = (float)brushWidget.ReadOnlyBrush.Sprite.Width;
			brushWidget.SuggestedHeight = (float)brushWidget.ReadOnlyBrush.Sprite.Height;
			brushWidget.HorizontalAlignment = HorizontalAlignment.Center;
			brushWidget.AddState("Left");
			brushWidget.AddState("Right");
			brushWidget.AddState("Straight");
			this.LineContainer.AddChild(brushWidget);
			return brushWidget;
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x000332C6 File Offset: 0x000314C6
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x000332CE File Offset: 0x000314CE
		[Editor(false)]
		public bool IsAlternativeUpgrade
		{
			get
			{
				return this._isAlternativeUpgrade;
			}
			set
			{
				if (value != this._isAlternativeUpgrade)
				{
					this._isAlternativeUpgrade = value;
					base.OnPropertyChanged(value, "IsAlternativeUpgrade");
				}
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x000332EC File Offset: 0x000314EC
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x000332F4 File Offset: 0x000314F4
		[Editor(false)]
		public ListPanel ChildContainer
		{
			get
			{
				return this._childContainer;
			}
			set
			{
				if (this._childContainer != value)
				{
					ListPanel childContainer = this._childContainer;
					if (childContainer != null)
					{
						childContainer.ItemAddEventHandlers.Remove(this._listItemAddedHandler);
					}
					this._childContainer = value;
					base.OnPropertyChanged<ListPanel>(value, "ChildContainer");
					ListPanel childContainer2 = this._childContainer;
					if (childContainer2 == null)
					{
						return;
					}
					childContainer2.ItemAddEventHandlers.Add(this._listItemAddedHandler);
				}
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x00033355 File Offset: 0x00031555
		// (set) Token: 0x0600128C RID: 4748 RVA: 0x0003335D File Offset: 0x0003155D
		[Editor(false)]
		public Widget LineContainer
		{
			get
			{
				return this._lineContainer;
			}
			set
			{
				if (this._lineContainer != value)
				{
					this._lineContainer = value;
					base.OnPropertyChanged<Widget>(value, "LineContainer");
				}
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x0003337B File Offset: 0x0003157B
		// (set) Token: 0x0600128E RID: 4750 RVA: 0x00033383 File Offset: 0x00031583
		[Editor(false)]
		public Brush LineBrush
		{
			get
			{
				return this._lineBrush;
			}
			set
			{
				if (this._lineBrush != value)
				{
					this._lineBrush = value;
					base.OnPropertyChanged<Brush>(value, "LineBrush");
				}
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x000333A1 File Offset: 0x000315A1
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x000333A9 File Offset: 0x000315A9
		[Editor(false)]
		public Brush AlternateLineBrush
		{
			get
			{
				return this._alternateLineBrush;
			}
			set
			{
				if (this._alternateLineBrush != value)
				{
					this._alternateLineBrush = value;
					base.OnPropertyChanged<Brush>(value, "AlternateLineBrush");
				}
			}
		}

		// Token: 0x04000866 RID: 2150
		private Action<Widget, Widget> _listItemAddedHandler;

		// Token: 0x04000867 RID: 2151
		private bool _isLinesDirty;

		// Token: 0x04000868 RID: 2152
		private bool _isAlternativeUpgrade;

		// Token: 0x04000869 RID: 2153
		private ListPanel _childContainer;

		// Token: 0x0400086A RID: 2154
		private Widget _lineContainer;

		// Token: 0x0400086B RID: 2155
		private Brush _lineBrush;

		// Token: 0x0400086C RID: 2156
		private Brush _alternateLineBrush;
	}
}
