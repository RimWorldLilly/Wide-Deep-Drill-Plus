using System;
using System.Collections.Generic;
using HarmonyLib;
using GuangJueDeepDrill;
using RimWorld;
using UnityEngine;
using Verse;

namespace WideDeepDrillPlus
{
    public sealed class WideDeepDrillPlusMod : Mod
    {
        public static WideDeepDrillPlusSettings Settings;
        public static WideDeepDrillPlusMod Instance { get; private set; }

        public WideDeepDrillPlusMod(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<WideDeepDrillPlusSettings>();

            // Mod instances are created before Def databases are populated.
            // Apply persisted settings only after the initial loading event completes.
            LongEventHandler.ExecuteWhenFinished(ApplyLoadedSettings);
        }

        public override string SettingsCategory()
        {
            return "WDDP_SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            DrillSettingsWindowPatch.DrawModSettings(inRect, Settings);
        }

        internal static void ApplyDrillDefSettings()
        {
            DrillDefinitionSettings.Apply(Settings);
        }

        internal static void ApplyLoadedSettings()
        {
            if (Settings == null)
            {
                return;
            }

            ApplyDrillDefSettings();
            DrillSettingsWindowPatch.ApplyAutoDrillWorkPerTick();
        }

        internal static void ApplyWorkPerTick(ThingDef def)
        {
            DrillDefinitionSettings.ApplyWorkPerTick(def, Settings);
        }
    }

    public sealed class WideDeepDrillPlusSettings : ModSettings
    {
        internal const float MinWorkSpeedFactor = 0.2f;
        internal const float MaxWorkSpeedFactor = 500f;
        internal const float MinWorkPerTick = 1f;
        internal const float MaxWorkPerTick = 60000f;
        internal const int MinFootprintSize = 1;
        internal const int MaxFootprintSize = 20;
        internal const float MinDrawSize = 0.1f;
        internal const float MaxDrawSize = 20f;
        internal const int MinInteractionOffset = -10;
        internal const int MaxInteractionOffset = 10;

        public bool overrideManualSize = true;
        public int manualSizeX = 1;
        public int manualSizeZ = 1;
        public bool overrideManualDrawSize = true;
        public float manualDrawSizeX = 1f;
        public float manualDrawSizeZ = 1f;
        public bool overrideManualInteractionCell = true;
        public int interactionCellX = 0;
        public int interactionCellZ = -1;
        public bool bypassManualPlacementRestriction = true;

        public bool overrideAutoSize = true;
        public int autoSizeX = 1;
        public int autoSizeZ = 1;
        public bool overrideAutoDrawSize = true;
        public float autoDrawSizeX = 1f;
        public float autoDrawSizeZ = 1f;
        public bool bypassAutoPlacementRestriction = true;

        public bool overrideTerrainAffordance = true;
        public string terrainAffordanceDefName = "Walkable";

        public bool overrideWorkSpeedFactor = true;
        public float workSpeedFactor = 1f;
        public bool overrideAutoWorkPerTick = true;
        public float workPerTick = 1f;

        public void ResetToDefaults()
        {
            overrideManualSize = true;
            manualSizeX = 1;
            manualSizeZ = 1;
            overrideManualDrawSize = true;
            manualDrawSizeX = 1f;
            manualDrawSizeZ = 1f;
            overrideManualInteractionCell = true;
            interactionCellX = 0;
            interactionCellZ = -1;
            bypassManualPlacementRestriction = true;

            overrideAutoSize = true;
            autoSizeX = 1;
            autoSizeZ = 1;
            overrideAutoDrawSize = true;
            autoDrawSizeX = 1f;
            autoDrawSizeZ = 1f;
            bypassAutoPlacementRestriction = true;

            overrideTerrainAffordance = true;
            terrainAffordanceDefName = "Walkable";

            overrideWorkSpeedFactor = true;
            workSpeedFactor = 1f;
            overrideAutoWorkPerTick = true;
            workPerTick = 1f;
        }

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(ref overrideManualSize, "overrideManualSize", true);
            Scribe_Values.Look(ref manualSizeX, "manualSizeX", 1);
            Scribe_Values.Look(ref manualSizeZ, "manualSizeZ", 1);
            Scribe_Values.Look(ref overrideManualDrawSize, "overrideManualDrawSize", true);
            Scribe_Values.Look(ref manualDrawSizeX, "manualDrawSizeX", 1f);
            Scribe_Values.Look(ref manualDrawSizeZ, "manualDrawSizeZ", 1f);
            Scribe_Values.Look(ref overrideManualInteractionCell, "overrideManualInteractionCell", true);
            Scribe_Values.Look(ref interactionCellX, "interactionCellX", 0);
            Scribe_Values.Look(ref interactionCellZ, "interactionCellZ", -1);
            Scribe_Values.Look(ref bypassManualPlacementRestriction, "bypassManualPlacementRestriction", true);

