using System;
using System.Diagnostics;
using UnityEngine;

public class Lab12_BenchmarkAndDemo : MonoBehaviour
{
    public PlayerObserver player;

    private event Action<int> benchmarkEvent;
    private int dummyCounter;

    private void Start()
    {
        // 1. Початкова демонстрація подій (HP та підбір предмета) для наочного логу
        if (player != null)
        {
            player.TakeDamage(20);
            player.CollectItem("Starter Sword");
        }

        // 2. Вимірювання різниці між прямим викликом методу та викликом через подію (100 000 ітерацій)
        const int iterations = 100_000;
        benchmarkEvent += DummySubscriber;

        Stopwatch swDirect = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            DummySubscriber(i);
        }
        swDirect.Stop();

        Stopwatch swEvent = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            benchmarkEvent?.Invoke(i);
        }
        swEvent.Stop();

        benchmarkEvent -= DummySubscriber;

        UnityEngine.Debug.Log(
            $"[Benchmark x{iterations}] Прямий виклик: {swDirect.Elapsed.TotalMilliseconds:F3} мс | " +
            $"Через подію (event): {swEvent.Elapsed.TotalMilliseconds:F3} мс | " +
            $"Різниця: {(swEvent.Elapsed.TotalMilliseconds - swDirect.Elapsed.TotalMilliseconds):F3} мс (dummy={dummyCounter})"
        );
    }

    private void DummySubscriber(int value)
    {
        dummyCounter += value & 1;
    }
}