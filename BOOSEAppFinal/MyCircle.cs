using BOOSE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSEAppFinal
{
    public class MyCircle : CommandOneParameter
    {
        private int radius; //parameter after execution.

        /// <summary>
        /// blank constructor for factory instantiation
        /// </summary>
        public MyCircle() : base()
        {
            this.radius = radius;
        }

        public override void Execute()
        {
            base.Execute();
            if (IsDouble)
                throw new CanvasException("Circle command doesn't accept double parameters.");
            radius = paramsint[0];

            if (radius < 1 )
                throw new CanvasException("Circle radius must be positive integer - 1+.");
            Canvas.Circle(radius, false);   
            
        }

        public override void CheckParameters(string[] parameterList)
        {
            base.CheckParameters(parameterList);
            if (parameterList.Length != 1)
                throw new CommandException("Circle command requires exactly one parameter.");
            {
                
            }
        }
    }
}
