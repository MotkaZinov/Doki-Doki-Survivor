using UnityEditor;
using UnityEngine;

public static class RetimeWalkClips
{
    static readonly string[] Clips =
    {
        "Assets/Animations/Player/Player_Run_Front.anim",
        "Assets/Animations/Player/Player_Run_Back.anim",
        "Assets/Animations/Player/Player_Run_Side.anim",
        "Assets/Animations/Enemies/Bear_Walk_Front.anim",
        "Assets/Animations/Enemies/Bear_Walk_Back.anim",
        "Assets/Animations/Enemies/Bear_Walk_Side.anim",
        "Assets/Animations/Enemies/Fox_Walk_Front.anim",
        "Assets/Animations/Enemies/Fox_Walk_Back.anim",
        "Assets/Animations/Enemies/Fox_Walk_Side.anim",
        "Assets/Animations/Enemies/Squirrel_Walk_Front.anim",
        "Assets/Animations/Enemies/Squirrel_Walk_Back.anim",
        "Assets/Animations/Enemies/Squirrel_Walk_Side.anim",
        "Assets/Animations/Enemies/Momonga_Walk_Back.anim", 
        "Assets/Animations/Enemies/Momonga_Walk_Front.anim"
    };

    [MenuItem("Tools/DokiDoki/Retime Walk Clips")]
    static void Retime()
    {
        foreach (var path in Clips)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (clip == null)
            {
                Debug.LogWarning("No encontrado: " + path);
                continue;
            }

            var bindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
            foreach (var binding in bindings)
            {
                var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                for (int i = 0; i < keys.Length; i++)
                    keys[i].time = i * 0.125f;

                AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            }

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            settings.stopTime = 0.5f;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            clip.frameRate = 8f;
            EditorUtility.SetDirty(clip);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Clips de caminata retimeados a 8 samples / 0.5 s.");
    }
}