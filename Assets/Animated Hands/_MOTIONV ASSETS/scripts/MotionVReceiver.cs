using UnityEngine;
using System.IO.Ports;
using System.Threading;
using System.Collections.Concurrent;

public class MotionVSerialReceiver : MonoBehaviour
{
    [Header("Serial Settings")]
    public string portName = "COM5";   // change in Inspector, e.g. COM3
    public int baudRate = 115200;

    public event System.Action<int> OnFootState;

    SerialPort serial;
    Thread readThread;
    bool running = false;
    ConcurrentQueue<string> messages = new ConcurrentQueue<string>();

    void Start()
    {
        serial = new SerialPort(portName.Trim(), baudRate);
        serial.ReadTimeout = 100;

        try
        {
            serial.Open();
            running = true;

            readThread = new Thread(ReadData);
            readThread.IsBackground = true;
            readThread.Start();

            Debug.Log("MOTIONV: ESP32 connected on " + portName);
        }
        catch (System.Exception e)
        {
            Debug.LogError("SERIAL ERROR on " + portName + ": " + e.Message);
            Debug.Log("Available ports: " + string.Join(", ", SerialPort.GetPortNames()));
        }
    }

    void ReadData()
    {
        while (running)
        {
            try
            {
                messages.Enqueue(serial.ReadLine().Trim());
            }
            catch (System.TimeoutException) { }
            catch { }
        }
    }

    void Update()
    {
        while (messages.TryDequeue(out string msg))
        {
            Debug.Log("MOTIONV RECEIVED: " + msg);

            if (msg == "MOTIONV,FOOT,1") OnFootState?.Invoke(1);
            else if (msg == "MOTIONV,FOOT,0") OnFootState?.Invoke(0);
        }
    }

    void OnDestroy()
    {
        running = false;

        if (readThread != null && readThread.IsAlive)
            readThread.Join(200);

        if (serial != null && serial.IsOpen)
            serial.Close();
    }
}