using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// ============================================================================================
//  NO BORRÉIS ESTA CARPETA (Assets/ProjectSetup)
//
//  Un .unitypackage solo lleva lo que hay dentro de Assets. NO lleva ProjectSettings ni
//  Packages, y el juego necesita cosas de ahí. Este script las pone solo al abrir o importar
//  el proyecto, para que al importar vuestro .unitypackage en un proyecto nuevo todo funcione:
//
//    - La capa "Ground" (capa 6). Sin ella el jugador no puede saltar.
//    - Las escenas Level1 y Level2 en Build Profiles -> Scene List. Sin ellas
//      SceneManager.LoadScene("Level2") falla.
//    - El Input Manager antiguo activado (Active Input Handling = Input Manager u "Both").
//  (uGUI y Test Framework no hacen falta: vienen en todas las plantillas de Unity Hub)
//
//  Si añadís capas, etiquetas o escenas propias (por ejemplo para los checkpoints), añadidlas
//  también en las listas de abajo: si no, en el proyecto donde se importe vuestra entrega
//  no existirán.
//
//  Está en su propio assembly (RetroPlatformer.ProjectSetup.asmdef), sin depender del código
//  del juego, para que no le afecten los asmdef que creéis vosotros.
// ============================================================================================
[InitializeOnLoad]
public static class ProjectSetup
{
    // Capas con número fijo: los prefabs y las escenas guardan el número, no el nombre
    static readonly Dictionary<int, string> Layers = new Dictionary<int, string>
    {
        { 6, "Ground" },
    };

    // Etiquetas propias (Player ya viene con Unity)
    static readonly string[] Tags = { };

    // Escenas que se cargan con SceneManager.LoadScene (en este orden)
    static readonly string[] Scenes =
    {
        "Assets/Scenes/Level1.unity",
        "Assets/Scenes/Level2.unity",
    };

    const string LogPrefix = "[Retro Platformer] ";

    static ProjectSetup()
    {
        Apply();
        // Por si las escenas todavía no estaban importadas cuando se ejecutó lo anterior
        EditorApplication.delayCall += ApplyScenes;
    }

    [MenuItem("Tools/Retro Platformer/Configurar proyecto")]
    public static void Apply()
    {
        ApplyLayersAndTags();
        ApplyScenes();
        ApplyInputHandling();
    }

    // ---------- Capas y etiquetas (ProjectSettings/TagManager.asset) ----------

    static void ApplyLayersAndTags()
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0)
        {
            return;
        }

        var tagManager = new SerializedObject(assets[0]);
        bool changed = false;

        var layers = tagManager.FindProperty("layers");
        foreach (var pair in Layers)
        {
            var slot = layers.GetArrayElementAtIndex(pair.Key);
            if (slot.stringValue == pair.Value)
            {
                continue;
            }

            if (string.IsNullOrEmpty(slot.stringValue))
            {
                slot.stringValue = pair.Value;
                changed = true;
                Debug.Log(LogPrefix + "Añadida la capa '" + pair.Value + "' (capa " + pair.Key + ").");
            }
            else
            {
                Debug.LogWarning(LogPrefix + "La capa " + pair.Key + " se llama '" + slot.stringValue +
                                 "', pero el juego necesita que se llame '" + pair.Value + "'. Cámbiala en Project Settings -> Tags and Layers.");
            }
        }

        var tags = tagManager.FindProperty("tags");
        var existing = new HashSet<string>();
        for (int i = 0; i < tags.arraySize; i++)
        {
            existing.Add(tags.GetArrayElementAtIndex(i).stringValue);
        }

        foreach (string tag in Tags)
        {
            if (!existing.Contains(tag))
            {
                tags.InsertArrayElementAtIndex(tags.arraySize);
                tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
                changed = true;
                Debug.Log(LogPrefix + "Añadida la etiqueta '" + tag + "'.");
            }
        }

        if (changed)
        {
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }
    }

    // ---------- Escenas (Build Profiles -> Scene List) ----------

    static void ApplyScenes()
    {
        var list = EditorBuildSettings.scenes.ToList();
        bool changed = false;

        foreach (string path in Scenes)
        {
            if (!File.Exists(path))
            {
                continue;   // todavía no importada: se volverá a intentar
            }

            int index = list.FindIndex(s => s.path == path);
            if (index < 0)
            {
                list.Add(new EditorBuildSettingsScene(path, true));
                changed = true;
                Debug.Log(LogPrefix + "Añadida la escena " + path + " a Build Profiles -> Scene List.");
            }
            else if (!list[index].enabled)
            {
                list[index].enabled = true;
                changed = true;
            }
        }

        if (changed)
        {
            EditorBuildSettings.scenes = list.ToArray();
        }
    }

    // ---------- Entrada (Project Settings -> Player -> Active Input Handling) ----------

    static void ApplyInputHandling()
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (assets == null || assets.Length == 0)
        {
            return;
        }

        var playerSettings = new SerializedObject(assets[0]);
        var handler = playerSettings.FindProperty("activeInputHandler");

        // 0 = Input Manager (antiguo), 1 = Input System (nuevo), 2 = Both
        if (handler == null || handler.intValue != 1)
        {
            return;
        }

        handler.intValue = 2;
        playerSettings.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();

        const string message = "El juego usa el Input Manager antiguo (Input.GetAxisRaw) y este proyecto solo tenía activado " +
                               "el Input System nuevo. Se ha cambiado 'Active Input Handling' a 'Both'. " +
                               "Hay que reiniciar Unity para que el cambio tenga efecto.";
        Debug.LogWarning(LogPrefix + message);

        if (!Application.isBatchMode &&
            EditorUtility.DisplayDialog("Retro Platformer", message, "Reiniciar ahora", "Más tarde"))
        {
            EditorApplication.OpenProject(Directory.GetCurrentDirectory());
        }
    }

    // Si las escenas se importan después de recargar los scripts, se añaden al terminar
    class ScenePostprocessor : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (imported.Any(p => Scenes.Contains(p)))
            {
                ApplyScenes();
            }
        }
    }
}
