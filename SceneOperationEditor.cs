using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class SceneOperationEditor : EditorWindow
{
    [MenuItem("MyEditor/编辑器/场景/场景处理编辑器")]
    public static void MenuImportEnemies()
    {
        foreach (GameObject obj in Object.FindObjectsOfType(typeof(GameObject)))
        {
            if (obj.layer == LayerMask.NameToLayer("Terrain"))
            {
                Debug.Log(obj.name);

                if (obj.tag == "Terrain")
                {
                    MeshCollider meshCollider = obj.GetComponent<MeshCollider>();
                    if (meshCollider == null)
                        obj.AddComponent<MeshCollider>();

                    MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();
                    meshRenderer.enabled = false;

                    obj.isStatic = false;
                }
                else
                {
                    MeshCollider meshCollider = obj.GetComponent<MeshCollider>();
                    if (meshCollider != null)
                        DestroyImmediate(meshCollider);

                    MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();
                    if (meshRenderer != null)
                    {
                        meshRenderer.receiveShadows = true;
                        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }

                    obj.isStatic = true;
                    GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.LightmapStatic);
                }
            }

			else if (obj.layer == LayerMask.NameToLayer("Shield_Ray"))
            {
                MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();
                if (meshRenderer != null)
                {
                    meshRenderer.receiveShadows = false;
                    meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                    obj.isStatic = true;
                    GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.LightmapStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.BatchingStatic);
                }

                MeshCollider meshCollider = obj.GetComponent<MeshCollider>();
                if (meshCollider != null)
                    DestroyImmediate(meshCollider);
            }

            else if (obj.layer == LayerMask.NameToLayer("Decorate"))
            {
                MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();
                if (meshRenderer != null)
                {
                    meshRenderer.receiveShadows = false;
                    meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                    obj.isStatic = true;
                    GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.LightmapStatic | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
                }

                MeshCollider meshCollider = obj.GetComponent<MeshCollider>();
                if (meshCollider != null)
                    DestroyImmediate(meshCollider);
            }

            else if (obj.layer == LayerMask.NameToLayer("Movie"))
            {

            }

            else
            {
                obj.layer = LayerMask.NameToLayer("Scence");

                MeshRenderer meshRenderer = obj.GetComponent<MeshRenderer>();
                if (meshRenderer != null)
                {
                    meshRenderer.receiveShadows = false;
                    meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                    obj.isStatic = true;
                    GameObjectUtility.SetStaticEditorFlags(obj, StaticEditorFlags.LightmapStatic | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
                }

                MeshCollider meshCollider = obj.GetComponent<MeshCollider>();
                if (meshCollider != null)
                    DestroyImmediate(meshCollider);
            }
        }

        Debug.LogError("场景处理编辑______ Over");
    }
}
