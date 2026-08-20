using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FlagMarker.Targets
{
	// Token: 0x0200009A RID: 154
	public abstract class MissionMarkerTargetVM : ViewModel
	{
		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000F0B RID: 3851
		public abstract Vec3 WorldPosition { get; }

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000F0C RID: 3852
		protected abstract float HeightOffset { get; }

		// Token: 0x06000F0D RID: 3853 RVA: 0x0002E6E4 File Offset: 0x0002C8E4
		public MissionMarkerTargetVM(MissionMarkerType markerType)
		{
			this.MissionMarkerType = markerType;
			this.MarkerType = (int)markerType;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0002E6FC File Offset: 0x0002C8FC
		public virtual void UpdateScreenPosition(Camera missionCamera)
		{
			float a = -100f;
			float b = -100f;
			float num = 0f;
			Vec3 worldPosition = this.WorldPosition;
			worldPosition.z += this.HeightOffset;
			MBWindowManager.WorldToScreenInsideUsableArea(missionCamera, worldPosition, ref a, ref b, ref num);
			if (num > 0f)
			{
				this.ScreenPosition = new Vec2(a, b);
				this.Distance = (int)(this.WorldPosition - missionCamera.Position).Length;
				return;
			}
			this.Distance = -1;
			this.ScreenPosition = new Vec2(-100f, -100f);
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0002E794 File Offset: 0x0002C994
		protected void RefreshColor(uint color, uint color2)
		{
			if (color != 0U)
			{
				string text = color.ToString("X");
				char c = text[0];
				char c2 = text[1];
				text = text.Remove(0, 2);
				text = text.Add(c.ToString() + c2.ToString(), false);
				this.Color = "#" + text;
			}
			else
			{
				this.Color = "#FFFFFFFF";
			}
			if (color2 != 0U)
			{
				string text2 = color2.ToString("X");
				char c3 = text2[0];
				char c4 = text2[1];
				text2 = text2.Remove(0, 2);
				text2 = text2.Add(c3.ToString() + c4.ToString(), false);
				this.Color2 = "#" + text2;
				return;
			}
			this.Color2 = "#FFFFFFFF";
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x0002E866 File Offset: 0x0002CA66
		// (set) Token: 0x06000F11 RID: 3857 RVA: 0x0002E86E File Offset: 0x0002CA6E
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value.x != this._screenPosition.x || value.y != this._screenPosition.y)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x0002E8A9 File Offset: 0x0002CAA9
		// (set) Token: 0x06000F13 RID: 3859 RVA: 0x0002E8B1 File Offset: 0x0002CAB1
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x0002E8D4 File Offset: 0x0002CAD4
		// (set) Token: 0x06000F15 RID: 3861 RVA: 0x0002E8DC File Offset: 0x0002CADC
		[DataSourceProperty]
		public int Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (value != this._distance)
				{
					this._distance = value;
					base.OnPropertyChangedWithValue(value, "Distance");
				}
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x0002E8FA File Offset: 0x0002CAFA
		// (set) Token: 0x06000F17 RID: 3863 RVA: 0x0002E902 File Offset: 0x0002CB02
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x0002E920 File Offset: 0x0002CB20
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x0002E928 File Offset: 0x0002CB28
		[DataSourceProperty]
		public string Color
		{
			get
			{
				return this._color;
			}
			set
			{
				if (value != this._color)
				{
					this._color = value;
					base.OnPropertyChangedWithValue<string>(value, "Color");
				}
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0002E94B File Offset: 0x0002CB4B
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x0002E953 File Offset: 0x0002CB53
		[DataSourceProperty]
		public string Color2
		{
			get
			{
				return this._color2;
			}
			set
			{
				if (value != this._color2)
				{
					this._color2 = value;
					base.OnPropertyChangedWithValue<string>(value, "Color2");
				}
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x0002E976 File Offset: 0x0002CB76
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x0002E97E File Offset: 0x0002CB7E
		[DataSourceProperty]
		public int MarkerType
		{
			get
			{
				return this._markerType;
			}
			set
			{
				if (value != this._markerType)
				{
					this._markerType = value;
					base.OnPropertyChangedWithValue(value, "MarkerType");
				}
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x0002E99C File Offset: 0x0002CB9C
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x0002E9A4 File Offset: 0x0002CBA4
		[DataSourceProperty]
		public string VisualState
		{
			get
			{
				return this._visualState;
			}
			set
			{
				if (value != this._visualState)
				{
					this._visualState = value;
					base.OnPropertyChangedWithValue<string>(value, "VisualState");
				}
			}
		}

		// Token: 0x040006F0 RID: 1776
		public readonly MissionMarkerType MissionMarkerType;

		// Token: 0x040006F1 RID: 1777
		private Vec2 _screenPosition;

		// Token: 0x040006F2 RID: 1778
		private int _distance;

		// Token: 0x040006F3 RID: 1779
		private string _name;

		// Token: 0x040006F4 RID: 1780
		private bool _isEnabled;

		// Token: 0x040006F5 RID: 1781
		private string _color;

		// Token: 0x040006F6 RID: 1782
		private string _color2;

		// Token: 0x040006F7 RID: 1783
		private int _markerType;

		// Token: 0x040006F8 RID: 1784
		private string _visualState;
	}
}
