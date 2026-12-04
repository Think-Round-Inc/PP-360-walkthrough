using System.Runtime.InteropServices;

// One device voice owned by the exhibit narrator.
internal sealed class DeviceSpeech
{
    internal bool IsSpeaking => DeviceIsSpeaking();
    internal void SetVolume(float volume) => SetDeviceVolume(volume);
    internal void Stop() => StopDeviceSpeech();

    internal void Speak(string text, float speed, bool paintingTitle = false)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (paintingTitle)
        {
            SpeakPaintingTitle(text, speed);
            return;
        }
#endif
        SpeakOnDevice(text, speed);
    }

    internal void Release()
    {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        if (synthesizer != System.IntPtr.Zero)
        {
            SendVoid(synthesizer, sel_registerName("release"));
            synthesizer = System.IntPtr.Zero;
        }
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void SpeakPaintingTitle(string title, float rateMultiplier);
    [DllImport("__Internal")] private static extern void SpeakOnDevice(string text, float rateMultiplier);
    [DllImport("__Internal")] private static extern void StopDeviceSpeech();
    [DllImport("__Internal")] private static extern int TTSDeviceBusy();
    [DllImport("__Internal")] private static extern void SetDeviceVolume(float value);

    private static bool DeviceIsSpeaking() => TTSDeviceBusy() != 0;
#elif UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
    private const string ObjC = "/usr/lib/libobjc.A.dylib";
    private const string CoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
    private System.IntPtr synthesizer;
    private float defaultDeviceRate;

    [DllImport(ObjC)] private static extern System.IntPtr objc_getClass(string name);
    [DllImport(ObjC)] private static extern System.IntPtr sel_registerName(string name);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern System.IntPtr Send(System.IntPtr target, System.IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern void SendVoid(System.IntPtr target, System.IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern void SendFloat(System.IntPtr target, System.IntPtr selector, float value);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern float SendRate(System.IntPtr target, System.IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern byte SendBool(System.IntPtr target, System.IntPtr selector);
    [DllImport(ObjC, EntryPoint = "objc_msgSend")] private static extern byte SendString(System.IntPtr target, System.IntPtr selector, System.IntPtr value);
    [DllImport(CoreFoundation)] private static extern System.IntPtr CFStringCreateWithCString(System.IntPtr allocator, [MarshalAs(UnmanagedType.LPUTF8Str)] string text, uint encoding);
    [DllImport(CoreFoundation)] private static extern void CFRelease(System.IntPtr value);

    private void SpeakOnDevice(string text, float rateMultiplier)
    {
        if (synthesizer == System.IntPtr.Zero)
            return;
        System.IntPtr value = CFStringCreateWithCString(System.IntPtr.Zero, text, 0x08000100);
        if (value == System.IntPtr.Zero)
            return;
        try
        {
            SendFloat(synthesizer, sel_registerName("setRate:"), defaultDeviceRate * rateMultiplier);
            SendString(synthesizer, sel_registerName("startSpeakingString:"), value);
        }
        finally
        {
            CFRelease(value);
        }
    }

    private void StopDeviceSpeech()
    {
        if (synthesizer != System.IntPtr.Zero)
            SendVoid(synthesizer, sel_registerName("stopSpeaking"));
    }

    private bool DeviceIsSpeaking()
    {
        return synthesizer != System.IntPtr.Zero && SendBool(synthesizer, sel_registerName("isSpeaking")) != 0;
    }

    private void SetDeviceVolume(float value)
    {
        if (synthesizer == System.IntPtr.Zero)
        {
            var speechClass = objc_getClass("NSSpeechSynthesizer");
            synthesizer = Send(Send(speechClass, sel_registerName("alloc")), sel_registerName("init"));
            if (synthesizer != System.IntPtr.Zero)
                defaultDeviceRate = SendRate(synthesizer, sel_registerName("rate"));
        }
        if (synthesizer != System.IntPtr.Zero)
            SendFloat(synthesizer, sel_registerName("setVolume:"), value);
    }
#else
    private static void SpeakOnDevice(string text, float rateMultiplier) { }
    private static void StopDeviceSpeech() { }
    private static bool DeviceIsSpeaking() => false;
    private static void SetDeviceVolume(float value) { }
#endif
}
