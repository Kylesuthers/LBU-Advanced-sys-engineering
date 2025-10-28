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
            // initialize radius to zero
            this.radius = radius;
        }

        public override void Execute()
        {
            // call base execute to process parameters
            base.Execute();

            // check for double parameters
            if (IsDouble)
                throw new CanvasException("Circle command doesn't accept double parameters.");
            radius = paramsint[0];

            // validate radius
            if (radius < 1 )
                throw new CanvasException("Circle radius must be positive integer - 1+.");
            Canvas.Circle(radius, false);   
            
        }

        public override void CheckParameters(string[] parameterList)
        {
            // call base check parameters
            base.CheckParameters(parameterList);
            // ensure exactly one parameter is provided
            if (parameterList.Length != 1)
                throw new CommandException("Circle command requires exactly one parameter.");
            {
                
            }
        }
    }
}
