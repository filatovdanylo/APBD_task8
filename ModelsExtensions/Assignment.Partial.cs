using Microsoft.VisualBasic;

namespace APBD_task8.Models
{
    public partial class Assignment
    {
        public bool isOverdue()
        {
            return DueDate < DateTime.Now;
        }
    }
}