            Scribe_Values.Look(ref overrideAutoSize, "overrideAutoSize", true);
            Scribe_Values.Look(ref autoSizeX, "autoSizeX", 1);
            Scribe_Values.Look(ref autoSizeZ, "autoSizeZ", 1);
            Scribe_Values.Look(ref overrideAutoDrawSize, "overrideAutoDrawSize", true);
            Scribe_Values.Look(ref autoDrawSizeX, "autoDrawSizeX", 1f);
            Scribe_Values.Look(ref autoDrawSizeZ, "autoDrawSizeZ", 1f);
            Scribe_Values.Look(ref bypassAutoPlacementRestriction, "bypassAutoPlacementRestriction", true);

            Scribe_Values.Look(ref overrideTerrainAffordance, "overrideTerrainAffordance", true);
            Scribe_Values.Look(ref terrainAffordanceDefName, "terrainAffordanceDefName", "Walkable");

            Scribe_Values.Look(ref overrideWorkSpeedFactor, "overrideWorkSpeedFactor", true);
            Scribe_Values.Look(ref workSpeedFactor, "workSpeedFactor", 1f);
            Scribe_Values.Look(ref overrideAutoWorkPerTick, "overrideAutoWorkPerTick", true);
            Scribe_Values.Look(ref workPerTick, "workPerTick", MinWorkPerTick);

            manualSizeX = Mathf.Clamp(manualSizeX, MinFootprintSize, MaxFootprintSize);
            manualSizeZ = Mathf.Clamp(manualSizeZ, MinFootprintSize, MaxFootprintSize);
            autoSizeX = Mathf.Clamp(autoSizeX, MinFootprintSize, MaxFootprintSize);
            autoSizeZ = Mathf.Clamp(autoSizeZ, MinFootprintSize, MaxFootprintSize);
            manualDrawSizeX = Mathf.Clamp(manualDrawSizeX, MinDrawSize, MaxDrawSize);
            manualDrawSizeZ = Mathf.Clamp(manualDrawSizeZ, MinDrawSize, MaxDrawSize);
            autoDrawSizeX = Mathf.Clamp(autoDrawSizeX, MinDrawSize, MaxDrawSize);
            autoDrawSizeZ = Mathf.Clamp(autoDrawSizeZ, MinDrawSize, MaxDrawSize);
            interactionCellX = Mathf.Clamp(interactionCellX, MinInteractionOffset, MaxInteractionOffset);
            interactionCellZ = Mathf.Clamp(interactionCellZ, MinInteractionOffset, MaxInteractionOffset);
            workSpeedFactor = Mathf.Clamp(workSpeedFactor, MinWorkSpeedFactor, MaxWorkSpeedFactor);
            workPerTick = Mathf.Clamp(workPerTick, MinWorkPerTick, MaxWorkPerTick);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (string.IsNullOrWhiteSpace(terrainAffordanceDefName))
                {
                    terrainAffordanceDefName = "Walkable";
                }

