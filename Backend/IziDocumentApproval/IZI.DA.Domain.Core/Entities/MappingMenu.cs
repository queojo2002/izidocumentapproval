using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Domain.Core.Entities
{
    public class MappingMenu
    {
        public Guid Id { get; set; }                
        public Guid? IdMenu { get; set; }             
        public int? Sort { get; set; }
        public int? TypeMenu { get; set; }
        public DateTime? Created { get; set; }       
        public string? MenuName { get; set; }         
        public Guid? IdParent { get; set; }          
        public string? Icon { get; set; }
        public string? Url { get; set; }
        public Guid? AppId { get; set; }
        public Guid? AnalystId { get; set; }
        public MappingMenu? Parent { get; set; }
        public List<MappingMenu> Children { get; set; } = new List<MappingMenu>();
    }
}
