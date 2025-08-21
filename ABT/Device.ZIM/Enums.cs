using System.ComponentModel;

namespace MinTech.Device.ZIM
{

    public enum eDeviceType
    {
        [Description("Battery Cycler")]
        NotAssigned,
        [Description("FuelCellSystem")]
        SMART,
        [Description("Impedance Meter")]
        ZIM,
    }

    public enum State
    {
        [Description("N/A")]
        NotAssigned,
        [Description("Ready")]
        Idle,
        [Description("Measuring impedance")]
        Running,
        [Description("Measurement termination")]
        Finished,
        [Description("Manually stopped")]
        Stopped,
        [Description("Measuring noise level...")]
        RunningNoiseLevel,
        [Description("Heat sink is very hot...")]
        DetectedOverTemperatue,
        [Description("Something wrong, check cables...")]
        DetectedFaild,
        [Description("Unstable AC voltage...")]
        DetectedNotYetReady,
        [Description("ZIM not found...")]
        DetecteNoZIM,
        [Description("Ready(Not yet calibrated)")]
        DetecteNotYetCalibrated,
        [Description("Ready(Communication error with ZIM)")]
        DetecteErrorCommZIM,
        [Description("Ready(Failed current control)")]
        DetecteFailedControl,
    }

    public enum VoltageRange
    {
        [Description("Auto")]
        NotAssigned = -1,
        [Description("1000 V")]
        V1000 = 0,
        [Description("100 V")]
        V100 = 1,
    }

    public enum CurrentRange
    {
        [Description("Auto")]
        NotAssigned = -1,
        [Description("2 A")]
        I2A = 0,
        [Description("400 mA")]
        I400mA = 1,
        [Description("200 mA")]
        I200mA = 2,
        [Description("40 mA")]
        I40mA = 3,
        [Description("20 mA")]
        I20mA = 4,
        [Description("4 mA")]
        I4mA = 5,
        [Description("2 mA")]
        I2mA = 6,
        [Description("400 uA")]
        I400uA = 7,
    }
}
