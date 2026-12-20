using Colossal.IO.AssetDatabase;
using Game;
using Game.Common;
using Game.Companies;
using Game.SceneFlow;
using Game.Tools;
using HarmonyLib;
using System;
using System.Reflection;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine.Scripting;
using static Game.Modding.ModManager;

namespace ChangeCompany
{
    /// <summary>
    /// Set the workplaces for a company that was updated by the Realistic Workplaces and Households (RWH) mod.
    /// </summary>
    public partial class RWHCompanyWorkplacesSystem1 : RWHCompanyWorkplacesSystem
    {
        private static RWHCompanyWorkplacesSystem1 _thisSystem;
        [Preserve] protected override void OnWorldReady() { _thisSystem = this; base.OnWorldReady(this, "WorkplaceUpdateSystem"); }
        [Preserve] private static void RWHSystemOnUpdatePostfix() { _thisSystem.RWHSystemOnUpdatePostfixImpl(false); }
    }
    public partial class RWHCompanyWorkplacesSystem2 : RWHCompanyWorkplacesSystem
    {
        private static RWHCompanyWorkplacesSystem2 _thisSystem;
        [Preserve] protected override void OnWorldReady() { _thisSystem = this; base.OnWorldReady(this, "RestoreWorkplaceCapacitySystem"); }
        [Preserve] private static void RWHSystemOnUpdatePostfix() { _thisSystem.RWHSystemOnUpdatePostfixImpl(false); }
    }
    public partial class RWHCompanyWorkplacesSystem3 : RWHCompanyWorkplacesSystem
    {
        private static RWHCompanyWorkplacesSystem3 _thisSystem;
        [Preserve] protected override void OnWorldReady() { _thisSystem = this; base.OnWorldReady(this, "WarehouseUpdateSystem"); }
        [Preserve] private static void RWHSystemOnUpdatePostfix() { _thisSystem.RWHSystemOnUpdatePostfixImpl(true); }
    }

    /// <summary>
    /// Set the workplaces for a company that was updated by the Realistic Workplaces and Households (RWH) mod.
    /// </summary>
    public partial class RWHCompanyWorkplacesSystem : GameSystemBase
    {
        private GameSystemBase _rwhSystem;          // A system from RWH that sets max workers on a company.
        private PropertyInfo _rwhDependency;        // Property info for the Dependency property of the RWH system.
        private EntityQuery _companyQuery;          // Query to get companies with a Change Company override.
        private bool _initialized;                  // Whether or not this system was properly initialized.
        private EndFrameBarrier _endFrameBarrier;

        /// <summary>
        /// Initialize this system.
        /// </summary>
        [Preserve]
        protected override void OnCreate()
        { 
            Mod.log.Info($"{GetType().Name}.{nameof(OnCreate)}");

            base.OnCreate();
            
            // Construct the query to get companies with an override.
            _companyQuery = SystemAPI.QueryBuilder()
                .WithAll<WorkplacesOverride, WorkProvider>()
                .WithNone<Deleted, Temp>()
                .Build();

            // Get other systems.
            _endFrameBarrier = World.GetOrCreateSystemManaged<EndFrameBarrier>();
        }

