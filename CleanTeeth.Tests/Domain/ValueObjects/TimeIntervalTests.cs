using Domain.Exceptions;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Tests.Domain.ValueObjects
{
    [TestClass]
    public class TimeIntervalTests
    {
        [TestMethod]
        public void Constructor_startIsAfterThanEnd()
        {
            var startTime = new DateTime(2026, 10, 10);
            var endTime = new DateTime(2026, 10,9);

            Assert.ThrowsExactly<BusinessRuleException>(() => new TimeInterval(startTime, endTime));
        }

        [TestMethod]
        public void Constructor_ValidTimeInterval_NoThrows()
        {
            var startTime = new DateTime(2026, 10, 10);
            var endTime = new DateTime(2026, 10,11);

            new TimeInterval(startTime, endTime);
        }
    }
}
