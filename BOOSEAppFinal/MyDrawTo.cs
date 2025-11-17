using BOOSE;

namespace BOOSEAppFinal
{
    public class MyDrawTo : CommandTwoParameters
    {
        public override void Execute()
        {
            base.Execute();

            int x = paramsint[0];
            int y = paramsint[1];

            if (x < 0 || y < 0)
                throw new CanvasException("Positive numbers only.");

            Canvas.DrawTo(x, y);
        }
    }
}
