using System;
using System.Collections.Generic;
using System.IO;

static class Program
{
    static int Main()
    {
        try
        {
            NormalizeTests();
            ConfigFileTests();
            DefaultsTests();
            LogOnceTests();
            Console.WriteLine("OK: filtro de sonidos");
            return 0;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine("FALLO: " + e.Message);
            return 1;
        }
    }

    static void NormalizeTests()
    {
        Check(SoundFilter.Normalize(" Sounds/Misc/Open_Chest.WAV ") == "Open_Chest", "normaliza ruta y extensión");
        Check(SoundFilter.Normalize("C:\\Sounds\\open_chest.ogg") == "open_chest", "normaliza ruta de Windows");
        Check(SoundFilter.Normalize("open_chest") == "open_chest", "deja el nombre intacto");
    }

    static void ConfigFileTests()
    {
        string dir = TempDir();
        try
        {
            File.WriteAllText(Path.Combine(dir, "blocked-sounds.txt"), "  OPEN_CHEST  \n# comentario\n\n");
            SoundFilter.Reset();
            SoundFilter.Load(dir, delegate { });

            Check(SoundFilter.IsBlocked("Sounds/Open_Chest.wav"), "el archivo bloquea con mayúsculas, ruta y extensión");
            Check(!SoundFilter.IsBlocked("treefallimpact"), "el archivo reemplaza la lista interna");
            Check(!SoundFilter.IsBlocked(null), "null no está bloqueado");
            Check(!SoundFilter.IsBlocked(""), "vacío no está bloqueado");
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    static void DefaultsTests()
    {
        string dir = TempDir();
        try
        {
            SoundFilter.Reset();
            SoundFilter.Load(dir, delegate { });

            Check(SoundFilter.IsBlocked("treefallimpact"), "la lista interna bloquea árboles");
            Check(SoundFilter.IsBlocked("open_chest"), "la lista interna bloquea cofres");
            Check(!SoundFilter.IsBlocked("open_door_wood"), "las puertas siguen sonando");
            Check(!SoundFilter.IsBlocked("zombie_01"), "los zombies siguen sonando");
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    static void LogOnceTests()
    {
        string dir = TempDir();
        try
        {
            File.WriteAllText(Path.Combine(dir, "blocked-sounds.txt"), "open_chest\n");
            var logs = new List<string>();
            SoundFilter.Reset();
            SoundFilter.Load(dir, logs.Add);

            SoundFilter.IsBlocked("open_chest");
            SoundFilter.IsBlocked("open_chest");

            int count = 0;
            foreach (string line in logs)
                if (line == "Silenciado: open_chest") count++;
            Check(count == 1, "cada sonido se registra una sola vez");
        }
        finally
        {
            Directory.Delete(dir, true);
        }
    }

    static string TempDir()
    {
        string dir = Path.Combine(Path.GetTempPath(), "silenciotareas-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
