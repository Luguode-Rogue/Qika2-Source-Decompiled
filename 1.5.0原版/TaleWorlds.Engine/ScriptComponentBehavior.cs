using System;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000088 RID: 136
	public abstract class ScriptComponentBehavior : DotNetObject
	{
		// Token: 0x06000C35 RID: 3125 RVA: 0x0000D983 File Offset: 0x0000BB83
		protected void InvalidateWeakPointersIfValid()
		{
			this._scriptComponent.ManualInvalidate();
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x0000D990 File Offset: 0x0000BB90
		public WeakGameEntity GameEntity
		{
			get
			{
				return this._gameEntity;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x0000D998 File Offset: 0x0000BB98
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x0000D9B1 File Offset: 0x0000BBB1
		public ManagedScriptComponent ScriptComponent
		{
			get
			{
				WeakNativeObjectReference scriptComponent = this._scriptComponent;
				return ((scriptComponent != null) ? scriptComponent.GetNativeObject() : null) as ManagedScriptComponent;
			}
			private set
			{
				this._scriptComponent = new WeakNativeObjectReference(value);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0000D9BF File Offset: 0x0000BBBF
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x0000D9C7 File Offset: 0x0000BBC7
		private protected ManagedScriptHolder ManagedScriptHolder { protected get; private set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x0000D9E9 File Offset: 0x0000BBE9
		public Scene Scene
		{
			get
			{
				WeakNativeObjectReference scene = this._scene;
				return ((scene != null) ? scene.GetNativeObject() : null) as Scene;
			}
			private set
			{
				this._scene = new WeakNativeObjectReference(value);
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0000D9F7 File Offset: 0x0000BBF7
		static ScriptComponentBehavior()
		{
			if (ScriptComponentBehavior.CachedFields == null)
			{
				ScriptComponentBehavior.CachedFields = new Dictionary<string, string[]>();
				ScriptComponentBehavior.CacheEditableFieldsForAllScriptComponents();
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0000DA2B File Offset: 0x0000BC2B
		internal void Construct(UIntPtr myEntityPtr, ManagedScriptComponent scriptComponent)
		{
			this._gameEntity = new WeakGameEntity(myEntityPtr);
			this.Scene = this._gameEntity.Scene;
			this.ScriptComponent = scriptComponent;
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0000DA51 File Offset: 0x0000BC51
		internal void SetOwnerManagedScriptHolder(ManagedScriptHolder managedScriptHolder)
		{
			this.ManagedScriptHolder = managedScriptHolder;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0000DA5A File Offset: 0x0000BC5A
		private void SetScriptComponentToTickAux(ScriptComponentBehavior.TickRequirement value)
		{
			if (this._lastTickRequirement != value)
			{
				this.ManagedScriptHolder.UpdateTickRequirement(this, this._lastTickRequirement, value);
				this._lastTickRequirement = value;
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0000DA7F File Offset: 0x0000BC7F
		public void SetScriptComponentToTick(ScriptComponentBehavior.TickRequirement tickReq)
		{
			if (this.ManagedScriptHolder != null)
			{
				this.SetScriptComponentToTickAux(tickReq);
			}
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0000DA90 File Offset: 0x0000BC90
		public void SetScriptComponentToTickMT(ScriptComponentBehavior.TickRequirement value)
		{
			if (this.ManagedScriptHolder != null)
			{
				object addRemoveLockObject = this.ManagedScriptHolder.AddRemoveLockObject;
				lock (addRemoveLockObject)
				{
					this.SetScriptComponentToTickAux(value);
				}
			}
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0000DAE0 File Offset: 0x0000BCE0
		[EngineCallback(null, false)]
		internal void AddScriptComponentToTick()
		{
			List<ScriptComponentBehavior> prefabScriptComponents = ScriptComponentBehavior._prefabScriptComponents;
			lock (prefabScriptComponents)
			{
				if (!ScriptComponentBehavior._prefabScriptComponents.Contains(this))
				{
					ScriptComponentBehavior._prefabScriptComponents.Add(this);
				}
			}
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0000DB34 File Offset: 0x0000BD34
		[EngineCallback(null, false)]
		internal void RegisterAsPrefabScriptComponent()
		{
			List<ScriptComponentBehavior> prefabScriptComponents = ScriptComponentBehavior._prefabScriptComponents;
			lock (prefabScriptComponents)
			{
				if (!ScriptComponentBehavior._prefabScriptComponents.Contains(this))
				{
					ScriptComponentBehavior._prefabScriptComponents.Add(this);
				}
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0000DB88 File Offset: 0x0000BD88
		[EngineCallback(null, false)]
		internal void DeregisterAsPrefabScriptComponent()
		{
			List<ScriptComponentBehavior> prefabScriptComponents = ScriptComponentBehavior._prefabScriptComponents;
			lock (prefabScriptComponents)
			{
				ScriptComponentBehavior._prefabScriptComponents.Remove(this);
			}
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
		[EngineCallback(null, false)]
		internal void RegisterAsUndoStackScriptComponent()
		{
			if (!ScriptComponentBehavior._undoStackScriptComponents.Contains(this))
			{
				ScriptComponentBehavior._undoStackScriptComponents.Add(this);
			}
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0000DBEA File Offset: 0x0000BDEA
		[EngineCallback(null, false)]
		internal void DeregisterAsUndoStackScriptComponent()
		{
			if (ScriptComponentBehavior._undoStackScriptComponents.Contains(this))
			{
				ScriptComponentBehavior._undoStackScriptComponents.Remove(this);
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0000DC05 File Offset: 0x0000BE05
		[EngineCallback(null, false)]
		protected internal virtual void SetScene(Scene scene)
		{
			this.Scene = scene;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0000DC0E File Offset: 0x0000BE0E
		[EngineCallback(null, false)]
		protected internal virtual void OnInit()
		{
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0000DC10 File Offset: 0x0000BE10
		[EngineCallback(null, false)]
		protected internal void HandleOnRemoved(int removeReason)
		{
			this.OnRemoved(removeReason);
			this._scene = null;
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0000DC20 File Offset: 0x0000BE20
		protected virtual void OnRemoved(int removeReason)
		{
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0000DC22 File Offset: 0x0000BE22
		public virtual ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.None;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0000DC25 File Offset: 0x0000BE25
		protected internal virtual bool CanPhysicsCollideBetweenTwoEntities(WeakGameEntity myEntity, BodyFlags myEntityBodyFlags, WeakGameEntity otherEntity, BodyFlags otherEntityBodyFlags)
		{
			return true;
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0000DC28 File Offset: 0x0000BE28
		protected internal virtual void OnFixedTick(float fixedDt)
		{
			Debug.FailedAssert("This base function should never be called.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\ScriptComponentBehavior.cs", "OnFixedTick", 253);
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0000DC43 File Offset: 0x0000BE43
		protected internal virtual void OnParallelFixedTick(float fixedDt)
		{
			Debug.FailedAssert("This base function should never be called.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\ScriptComponentBehavior.cs", "OnParallelFixedTick", 259);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0000DC5E File Offset: 0x0000BE5E
		protected internal virtual void OnTick(float dt)
		{
			Debug.FailedAssert("This base function should never be called.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\ScriptComponentBehavior.cs", "OnTick", 265);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0000DC79 File Offset: 0x0000BE79
		protected internal virtual void OnTickParallel(float dt)
		{
			Debug.FailedAssert("This base function should never be called.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\ScriptComponentBehavior.cs", "OnTickParallel", 271);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0000DC94 File Offset: 0x0000BE94
		protected internal virtual void OnTickParallel2(float dt)
		{
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0000DC96 File Offset: 0x0000BE96
		protected internal virtual void OnTickParallel3(float dt)
		{
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0000DC98 File Offset: 0x0000BE98
		protected internal virtual void OnTickOccasionally(float currentFrameDeltaTime)
		{
			Debug.FailedAssert("This base function should never be called.", "C:\\BuildAgent\\work\\mb3\\Source\\Engine\\TaleWorlds.Engine\\ScriptComponentBehavior.cs", "OnTickOccasionally", 289);
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0000DCB3 File Offset: 0x0000BEB3
		[EngineCallback(null, false)]
		protected internal virtual void OnPreInit()
		{
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0000DCB5 File Offset: 0x0000BEB5
		[EngineCallback(null, false)]
		protected internal virtual void OnEditorInit()
		{
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0000DCB7 File Offset: 0x0000BEB7
		[EngineCallback(null, false)]
		protected internal virtual void OnEditorTick(float dt)
		{
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0000DCB9 File Offset: 0x0000BEB9
		[EngineCallback(null, false)]
		protected internal virtual void OnEditorValidate()
		{
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0000DCBB File Offset: 0x0000BEBB
		[EngineCallback(null, false)]
		protected internal virtual bool IsOnlyVisual()
		{
			return false;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0000DCBE File Offset: 0x0000BEBE
		[EngineCallback(null, false)]
		protected internal virtual bool MovesEntity()
		{
			return true;
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0000DCC1 File Offset: 0x0000BEC1
		[EngineCallback(null, false)]
		protected internal virtual bool DisablesOroCreation()
		{
			return true;
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0000DCC4 File Offset: 0x0000BEC4
		[EngineCallback(null, false)]
		protected internal virtual void OnEditorVariableChanged(string variableName)
		{
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0000DCC6 File Offset: 0x0000BEC6
		protected internal virtual bool SkeletonPostIntegrateCallback(AnimResult animResult)
		{
			return false;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0000DCCC File Offset: 0x0000BECC
		[EngineCallback(null, false)]
		internal static bool SkeletonPostIntegrateCallbackAux(ScriptComponentBehavior script, UIntPtr animResultPointer)
		{
			AnimResult animResult = AnimResult.CreateWithPointer(animResultPointer);
			return script.SkeletonPostIntegrateCallback(animResult);
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0000DCE7 File Offset: 0x0000BEE7
		[EngineCallback(null, false)]
		protected internal virtual void OnSceneSave(string saveFolder)
		{
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0000DCE9 File Offset: 0x0000BEE9
		[EngineCallback(null, false)]
		protected internal virtual bool OnCheckForProblems()
		{
			return false;
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0000DCEC File Offset: 0x0000BEEC
		[EngineCallback(null, false)]
		protected internal virtual void OnSaveAsPrefab()
		{
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0000DCEE File Offset: 0x0000BEEE
		[EngineCallback(null, false)]
		protected internal virtual void OnTerrainReload(int step)
		{
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
		[EngineCallback(null, false)]
		protected internal void OnPhysicsCollisionAux(ref PhysicsContact contact, UIntPtr entity0, UIntPtr entity1)
		{
			this.OnPhysicsCollision(ref contact, new WeakGameEntity(entity0), new WeakGameEntity(entity1));
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0000DD05 File Offset: 0x0000BF05
		protected internal virtual void OnPhysicsCollision(ref PhysicsContact contact, WeakGameEntity entity0, WeakGameEntity entity1)
		{
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0000DD07 File Offset: 0x0000BF07
		[EngineCallback(null, false)]
		protected internal virtual void OnEditModeVisibilityChanged(bool currentVisibility)
		{
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0000DD09 File Offset: 0x0000BF09
		[EngineCallback(null, false)]
		protected internal virtual void OnBoundingBoxValidate()
		{
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0000DD0B File Offset: 0x0000BF0B
		[EngineCallback(null, false)]
		protected internal virtual void OnDynamicNavmeshVertexUpdate()
		{
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0000DD10 File Offset: 0x0000BF10
		private static void CacheEditableFieldsForAllScriptComponents()
		{
			foreach (KeyValuePair<string, Type> keyValuePair in Managed.ModuleTypes)
			{
				Type value = keyValuePair.Value;
				string key = keyValuePair.Key;
				object[] customAttributesSafe = value.GetCustomAttributesSafe(typeof(ScriptComponentParams), true);
				if (customAttributesSafe.Length != 0)
				{
					ScriptComponentParams scriptComponentParams = (ScriptComponentParams)customAttributesSafe[0];
					if (scriptComponentParams.NameOverride.Length > 0)
					{
						key = scriptComponentParams.NameOverride;
					}
				}
				ScriptComponentBehavior.CachedFields.Add(key, ScriptComponentBehavior.CollectEditableFields(value));
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		private static string[] CollectEditableFields(Type type)
		{
			List<string> list = new List<string>();
			List<FieldInfo> list2 = new List<FieldInfo>();
			while (type != null)
			{
				list2.AddRange(type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
				type = type.BaseType;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				FieldInfo fieldInfo = list2[i];
				string item = list2[i].Name;
				object[] customAttributesSafe = fieldInfo.GetCustomAttributesSafe(typeof(EditableScriptComponentVariable), true);
				bool flag = false;
				if (customAttributesSafe.Length != 0)
				{
					EditableScriptComponentVariable editableScriptComponentVariable = (EditableScriptComponentVariable)customAttributesSafe[0];
					bool isStatic = fieldInfo.IsStatic;
					bool isInitOnly = fieldInfo.IsInitOnly;
					if (editableScriptComponentVariable.OverrideFieldName.Length > 0)
					{
						item = editableScriptComponentVariable.OverrideFieldName;
					}
					flag = editableScriptComponentVariable.Visible;
				}
				else if (!fieldInfo.IsPrivate && !fieldInfo.IsFamily)
				{
					flag = true;
				}
				if (fieldInfo.IsStatic)
				{
					flag = false;
				}
				if (flag)
				{
					list.Add(item);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0000DEA8 File Offset: 0x0000C0A8
		[EngineCallback(null, false)]
		internal static string[] GetEditableFields(string className)
		{
			string[] result;
			ScriptComponentBehavior.CachedFields.TryGetValue(className, out result);
			return result;
		}

		// Token: 0x040001B7 RID: 439
		private static List<ScriptComponentBehavior> _prefabScriptComponents = new List<ScriptComponentBehavior>();

		// Token: 0x040001B8 RID: 440
		private static List<ScriptComponentBehavior> _undoStackScriptComponents = new List<ScriptComponentBehavior>();

		// Token: 0x040001B9 RID: 441
		private WeakGameEntity _gameEntity;

		// Token: 0x040001BA RID: 442
		private WeakNativeObjectReference _scriptComponent;

		// Token: 0x040001BB RID: 443
		private ScriptComponentBehavior.TickRequirement _lastTickRequirement;

		// Token: 0x040001BC RID: 444
		private static readonly Dictionary<string, string[]> CachedFields;

		// Token: 0x040001BE RID: 446
		private WeakNativeObjectReference _scene;

		// Token: 0x020000D0 RID: 208
		[Flags]
		public enum TickRequirement : uint
		{
			// Token: 0x0400043E RID: 1086
			None = 0U,
			// Token: 0x0400043F RID: 1087
			TickOccasionally = 1U,
			// Token: 0x04000440 RID: 1088
			Tick = 2U,
			// Token: 0x04000441 RID: 1089
			TickParallel = 4U,
			// Token: 0x04000442 RID: 1090
			TickParallel2 = 8U,
			// Token: 0x04000443 RID: 1091
			FixedTick = 16U,
			// Token: 0x04000444 RID: 1092
			FixedParallelTick = 32U,
			// Token: 0x04000445 RID: 1093
			TickParallel3 = 64U
		}
	}
}
