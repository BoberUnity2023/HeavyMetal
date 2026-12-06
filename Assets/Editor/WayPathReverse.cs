using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WayPath))]
public class WayPathReverse : Editor
{
    public override void OnInspectorGUI()
    {
        // Рисуем стандартный инспектор WayPath (Script, Way Color, Points, Max Speeds)
        DrawDefaultInspector();

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Reverse points", GUILayout.Height(30)))
        {
            ReverseChildrenOrder((WayPath)target);
        }
    }

    // Также доступно через шестерёнку / ПКМ по компоненту WayPath
    [MenuItem("Tools/WayPath/Reverse Points")]
    private static void ReverseFromContextMenu(MenuCommand command)
    {
        ReverseChildrenOrder((WayPath)command.context);
    }

    private static void ReverseChildrenOrder(WayPath wayPath)
    {
        Transform parent = wayPath.transform;
        int childCount = parent.childCount;

        if (childCount < 2)
        {
            Debug.LogWarning($"[WayPath] У объекта {wayPath.name} меньше 2 дочерних поинтов.");
            return;
        }

        // Собираем текущий список дочерних поинтов
        List<Transform> children = new List<Transform>(childCount);
        for (int i = 0; i < childCount; i++)
        {
            children.Add(parent.GetChild(i));
        }

        // Регистрируем операцию для поддержки Ctrl+Z и пометки сцены как изменённой (*)
        Undo.RegisterFullObjectHierarchyUndo(wayPath.gameObject, "Reverse WayPath Points");

        // Выставляем индексы в обратном порядке (Point19 станет 0-м, ..., Point0 станет последним)
        for (int i = 0; i < childCount; i++)
        {
            children[childCount - 1 - i].SetSiblingIndex(i);
        }

        EditorUtility.SetDirty(wayPath.gameObject);
        Debug.Log($"[WayPath] Порядок {childCount} поинтов в '{wayPath.name}' успешно развёрнут.");
    }
}

