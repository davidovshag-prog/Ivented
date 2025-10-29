namespace Ivented;

public class Car
{
    public delegate void DisplayInfoDelegate(string info);

    public delegate void ProblemDelegate(string problem);

    public event DisplayInfoDelegate? DisplayInfoEvent;

    public event ProblemDelegate? ProblemEvent;


    private string? model;
    private int speed;
    private int maxSpeed;

    public Car()
    {
        maxSpeed = 200;
    }
    public Car(string? model, int maxSpeed)
    {
        this.model = model;
        this.maxSpeed = maxSpeed;
        speed = 0;
    }


    public void Run(int speed)
    {
        this.speed += speed;

        if (this.speed > 0)
        {
            DisplayInfoEvent?.Invoke($"Автомобіль {model} рухається " +
                $"зі швидкістю {this.speed} км/год");

            if (this.speed >= maxSpeed)
            {
                ProblemEvent?.Invoke($"Автомобіль {model} досяг максимальної " +
                    $"швидкості {maxSpeed}. Пригальмуйте!");
            }
        }
        else
        {
            DisplayInfoEvent?.Invoke($"Автомобіль {model} стоїть.");
            this.speed = 0;
        }
    }

    public int Speed
    {
        get { return speed; }
    }

    public string? Moddel
    {
        get { return model; }
        set { model = value; }
    }
}