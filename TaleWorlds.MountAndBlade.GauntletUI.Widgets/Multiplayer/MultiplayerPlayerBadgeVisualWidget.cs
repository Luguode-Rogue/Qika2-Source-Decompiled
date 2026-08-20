using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x0200008D RID: 141
	public class MultiplayerPlayerBadgeVisualWidget : Widget
	{
		// Token: 0x060007CB RID: 1995 RVA: 0x00016C2A File Offset: 0x00014E2A
		public MultiplayerPlayerBadgeVisualWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00016C33 File Offset: 0x00014E33
		private void UpdateVisual(string badgeId)
		{
			if (badgeId == "badge_official_server_admin")
			{
				badgeId = "badge_taleworlds_dev";
			}
			base.Sprite = base.Context.SpriteData.GetSprite("MPPlayerBadges\\" + badgeId);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00016C6A File Offset: 0x00014E6A
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._hasForcedSize)
			{
				base.SuggestedWidth = this._forcedWidth;
				base.SuggestedHeight = this._forcedHeight;
			}
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00016C93 File Offset: 0x00014E93
		public void SetForcedSize(float width, float height)
		{
			this._forcedWidth = width;
			this._forcedHeight = height;
			this._hasForcedSize = true;
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x00016CAA File Offset: 0x00014EAA
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x00016CB2 File Offset: 0x00014EB2
		public string BadgeId
		{
			get
			{
				return this._badgeId;
			}
			set
			{
				if (value != this._badgeId)
				{
					this._badgeId = value;
					base.OnPropertyChanged<string>(value, "BadgeId");
					this.UpdateVisual(value);
				}
			}
		}

		// Token: 0x04000368 RID: 872
		private float _forcedWidth;

		// Token: 0x04000369 RID: 873
		private float _forcedHeight;

		// Token: 0x0400036A RID: 874
		private bool _hasForcedSize;

		// Token: 0x0400036B RID: 875
		private string _badgeId;
	}
}
