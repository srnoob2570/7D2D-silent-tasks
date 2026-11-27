using System;
using System.Collections.Generic;
using System.IO;

// Filtro puro, sin dependencias del juego: se puede probar con mcs/mono.
internal static class SoundFilter
{
    static readonly HashSet<string> Blocked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    static readonly HashSet<string> Logged = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    static Action<string> log = delegate { };
    static bool loaded;

    internal static int Count { get { return Blocked.Count; } }

    internal static void Load(string folder, Action<string> logger)
    {
        if (loaded) return;
        loaded = true;
        log = logger ?? delegate { };

        string path = null;
        if (!string.IsNullOrEmpty(folder))
        {
            if (File.Exists(folder)) folder = Path.GetDirectoryName(folder);
            if (!string.IsNullOrEmpty(folder)) path = Path.Combine(folder, "blocked-sounds.txt");
        }

        if (path != null && File.Exists(path))
        {
            try
            {
                LoadLines(File.ReadAllLines(path));
                log("Lista cargada: " + path + " (" + Blocked.Count + " sonidos).");
                return;
            }
            catch (Exception e)
            {
                log("No pude leer " + path + ": " + e.Message + ". Uso la lista interna.");
                Blocked.Clear();
            }
        }

        LoadLines(Defaults.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
        log("Lista interna cargada (" + Blocked.Count + " sonidos).");
    }

    internal static void LoadLines(IEnumerable<string> lines)
    {
        foreach (string raw in lines)
        {
            if (raw == null) continue;
            string line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            Blocked.Add(Normalize(line));
        }
    }

    internal static bool IsBlocked(string soundGroupName)
    {
        if (string.IsNullOrEmpty(soundGroupName)) return false;
        string name = Normalize(soundGroupName);
        if (!Blocked.Contains(name)) return false;

        lock (Logged)
        {
            if (Logged.Add(name)) log("Silenciado: " + name);
        }
        return true;
    }

    internal static string Normalize(string name)
    {
        name = name.Trim();
        int slash = name.LastIndexOf('/');
        int backslash = name.LastIndexOf('\\');
        if (backslash > slash) slash = backslash;
        if (slash >= 0) name = name.Substring(slash + 1);

        int dot = name.LastIndexOf('.');
        if (dot > 0)
        {
            string ext = name.Substring(dot).ToLowerInvariant();
            if (ext == ".wav" || ext == ".ogg" || ext == ".mp3") name = name.Substring(0, dot);
        }
        return name;
    }

    internal static void Reset()
    {
        Blocked.Clear();
        Logged.Clear();
        log = delegate { };
        loaded = false;
    }

    const string Defaults = @"
trunkbreak
treefallimpact
treelogimpact
woodhitwood

open_workbench
close_workbench
campfire_open
campfire_close
forge_open
forge_close
chem_station_open
chem_station_close
cement_mixer_open
cement_mixer_close
craft_click_craft
craft_click_recipe
campfire_click_craft
campfire_cook_click
forge_smelt_click
chem_station_mix_click
chem_station_click_craft
cement_mixer_start_click

open_chest
close_chest
open_cardboard
close_cardboard
open_cash_register
close_cash_register
open_clothes_rack
close_clothes_rack
open_cooler
close_cooler
open_corpse
close_corpse
open_cupboard
close_cupboard
open_drawer
close_drawer
open_dumpster
close_dumpster
open_file_cabinet
close_file_cabinet
open_fridge
close_fridge
open_garbage
close_garbage
open_locker
close_locker
open_mailbox
close_mailbox
open_medicine_cabinet
close_medicine_cabinet
open_pill_case
close_pill_case
open_safe
close_safe
open_shopping_basket
close_shopping_basket
open_shopping_cart
close_shopping_cart
open_stump
close_stump
open_suitcase
close_suitcase
open_supply_crate
close_supply_crate
open_toolbox
close_toolbox
open_toolchest
close_toolchest
open_trashcan
close_trashcan
open_vending
close_vending
open_backpack
close_backpack
open_apache_artifact_chest
close_apache_artifact_chest
crate_wood_open
crate_wood_close
crate_iron_open
crate_iron_close
crate_steel_open
crate_steel_close
coffin_wood_open
coffin_wood_close
casket_metal_open
casket_metal_close
";
}
