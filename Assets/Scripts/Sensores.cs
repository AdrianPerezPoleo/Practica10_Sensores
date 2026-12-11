using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class Sensores : MonoBehaviour
{
    public TMP_Text metricas;

    void Start()
    {
        HabilitarSensor(Accelerometer.current);
        HabilitarSensor(UnityEngine.InputSystem.Gyroscope.current);
        HabilitarSensor(GravitySensor.current);
        HabilitarSensor(AttitudeSensor.current);
        HabilitarSensor(LinearAccelerationSensor.current);
        HabilitarSensor(MagneticFieldSensor.current);
        HabilitarSensor(LightSensor.current);
        HabilitarSensor(PressureSensor.current);
        HabilitarSensor(ProximitySensor.current);
        HabilitarSensor(HumiditySensor.current);
        HabilitarSensor(AmbientTemperatureSensor.current);
        HabilitarSensor(StepCounter.current);
    }

    void Update()
    {
        if (metricas == null) return;

        string acelerometro = Accelerometer.current != null
            ? $"{Accelerometer.current.acceleration.ReadValue():F2} g" : "No disp.";

        string giroscopio = UnityEngine.InputSystem.Gyroscope.current != null
            ? $"{UnityEngine.InputSystem.Gyroscope.current.angularVelocity.ReadValue():F2} rad/s" : "No disp.";

        string gravedad = GravitySensor.current != null
            ? $"{GravitySensor.current.gravity.ReadValue():F2} m/s²" : "No disp.";

        string actitud = AttitudeSensor.current != null
            ? $"{AttitudeSensor.current.attitude.ReadValue():F2}" : "No disp.";

        string acelLineal = LinearAccelerationSensor.current != null
            ? $"{LinearAccelerationSensor.current.acceleration.ReadValue():F2} m/s²" : "No disp.";

        string magnetico = MagneticFieldSensor.current != null
            ? $"{MagneticFieldSensor.current.magneticField.ReadValue():F2} μT" : "No disp.";

        string luz = LightSensor.current != null
            ? $"{LightSensor.current.lightLevel.ReadValue():F1} lux" : "No disp.";

        string presion = PressureSensor.current != null
            ? $"{PressureSensor.current.atmosphericPressure.ReadValue():F1} hPa" : "No disp.";

        string proximidad = ProximitySensor.current != null
            ? $"{ProximitySensor.current.distance.ReadValue():F1} cm" : "No disp.";

        string humedad = HumiditySensor.current != null
            ? $"{HumiditySensor.current.relativeHumidity.ReadValue():F1} %" : "No disp.";

        string temperatura = AmbientTemperatureSensor.current != null
            ? $"{AmbientTemperatureSensor.current.ambientTemperature.ReadValue():F1} °C" : "No disp.";

        string pasos = StepCounter.current != null
            ? $"{StepCounter.current.stepCounter.ReadValue()} pasos" : "No disp.";

        metricas.text =
            $"Acelerómetro: {acelerometro}\n" +
            $"Giroscopio: {giroscopio}\n" +
            $"Gravedad: {gravedad}\n" +
            $"Actitud (Quat): {actitud}\n" +
            $"Acel. Lineal: {acelLineal}\n" +
            $"Campo Magnético: {magnetico}\n" +
            $"Luz: {luz}\n" +
            $"Presión: {presion}\n" +
            $"Proximidad: {proximidad}\n" +
            $"Humedad: {humedad}\n" +
            $"Temperatura: {temperatura}\n" +
            $"Podómetro: {pasos}";
    }

    void OnDestroy()
    {
        DeshabilitarSensor(Accelerometer.current);
        DeshabilitarSensor(UnityEngine.InputSystem.Gyroscope.current);
        DeshabilitarSensor(GravitySensor.current);
        DeshabilitarSensor(AttitudeSensor.current);
        DeshabilitarSensor(LinearAccelerationSensor.current);
        DeshabilitarSensor(MagneticFieldSensor.current);
        DeshabilitarSensor(LightSensor.current);
        DeshabilitarSensor(PressureSensor.current);
        DeshabilitarSensor(ProximitySensor.current);
        DeshabilitarSensor(HumiditySensor.current);
        DeshabilitarSensor(AmbientTemperatureSensor.current);
        DeshabilitarSensor(StepCounter.current);
    }

    private void HabilitarSensor(InputDevice sensor)
    {
        if (sensor != null) InputSystem.EnableDevice(sensor);
    }

    private void DeshabilitarSensor(InputDevice sensor)
    {
        if (sensor != null) InputSystem.DisableDevice(sensor);
    }
}