        /// <summary>
        /// Called by the game when the world is ready.
        /// </summary>
        protected void OnWorldReady(RWHCompanyWorkplacesSystem derivedSystem, string rwhSystemName)
        {
            try
            {
                Mod.log.Info($"{derivedSystem.GetType().Name}.{nameof(OnWorldReady)}");

                base.OnWorldReady();

                // Check if RWH mod is active.
                bool rwhModActive = false;
                ExecutableAsset[] modAssets = ExecutableAsset.GetModAssets();
                foreach (ExecutableAsset executableAsset in modAssets)
                {
                    ModInfo modInfo = new(executableAsset);
                    if (modInfo.isValid && modInfo.asset != null && modInfo.asset.name == "RWH")
                    {
                        // RWH mod is active.
                        rwhModActive = true;

                        // Find the RWH system.
                        string rwhSystemFullName = "RealisticWorkplacesAndHouseholds.Systems." + rwhSystemName;
                        Type[] assemblyTypes = modInfo.asset.assembly.GetTypes();
                        foreach (Type assemblyType in assemblyTypes)
                        {
                            if (assemblyType.FullName == rwhSystemFullName)
                            {
                                // Get the RWH system.
                                _rwhSystem = (GameSystemBase)World.GetOrCreateSystemManaged(assemblyType);
            
                                // Get property info for the Dependency property of the RWH system.
                                _rwhDependency = assemblyType.GetProperty("Dependency", BindingFlags.Instance | BindingFlags.NonPublic);

                                // Create an OnUpdate postfix patch on the RWH system.
                                const string originalMethodName = "OnUpdate";
                                MethodInfo originalMethod = assemblyType.GetMethod(originalMethodName, BindingFlags.Instance | BindingFlags.NonPublic);
                                if (originalMethod == null)
                                {
                                    Mod.log.Error($"Unable to find patch original method {rwhSystemName}.{originalMethodName}.");
                                    break;
                                }
                                const string postfixMethodName = "RWHSystemOnUpdatePostfix";
                                MethodInfo postfixMethod = derivedSystem.GetType().GetMethod(postfixMethodName, BindingFlags.Static | BindingFlags.NonPublic);
                                if (postfixMethod == null)
                                {
                                    Mod.log.Error($"Unable to find patch postfix method {nameof(RWHCompanyWorkplacesSystem)}.{postfixMethodName}.");
                                    break;
                                }
                                new Harmony(Mod.HarmonyID).Patch(originalMethod, null, new HarmonyMethod(postfixMethod));

                                // Initialized.
                                Mod.log.Info($"Realistic Workplaces and Households mod found with {rwhSystemName}.");
                                _initialized = true;

                                // Done checking for the RWH system.
                                break;
                            }
                        }
                        if (_rwhSystem == null)
                        {
                            Mod.log.Warn($"Found the RWH mod but not {rwhSystemName} in the mod.");
                        }

                        // Done checking for the RWH mod.
                        break;
                    }
                }
                if (!rwhModActive)
                {
                    // RWH mod not found.
                    // This is not an error, the mod is simply not active.
                    Mod.log.Info("Realistic Workplaces and Households mod not found.");
                }
            }
            catch (Exception ex)
            {
                Mod.log.Error(ex);
            }
        }

        /// <summary>
        /// Never called because system is never activated to run in a system update phase.
        /// </summary>
        [Preserve]
        protected override void OnUpdate()
        {
            // System is never activated, so OnUpdate never executes.
            // But implementation is required.
            // Logic is in the postfix patch method implementation.
        }
        
        /// <summary>
        /// Postfix patch method implementation for RWH system OnUpdate().
        /// </summary>
        protected void RWHSystemOnUpdatePostfixImpl(bool useEntityCommandBuffer)
        {
            // Skip if not initialized or not in a game.
            if (!_initialized || GameManager.instance.gameMode != GameMode.Game)
            {
                return;
            }

            // Skip if there are no companies with an override.
            if (_companyQuery.IsEmptyIgnoreFilter)
            {
                return;
            }

            // Create and schedule the job.
            if (useEntityCommandBuffer)
            {
                // Create the job using entity command buffer.
                OverrideWorkplacesJobUsingECB overrideWorkplacesJob = new()
                {
                    EntityTypeHandle                      = SystemAPI.GetEntityTypeHandle(),
                    ComponentTypeHandleWorkProvider       = SystemAPI.GetComponentTypeHandle<WorkProvider>(false),
                    ComponentTypeHandleWorkplacesOverride = SystemAPI.GetComponentTypeHandle<WorkplacesOverride>(true),
                    EntityCommandBuffer                   = _endFrameBarrier.CreateCommandBuffer().AsParallelWriter(),
                };

                // Schedule the job to run in parallel after the RWH system job.
                JobHandle rwhDependency = (JobHandle)_rwhDependency.GetValue(_rwhSystem);
                base.Dependency = overrideWorkplacesJob.ScheduleParallel(_companyQuery, JobHandle.CombineDependencies(base.Dependency, rwhDependency));
                _endFrameBarrier.AddJobHandleForProducer(base.Dependency);
            }
            else
            {
                // Create the job for direct.
                OverrideWorkplacesJobDirect overrideWorkplacesJob = new()
                {
                    ComponentTypeHandleWorkProvider       = SystemAPI.GetComponentTypeHandle<WorkProvider>(false),
                    ComponentTypeHandleWorkplacesOverride = SystemAPI.GetComponentTypeHandle<WorkplacesOverride>(true),
                };

                // Schedule the job to run in parallel after the RWH system job.
                JobHandle rwhDependency = (JobHandle)_rwhDependency.GetValue(_rwhSystem);
                base.Dependency = overrideWorkplacesJob.ScheduleParallel(_companyQuery, JobHandle.CombineDependencies(base.Dependency, rwhDependency));
            }
        }

