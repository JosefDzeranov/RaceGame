public class MovingObject
{
    public Control Control;
    public int Speed;
    private Random random;

    public MovingObject(Control control, int speed, Random random)
    {
        Control = control;
        Speed = speed;
        this.random = random;
    }

    public void Move(int formHeight, int formWidth)
    {
        Control.Top += Speed;

        if (Control.Top > formHeight)
        {
            Control.Top = -Control.Height;
            Control.Left = random.Next(0, formWidth - Control.Width);
        }
    }

    public void Reset(int formWidth)
    {
        Control.Top = -Control.Height;
        Control.Left = random.Next(0, formWidth - Control.Width);
    }
}
