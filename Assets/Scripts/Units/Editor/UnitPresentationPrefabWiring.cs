#if UNITY_EDITOR

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class UnitPresentationPrefabWiring
{
    private const string FloatingTagPrefabPath =
    "Assets/Prefabs/FloatingTag.prefab";

    private static FloatingTag LoadFloatingTagPrefab()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            FloatingTagPrefabPath
        );

        if (prefab == null)
        {
            Debug.LogError(
                $"FloatingTag prefab not found: {FloatingTagPrefabPath}"
            );

            return null;
        }

        FloatingTag floatingTag = prefab.GetComponent<FloatingTag>();

        if (floatingTag == null)
        {
            Debug.LogError(
                $"FloatingTag component is missing from: {FloatingTagPrefabPath}",
                prefab
            );
        }

        return floatingTag;
    }

    [MenuItem("Tools/Reel Wars/Units/Auto-Wire Unit Presentations")]
    private static void AutoWireUnitPresentations()
    {
        FloatingTag floatingTagPrefab = LoadFloatingTagPrefab();

        if (floatingTagPrefab == null)
            return;

        HashSet<string> unitPrefabPaths = FindReferencedUnitPrefabs();

        if (unitPrefabPaths.Count == 0)
        {
            Debug.LogWarning(
                "No unit prefabs were found through UnitType assets."
            );

            return;
        }

        int successfulPrefabs = 0;
        int incompletePrefabs = 0;

        foreach (string prefabPath in unitPrefabPaths)
        {
            GameObject prefabRoot =
                PrefabUtility.LoadPrefabContents(prefabPath);

            try
            {
                UnitBehaviour[] units =
                    prefabRoot.GetComponentsInChildren<UnitBehaviour>(true);

                if (units.Length == 0)
                {
                    Debug.LogWarning(
                        $"Prefab does not contain a UnitBehaviour: {prefabPath}"
                    );

                    incompletePrefabs++;
                    continue;
                }

                bool prefabComplete = true;

                foreach (UnitBehaviour unit in units)
                {
                    UnitPresentation presentation =
                        unit.GetComponent<UnitPresentation>();

                    if (presentation == null)
                    {
                        presentation =
                            unit.gameObject.AddComponent<UnitPresentation>();
                    }

                    bool presentationComplete =
                        presentation.EditorAutoWire(floatingTagPrefab);

                    prefabComplete &= presentationComplete;

                    EditorUtility.SetDirty(presentation);
                }

                PrefabUtility.SaveAsPrefabAsset(
                    prefabRoot,
                    prefabPath,
                    out bool saveSucceeded
                );

                if (prefabComplete && saveSucceeded)
                {
                    successfulPrefabs++;
                }
                else
                {
                    incompletePrefabs++;

                    if (!saveSucceeded)
                    {
                        Debug.LogError(
                            $"Failed to save unit prefab: {prefabPath}",
                            prefabRoot
                        );
                    }
                }
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        AssetDatabase.SaveAssets();

        Debug.Log(
            $"Unit presentation auto-wiring finished. " +
            $"Successful: {successfulPrefabs}, " +
            $"incomplete: {incompletePrefabs}."
        );
    }

    private static HashSet<string> FindReferencedUnitPrefabs()
    {
        HashSet<string> prefabPaths = new();

        string[] unitTypeGuids =
            AssetDatabase.FindAssets("t:UnitType");

        foreach (string guid in unitTypeGuids)
        {
            string unitTypePath =
                AssetDatabase.GUIDToAssetPath(guid);

            UnitType unitType =
                AssetDatabase.LoadAssetAtPath<UnitType>(
                    unitTypePath
                );

            if (unitType == null || unitType.UnitPrefab == null)
                continue;

            string prefabPath =
                AssetDatabase.GetAssetPath(unitType.UnitPrefab);

            if (!string.IsNullOrWhiteSpace(prefabPath))
                prefabPaths.Add(prefabPath);
        }

        return prefabPaths;
    }
}

#endif