        /// <summary>
        /// Job to set the workplaces for all companies with an override using entity command buffer.
        /// Use entity command buffer to ensure these updates are made after the RWH entity command buffer updates.
        /// </summary>
        [BurstCompile]
        private struct OverrideWorkplacesJobUsingECB : IJobChunk
        {
            // Parameters.
            [ReadOnly] public EntityTypeHandle EntityTypeHandle;
            [ReadOnly] public ComponentTypeHandle<WorkProvider> ComponentTypeHandleWorkProvider;
            [ReadOnly] public ComponentTypeHandle<WorkplacesOverride> ComponentTypeHandleWorkplacesOverride;
            public EntityCommandBuffer.ParallelWriter EntityCommandBuffer;

            /// <summary>
            /// Job execution.
            /// </summary>
            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
            {
                // Do each override.
                NativeArray<Entity            > entities            = chunk.GetNativeArray(EntityTypeHandle);
                NativeArray<WorkProvider      > workProviders       = chunk.GetNativeArray(ref ComponentTypeHandleWorkProvider);
                NativeArray<WorkplacesOverride> workplacesOverrides = chunk.GetNativeArray(ref ComponentTypeHandleWorkplacesOverride);
                int length = workplacesOverrides.Length;
                for (int i = 0; i < length; i++)
                {
                    // Set workplaces to override value using entity command buffer.
                    WorkProvider workProvider = workProviders[i];
                    workProvider.m_MaxWorkers = workplacesOverrides[i].Value;
                    EntityCommandBuffer.SetComponent(unfilteredChunkIndex, entities[i], workProvider);
                }
            }
        }

        /// <summary>
        /// Job to set the workplaces for all companies with an override directly.
        /// When entity command buffer is not needed, it is because RWH updated WorkProvider directly in its job.
        /// So WorkProvider can be updated directly in this job.
        /// </summary>
        [BurstCompile]
        private struct OverrideWorkplacesJobDirect : IJobChunk
        {
            // Parameters.
            public ComponentTypeHandle<WorkProvider> ComponentTypeHandleWorkProvider;
            [ReadOnly] public ComponentTypeHandle<WorkplacesOverride> ComponentTypeHandleWorkplacesOverride;

            /// <summary>
            /// Job execution.
            /// </summary>
            public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
            {
                // Do each override.
                NativeArray<WorkProvider      > workProviders       = chunk.GetNativeArray(ref ComponentTypeHandleWorkProvider);
                NativeArray<WorkplacesOverride> workplacesOverrides = chunk.GetNativeArray(ref ComponentTypeHandleWorkplacesOverride);
                int length = workplacesOverrides.Length;
                for (int i = 0; i < length; i++)
                {
                    // Set workplaces to override value directly.
                    WorkProvider workProvider = workProviders[i];
                    workProvider.m_MaxWorkers = workplacesOverrides[i].Value;
                    workProviders[i] = workProvider;
                }
            }
        }
    }
}
