using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class WayPathAligner : EditorWindow
{
    [MenuItem("Tools/WayPath/Align Points")]
    public static void AlignWaypoints()
    {
        // 1. Находим все объекты WayPath на текущей открытой сцене
        WayPath[] paths = GameObject.FindObjectsByType<WayPath>(FindObjectsSortMode.None);

        if (paths.Length == 0)
        {
            EditorUtility.DisplayDialog("Ошибка", "На сцене не найдено ни одного компонента WayPath!", "ОК");
            return;
        }

        int totalWaypointsAligned = 0;

        foreach (WayPath path in paths)
        {
            // Собираем строго дочерние точки с компонентом WayPoint
            List<Transform> waypoints = new List<Transform>();
            foreach (Transform child in path.transform)
            {
                if (child.GetComponent<WayPoint>() != null)
                {
                    waypoints.Add(child);
                }
            }

            int count = waypoints.Count;
            if (count < 2) continue;

            // Регистрируем операцию в системе Undo Unity, чтобы изменения можно было отменить (Ctrl+Z)
            Undo.RegisterCompleteObjectUndo(waypoints.ToArray(), "Align Waypoints");

            // ШАГ 1: Прижимаем каждую точку к земле с запасом 1 метр по вертикали
            for (int i = 0; i < count; i++)
            {
                Transform currentPoint = waypoints[i];

                // Пускаем луч сверху вниз из точки, приподнятой на 5 метров, чтобы поймать коллайдер земли
                RaycastHit hit;
                Vector3 rayStart = currentPoint.position + Vector3.up * 5f;

                if (Physics.Raycast(rayStart, Vector3.down, out hit, 100f))
                {
                    // Точная позиция: точка соприкосновения с землей + 1 метр ровно вверх!
                    currentPoint.position = hit.point + Vector3.up * 1f;
                    totalWaypointsAligned++;
                }
                else
                {
                    Debug.LogWarning(string.Format("<color=yellow>[WayPath Aligner]</color> Не удалось найти землю под точкой <b>{0}</b> в {1}. Проверьте наличие коллайдеров!", currentPoint.name, path.gameObject.name), currentPoint);
                }
            }

            // ШАГ 2: Разворачиваем точки по направлению к следующему вейпоинту
            for (int i = 0; i < count; i++)
            {
                Transform currentPoint = waypoints[i];

                // Вычисляем индекс следующей точки. Если точка последняя (count - 1) — берем самую нулевую (0)
                int nextIndex = (i == count - 1) ? 0 : i + 1;
                Transform nextPoint = waypoints[nextIndex];

                // Получаем чистый вектор направления на следующую цель
                Vector3 direction = nextPoint.position - currentPoint.position;

                if (direction.sqrMagnitude > 0.001f)
                {
                    // Создаем кватернион разворота лицом к цели. 
                    // Vector3.up гарантирует, что локальная ось Z (forward) посмотрит на следующую точку,
                    // а сама точка не завалится боком.
                    currentPoint.rotation = Quaternion.LookRotation(direction, Vector3.up);
                }
            }

            // Помечаем компоненты измененными, чтобы Unity зафиксировал новые координаты в сцене
            EditorUtility.SetDirty(path);
        }

        Debug.Log(string.Format("<color=green>=== ВЫРАВНИВАНИЕ ВЕЙПОИНТОВ ЗАВЕРШЕНО ===</color> Успешно настроено точек: <b>{0}</b>", totalWaypointsAligned));

        EditorUtility.DisplayDialog(
            "Успех!",
            string.Format("Все трассы WayPath успешно обработаны!\n\nВыровнено и развернуто точек: {0}\nСистема ReturnOnRoad готова к тестам.", totalWaypointsAligned),
            "Отлично"
        );
    }
}

