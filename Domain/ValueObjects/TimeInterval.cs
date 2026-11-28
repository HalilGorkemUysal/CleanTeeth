using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public record TimeInterval
    {
        public DateTime StartTime { get; }
        public DateTime EndTime { get; }
        public TimeInterval(DateTime startTime, DateTime endTime)
        {
            if (startTime > endTime)
            {
                throw new BusinessRuleException("The start time can't be after the end time of the appointment");
            }

            StartTime = startTime; 
            EndTime = endTime;

        }
    }
}
