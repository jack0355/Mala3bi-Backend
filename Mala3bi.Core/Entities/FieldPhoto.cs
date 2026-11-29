using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mala3bi.Core.Entities
{
    public class FieldPhoto
    {
        public Guid Id { get; set; } = Guid.NewGuid();



        public Guid FieldId { get; set; }
        public Fields Field { get; set; } = null!;



        public string Url { get; set; } = string.Empty;
        public int SortOrder { get; set; }  

    }
}
