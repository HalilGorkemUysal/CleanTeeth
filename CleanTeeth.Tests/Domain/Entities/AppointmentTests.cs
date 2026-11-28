using Domain.Entities;
using Domain.Enums;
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
    public class AppointmentTests
    {
        private Guid patientId = Guid.CreateVersion7();
        private Guid dentistId = Guid.CreateVersion7();
        private Guid dentalOfficetId = Guid.CreateVersion7();
        TimeInterval timeInterval = new TimeInterval(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));


        [TestMethod]
        public void Constructor_startTimeIsAfterThanNow_Throws()
        {
            var timeInterval = new TimeInterval(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);

            Assert.ThrowsExactly<BusinessRuleException>(() => new Appointment(patientId, dentistId, dentalOfficetId, timeInterval));
        }

        [TestMethod]
        public void Constructor_ValidAppointment_StatusIsScheduled()
        {
            var appointment = new Appointment(patientId, dentistId, dentalOfficetId, timeInterval);

            Assert.AreEqual(AppointmentStatus.Scheduled, appointment.Status);
            Assert.AreEqual(patientId, appointment.PatientId);
            Assert.AreEqual(dentistId, appointment.DentistId);
            Assert.AreEqual(dentalOfficetId, appointment.DentalOfficeId);
            Assert.AreNotEqual(Guid.Empty, appointment.Id);

        }

        [TestMethod]
        public void Constructor_AppointmentInThePast_Throws()
        {
            var timeInterval = new TimeInterval(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);

            Assert.ThrowsExactly<BusinessRuleException>(() => new Appointment(patientId, dentistId, dentalOfficetId, timeInterval));
        }

        [TestMethod]
        public void Cancel_CancellingAppointment_ChangeStatusToCancelled()
        {
            var appointment = new Appointment(patientId, dentistId, dentalOfficetId, timeInterval);

            appointment.Cancel();

            Assert.AreEqual(AppointmentStatus.Cancelled, appointment.Status);         
        }

        [TestMethod]
        public void Cancel_CancellingAppointment_ThrowsIfStatusIsNotScheduled()
        {
            var appointment = new Appointment(patientId, dentistId, dentalOfficetId, timeInterval);

            appointment.Cancel();

            Assert.ThrowsExactly<BusinessRuleException>(() => appointment.Cancel());

        }


        [TestMethod]
        public void Complete_CompletingAppointment_ChangeStatusToCompleted()
        {
            var appointment = new Appointment(patientId, dentistId, dentalOfficetId, timeInterval);

            appointment.Complete();

            Assert.AreEqual(AppointmentStatus.Completed, appointment.Status);         
        }


        [TestMethod]
        public void Complete_CompletingAppointment_ThrowsIfStatusIsNotScheduled()
        {
            var appointment = new Appointment(patientId, dentistId, dentalOfficetId, timeInterval);

            appointment.Complete();

            Assert.ThrowsExactly<BusinessRuleException>(() => appointment.Complete());

        }
    }
}
