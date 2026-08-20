using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FlagMarker.Targets
{
	// Token: 0x02000097 RID: 151
	public class MissionAlwaysVisibleMarkerTargetVM : MissionMarkerTargetVM
	{
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x0002E2F2 File Offset: 0x0002C4F2
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x0002E2FA File Offset: 0x0002C4FA
		public MissionPeer TargetPeer { get; private set; }

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x0002E303 File Offset: 0x0002C503
		public override Vec3 WorldPosition
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x0002E30B File Offset: 0x0002C50B
		protected override float HeightOffset
		{
			get
			{
				return 0.75f;
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0002E312 File Offset: 0x0002C512
		public MissionAlwaysVisibleMarkerTargetVM(MissionPeer peer, Vec3 position, Action<MissionAlwaysVisibleMarkerTargetVM> onRemove) : base(MissionMarkerType.Peer)
		{
			this.TargetPeer = peer;
			this._position = position;
			this._onRemove = onRemove;
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0002E330 File Offset: 0x0002C530
		public void ExecuteRemove()
		{
			Action<MissionAlwaysVisibleMarkerTargetVM> onRemove = this._onRemove;
			if (onRemove == null)
			{
				return;
			}
			onRemove(this);
		}

		// Token: 0x040006E5 RID: 1765
		private Vec3 _position;

		// Token: 0x040006E6 RID: 1766
		private Action<MissionAlwaysVisibleMarkerTargetVM> _onRemove;
	}
}
