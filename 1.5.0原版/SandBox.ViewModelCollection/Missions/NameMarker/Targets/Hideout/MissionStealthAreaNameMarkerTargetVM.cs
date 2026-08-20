using System;
using SandBox.Objects.AreaMarkers;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Missions.NameMarker.Targets.Hideout
{
	// Token: 0x0200003D RID: 61
	public class MissionStealthAreaNameMarkerTargetVM : MissionNameMarkerTargetVM<StealthAreaMarker>
	{
		// Token: 0x0600042B RID: 1067 RVA: 0x000116BE File Offset: 0x0000F8BE
		public MissionStealthAreaNameMarkerTargetVM(StealthAreaMarker target, Vec3 position) : base(target)
		{
			this._position = position;
			base.NameType = "Passage";
			base.IconType = "stealth_area";
			this.RefreshValues();
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000116EA File Offset: 0x0000F8EA
		public override void UpdatePosition(Camera missionCamera)
		{
			base.UpdatePositionWith(missionCamera, this._position + MissionNameMarkerHelper.DefaultHeightOffset);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00011703 File Offset: 0x0000F903
		protected override TextObject GetName()
		{
			return new TextObject("{=WcSky2KB}Stealth Area", null);
		}

		// Token: 0x04000226 RID: 550
		private readonly Vec3 _position;
	}
}
