using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Appointment
    {//entity sadece kendi içinden doğrulanabilen kuralları (zaman aralığı doğru mu, Id'ler boş mu) kontrol eder.
        public Guid Id { get; private set; }
        public Guid PatientId { get; private set; }
        public Guid DentistId { get; private set; }
        public Guid DentalOfficeId { get; private set; }
        public AppointmentStatus Status { get; private set; }
        public TimeInterval TimeInterval { get; private set; }
        public Patient? Patient { get; private set; }
        public Dentist? Dentist { get; private set; }
        public DentalOffice? DentalOffice { get; private set; }

        public Appointment(Guid patientId, Guid dentistId, Guid dentalOfficeId,
            TimeInterval timeInterval)
        {

            if (timeInterval.StartTime < DateTime.UtcNow)
            {
                throw new BusinessRuleException("The start time can't be in the past");
            }

            PatientId = patientId;
            DentistId = dentistId;
            DentalOfficeId = dentalOfficeId;
            TimeInterval = timeInterval;
            Status = AppointmentStatus.Scheduled;
            Id = Guid.CreateVersion7();
        }

        public void Cancel()
        {
            if(Status != AppointmentStatus.Scheduled)
            {
                throw new BusinessRuleException("Only scheduled appointments can be cancelled");
            }

            Status = AppointmentStatus.Cancelled;
        }

        public void Complete()
        {
            if(Status != AppointmentStatus.Scheduled)
            {
                throw new BusinessRuleException("Only scheduled appointments can be completed");
            }

            Status = AppointmentStatus.Completed;
        }
    }
}
