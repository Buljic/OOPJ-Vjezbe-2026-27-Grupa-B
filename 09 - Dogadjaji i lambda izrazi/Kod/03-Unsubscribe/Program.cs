var sensor = new Sensor();

sensor.Reading += (_, t) => Console.WriteLine($"A: {t} C");
sensor.Reading -= (_, t) => Console.WriteLine($"A: {t} C");
sensor.Read(21);

EventHandler<int> b = (_, t) => Console.WriteLine($"B: {t} C");
sensor.Reading += b;
sensor.Read(22);
sensor.Reading -= b;
sensor.Read(23);

class Sensor
{
    public event EventHandler<int>? Reading;

    public void Read(int temperature)
    {
        Console.WriteLine($"Reading {temperature} C");
        Reading?.Invoke(this, temperature);
    }
}
