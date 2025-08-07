using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignment_5
{
    public interface INotificationService
    {
        void SendNotification(string recipient, string message);
    }
}
