using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A0 RID: 160
	[ScriptComponentParams("ship_visual_only", "pulley_system")]
	internal class PulleySystem : ScriptComponentBehavior
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0005707C File Offset: 0x0005527C
		public WeakGameEntity FirstFixedEntity
		{
			get
			{
				if (this._fixedSegments.Count > 0)
				{
					return this._fixedSegments[0].RopeEntity.WeakEntity;
				}
				return WeakGameEntity.Invalid;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x000570A8 File Offset: 0x000552A8
		public List<RopeSegment> TiedToYardSegments
		{
			get
			{
				return this._tiedToYardSegments;
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000570B0 File Offset: 0x000552B0
		private PulleySystem()
		{
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00057101 File Offset: 0x00055301
		protected override void OnEditorInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0005710C File Offset: 0x0005530C
		protected override void OnEditorTick(float dt)
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.FetchEntities();
				this.TickAux();
			}
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00057135 File Offset: 0x00055335
		protected override void OnInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00057140 File Offset: 0x00055340
		protected override void OnTickParallel2(float dt)
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.TickAux();
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00057164 File Offset: 0x00055364
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			this._pulleyEntity = null;
			this._pulleyWheelEntity = null;
			this._pulleyLeftRopeConnectionEntity = null;
			this._pulleyRightRopeConnectionEntity = null;
			this._tiedToYardSegments.Clear();
			this._freeSegments.Clear();
			this._fixedSegments.Clear();
			this._endPointRope.RopeEntity = null;
			this._endPointRope.RopeSegment = null;
			this._endTargetEntity = null;
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000571D4 File Offset: 0x000553D4
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickParallel2;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000571D8 File Offset: 0x000553D8
		private void FetchEntities()
		{
			this._tiedToYardSegments.Clear();
			this.FetchRopeSegmentsForSide(base.GameEntity, true, ref this._fixedSegments);
			this.FetchRopeSegmentsForSide(base.GameEntity, false, ref this._freeSegments);
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				segmentData.RopeSegment.SetUseDistanceAsRopeLength();
				segmentData.RopeSegment.SetAsDynamic();
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				segmentData2.RopeSegment.SetAsDynamic();
			}
			List<WeakGameEntity> list = new List<WeakGameEntity>();
			base.GameEntity.GetChildrenRecursive(ref list);
			foreach (WeakGameEntity weakEntity in list)
			{
				if (weakEntity.HasTag("pulley"))
				{
					this._pulleyEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
				}
				else if (weakEntity.HasTag("end_point_rope"))
				{
					this._endPointRope.RopeEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
					this._endPointRope.RopeSegment = this._endPointRope.RopeEntity.GetFirstScriptOfType<RopeSegment>();
				}
				else if (weakEntity.HasTag("end_point_target"))
				{
					this._endTargetEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
				}
			}
			if (this._pulleyEntity != null)
			{
				this._pulleyRightRopeConnectionEntity = this._pulleyEntity.GetFirstChildEntityWithTag("pulley_right_point");
				this._pulleyLeftRopeConnectionEntity = this._pulleyEntity.GetFirstChildEntityWithTag("pulley_left_point");
				this._pulleyWheelEntity = this._pulleyEntity.GetFirstChildEntityWithTag("pulley_wheel");
				Mesh firstMesh = this._pulleyEntity.GetFirstMesh();
				if (firstMesh != null)
				{
					Vec3 vec = firstMesh.GetBoundingBoxMax() - firstMesh.GetBoundingBoxMin();
					this._endRopeConnectionOffset = vec.z;
				}
			}
			if (this._freeSegments.Count > 0)
			{
				int count = this._freeSegments.Count;
				for (int i = 0; i < count - 1; i++)
				{
					this._freeSegments[i].RopeSegment.SetEndEntity(this._freeSegments[i + 1].RopeEntity.WeakEntity);
				}
				this._freeSegments[count - 1].RopeSegment.SetEndEntity(this._pulleyLeftRopeConnectionEntity.WeakEntity);
			}
			if (this._fixedSegments.Count > 0)
			{
				int count2 = this._fixedSegments.Count;
				for (int j = 0; j < count2 - 1; j++)
				{
					this._fixedSegments[j].RopeSegment.SetEndEntity(this._fixedSegments[j + 1].RopeEntity.WeakEntity);
				}
				this._fixedSegments[count2 - 1].RopeSegment.SetEndEntity(this._pulleyRightRopeConnectionEntity.WeakEntity);
			}
			if (this._endPointRope.RopeSegment != null)
			{
				this._endPointRope.RopeSegment.SetEndEntity(this._endTargetEntity.WeakEntity);
				this._endPointRope.RopeSegment.SetAsFixedEntity();
				this._endPointRope.RopeSegment.SetAsDynamic();
			}
			base.GameEntity.SetDoNotCheckVisibility(true);
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x00057558 File Offset: 0x00055758
		private void TickAux()
		{
			if (this._pulleyEntity == null || this._freeSegments.Count == 0 || this._fixedSegments.Count == 0 || this._pulleyLeftRopeConnectionEntity == null || this._pulleyRightRopeConnectionEntity == null || this._endTargetEntity == null)
			{
				return;
			}
			Vec3 origin = this._endTargetEntity.GetGlobalFrame().origin;
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			Vec3 zero = Vec3.Zero;
			Vec3 v = (this._freeSegments[this._freeSegments.Count - 1].RopeEntity.GetGlobalFrame().origin + this._fixedSegments[this._fixedSegments.Count - 1].RopeEntity.GetGlobalFrame().origin) * 0.5f - origin;
			v.Normalize();
			MatrixFrame globalFrame2 = this._pulleyEntity.GetGlobalFrame();
			float x = globalFrame2.rotation.GetScaleVector().x;
			float f = this._endRopeLength * x;
			globalFrame2.origin = origin + v * f;
			this._pulleyEntity.SetGlobalFrame(globalFrame2, true);
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation = globalFrame.rotation;
			Vec3 v2 = identity.TransformToLocalNonOrthogonal(v);
			Vec3 vec = globalFrame.TransformToLocalNonOrthogonal(origin);
			if (this._firstTick)
			{
				this._targetPositionLocalPrevFrame = vec;
				this._firstTick = false;
			}
			Vec3 v3 = vec - this._targetPositionLocalPrevFrame;
			float num = v3.Length;
			if (Vec3.DotProduct(v2, v3) < 0f)
			{
				num *= -1f;
			}
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; i < this._freeSegments.Count - 1; i++)
			{
				WeakGameEntity weakEntity = this._freeSegments[i + 1].RopeEntity.WeakEntity;
				this.SetRopeParamsForSegment(weakEntity, this._freeSegments[i], true, num * 2f, true, false);
			}
			num2 += this.SetRopeParamsForSegment(this._pulleyLeftRopeConnectionEntity.WeakEntity, this._freeSegments[this._freeSegments.Count - 1], true, num * 2f, true, false);
			for (int j = 0; j < this._fixedSegments.Count - 1; j++)
			{
				WeakGameEntity weakEntity2 = this._fixedSegments[j + 1].RopeEntity.WeakEntity;
				this.SetRopeParamsForSegment(weakEntity2, this._fixedSegments[j], true, num * 2f, false, false);
			}
			num3 += this.SetRopeParamsForSegment(this._pulleyLeftRopeConnectionEntity.WeakEntity, this._fixedSegments[this._fixedSegments.Count - 1], true, num * 2f, false, false);
			this.ComputePulleyFrame(0f, (num2 + num3) * 0.5f);
			int num4 = 5;
			for (int k = 0; k < num4; k++)
			{
				this.SetRopeParamsForSegment(this._pulleyLeftRopeConnectionEntity.WeakEntity, this._freeSegments[this._freeSegments.Count - 1], true, 0f, false, false);
				this.SetRopeParamsForSegment(this._pulleyRightRopeConnectionEntity.WeakEntity, this._fixedSegments[this._fixedSegments.Count - 1], true, 0f, false, false);
			}
			if (this._endPointRope.RopeEntity != null)
			{
				MatrixFrame globalFrame3 = this._pulleyEntity.GetGlobalFrame();
				Vec3 vec2 = globalFrame3.origin;
				vec2 += (this._endRopeConnectionOffset - 0.165f) * globalFrame3.rotation.u;
				MatrixFrame globalFrame4 = this._endPointRope.RopeEntity.GetGlobalFrame();
				globalFrame4.origin = vec2;
				this._endPointRope.RopeEntity.SetGlobalFrame(globalFrame4, true);
				this.SetRopeParamsForSegment(this._endTargetEntity.WeakEntity, this._endPointRope, true, 0f, false, true);
			}
			this._targetPositionLocalPrevFrame = vec;
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00057974 File Offset: 0x00055B74
		private void ComputePulleyFrame(float move_amount, float total_rope_length)
		{
			Vec3 vec = Vec3.Zero;
			float num = 0f;
			int num2 = 0;
			float num3 = 0f;
			RopeSegment ropeSegment = this._endPointRope.RopeSegment;
			Vec3 origin = this._freeSegments[this._freeSegments.Count - 1].RopeEntity.WeakEntity.GetGlobalFrame().origin;
			Vec3 origin2 = this._freeSegments[this._freeSegments.Count - 1].RopeEntity.WeakEntity.GetGlobalFrame().origin;
			vec += origin;
			RopeSegment ropeSegment2 = this._freeSegments[this._freeSegments.Count - 1].RopeSegment;
			if (ropeSegment2 != null)
			{
				num += MathF.Max(0.0005f, ropeSegment2.LooseAmount * this._looseAmountMultiplier);
				num2++;
			}
			vec += origin2;
			RopeSegment ropeSegment3 = this._fixedSegments[this._fixedSegments.Count - 1].RopeSegment;
			if (ropeSegment3 != null)
			{
				num += MathF.Max(0.0005f, ropeSegment3.LooseAmount * this._looseAmountMultiplier);
				num2++;
			}
			if (ropeSegment != null)
			{
				num3 = MathF.Max(0.0005f, ropeSegment.LooseAmount * this._looseAmountMultiplier);
			}
			vec *= 0.5f;
			if (num2 > 0)
			{
				num /= (float)num2;
			}
			Vec3 origin3 = this._endTargetEntity.GetGlobalFrame().origin;
			float num4 = vec.Distance(origin3);
			num4 += num + num3;
			float x = this._pulleyEntity.GetGlobalFrame().rotation.GetScaleVector().x;
			float num5 = this._endRopeLength * x;
			float num6 = 1f - num5 / num4;
			num6 = MathF.Clamp(num6, 0f, 1f);
			Vec3 vec2 = RopeSegment.CalculateAutoCurvePosition(vec, origin3, num4, num6);
			float dx = MathF.Min(num6 + 0.01f, 1f);
			Vec3 vec3 = RopeSegment.CalculateAutoCurvePosition(vec, origin3, num4, dx) - vec2;
			if (vec3.LengthSquared > 0f)
			{
				vec3.Normalize();
			}
			vec3 = vec3 * 0.5f + (origin3 - vec2) * 0.5f;
			vec3.Normalize();
			WeakGameEntity weakEntity = this._fixedSegments[this._fixedSegments.Count - 1].RopeEntity.WeakEntity;
			WeakGameEntity weakEntity2 = this._freeSegments[this._freeSegments.Count - 1].RopeEntity.WeakEntity;
			Vec3 s = weakEntity.GetGlobalFrame().origin - weakEntity2.GetGlobalFrame().origin;
			if (s.Length < 1E-06f)
			{
				return;
			}
			s.Normalize();
			MatrixFrame frame = this._pulleyEntity.GetFrame();
			frame.rotation.u = vec3;
			frame.rotation.s = s;
			frame.rotation.f = Vec3.CrossProduct(frame.rotation.s, frame.rotation.u);
			frame.rotation.f.Normalize();
			frame.rotation.s = Vec3.CrossProduct(frame.rotation.f, frame.rotation.u);
			frame.rotation.s.Normalize();
			WeakGameEntity parent = this._pulleyEntity.WeakEntity.Parent;
			if (parent != null)
			{
				frame.rotation = parent.GetGlobalFrame().TransformToLocalNonOrthogonal(frame).rotation;
			}
			frame.rotation.Orthonormalize();
			this._pulleyEntity.SetFrame(ref frame, true);
			MatrixFrame globalFrame = this._pulleyEntity.GetGlobalFrame();
			globalFrame.origin = vec2;
			this._pulleyEntity.SetGlobalFrame(globalFrame, true);
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x00057D54 File Offset: 0x00055F54
		private float SetRopeParamsForSegment(WeakGameEntity pulleyRopeConnectPoint, PulleySystem.SegmentData segmentData, bool isFixed, float pull_amount, bool moveUV, bool is_end_rope)
		{
			pulleyRopeConnectPoint.GetGlobalFrame();
			segmentData.RopeEntity.GetGlobalFrame();
			if (moveUV)
			{
				Vec3 vectorArgument = segmentData.RopeSegment.RopeMesh.GetVectorArgument2();
				vectorArgument.w += pull_amount * 25.9f;
				segmentData.RopeSegment.RopeMesh.SetVectorArgument2(vectorArgument.x, vectorArgument.y, vectorArgument.z, vectorArgument.w);
			}
			if (!isFixed || moveUV)
			{
				segmentData.RopeSegment.ShiftRope(-pull_amount);
			}
			return 25.9f;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x00057DE4 File Offset: 0x00055FE4
		public void SetEndTargetPosition(Vec3 position)
		{
			if (this._endTargetEntity != null)
			{
				MatrixFrame globalFrame = this._endTargetEntity.GetGlobalFrame();
				globalFrame.origin = position;
				this._endTargetEntity.SetGlobalFrame(globalFrame, true);
			}
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x00057E24 File Offset: 0x00056024
		public void SetLinearMode(bool value)
		{
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				segmentData.RopeSegment.SetLinearMode(value);
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				segmentData2.RopeSegment.SetLinearMode(value);
			}
			if (this._endPointRope.RopeSegment != null)
			{
				this._endPointRope.RopeSegment.SetLinearMode(value);
			}
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x00057EE0 File Offset: 0x000560E0
		public bool DeregisterRopeSegmentCosmetics(RopeSegmentCosmetics cosmetics)
		{
			bool result = false;
			using (List<PulleySystem.SegmentData>.Enumerator enumerator = this._fixedSegments.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.RopeSegment.DeregisterRopeSegmentCosmetics(cosmetics))
					{
						result = true;
					}
				}
			}
			using (List<PulleySystem.SegmentData>.Enumerator enumerator = this._freeSegments.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.RopeSegment.DeregisterRopeSegmentCosmetics(cosmetics))
					{
						result = true;
					}
				}
			}
			if (this._endPointRope.RopeSegment != null && this._endPointRope.RopeSegment.DeregisterRopeSegmentCosmetics(cosmetics))
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00057FA8 File Offset: 0x000561A8
		private void FetchRopeSegmentsForSide(WeakGameEntity parentEntity, bool isFixed, ref List<PulleySystem.SegmentData> output)
		{
			output.Clear();
			foreach (WeakGameEntity weakEntity in base.GameEntity.GetChildren())
			{
				RopeSegment firstScriptOfType = weakEntity.GetFirstScriptOfType<RopeSegment>();
				if (firstScriptOfType != null && firstScriptOfType.IsFixed == isFixed && !weakEntity.HasTag("end_point_rope"))
				{
					PulleySystem.SegmentData item = default(PulleySystem.SegmentData);
					item.RopeSegment = firstScriptOfType;
					item.RopeEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
					output.Add(item);
					if (weakEntity.HasTag("attached_to_yard"))
					{
						this._tiedToYardSegments.Add(firstScriptOfType);
					}
				}
			}
			output.Sort((PulleySystem.SegmentData a, PulleySystem.SegmentData b) => a.RopeSegment.SegmentIndex.CompareTo(b.RopeSegment.SegmentIndex));
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x00058088 File Offset: 0x00056288
		public void SetRuntimeLooseMultiplier(float value)
		{
			this._looseAmountMultiplier = value;
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				segmentData.RopeSegment.SetRuntimeLooseMultiplier(value);
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				segmentData2.RopeSegment.SetRuntimeLooseMultiplier(value);
			}
			this._endPointRope.RopeSegment.SetRuntimeLooseMultiplier(value * 0.25f);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00058144 File Offset: 0x00056344
		public void ApplyBoundingBox(MatrixFrame parentFrame, ref BoundingBox bb)
		{
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				MatrixFrame globalFrame = segmentData.RopeEntity.GetGlobalFrame();
				Vec3 v = parentFrame.TransformToLocalNonOrthogonal(globalFrame.origin);
				Vec3 vec = v + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
				vec = v - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				MatrixFrame globalFrame = segmentData2.RopeEntity.GetGlobalFrame();
				Vec3 v2 = parentFrame.TransformToLocalNonOrthogonal(globalFrame.origin);
				Vec3 vec = v2 + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
				vec = v2 - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
			}
			if (this._endTargetEntity != null)
			{
				MatrixFrame globalFrame = this._endTargetEntity.GetGlobalFrame();
				Vec3 v3 = parentFrame.TransformToLocalNonOrthogonal(globalFrame.origin);
				Vec3 vec = v3 + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
				vec = v3 - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x000582EC File Offset: 0x000564EC
		public Vec3 GetTiePointCenter()
		{
			if (this._freeSegments.Count == 0 || this._fixedSegments.Count == 0)
			{
				return Vec3.Zero;
			}
			return (this._freeSegments[this._freeSegments.Count - 1].RopeEntity.GetGlobalFrame().origin + this._fixedSegments[this._fixedSegments.Count - 1].RopeEntity.GetGlobalFrame().origin) * 0.5f;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00058378 File Offset: 0x00056578
		public void SetFirstFreeGlobalPosition(Vec3 position)
		{
			if (this._freeSegments.Count > 0)
			{
				MatrixFrame globalFrame = this._freeSegments[0].RopeEntity.GetGlobalFrame();
				globalFrame.origin = position;
				this._freeSegments[0].RopeEntity.SetGlobalFrame(globalFrame, true);
			}
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000583CC File Offset: 0x000565CC
		public void SetFirstFixedGlobalPosition(Vec3 position)
		{
			if (this._fixedSegments.Count > 0)
			{
				MatrixFrame globalFrame = this._fixedSegments[0].RopeEntity.GetGlobalFrame();
				globalFrame.origin = position;
				this._fixedSegments[0].RopeEntity.SetGlobalFrame(globalFrame, true);
			}
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00058420 File Offset: 0x00056620
		public void FillBurningRecord(BurningSystem system)
		{
			float nodeLength = 2f;
			string prefabName = "burning_node_rope";
			if (this._endPointRope.RopeSegment != null)
			{
				this._endPointRope.RopeSegment.FillBurningRecordForSegment(system, prefabName, nodeLength, true);
				foreach (PulleySystem.SegmentData segmentData in ((MBRandom.RandomFloat > 0.5f) ? this._freeSegments : this._fixedSegments))
				{
					segmentData.RopeSegment.FillBurningRecordForSegment(system, prefabName, nodeLength, true);
				}
			}
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000584BC File Offset: 0x000566BC
		public void SetAlpha(float value)
		{
			if (value <= 0f)
			{
				base.GameEntity.SetVisibilityExcludeParents(false);
				return;
			}
			base.GameEntity.SetVisibilityExcludeParents(true);
			base.GameEntity.SetAlpha(MathF.Clamp(value, 0f, 1f));
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00058510 File Offset: 0x00056710
		public void GetAllRopeSegments(ref List<RopeSegment> segments, float maximumRopeThickness)
		{
			foreach (PulleySystem.SegmentData segmentData in this._freeSegments)
			{
				if (segmentData.RopeSegment.RopeMesh != null && segmentData.RopeSegment.RopeMesh.GetVectorArgument().w < maximumRopeThickness)
				{
					segments.Add(segmentData.RopeSegment);
				}
			}
			foreach (PulleySystem.SegmentData segmentData2 in this._fixedSegments)
			{
				if (segmentData2.RopeSegment.RopeMesh != null && segmentData2.RopeSegment.RopeMesh.GetVectorArgument().w < maximumRopeThickness)
				{
					segments.Add(segmentData2.RopeSegment);
				}
			}
			if (this._endPointRope.RopeSegment != null && this._endPointRope.RopeSegment.RopeMesh != null && this._endPointRope.RopeSegment.RopeMesh.GetVectorArgument().w < maximumRopeThickness)
			{
				segments.Add(this._endPointRope.RopeSegment);
			}
		}

		// Token: 0x04000700 RID: 1792
		private const string PulleyTag = "pulley";

		// Token: 0x04000701 RID: 1793
		private const string PulleyWheelTag = "pulley_wheel";

		// Token: 0x04000702 RID: 1794
		private const string PulleyLeftPointTag = "pulley_left_point";

		// Token: 0x04000703 RID: 1795
		private const string PulleyRightPointTag = "pulley_right_point";

		// Token: 0x04000704 RID: 1796
		private const string EndPointRopeTag = "end_point_rope";

		// Token: 0x04000705 RID: 1797
		private const string EndPointTargetTag = "end_point_target";

		// Token: 0x04000706 RID: 1798
		private const string AttachedToYardTag = "attached_to_yard";

		// Token: 0x04000707 RID: 1799
		private const string FreePileTag = "free_pile";

		// Token: 0x04000708 RID: 1800
		[EditableScriptComponentVariable(true, "End Rope Length")]
		private float _endRopeLength = 2f;

		// Token: 0x04000709 RID: 1801
		private GameEntity _pulleyEntity;

		// Token: 0x0400070A RID: 1802
		private GameEntity _pulleyWheelEntity;

		// Token: 0x0400070B RID: 1803
		private GameEntity _pulleyLeftRopeConnectionEntity;

		// Token: 0x0400070C RID: 1804
		private GameEntity _pulleyRightRopeConnectionEntity;

		// Token: 0x0400070D RID: 1805
		private List<RopeSegment> _tiedToYardSegments = new List<RopeSegment>();

		// Token: 0x0400070E RID: 1806
		private List<PulleySystem.SegmentData> _fixedSegments = new List<PulleySystem.SegmentData>();

		// Token: 0x0400070F RID: 1807
		private List<PulleySystem.SegmentData> _freeSegments = new List<PulleySystem.SegmentData>();

		// Token: 0x04000710 RID: 1808
		private PulleySystem.SegmentData _endPointRope;

		// Token: 0x04000711 RID: 1809
		private GameEntity _endTargetEntity;

		// Token: 0x04000712 RID: 1810
		private Vec3 _targetPositionLocalPrevFrame = Vec3.Zero;

		// Token: 0x04000713 RID: 1811
		private float _endRopeConnectionOffset;

		// Token: 0x04000714 RID: 1812
		private float _looseAmountMultiplier;

		// Token: 0x04000715 RID: 1813
		private bool _firstTick = true;

		// Token: 0x0200022B RID: 555
		private struct SegmentData
		{
			// Token: 0x04000F72 RID: 3954
			internal RopeSegment RopeSegment;

			// Token: 0x04000F73 RID: 3955
			internal GameEntity RopeEntity;
		}
	}
}
