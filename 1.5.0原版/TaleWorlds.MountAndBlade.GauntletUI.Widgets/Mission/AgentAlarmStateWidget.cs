using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000D3 RID: 211
	public class AgentAlarmStateWidget : Widget
	{
		// Token: 0x06000ADD RID: 2781 RVA: 0x0001E7B0 File Offset: 0x0001C9B0
		public AgentAlarmStateWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0001E7B9 File Offset: 0x0001C9B9
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.UpdatePosition();
			this.UpdateVisuals();
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0001E7CE File Offset: 0x0001C9CE
		private void UpdateVisuals()
		{
			if (this.AlarmState != null)
			{
				this.SetState(this.AlarmState);
			}
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0001E7E4 File Offset: 0x0001C9E4
		private void UpdatePosition()
		{
			float num = this.Position.X - base.Size.X / 2f;
			float num2 = this.Position.X + base.Size.X / 2f;
			float num3 = this.Position.Y - base.Size.Y / 2f;
			float num4 = this.Position.Y + base.Size.Y / 2f;
			bool flag = this.WSign > 0 && num > 0f && num2 < base.Context.EventManager.PageSize.X && num3 > 0f && num4 < base.Context.EventManager.PageSize.Y;
			bool flag2 = this.WSign > 0 && (num2 > 0f || num < base.Context.EventManager.PageSize.X) && (num4 > 0f || num3 < base.Context.EventManager.PageSize.Y);
			if (!flag)
			{
				Vec2 vec = new Vec2(num, num3);
				Vector2 vector = base.Context.EventManager.PageSize - base.Size;
				Vec2 vec2 = vector / 2f;
				vec -= vec2;
				if (this.WSign < 0)
				{
					vec *= -1f;
				}
				float radian = Mathf.Atan2(vec.y, vec.x) - 1.5707964f;
				float num5 = Mathf.Cos(radian);
				float num6 = Mathf.Sin(radian);
				float num7 = num5 / num6;
				Vec2 vec3 = vec2 * 1f;
				vec = ((num5 > 0f) ? new Vec2(-vec3.y / num7, vec2.y) : new Vec2(vec3.y / num7, -vec2.y));
				if (vec.x > vec3.x)
				{
					vec = new Vec2(vec3.x, -vec3.x * num7);
				}
				else if (vec.x < -vec3.x)
				{
					vec = new Vec2(-vec3.x, vec3.x * num7);
				}
				vec += vec2;
				base.ScaledPositionXOffset = Mathf.Clamp(vec.x, 0f, vector.X);
				base.ScaledPositionYOffset = Mathf.Clamp(vec.y, 0f, vector.Y);
				return;
			}
			if (flag || flag2)
			{
				base.ScaledPositionXOffset = num;
				base.ScaledPositionYOffset = num3;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0001EAA4 File Offset: 0x0001CCA4
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x0001EAAC File Offset: 0x0001CCAC
		public string AlarmState
		{
			get
			{
				return this._alarmState;
			}
			set
			{
				if (this._alarmState != value)
				{
					this._alarmState = value;
					base.OnPropertyChanged<string>(value, "AlarmState");
				}
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x0001EACF File Offset: 0x0001CCCF
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x0001EAD7 File Offset: 0x0001CCD7
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (value != this._wSign)
				{
					this._wSign = value;
					base.OnPropertyChanged(value, "WSign");
				}
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x0001EAF5 File Offset: 0x0001CCF5
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x0001EAFD File Offset: 0x0001CCFD
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (value != this._position)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x040004ED RID: 1261
		private string _alarmState;

		// Token: 0x040004EE RID: 1262
		private int _wSign;

		// Token: 0x040004EF RID: 1263
		private Vec2 _position;
	}
}
