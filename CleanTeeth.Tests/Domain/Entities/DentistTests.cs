using Domain.Entities;
using Domain.Exceptions;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Tests.Domain.Entities
{
    [TestClass]
    public class DentistTests
    {
        [TestMethod]
        public void Constructor_NullName_Throws()
        {
            var email = new Email("hguysal@gmail.com");

            Assert.ThrowsExactly<BusinessRuleException>(() => new Dentist(null, email));
        }

        [TestMethod]
        public void Constructor_NullEmail_Throws()
        {

            Assert.ThrowsExactly<BusinessRuleException>(() => new Dentist("Gorkem", null));
        }

        [TestMethod]
        public void Constructor_ValidDentist_NoThrows()
        {
            var email = new Email("hguysal@gmail.com");
            new Dentist("Gorkem", email);
        }
    }
}
