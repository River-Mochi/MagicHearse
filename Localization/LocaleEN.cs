// <copyright file="LocaleEN.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleEN.cs
// English en-US locale for Magic Hearse.

namespace MagicHearse
{
    using System.Collections.Generic; // IEnumerable, Dictionary, KeyValuePair
    using Colossal; // IDictionarySource, IDictionaryEntryError

    /// <summary>
    /// English localization source for Magic Hearse [MH].</summary>
    public sealed class LocaleEN : IDictionarySource
    {
        private readonly MHSetting m_Setting;

        /// <summary>
        /// Constructs the English locale generator.</summary>
        /// <param name="setting">Settings object used for locale IDs.</param>
        public LocaleEN(MHSetting setting)
        {
            m_Setting = setting;
        }

        /// <summary>
        /// Creates all English localization entries for this mod.</summary>
        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            string title = Mod.kModName;

            if (!string.IsNullOrEmpty(Mod.ModVersion))
            {
                title = title + " (" + Mod.ModVersion + ")";
            }
            return new Dictionary<string, string>

            {
                // Options mod name
                { m_Setting.GetSettingsLocaleID(), title },

                // Tabs
                { m_Setting.GetOptionTabLocaleID(MHSetting.kActionsTab), "Actions" },
                { m_Setting.GetOptionTabLocaleID(MHSetting.kAboutTab), "About" },

                // Groups
                { m_Setting.GetOptionGroupLocaleID(MHSetting.kAutoCleanGrp),   "Auto Clean" },
                { m_Setting.GetOptionGroupLocaleID(MHSetting.kSelfManageGrp),  "Self Manage" },
                { m_Setting.GetOptionGroupLocaleID(MHSetting.kAdvancedGrp),    "Advanced" },
                { m_Setting.GetOptionGroupLocaleID(MHSetting.kStatusGrp),      "Status" },
                { m_Setting.GetOptionGroupLocaleID(MHSetting.kAboutInfoGrp),   "Mod info" },
                { m_Setting.GetOptionGroupLocaleID(MHSetting.kAboutLinksGrp),  "Links" },
                { m_Setting.GetOptionGroupLocaleID(MHSetting.kDebugGrp),       "Debug" },

                // Auto Clean (magic)
                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.EnableMagicHearse)), "Enable Magic Clean" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.EnableMagicHearse)),
                    "Auto removes dead corpses that require transport (hearse).\n" +
                    "Magic clean is mutually exclusive with self-manage, pick one or the other.\n"+
                    "Turn off all checkboxes to disable the mod without removing it.\n"+
                    "Tech note: must be IsDead = true and WaitingForHearse = true."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.MagicResetCemetery)), "Reset full cemetery" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.MagicResetCemetery)),
                    "**Empties a full cemetery** so it's not blocked with a FULL icon.\n" +
                    "Magic Clean removes most corpses before burial — this still clears any cemetery that's **already full**.\n" +
                    "<[ ] Default OFF>.\n" +
                    "Enable this only if cemeteries are already full.\n" +
                    "This option helps when cleaning up old cities, but should not need to stay enabled if Magic Clean is enabled.\n" +
                    "A new cemetery will normally never fill up if Magic Clean is ON."
                },

                // Self Manage (FD)
                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.FuneralDirector)), "Funeral Director" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.FuneralDirector)),
                    "Self manage and optimize normal game death systems.\n" +
                    "**Scale values:** rate, fleet, storage.\n" +
                    "Optional: **increase workers** too."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.HearseWarningMinutes)), "Death alert icon delay" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.HearseWarningMinutes)),
                    "This is the total minutes a hearse has to get to a building before **waiting-for-hearse** problem icons appear.\n" +
                    "**3 minutes** is close to the game default of ~2.5 simulation minutes.\n" +
                    "This can be increased to give hearses a more reasonable time to complete the trip before the death icon appears.\n" +
                    "Note:\n"+
                    "- <Suggested: 10 minutes>. Try higher for heavily congested cities.\n"+
                    "- Check the Status report at the bottom for how many are past due.\n" +
                    "- existing visible icons are not hidden when the time value is first increased, give it time to settle in while old jobs finish.\n" +
                    "- allow current dispatches to finish naturally or use <Magic Clean [x]> checkbox one time for a quick fresh start with new time schedules."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.ProcScalar)), "Crematorium processing" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.ProcScalar)),
                    "**Crematorium processing speed.**\n" +
                    "Higher values cremate bodies and free facility storage sooner.\n" +
                    "**100%** = vanilla game default."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.StorageScalar)), "Cemetery storage" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.StorageScalar)),
                    "**Cemetery storage capacity** for the main building.\n" +
                    "More capacity lets a full cemetery accept pickups again.\n" +
                    "It does not send more hearses unless lack of room was blocking the facility.\n" +
                    "**100%** = vanilla game default."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.AutoResetCemetery)), "Reset full cemetery" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.AutoResetCemetery)),
                    "**Empties a full cemetery** so it's not blocked with a FULL icon above the building.\n" +
                    "No need to delete and rebuild full cemeteries anymore.\n" +
                    "Turn this OFF to use gradual **Cemetery turnover rate** instead.\n" +
                    "<[ ✓ ] Default ON>"
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.CemeteryTurnoverScalar)), "Cemetery turnover rate" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.CemeteryTurnoverScalar)),
                    "**Gradually frees occupied cemetery graves.**\n" +
                    "Higher values make grave spaces available again faster than vanilla.\n" +
                    "If cemeteries still fill too often at 500%,\n" +
                    "enable **[Reset full cemetery]** instead.\n" +
                    "**100%** = game default rate of recycling for graves."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.FleetScalar)), "Total Hearses" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.FleetScalar)),
                    "**Maximum hearses** per facility.\n" +
                    "**100%** = vanilla game default.\n" +
                    "**[Note]** Too many hearses may affect traffic depending on death rate."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.HearseSpeedScalar)), "Hearse speed" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.HearseSpeedScalar)),
                    "**Increases hearse maximum allowed driving speed**.\n" +
                    "**100%** = vanilla game default.\n" +
                    "<Road speed limits still apply>.\n\n" +
                    "Also scales acceleration/braking (gentle) so the new top speed does not create extreme launch/stop behavior.\n" +
                    "Note: even if the hearse’s max speed is increased, its actual driving speed is influenced by:\n" +
                    "vehicle max allowed, road speed limit, Game's own AI safe speed (curves, road damage), and traffic."

                },

                // Workers compatibility toggle
                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.ControlWorkers)), "Adjust workers" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.ControlWorkers)),
                    "Compatibility toggle:\n" +
                    "**Enable [✓]** to increase the number of workers.\n" +
                    "**[o_o]** Leave OFF if you want **ConfigXML** or another mod to control deathcare workers."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.WorkersScalar)), "Maximum workers" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.WorkersScalar)),
                    "**Increases maximum workers** allowed.\n" +
                    "**100%** = vanilla game default."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.ResetGameDefaults)), "Reset sliders" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.ResetGameDefaults)),
                    "Sets percentage sliders to **100%** and the death alert icon delay to **3 minutes**.\n" +
                    "100% = vanilla game default."
                },

                // STATUS fields (SHORT labels; left column is narrow!)

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.StatusSummary1)), "Hearse needed" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.StatusSummary1)),
                    "**Waiting** = all dead citizens still outside and awaiting pickup.\n" +
                    "**Past due** = waiting citizens whose selected notification delay has expired.\n" +
                    " - if you have a lot past due, consider increasing the Death alert icon delay."
                },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.StatusSummary2)), "Volume" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.StatusSummary2)),
                     "**Monthly totals** from game stats.\n" +
                     "**Max/mo.** = crematorium processing plus cemetery turnover at current efficiency.\n" +
                     "This is the maximum bodies all active deathcare facilities could handle per month."
                 },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.StatusSummary3)), "Assets" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.StatusSummary3)),
                    "**Active building capacities:** total hearses, buildings, max workers.\n\n" +
                    "**Notes:**\n" +
                    "▪ Hearse: Active-not parked / (Total* hearses)\n" +
                    "▪ *Total hearse:\n" +
                    "== includes hearse in maintenance (e.g. low service budget), \n" +
                    "== does not include any disabled building hearses.\n" +
                    "▪ Status scan runs only while Options is open (or you use a slider); " +
                    "does not run per-frame in the city, so basically no performance impact :)"
                },

                // Status text templates
                { "MH_STATUS_NOT_LOADED", "Status not loaded." },
                { "MH_STATUS_NO_CITY_LOADED", "No city loaded." },
                { "MH_STATUS_STATS_NOT_AVAIL", "No city... ¯\\_(ツ)_/¯ ...No stats" },

                { "MH_STATUS_LINE1_V2", "{0} waiting | {1} past due | {2} deaths/mo" },
                { "MH_STATUS_LINE2_V2", "{0} max/mo." },
                { "MH_STATUS_LINE3", "{0} / {1} hearses | {2} / {3} buildings | {4} max workers" },
                { "MH_STATUS_UPDATED", "updated {0}" },
                { "MH_STATUS_PROCESSING_SUGGESTED", "suggested now: ~{0}% crematorium processing" },
                { "MH_STATUS_PROCESSING_MORE", "suggested now: 500% crematorium processing + more active facilities" },
                { "MH_STATUS_PROCESSING_NONE", "suggested: turn on/add crematoriums" },

                // Cemetery reset tally (session status; row + named list below Assets)
                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.StatusSummary4)), "Cemetery" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.StatusSummary4)),
                    "Shows **graves used**, active cemetery facilities, and full-cemetery resets this session.\n" +
                    "Status clears on reboot or when you switch city."
                },

                { "MH_STATUS_LINE4_V2", "{0} / {1} graves used | {2} facilities | {3}" },
                { "MH_STATUS_RESET_SINGULAR", "{0} reset" },
                { "MH_STATUS_RESET_PLURAL", "{0} resets" },
                { "MH_STATUS_CEMETERY_NONE", "none this session" },
                { "MH_STATUS_CEMETERY_ROW", "{0} ×{1}" },
                { "MH_STATUS_CEMETERY_MORE", "+{0} more" },

                // About
                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.AboutName)), "Mod" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.AboutName)), "Display name of this mod." },
                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.AboutVersion)), "Version" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.AboutVersion)), "Current version." },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.OpenParadoxMods)), "Mochi's Paradox Mods" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.OpenParadoxMods)),
                    "Opens the author’s Paradox mods page." },

                // Debug report
                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.LogReport)), "Log Report" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.LogReport)),
                    "Writes a detailed deathcare report and likely problem areas to MagicHearse.log." },

                { m_Setting.GetOptionLabelLocaleID(nameof(MHSetting.OpenLog)), "Open Log" },
                { m_Setting.GetOptionDescLocaleID(nameof(MHSetting.OpenLog)),
                    "Opens **Logs/MagicHearse.log** if it exists.\n" +
                    "If the file is not found yet, opens the Logs folder instead." },
            };
        }

        public void Unload()
        { }
    }
}
