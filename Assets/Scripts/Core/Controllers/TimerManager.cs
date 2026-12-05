using System;
using System.Collections.Generic;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    private class TimerTask
    {
        public float TimeLeft;
        public Action Callback;
        public bool IsRepeating;
        public float RepeatInterval;
    }

    private List<TimerTask> _activeTimers = new List<TimerTask>(64);

    // Метод добавления таймера — принимает чистую функцию (делегат), никаких строк!
    public void Add(Action callback, float time, bool isRepeating = false)
    {
        //if (_instance == null) return;

        _activeTimers.Add(new TimerTask
        {
            TimeLeft = time,
            Callback = callback,
            IsRepeating = isRepeating,
            RepeatInterval = time
        });
    }

    // Единственный Update на всю игру!
    private void Update()
    {
        if (Time.timeScale == 0) return;

        float dt = Time.deltaTime;
        // Перебираем циклом for с конца, чтобы безопасно удалять завершенные таймеры
        for (int i = _activeTimers.Count - 1; i >= 0; i--)
        {
            TimerTask task = _activeTimers[i];
            task.TimeLeft -= dt;

            if (task.TimeLeft <= 0)
            {
                // Вызываем метод напрямую по ссылке в памяти (0% рефлексии!)
                task.Callback?.Invoke();

                if (task.IsRepeating)
                {
                    task.TimeLeft = task.RepeatInterval;
                }
                else
                {
                    _activeTimers.RemoveAt(i);
                }
            }
        }
    }

    // Метод для очистки таймеров конкретного объекта при его уничтожении
    public void Remove(Action callback)
    {
        _activeTimers.RemoveAll(t => t.Callback == callback);
    }
}

//    TimerManager.AddTimer(_tryAIShootTime, TryAIShoot, isRepeating: true);
//    TimerManager.AddTimer(0.8f, ResetPatronCooldown);


//private void OnDestroy()
//{
//    // Обязательно выписываемся из глобального менеджера при взрыве/рестарте машины
//    TimerManager.RemoveTimersFor(TryAIShoot);
//    TimerManager.RemoveTimersFor(ResetPatronCooldown);
//}


