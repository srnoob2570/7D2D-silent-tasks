using System.IO;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

public class SilencioTareasMod : IModApi
{
    public void InitMod(Mod modInstance)
    {
        string folder = modInstance != null ? modInstance.Path : null;
        if (string.IsNullOrEmpty(folder))
            folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        SoundFilter.Load(folder, msg => Log.Out("[SilencioTareas] " + msg));
        new Harmony("silenciotareas.client").PatchAll();
        Log.Out("[SilencioTareas] Activo (" + SoundFilter.Count + " sonidos bloqueados).");
    }
}

[HarmonyPatch(typeof(Audio.Manager), "Play", new[] { typeof(Vector3), typeof(string), typeof(int), typeof(bool), typeof(float) })]
static class PlayAtPositionPatch
{
    static bool Prefix(Vector3 position, string soundGroupName, int entityId, float _volumeScale, bool wantHandle, ref Audio.Handle __result)
    {
        if (!SoundFilter.IsBlocked(soundGroupName)) return true;

        // El sonido se silencia, pero la IA debe seguir oyéndolo igual que antes.
        Entity entity = null;
        if (entityId >= 0 && GameManager.Instance != null && GameManager.Instance.World != null)
            entity = GameManager.Instance.World.GetEntity(entityId);

        string resolved = soundGroupName;
        Audio.Manager.ConvertName(ref resolved, null);
        Audio.Manager.SignalAI(entity, position, resolved, _volumeScale);

        // Si el llamador espera un Handle, devolvemos uno vacío en vez de null.
        if (wantHandle) __result = new Audio.Handle(soundGroupName, null, null);
        return false;
    }
}

[HarmonyPatch(typeof(Audio.Manager), "Play", new[] { typeof(Entity), typeof(string), typeof(float), typeof(bool) })]
static class PlayOnEntityPatch
{
    static bool Prefix(Entity _entity, string soundGroupName, float volumeScale, bool wantHandle, ref Audio.Handle __result)
    {
        if (!SoundFilter.IsBlocked(soundGroupName)) return true;

        string resolved = soundGroupName;
        Audio.Manager.ConvertName(ref resolved, _entity);
        if (_entity != null)
            Audio.Manager.SignalAI(_entity, _entity.position, resolved, volumeScale);

        if (wantHandle) __result = new Audio.Handle(soundGroupName, null, null);
        return false;
    }
}

[HarmonyPatch(typeof(Audio.Manager), "PlayInsidePlayerHead", new[] { typeof(string), typeof(int), typeof(float), typeof(bool), typeof(bool) })]
static class PlayInsidePlayerHeadPatch
{
    static bool Prefix(string soundGroupName)
    {
        return !SoundFilter.IsBlocked(soundGroupName);
    }
}

[HarmonyPatch(typeof(Audio.Manager), "PlayInsidePlayerHead", new[] { typeof(string), typeof(int) })]
static class PlayInsidePlayerHeadLoopPatch
{
    static bool Prefix(string soundGroupNameBegin)
    {
        return !SoundFilter.IsBlocked(soundGroupNameBegin);
    }
}
