using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Siege
{
	// Token: 0x0200011C RID: 284
	public class MapSiegePOIBrushWidget : BrushWidget
	{
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x00029853 File Offset: 0x00027A53
		private Color _fullColor
		{
			get
			{
				return new Color(0.2784314f, 0.9882353f, 0.44313726f, 1f);
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x0002986E File Offset: 0x00027A6E
		private Color _emptyColor
		{
			get
			{
				return new Color(0.9882353f, 0.2784314f, 0.2784314f, 1f);
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x00029889 File Offset: 0x00027A89
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x00029891 File Offset: 0x00027A91
		public SliderWidget Slider { get; set; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0002989A File Offset: 0x00027A9A
		// (set) Token: 0x06000F05 RID: 3845 RVA: 0x000298A2 File Offset: 0x00027AA2
		public Brush ConstructionBrush { get; set; }

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x000298AB File Offset: 0x00027AAB
		// (set) Token: 0x06000F07 RID: 3847 RVA: 0x000298B3 File Offset: 0x00027AB3
		public Brush NormalBrush { get; set; }

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x000298BC File Offset: 0x00027ABC
		// (set) Token: 0x06000F09 RID: 3849 RVA: 0x000298C4 File Offset: 0x00027AC4
		public Vec2 ScreenPosition { get; set; }

		// Token: 0x06000F0A RID: 3850 RVA: 0x000298CD File Offset: 0x00027ACD
		public MapSiegePOIBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000298E4 File Offset: 0x00027AE4
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			base.ScaledPositionXOffset = this.ScreenPosition.x - base.Size.X / 2f;
			base.ScaledPositionYOffset = this.ScreenPosition.y;
			float valueTo = (float)(this.IsInVisibleRange ? 1 : 0);
			float alphaFactor = MathF.Lerp(base.ReadOnlyBrush.GlobalAlphaFactor, valueTo, dt * 10f, 1E-05f);
			this.SetGlobalAlphaRecursively(alphaFactor);
			base.IsEnabled = false;
			if (this._animState == MapSiegePOIBrushWidget.AnimState.Start)
			{
				this._tickCount++;
				if (this._tickCount > 5)
				{
					this._animState = MapSiegePOIBrushWidget.AnimState.Starting;
				}
			}
			else if (this._animState == MapSiegePOIBrushWidget.AnimState.Starting)
			{
				(this.Slider.Filler as BrushWidget).BrushRenderer.RestartAnimation();
				if (this.QueueIndex == 0)
				{
					this.HammerAnimWidget.BrushRenderer.RestartAnimation();
				}
				this._animState = MapSiegePOIBrushWidget.AnimState.Playing;
			}
			if (!this._isBrushChanged)
			{
				(this.Slider.Filler as BrushWidget).Brush = (this.IsConstructing ? this.ConstructionBrush : this.NormalBrush);
				this._animState = MapSiegePOIBrushWidget.AnimState.Start;
				this._isBrushChanged = true;
			}
			if (!this.IsConstructing)
			{
				this.UpdateColorOfSlider();
			}
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x00029A20 File Offset: 0x00027C20
		protected override void OnMousePressed()
		{
			base.OnMousePressed();
			this.IsPOISelected = true;
			base.EventFired("OnSelection", Array.Empty<object>());
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00029A3F File Offset: 0x00027C3F
		protected override void OnHoverBegin()
		{
			base.OnHoverBegin();
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00029A47 File Offset: 0x00027C47
		protected override void OnHoverEnd()
		{
			base.OnHoverEnd();
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00029A50 File Offset: 0x00027C50
		private void SetMachineTypeIcon(int machineType)
		{
			string text = "SPGeneral\\MapSiege\\";
			switch (machineType)
			{
			case 0:
				text += "wall";
				break;
			case 1:
				text += "broken_wall";
				break;
			case 2:
				text += "ballista";
				break;
			case 3:
				text += "trebuchet";
				break;
			case 4:
				text += "ladder";
				break;
			case 5:
				text += "ram";
				break;
			case 6:
				text += "tower";
				break;
			case 7:
				text += "mangonel";
				break;
			default:
				text += "fallback";
				break;
			}
			this.MachineTypeIconWidget.Sprite = base.Context.SpriteData.GetSprite(text);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00029B24 File Offset: 0x00027D24
		private void UpdateColorOfSlider()
		{
			(this.Slider.Filler as BrushWidget).Brush.Color = Color.Lerp(this._emptyColor, this._fullColor, this.Slider.ValueFloat / this.Slider.MaxValueFloat);
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00029B73 File Offset: 0x00027D73
		// (set) Token: 0x06000F12 RID: 3858 RVA: 0x00029B7B File Offset: 0x00027D7B
		public MapSiegeConstructionControllerWidget ConstructionControllerWidget
		{
			get
			{
				return this._constructionControllerWidget;
			}
			set
			{
				if (this._constructionControllerWidget != value)
				{
					this._constructionControllerWidget = value;
				}
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00029B8D File Offset: 0x00027D8D
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x00029B95 File Offset: 0x00027D95
		public bool IsPlayerSidePOI
		{
			get
			{
				return this._isPlayerSidePOI;
			}
			set
			{
				if (this._isPlayerSidePOI != value)
				{
					this._isPlayerSidePOI = value;
				}
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x00029BA7 File Offset: 0x00027DA7
		// (set) Token: 0x06000F16 RID: 3862 RVA: 0x00029BAF File Offset: 0x00027DAF
		public bool IsInVisibleRange
		{
			get
			{
				return this._isInVisibleRange;
			}
			set
			{
				if (this._isInVisibleRange != value)
				{
					this._isInVisibleRange = value;
				}
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00029BC1 File Offset: 0x00027DC1
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x00029BC9 File Offset: 0x00027DC9
		public bool IsPOISelected
		{
			get
			{
				return this._isPOISelected;
			}
			set
			{
				if (this._isPOISelected != value)
				{
					this._isPOISelected = value;
					this.ConstructionControllerWidget.SetCurrentPOIWidget(value ? this : null);
				}
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00029BED File Offset: 0x00027DED
		// (set) Token: 0x06000F1A RID: 3866 RVA: 0x00029BF5 File Offset: 0x00027DF5
		public bool IsConstructing
		{
			get
			{
				return this._isConstructing;
			}
			set
			{
				if (this._isConstructing != value)
				{
					this._isConstructing = value;
					this._isBrushChanged = false;
					this._animState = MapSiegePOIBrushWidget.AnimState.Idle;
				}
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00029C15 File Offset: 0x00027E15
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x00029C1D File Offset: 0x00027E1D
		public int MachineType
		{
			get
			{
				return this._machineType;
			}
			set
			{
				if (this._machineType != value)
				{
					this._machineType = value;
					this.SetMachineTypeIcon(value);
				}
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00029C36 File Offset: 0x00027E36
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00029C3E File Offset: 0x00027E3E
		public int QueueIndex
		{
			get
			{
				return this._queueIndex;
			}
			set
			{
				if (this._queueIndex != value)
				{
					this._queueIndex = value;
					this._animState = MapSiegePOIBrushWidget.AnimState.Start;
					this._tickCount = 0;
				}
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x00029C5E File Offset: 0x00027E5E
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x00029C66 File Offset: 0x00027E66
		public Widget MachineTypeIconWidget
		{
			get
			{
				return this._machineTypeIconWidget;
			}
			set
			{
				if (this._machineTypeIconWidget != value)
				{
					this._machineTypeIconWidget = value;
				}
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x00029C78 File Offset: 0x00027E78
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x00029C80 File Offset: 0x00027E80
		public BrushWidget HammerAnimWidget
		{
			get
			{
				return this._hammerAnimWidget;
			}
			set
			{
				if (this._hammerAnimWidget != value)
				{
					this._hammerAnimWidget = value;
				}
			}
		}

		// Token: 0x040006D4 RID: 1748
		private MapSiegePOIBrushWidget.AnimState _animState;

		// Token: 0x040006D9 RID: 1753
		private bool _isBrushChanged;

		// Token: 0x040006DA RID: 1754
		private int _tickCount;

		// Token: 0x040006DB RID: 1755
		private bool _isConstructing;

		// Token: 0x040006DC RID: 1756
		private bool _isPlayerSidePOI;

		// Token: 0x040006DD RID: 1757
		private bool _isInVisibleRange;

		// Token: 0x040006DE RID: 1758
		private bool _isPOISelected;

		// Token: 0x040006DF RID: 1759
		private BrushWidget _hammerAnimWidget;

		// Token: 0x040006E0 RID: 1760
		private Widget _machineTypeIconWidget;

		// Token: 0x040006E1 RID: 1761
		private int _machineType = -1;

		// Token: 0x040006E2 RID: 1762
		private int _queueIndex = -1;

		// Token: 0x040006E3 RID: 1763
		private MapSiegeConstructionControllerWidget _constructionControllerWidget;

		// Token: 0x020001C8 RID: 456
		public enum AnimState
		{
			// Token: 0x04000A2D RID: 2605
			Idle,
			// Token: 0x04000A2E RID: 2606
			Start,
			// Token: 0x04000A2F RID: 2607
			Starting,
			// Token: 0x04000A30 RID: 2608
			Playing
		}
	}
}
