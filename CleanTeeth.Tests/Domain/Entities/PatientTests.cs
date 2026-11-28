using Domain.Entities;
using Domain.Exceptions;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Tests.Domain.Entities
{
    [TestClass]
    public class PatientTests
    {
        [TestMethod]
        public void Constructor_NullName_Throws()
        {
            var email = new Email("hguysal@gmail.com");
            Assert.ThrowsExactly<BusinessRuleException>(() => new Patient(null, email));
        }

        [TestMethod]
        public void Constructor_NullEmail_Throws()
        {
            Assert.ThrowsExactly<BusinessRuleException>(() => new Patient("Gorkem", null));
        }

        [TestMethod]
        public void Constructor_ValidPatient_NoThrows()
        {
            var email = new Email("hguysal@gmail.com");

            new Patient("Gorkem", email);
        }
    }
}