                DrillSettingsWindowPatch.ResetNumericBuffers();
            }
        }
    }

    internal sealed class DrillDefOriginalSettings
    {
        internal IntVec2 size;
        internal Vector2 drawSize;
        internal IntVec3 interactionCellOffset;
        internal TerrainAffordanceDef terrainAffordanceNeeded;
        internal float autoWorkPerTick;
        internal bool hasAutoWorkPerTick;
    }

    internal static class DrillDefinitionSettings
    {
        private const string ManualDrillDefName = "GuangJueDeepDrill";
        private const string AutoDrillDefName = "GuangJueDeepDrill_Auto";
        private static readonly Dictionary<string, DrillDefOriginalSettings> originalSettings =
            new Dictionary<string, DrillDefOriginalSettings>();

        internal static void Apply(WideDeepDrillPlusSettings settings)
        {
            if (settings == null)
            {
                return;
            }

            ApplyToDef(DefDatabase<ThingDef>.GetNamedSilentFail(ManualDrillDefName), true, settings);
            ApplyToDef(DefDatabase<ThingDef>.GetNamedSilentFail(AutoDrillDefName), false, settings);
        }

        private static void ApplyToDef(ThingDef def, bool manual, WideDeepDrillPlusSettings settings)
        {
            if (def == null)
            {
                return;
            }

            DrillDefOriginalSettings original = GetOriginalSettings(def);

            bool overrideSize = manual ? settings.overrideManualSize : settings.overrideAutoSize;
            int sizeX = manual ? settings.manualSizeX : settings.autoSizeX;
            int sizeZ = manual ? settings.manualSizeZ : settings.autoSizeZ;
            IntVec2 desiredSize = overrideSize
                ? new IntVec2(sizeX, sizeZ)
                : original.size;
            if (!def.size.Equals(desiredSize))
            {
                def.size = desiredSize;
            }

            bool overrideDrawSize = manual ? settings.overrideManualDrawSize : settings.overrideAutoDrawSize;
            float drawSizeX = manual ? settings.manualDrawSizeX : settings.autoDrawSizeX;
            float drawSizeZ = manual ? settings.manualDrawSizeZ : settings.autoDrawSizeZ;
            Vector2 desiredDrawSize = overrideDrawSize
                ? new Vector2(drawSizeX, drawSizeZ)
                : original.drawSize;

            if (def.graphicData != null &&
                (!Mathf.Approximately(def.graphicData.drawSize.x, desiredDrawSize.x) ||
                 !Mathf.Approximately(def.graphicData.drawSize.y, desiredDrawSize.y)))
            {
                def.graphicData.drawSize = desiredDrawSize;
                // CopyFrom resets GraphicData's cached Graphic so the new draw size is used immediately.
                def.graphicData.CopyFrom(def.graphicData);
            }

            if (manual)
            {
                IntVec3 desiredInteractionCell = settings.overrideManualInteractionCell
                    ? new IntVec3(settings.interactionCellX, 0, settings.interactionCellZ)
                    : original.interactionCellOffset;

                if (!def.interactionCellOffset.Equals(desiredInteractionCell))
                {
                    def.interactionCellOffset = desiredInteractionCell;
                }
            }

            if (settings.overrideTerrainAffordance)
            {
                TerrainAffordanceDef selectedTerrain = DefDatabase<TerrainAffordanceDef>.GetNamedSilentFail(
                    settings.terrainAffordanceDefName);
                if (selectedTerrain != null)
                {
                    def.terrainAffordanceNeeded = selectedTerrain;
                }
            }
            else
            {
                def.terrainAffordanceNeeded = original.terrainAffordanceNeeded;
            }
        }

        internal static void ApplyWorkPerTick(ThingDef def, WideDeepDrillPlusSettings settings)
        {
            if (def == null || settings == null || def.comps == null)
            {
                return;
            }

            DrillDefOriginalSettings original = GetOriginalSettings(def);
            for (int i = 0; i < def.comps.Count; i++)
            {
                CompProperties_GJDD_AutoDeepDrill props = def.comps[i] as CompProperties_GJDD_AutoDeepDrill;
                if (props == null)
                {
                    continue;
                }

                props.workPerTick = settings.overrideAutoWorkPerTick
                    ? Mathf.Clamp(settings.workPerTick, WideDeepDrillPlusSettings.MinWorkPerTick, WideDeepDrillPlusSettings.MaxWorkPerTick)
                    : original.autoWorkPerTick;
                return;
            }
        }

        private static DrillDefOriginalSettings GetOriginalSettings(ThingDef def)
        {
            DrillDefOriginalSettings original;
            if (originalSettings.TryGetValue(def.defName, out original))
            {
                return original;
            }

            original = new DrillDefOriginalSettings
            {
                size = def.size,
                drawSize = def.graphicData != null ? def.graphicData.drawSize : Vector2.one,
                interactionCellOffset = def.interactionCellOffset,
                terrainAffordanceNeeded = def.terrainAffordanceNeeded
            };

            if (def.comps != null)
            {
                for (int i = 0; i < def.comps.Count; i++)
                {
                    CompProperties_GJDD_AutoDeepDrill props = def.comps[i] as CompProperties_GJDD_AutoDeepDrill;
                    if (props != null)
                    {
                        original.autoWorkPerTick = props.workPerTick;
                        original.hasAutoWorkPerTick = true;
                        break;
                    }
                }
            }

            originalSettings.Add(def.defName, original);
            return original;
        }
    }

    [StaticConstructorOnStartup]
    internal static class WideDeepDrillPlusBootstrap
    {
        static WideDeepDrillPlusBootstrap()
        {
            new Harmony("lilly.widedeepdrillplus").PatchAll();
        }
    }

    [HarmonyPatch(typeof(GuangJueDeepDrillSettings), nameof(GuangJueDeepDrillSettings.GetWorkSpeedFactor))]
    internal static class WorkSpeedFactorPatch
    {
        private static bool Prefix(GuangJueDeepDrillSettings __instance, ref float __result)
        {
            WideDeepDrillPlusSettings settings = WideDeepDrillPlusMod.Settings;
            if (settings == null || !settings.overrideWorkSpeedFactor)
            {
                return true;
            }

            __result = Mathf.Clamp(
                settings.workSpeedFactor,
                WideDeepDrillPlusSettings.MinWorkSpeedFactor,
                WideDeepDrillPlusSettings.MaxWorkSpeedFactor);
            return false;
        }
    }

    [HarmonyPatch(typeof(PlaceWorker_InvalidOverSubstructure), nameof(PlaceWorker_InvalidOverSubstructure.AllowsPlacing))]
    internal static class InvalidOverSubstructurePatch
    {
        private static bool Prefix(BuildableDef checkingDef, ref AcceptanceReport __result)
        {
            WideDeepDrillPlusSettings settings = WideDeepDrillPlusMod.Settings;
            if (settings == null || checkingDef == null)
            {
                return true;
            }

            bool bypassRestriction =
                (checkingDef.defName == "GuangJueDeepDrill" && settings.bypassManualPlacementRestriction) ||
                (checkingDef.defName == "GuangJueDeepDrill_Auto" && settings.bypassAutoPlacementRestriction);

            if (!bypassRestriction)
            {
                return true;
            }

            __result = AcceptanceReport.WasAccepted;
            return false;
        }
    }

    [HarmonyPatch(typeof(GuangJueDeepDrillSettings), nameof(GuangJueDeepDrillSettings.DoWindowContents))]
    internal static class DrillSettingsWindowPatch
    {
        private static string workSpeedBuffer = string.Empty;
        private static string workPerTickBuffer = string.Empty;
        private static string manualSizeXBuffer = string.Empty;
        private static string manualSizeZBuffer = string.Empty;
        private static string manualDrawSizeXBuffer = string.Empty;
        private static string manualDrawSizeZBuffer = string.Empty;
        private static string interactionCellXBuffer = string.Empty;
        private static string interactionCellZBuffer = string.Empty;
        private static string autoSizeXBuffer = string.Empty;
        private static string autoSizeZBuffer = string.Empty;
        private static string autoDrawSizeXBuffer = string.Empty;
        private static string autoDrawSizeZBuffer = string.Empty;
        private static bool numericBuffersInitialized;
        private static List<ThingDef> cachedDeepResources;
        private static Vector2 resourceScrollPosition;
        private static Vector2 settingsScrollPosition;
        private static float resourceScrollViewHeight = 300f;

        private static bool Prefix(Rect inRect, GuangJueDeepDrillSettings __instance)
        {
            WideDeepDrillPlusSettings settings = WideDeepDrillPlusMod.Settings;
            if (settings == null)
            {
                return true;
            }

            float headerHeight = Text.LineHeight * 10f + 12f;
            Rect headerRect = new Rect(inRect.x, inRect.y, inRect.width, headerHeight);
            Listing_Standard headerListing = new Listing_Standard();
            headerListing.Begin(headerRect);

            EnsureNumericBuffers(settings);

            bool settingsChanged = false;
            bool autoWorkPerTickChanged = false;
            DrawWorkSettings(headerListing, settings, ref settingsChanged, ref autoWorkPerTickChanged);

            headerListing.End();

            if (settingsChanged)
            {
                if (autoWorkPerTickChanged)
                {
                    ApplyAutoDrillWorkPerTick();
                }

                SaveSettings();
            }

            Rect listRect = new Rect(
                inRect.x,
                headerRect.yMax + 6f,
                inRect.width,
                inRect.height - headerRect.height - 6f);
            Rect viewRect = new Rect(0f, 0f, listRect.width - 16f, resourceScrollViewHeight);
            Widgets.BeginScrollView(listRect, ref resourceScrollPosition, viewRect);

            Listing_Standard list = new Listing_Standard();
            list.Begin(viewRect);
            list.Label("GJDD_SettingsResources".Translate());
            list.Label("GJDD_SettingsResourcesNote".Translate());
            list.GapLine();

            foreach (ThingDef def in GetDeepResourceDefs())
            {
                bool enabled = __instance.IsResourceEnabled(def);
                list.CheckboxLabeled(def.LabelCap, ref enabled);
                __instance.SetResourceEnabled(def, enabled);
            }

            resourceScrollViewHeight = list.CurHeight + 6f;
            list.End();
            Widgets.EndScrollView();
            return false;
        }

        internal static void DrawModSettings(Rect inRect, WideDeepDrillPlusSettings settings)
        {
            if (settings == null)
            {
                return;
            }

            EnsureNumericBuffers(settings);

            Rect viewRect = new Rect(0f, 0f, inRect.width - 16f, Mathf.Max(inRect.height, 1500f));
            Widgets.BeginScrollView(inRect, ref settingsScrollPosition, viewRect);

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(viewRect);

            bool settingsChanged = false;
            bool defSettingsChanged = false;
            bool autoWorkPerTickChanged = false;

            listing.Label("WDDP_ManualSection".Translate());
            listing.GapLine();

            DrawToggle(listing, "WDDP_ManualOverrideSize", ref settings.overrideManualSize, ref settingsChanged, ref defSettingsChanged);
            if (settings.overrideManualSize)
            {
                DrawIntSetting(listing, "WDDP_SizeX", ref settings.manualSizeX, ref manualSizeXBuffer,
                    WideDeepDrillPlusSettings.MinFootprintSize, WideDeepDrillPlusSettings.MaxFootprintSize,
                    ref settingsChanged, ref defSettingsChanged);
                DrawIntSetting(listing, "WDDP_SizeZ", ref settings.manualSizeZ, ref manualSizeZBuffer,
                    WideDeepDrillPlusSettings.MinFootprintSize, WideDeepDrillPlusSettings.MaxFootprintSize,
                    ref settingsChanged, ref defSettingsChanged);
            }

            DrawToggle(listing, "WDDP_ManualOverrideDrawSize", ref settings.overrideManualDrawSize, ref settingsChanged, ref defSettingsChanged);
            if (settings.overrideManualDrawSize)
            {
                DrawFloatSetting(listing, "WDDP_DrawSizeX", ref settings.manualDrawSizeX, ref manualDrawSizeXBuffer,
                    WideDeepDrillPlusSettings.MinDrawSize, WideDeepDrillPlusSettings.MaxDrawSize,
                    ref settingsChanged, ref defSettingsChanged);
                DrawFloatSetting(listing, "WDDP_DrawSizeZ", ref settings.manualDrawSizeZ, ref manualDrawSizeZBuffer,
                    WideDeepDrillPlusSettings.MinDrawSize, WideDeepDrillPlusSettings.MaxDrawSize,
                    ref settingsChanged, ref defSettingsChanged);
            }

            DrawToggle(listing, "WDDP_ManualOverrideInteractionCell", ref settings.overrideManualInteractionCell, ref settingsChanged, ref defSettingsChanged);
            if (settings.overrideManualInteractionCell)
            {
                DrawIntSetting(listing, "WDDP_InteractionCellX", ref settings.interactionCellX, ref interactionCellXBuffer,
                    WideDeepDrillPlusSettings.MinInteractionOffset, WideDeepDrillPlusSettings.MaxInteractionOffset,
                    ref settingsChanged, ref defSettingsChanged);
                DrawIntSetting(listing, "WDDP_InteractionCellZ", ref settings.interactionCellZ, ref interactionCellZBuffer,
                    WideDeepDrillPlusSettings.MinInteractionOffset, WideDeepDrillPlusSettings.MaxInteractionOffset,
                    ref settingsChanged, ref defSettingsChanged);
            }

            DrawToggle(listing, "WDDP_ManualBypassPlacementRestriction",
                ref settings.bypassManualPlacementRestriction, ref settingsChanged, ref defSettingsChanged);

            listing.Gap(12f);
            listing.Label("WDDP_AutoSection".Translate());
            listing.GapLine();

            DrawToggle(listing, "WDDP_AutoOverrideSize", ref settings.overrideAutoSize, ref settingsChanged, ref defSettingsChanged);
            if (settings.overrideAutoSize)
            {
                DrawIntSetting(listing, "WDDP_SizeX", ref settings.autoSizeX, ref autoSizeXBuffer,
                    WideDeepDrillPlusSettings.MinFootprintSize, WideDeepDrillPlusSettings.MaxFootprintSize,
                    ref settingsChanged, ref defSettingsChanged);
                DrawIntSetting(listing, "WDDP_SizeZ", ref settings.autoSizeZ, ref autoSizeZBuffer,
                    WideDeepDrillPlusSettings.MinFootprintSize, WideDeepDrillPlusSettings.MaxFootprintSize,
                    ref settingsChanged, ref defSettingsChanged);
            }

            DrawToggle(listing, "WDDP_AutoOverrideDrawSize", ref settings.overrideAutoDrawSize, ref settingsChanged, ref defSettingsChanged);
            if (settings.overrideAutoDrawSize)
            {
                DrawFloatSetting(listing, "WDDP_DrawSizeX", ref settings.autoDrawSizeX, ref autoDrawSizeXBuffer,
                    WideDeepDrillPlusSettings.MinDrawSize, WideDeepDrillPlusSettings.MaxDrawSize,
                    ref settingsChanged, ref defSettingsChanged);
                DrawFloatSetting(listing, "WDDP_DrawSizeZ", ref settings.autoDrawSizeZ, ref autoDrawSizeZBuffer,
                    WideDeepDrillPlusSettings.MinDrawSize, WideDeepDrillPlusSettings.MaxDrawSize,
                    ref settingsChanged, ref defSettingsChanged);
            }

            DrawToggle(listing, "WDDP_AutoBypassPlacementRestriction",
                ref settings.bypassAutoPlacementRestriction, ref settingsChanged, ref defSettingsChanged);

            listing.Gap(12f);
            listing.Label("WDDP_CommonSection".Translate());
            listing.GapLine();

            DrawToggle(listing, "WDDP_OverrideTerrainAffordance",
                ref settings.overrideTerrainAffordance, ref settingsChanged, ref defSettingsChanged);
            if (settings.overrideTerrainAffordance)
            {
                DrawTerrainAffordanceSelector(listing, settings);
            }

            listing.Gap(12f);
            listing.Label("WDDP_WorkSection".Translate());
            listing.GapLine();
            DrawWorkSettings(listing, settings, ref settingsChanged, ref autoWorkPerTickChanged);

            listing.Gap(12f);
            if (listing.ButtonText("WDDP_ResetSettings".Translate()))
            {
                settings.ResetToDefaults();
                ResetNumericBuffers();
                settingsChanged = true;
                defSettingsChanged = true;
                autoWorkPerTickChanged = true;
            }

            listing.End();
            Widgets.EndScrollView();

            if (settingsChanged)
            {
                if (defSettingsChanged)
                {
                    WideDeepDrillPlusMod.ApplyDrillDefSettings();
                }

                if (autoWorkPerTickChanged)
                {
                    ApplyAutoDrillWorkPerTick();
                }

                SaveSettings();
            }
        }

        private static void DrawToggle(
            Listing_Standard listing,
            string key,
            ref bool value,
            ref bool settingsChanged,
            ref bool defSettingsChanged)
        {
            bool previous = value;
            listing.CheckboxLabeled(key.Translate(), ref value);
            if (previous != value)
            {
                settingsChanged = true;
                defSettingsChanged = true;
            }
        }

        private static void DrawIntSetting(
            Listing_Standard listing,
            string labelKey,
            ref int value,
            ref string buffer,
            int min,
            int max,
            ref bool settingsChanged,
            ref bool defSettingsChanged)
        {
            listing.Label(labelKey.Translate());
            if (DrawIntSliderWithNumericField(listing, ref value, ref buffer, min, max))
            {
                settingsChanged = true;
                defSettingsChanged = true;
            }
        }

        private static void DrawFloatSetting(
            Listing_Standard listing,
            string labelKey,
            ref float value,
            ref string buffer,
            float min,
            float max,
            ref bool settingsChanged,
            ref bool defSettingsChanged)
        {
            listing.Label(labelKey.Translate());
            if (DrawSliderWithNumericField(listing, ref value, ref buffer, min, max))
            {
                settingsChanged = true;
                defSettingsChanged = true;
            }
        }

        private static bool DrawSliderWithNumericField(
            Listing_Standard listing,
            ref float value,
            ref string buffer,
            float min,
            float max)
        {
            Rect rowRect = listing.GetRect(30f);
            float fieldWidth = Mathf.Min(90f, rowRect.width * 0.35f);
            float sliderWidth = Mathf.Max(0f, rowRect.width - fieldWidth - 10f);
            Rect sliderRect = new Rect(rowRect.x, rowRect.y, sliderWidth, rowRect.height);
            Rect fieldRect = new Rect(sliderRect.xMax + 10f, rowRect.y, fieldWidth, rowRect.height);

            float previousValue = value;
            float sliderValue = Widgets.HorizontalSlider(sliderRect, value, min, max);
            if (!Mathf.Approximately(sliderValue, previousValue))
            {
                value = sliderValue;
                buffer = value.ToString("0.##");
            }

            Widgets.TextFieldNumeric<float>(fieldRect, ref value, ref buffer, min, max);
            value = Mathf.Clamp(value, min, max);
            if (!Mathf.Approximately(value, previousValue))
            {
                buffer = value.ToString("0.##");
                return true;
            }

            return false;
        }

        private static bool DrawIntSliderWithNumericField(
            Listing_Standard listing,
            ref int value,
            ref string buffer,
            int min,
            int max)
        {
            Rect rowRect = listing.GetRect(30f);
            float fieldWidth = Mathf.Min(90f, rowRect.width * 0.35f);
            float sliderWidth = Mathf.Max(0f, rowRect.width - fieldWidth - 10f);
            Rect sliderRect = new Rect(rowRect.x, rowRect.y, sliderWidth, rowRect.height);
            Rect fieldRect = new Rect(sliderRect.xMax + 10f, rowRect.y, fieldWidth, rowRect.height);

            int previousValue = value;
            float sliderValue = Widgets.HorizontalSlider(sliderRect, value, min, max);
            int roundedSliderValue = Mathf.Clamp(Mathf.RoundToInt(sliderValue), min, max);
            if (roundedSliderValue != value)
            {
                value = roundedSliderValue;
                buffer = value.ToString();
            }

            Widgets.TextFieldNumeric<int>(fieldRect, ref value, ref buffer, min, max);
            value = Mathf.Clamp(value, min, max);
            if (value != previousValue)
            {
                buffer = value.ToString();
                return true;
            }

            return false;
        }

        private static void DrawWorkSettings(
            Listing_Standard listing,
            WideDeepDrillPlusSettings settings,
            ref bool settingsChanged,
            ref bool autoWorkPerTickChanged)
        {
            bool previousOverrideWorkSpeed = settings.overrideWorkSpeedFactor;
            listing.CheckboxLabeled("WDDP_OverrideWorkSpeed".Translate(), ref settings.overrideWorkSpeedFactor);
            if (previousOverrideWorkSpeed != settings.overrideWorkSpeedFactor)
            {
                settingsChanged = true;
            }

            if (settings.overrideWorkSpeedFactor)
            {
                listing.Label("WDDP_SettingsWorkSpeed".Translate());
                int percent = Mathf.RoundToInt(settings.workSpeedFactor * 100f);
                listing.Label("WDDP_SettingsWorkSpeedValue".Translate(percent));
                if (DrawSliderWithNumericField(
                    listing,
                    ref settings.workSpeedFactor,
                    ref workSpeedBuffer,
                    WideDeepDrillPlusSettings.MinWorkSpeedFactor,
                    WideDeepDrillPlusSettings.MaxWorkSpeedFactor))
                {
                    settingsChanged = true;
                }
            }

            bool previousOverrideAutoWork = settings.overrideAutoWorkPerTick;
            listing.CheckboxLabeled("WDDP_OverrideWorkPerTick".Translate(), ref settings.overrideAutoWorkPerTick);
            if (previousOverrideAutoWork != settings.overrideAutoWorkPerTick)
            {
                settingsChanged = true;
                autoWorkPerTickChanged = true;
            }

            if (settings.overrideAutoWorkPerTick)
            {
                listing.Label("WDDP_SettingsWorkPerTick".Translate());
                listing.Label("WDDP_SettingsWorkPerTickValue".Translate(Mathf.RoundToInt(settings.workPerTick)));
                if (DrawSliderWithNumericField(
                    listing,
                    ref settings.workPerTick,
                    ref workPerTickBuffer,
                    WideDeepDrillPlusSettings.MinWorkPerTick,
                    WideDeepDrillPlusSettings.MaxWorkPerTick))
                {
                    settingsChanged = true;
                    autoWorkPerTickChanged = true;
                }
            }
        }

        private static void DrawTerrainAffordanceSelector(Listing_Standard listing, WideDeepDrillPlusSettings settings)
        {
            TerrainAffordanceDef current = DefDatabase<TerrainAffordanceDef>.GetNamedSilentFail(
                settings.terrainAffordanceDefName);
            string currentLabel = current != null
                ? current.LabelCap.ToString()
                : "WDDP_TerrainAffordanceMissing".Translate(settings.terrainAffordanceDefName).ToString();

            listing.Label("WDDP_TerrainAffordance".Translate());
            if (!listing.ButtonText(currentLabel))
            {
                return;
            }

            List<TerrainAffordanceDef> affordances = new List<TerrainAffordanceDef>(
                DefDatabase<TerrainAffordanceDef>.AllDefsListForReading);
            affordances.Sort((a, b) => string.Compare(
                a.LabelCap.ToString(),
                b.LabelCap.ToString(),
                StringComparison.OrdinalIgnoreCase));

            List<FloatMenuOption> options = new List<FloatMenuOption>();
            for (int i = 0; i < affordances.Count; i++)
            {
                TerrainAffordanceDef selected = affordances[i];
                options.Add(new FloatMenuOption(selected.LabelCap.ToString(), delegate
                {
                    settings.terrainAffordanceDefName = selected.defName;
                    WideDeepDrillPlusMod.ApplyDrillDefSettings();
                    SaveSettings();
                }));
            }

            Find.WindowStack.Add(new FloatMenu(options));
        }

        internal static void SaveSettings()
        {
            WideDeepDrillPlusMod.Instance?.WriteSettings();
        }

        internal static void ResetNumericBuffers()
        {
            numericBuffersInitialized = false;
            workSpeedBuffer = string.Empty;
            workPerTickBuffer = string.Empty;
            manualSizeXBuffer = string.Empty;
            manualSizeZBuffer = string.Empty;
            manualDrawSizeXBuffer = string.Empty;
            manualDrawSizeZBuffer = string.Empty;
            interactionCellXBuffer = string.Empty;
            interactionCellZBuffer = string.Empty;
            autoSizeXBuffer = string.Empty;
            autoSizeZBuffer = string.Empty;
            autoDrawSizeXBuffer = string.Empty;
            autoDrawSizeZBuffer = string.Empty;
        }

        private static void EnsureNumericBuffers(WideDeepDrillPlusSettings settings)
        {
            if (numericBuffersInitialized || settings == null)
            {
                return;
            }

            workSpeedBuffer = settings.workSpeedFactor.ToString("0.##");
            workPerTickBuffer = settings.workPerTick.ToString("0.##");
            manualSizeXBuffer = settings.manualSizeX.ToString();
            manualSizeZBuffer = settings.manualSizeZ.ToString();
            manualDrawSizeXBuffer = settings.manualDrawSizeX.ToString("0.##");
            manualDrawSizeZBuffer = settings.manualDrawSizeZ.ToString("0.##");
            interactionCellXBuffer = settings.interactionCellX.ToString();
            interactionCellZBuffer = settings.interactionCellZ.ToString();
            autoSizeXBuffer = settings.autoSizeX.ToString();
            autoSizeZBuffer = settings.autoSizeZ.ToString();
            autoDrawSizeXBuffer = settings.autoDrawSizeX.ToString("0.##");
            autoDrawSizeZBuffer = settings.autoDrawSizeZ.ToString("0.##");
            numericBuffersInitialized = true;
        }

        internal static void ApplyAutoDrillWorkPerTick()
        {
            List<ThingDef> defs = DefDatabase<ThingDef>.AllDefsListForReading;
            for (int i = 0; i < defs.Count; i++)
            {
                if (defs[i].defName == "GuangJueDeepDrill_Auto")
                {
                    WideDeepDrillPlusMod.ApplyWorkPerTick(defs[i]);
                }
            }
        }

        private static List<ThingDef> GetDeepResourceDefs()
        {
            if (cachedDeepResources != null)
            {
                return cachedDeepResources;
            }

            cachedDeepResources = new List<ThingDef>();
            List<ThingDef> allDefs = DefDatabase<ThingDef>.AllDefsListForReading;
            for (int i = 0; i < allDefs.Count; i++)
            {
                if (allDefs[i].deepCommonality > 0f)
                {
                    cachedDeepResources.Add(allDefs[i]);
                }
            }

            cachedDeepResources.Sort((a, b) => string.Compare(
                a.LabelCap.ToString(),
                b.LabelCap.ToString(),
                StringComparison.OrdinalIgnoreCase));
            return cachedDeepResources;
        }
    }

    [HarmonyPatch(typeof(Dialog_ModSettings), nameof(Dialog_ModSettings.PreClose))]
    internal static class Dialog_ModSettings_PreClose_Patch
    {
        private static void Postfix()
        {
            DrillSettingsWindowPatch.SaveSettings();
        }
    }

    [HarmonyPatch(typeof(CompGJDD_AutoDeepDrill), nameof(CompGJDD_AutoDeepDrill.PostSpawnSetup))]
    internal static class AutoDrillWorkPerTickPatch
    {
        private static void Postfix(CompGJDD_AutoDeepDrill __instance)
        {
            if (__instance.parent != null)
            {
                WideDeepDrillPlusMod.ApplyWorkPerTick(__instance.parent.def);
            }
        }
    }
}
