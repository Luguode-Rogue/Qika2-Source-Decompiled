using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Clan
{
	// Token: 0x020000B3 RID: 179
	public class MultiplayerLobbyClanMemberRankVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x0001A9AB File Offset: 0x00018BAB
		public MultiplayerLobbyClanMemberRankVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0001A9BC File Offset: 0x00018BBC
		private void UpdateTypeVisual()
		{
			if (this.Type == 0)
			{
				this.SetState("Member");
				return;
			}
			if (this.Type == 1)
			{
				this.SetState("Officer");
				return;
			}
			if (this.Type == 2)
			{
				this.SetState("Leader");
				return;
			}
			Debug.FailedAssert("This member type is not defined in widget", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Multiplayer\\Lobby\\Clan\\MultiplayerLobbyClanMemberRankVisualBrushWidget.cs", "UpdateTypeVisual", 28);
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x0001AA1D File Offset: 0x00018C1D
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x0001AA25 File Offset: 0x00018C25
		[Editor(false)]
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (this._type != value)
				{
					this._type = value;
					base.OnPropertyChanged(value, "Type");
					this.UpdateTypeVisual();
				}
			}
		}

		// Token: 0x0400043A RID: 1082
		private int _type = -1;
	}
}
