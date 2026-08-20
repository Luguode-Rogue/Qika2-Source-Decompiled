using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.NameMarker
{
	// Token: 0x020000F7 RID: 247
	public class NameMarkerScreenWidget : Widget
	{
		// Token: 0x06000CEC RID: 3308 RVA: 0x0002351B File Offset: 0x0002171B
		public NameMarkerScreenWidget(UIContext context) : base(context)
		{
			this._markers = new List<NameMarkerListPanel>();
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00023530 File Offset: 0x00021730
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			float end = this.IsMarkersEnabled ? this.TargetAlphaValue : 0f;
			float amount = MathF.Clamp(dt * 10f, 0f, 1f);
			base.AlphaFactor = Mathf.Lerp(base.AlphaFactor, end, amount);
			bool flag = this._markers.Count > 0;
			for (int i = 0; i < this._markers.Count; i++)
			{
				this._markers[i].Update(dt);
				flag &= (this._markers[i].TypeVisualWidget.AlphaFactor > 0f);
			}
			if (flag)
			{
				this._markers.Sort((NameMarkerListPanel m1, NameMarkerListPanel m2) => m1.Rect.Left.CompareTo(m2.Rect.Left));
				for (int j = 0; j < this._markers.Count; j++)
				{
					int num = j + 1;
					while (num < this._markers.Count && this._markers[num].Rect.Left - this._markers[j].Rect.Left <= this._markers[j].Rect.Width)
					{
						if (this._markers[j].Rect.IsOverlapping(this._markers[num].Rect))
						{
							this._markers[num].ScaledPositionXOffset += this._markers[j].Rect.Right - this._markers[num].Rect.Left;
							this._markers[num].UpdateRectangle();
						}
						num++;
					}
				}
				NameMarkerListPanel nameMarkerListPanel = null;
				float num2 = 3600f;
				for (int k = 0; k < this._markers.Count; k++)
				{
					if (this._markers[k].IsInScreenBoundaries)
					{
						NameMarkerListPanel nameMarkerListPanel2 = this._markers[k];
						float num3 = base.EventManager.PageSize.X / 2f;
						float num4 = base.EventManager.PageSize.Y / 2f;
						float num5 = Mathf.Abs(num3 - nameMarkerListPanel2.Rect.CenterX);
						float num6 = Mathf.Abs(num4 - nameMarkerListPanel2.Rect.CenterY);
						float num7 = num5 * num5 + num6 * num6;
						if (num7 < num2)
						{
							num2 = num7;
							nameMarkerListPanel = nameMarkerListPanel2;
						}
					}
				}
				if (nameMarkerListPanel != this._lastFocusedWidget)
				{
					if (this._lastFocusedWidget != null)
					{
						this._lastFocusedWidget.IsFocused = false;
					}
					this._lastFocusedWidget = nameMarkerListPanel;
					if (this._lastFocusedWidget != null)
					{
						this._lastFocusedWidget.IsFocused = true;
					}
				}
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00023814 File Offset: 0x00021A14
		private void OnMarkersChanged(Widget widget, string eventName, object[] args)
		{
			NameMarkerListPanel item;
			if (args.Length == 1 && (item = (args[0] as NameMarkerListPanel)) != null)
			{
				if (eventName == "ItemAdd")
				{
					this._markers.Add(item);
					return;
				}
				if (eventName == "ItemRemove")
				{
					this._markers.Remove(item);
				}
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x00023867 File Offset: 0x00021A67
		// (set) Token: 0x06000CF0 RID: 3312 RVA: 0x0002386F File Offset: 0x00021A6F
		public bool IsMarkersEnabled
		{
			get
			{
				return this._isMarkersEnabled;
			}
			set
			{
				if (this._isMarkersEnabled != value)
				{
					this._isMarkersEnabled = value;
					base.OnPropertyChanged(value, "IsMarkersEnabled");
				}
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x0002388D File Offset: 0x00021A8D
		// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x00023895 File Offset: 0x00021A95
		public float TargetAlphaValue
		{
			get
			{
				return this._targetAlphaValue;
			}
			set
			{
				if (this._targetAlphaValue != value)
				{
					this._targetAlphaValue = value;
					base.OnPropertyChanged(value, "TargetAlphaValue");
				}
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x000238B3 File Offset: 0x00021AB3
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x000238BC File Offset: 0x00021ABC
		[Editor(false)]
		public Widget MarkersContainer
		{
			get
			{
				return this._markersContainer;
			}
			set
			{
				if (value != this._markersContainer)
				{
					if (this._markersContainer != null)
					{
						this._markersContainer.EventFire += this.OnMarkersChanged;
					}
					this._markersContainer = value;
					if (this._markersContainer != null)
					{
						this._markersContainer.EventFire += this.OnMarkersChanged;
					}
					base.OnPropertyChanged<Widget>(value, "MarkersContainer");
				}
			}
		}

		// Token: 0x040005D7 RID: 1495
		private const float MinDistanceToFocusSquared = 3600f;

		// Token: 0x040005D8 RID: 1496
		private List<NameMarkerListPanel> _markers;

		// Token: 0x040005D9 RID: 1497
		private NameMarkerListPanel _lastFocusedWidget;

		// Token: 0x040005DA RID: 1498
		private bool _isMarkersEnabled;

		// Token: 0x040005DB RID: 1499
		private float _targetAlphaValue;

		// Token: 0x040005DC RID: 1500
		private Widget _markersContainer;
	}
}
