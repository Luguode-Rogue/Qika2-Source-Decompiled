using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000369 RID: 873
	public class TacticalPosition : MissionObject
	{
		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x000CDC48 File Offset: 0x000CBE48
		// (set) Token: 0x0600324F RID: 12879 RVA: 0x000CDC50 File Offset: 0x000CBE50
		public WorldPosition Position
		{
			get
			{
				return this._position;
			}
			set
			{
				this._position = value;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x000CDC59 File Offset: 0x000CBE59
		// (set) Token: 0x06003251 RID: 12881 RVA: 0x000CDC61 File Offset: 0x000CBE61
		public Vec2 Direction
		{
			get
			{
				return this._direction;
			}
			set
			{
				this._direction = value;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x000CDC6A File Offset: 0x000CBE6A
		public float Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x000CDC72 File Offset: 0x000CBE72
		public float Slope
		{
			get
			{
				return this._slope;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x000CDC7A File Offset: 0x000CBE7A
		public bool IsInsurmountable
		{
			get
			{
				return this._isInsurmountable;
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06003255 RID: 12885 RVA: 0x000CDC82 File Offset: 0x000CBE82
		public bool IsOuterEdge
		{
			get
			{
				return this._isOuterEdge;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x000CDC8A File Offset: 0x000CBE8A
		// (set) Token: 0x06003257 RID: 12887 RVA: 0x000CDC92 File Offset: 0x000CBE92
		public List<TacticalPosition> LinkedTacticalPositions
		{
			get
			{
				return this._linkedTacticalPositions;
			}
			set
			{
				this._linkedTacticalPositions = value;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x000CDC9B File Offset: 0x000CBE9B
		public TacticalPosition.TacticalPositionTypeEnum TacticalPositionType
		{
			get
			{
				return this._tacticalPositionType;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06003259 RID: 12889 RVA: 0x000CDCA3 File Offset: 0x000CBEA3
		public TacticalRegion.TacticalRegionTypeEnum TacticalRegionMembership
		{
			get
			{
				return this._tacticalRegionMembership;
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x000CDCAB File Offset: 0x000CBEAB
		public FormationAI.BehaviorSide TacticalPositionSide
		{
			get
			{
				return this._tacticalPositionSide;
			}
		}

		// Token: 0x0600325B RID: 12891 RVA: 0x000CDCB3 File Offset: 0x000CBEB3
		public TacticalPosition()
		{
			this._width = 1f;
			this._slope = 0f;
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x000CDCD8 File Offset: 0x000CBED8
		public TacticalPosition(WorldPosition position, Vec2 direction, float width, float slope = 0f, bool isInsurmountable = false, TacticalPosition.TacticalPositionTypeEnum tacticalPositionType = TacticalPosition.TacticalPositionTypeEnum.Regional, TacticalRegion.TacticalRegionTypeEnum tacticalRegionMembership = TacticalRegion.TacticalRegionTypeEnum.Opening)
		{
			this._position = position;
			this._direction = direction;
			this._width = width;
			this._slope = slope;
			this._isInsurmountable = isInsurmountable;
			this._tacticalPositionType = tacticalPositionType;
			this._tacticalRegionMembership = tacticalRegionMembership;
			this._tacticalPositionSide = FormationAI.BehaviorSide.BehaviorSideNotSet;
			this._isOuterEdge = false;
			this._linkedTacticalPositions = new List<TacticalPosition>();
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x000CDD40 File Offset: 0x000CBF40
		protected internal override void OnInit()
		{
			base.OnInit();
			this._position = new WorldPosition(base.GameEntity.GetScenePointer(), base.GameEntity.GlobalPosition);
			this._direction = base.GameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized();
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x000CDDA8 File Offset: 0x000CBFA8
		public override void AfterMissionStart()
		{
			base.AfterMissionStart();
			this.UpdateLinkedTacticalPositions();
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x000CDDB6 File Offset: 0x000CBFB6
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.ApplyChangesFromEditor();
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x000CDDC4 File Offset: 0x000CBFC4
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.ApplyChangesFromEditor();
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x000CDDD4 File Offset: 0x000CBFD4
		public void UpdateLinkedTacticalPositions()
		{
			this._linkedTacticalPositions = (from c in base.GameEntity.GetChildren()
			where c.HasScriptOfType<TacticalPosition>()
			select c.GetFirstScriptOfType<TacticalPosition>()).ToList<TacticalPosition>();
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x000CDE44 File Offset: 0x000CC044
		private void ApplyChangesFromEditor()
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			if (this._width > 0f && this._width != this._oldWidth)
			{
				globalFrame.rotation.MakeUnit();
				Vec3 vec = new Vec3(this._width, 1f, 1f, -1f);
				globalFrame.rotation.ApplyScaleLocal(vec);
				base.GameEntity.SetGlobalFrame(globalFrame, true);
				base.GameEntity.UpdateTriadFrameForEditorForAllChildren();
				this._oldWidth = this._width;
			}
			this._direction = globalFrame.rotation.f.AsVec2.Normalized();
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x000CDEFB File Offset: 0x000CC0FB
		public void SetWidth(float width)
		{
			this._width = width;
		}

		// Token: 0x04001541 RID: 5441
		private WorldPosition _position;

		// Token: 0x04001542 RID: 5442
		private Vec2 _direction;

		// Token: 0x04001543 RID: 5443
		private float _oldWidth;

		// Token: 0x04001544 RID: 5444
		[EditableScriptComponentVariable(true, "")]
		private float _width;

		// Token: 0x04001545 RID: 5445
		[EditableScriptComponentVariable(true, "")]
		private float _slope;

		// Token: 0x04001546 RID: 5446
		[EditableScriptComponentVariable(true, "")]
		private bool _isInsurmountable;

		// Token: 0x04001547 RID: 5447
		[EditableScriptComponentVariable(true, "")]
		private bool _isOuterEdge;

		// Token: 0x04001548 RID: 5448
		private List<TacticalPosition> _linkedTacticalPositions;

		// Token: 0x04001549 RID: 5449
		[EditableScriptComponentVariable(true, "")]
		private TacticalPosition.TacticalPositionTypeEnum _tacticalPositionType;

		// Token: 0x0400154A RID: 5450
		[EditableScriptComponentVariable(true, "")]
		private TacticalRegion.TacticalRegionTypeEnum _tacticalRegionMembership;

		// Token: 0x0400154B RID: 5451
		[EditableScriptComponentVariable(true, "")]
		private FormationAI.BehaviorSide _tacticalPositionSide = FormationAI.BehaviorSide.BehaviorSideNotSet;

		// Token: 0x02000649 RID: 1609
		public enum TacticalPositionTypeEnum
		{
			// Token: 0x0400215C RID: 8540
			Regional,
			// Token: 0x0400215D RID: 8541
			HighGround,
			// Token: 0x0400215E RID: 8542
			ChokePoint,
			// Token: 0x0400215F RID: 8543
			Cliff,
			// Token: 0x04002160 RID: 8544
			SpecialMissionPosition
		}
	}
}
