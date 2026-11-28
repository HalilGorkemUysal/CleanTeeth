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
    public class EmailTests
    {
        [TestMethod]
        public void Constructor_NullEmail_Throws()
        {
            Assert.ThrowsExactly<BusinessRuleException>(() => _ = new Email(null!));
        }

        [TestMethod]
        public void Constructor_EmailWithoutAt_Throws()
        {
            Assert.ThrowsExactly<BusinessRuleException>(() => _ = new Email("hguysalgmail.com"));
        }

        [TestMethod]
        public void Constructor_ValidEmail_NoThrows()
        {
            new Email("hguysal@gmail.com");
        }
    }
}
