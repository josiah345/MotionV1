using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Threading;
using System.Collections.Concurrent;

public class MotionVSerialReceiver : MonoBehaviour
{
    [Header("Serial Settings")]
    public string preferredPort = "COM5";   // tried first, optional
    public int baudRate = 115200;
    public float probeSeconds = 3f;         // how long to listen on each port

    public event Action<int> OnFootState;

    SerialPort serial;
    Thread workerThread;
    volatile bool running = false;
    ConcurrentQueue<string> messages = new ConcurrentQueue<string>();

    void Start()
    {
        running = true;
        workerThread = new Thread(WorkerLoop);
        workerThread.IsBackground = true;
        workerThread.Start();
    }

    void WorkerLoop()
    {
        while (running)
        {
            if (serial == null)
            {
                serial = FindMotionVPort();
                if (serial == null)
                {
                    Thread.Sleep(2000); // nothing found, retry shortly
                    continue;
                }
            }

            try
            {
                messages.Enqueue(serial.ReadLine().Trim());
            }
            catch (TimeoutException) { }
            catch (Exception)
            {
                UnityEngine.Debug.LogWarning("MOTIONV: connection lost, searching again...");
                try { serial.Close(); } catch { }
                serial = null;
            }
        }

        try { if (serial != null && serial.IsOpen) serial.Close(); } catch { }
    }

    SerialPort FindMotionVPort()
    {
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(preferredPort)) candidates.Add(preferredPort.Trim());
        foreach (var p in SerialPort.GetPortNames())
            if (!candidates.Contains(p)) candidates.Add(p);

        foreach (var name in candidates)
        {
            if (!running) return null;

            SerialPort port = null;
            try
            {
                port = new SerialPort(name, baudRate);
                port.ReadTimeout = 100;
                port.Open();

                var sw = Stopwatch.StartNew();
                while (running && sw.Elapsed.TotalSeconds < probeSeconds)
                {
                    try
                    {
                        string line = port.ReadLine().Trim();
                        if (line.StartsWith("MOTIONV"))
                        {
                            UnityEngine.Debug.Log("MOTIONV: ESP32 found on " + name);
                            messages.Enqueue(line);
                            return port;
                        }
                    }
                    catch (TimeoutException) { }
                }

                port.Close();
            }
            catch (Exception)
            {
                try { if (port != null) port.Close(); } catch { }
            }
        }

        return null;
    }

    void Update()
    {
        while (messages.TryDequeue(out string msg))
        {
            UnityEngine.Debug.Log("MOTIONV RECEIVED: " + msg);

            if (msg == "MOTIONV,FOOT,1") OnFootState?.Invoke(1);
            else if (msg == "MOTIONV,FOOT,0") OnFootState?.Invoke(0);
        }
    }

    void OnDestroy()
    {
        running = false;
        if (workerThread != null && workerThread.IsAlive)
            workerThread.Join(1000);
    }
}