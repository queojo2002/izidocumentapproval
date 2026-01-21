using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Dto.Args.Task
{
    public class UpdateScaleTaskArgs
    {
        public Guid Id { get; set; }
        public float? Scale { get; set; }
    }
}
