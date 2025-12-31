using ECourt.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECourt.Domain.ValueObjects
{
    public class Education : ValueObject
    {
        public string Institution { get; }
        public string Degree { get; }
        public string FieldOfStudy { get; }
        public DateTime StartDate { get; }
        public DateTime? EndDate { get; }
        public string Grade { get; }
        public string Description { get; }

        private Education() { }

        private Education(
            string institution,
            string degree,
            string fieldOfStudy,
            DateTime startDate,
            DateTime? endDate,
            string grade,
            string description)
        {
            Institution = institution;
            Degree = degree;
            FieldOfStudy = fieldOfStudy;
            StartDate = startDate;
            EndDate = endDate;
            Grade = grade;
            Description = description;
        }

        public static Education Create(
            string institution,
            string degree,
            string fieldOfStudy,
            DateTime startDate,
            DateTime? endDate = null,
            string grade = null,
            string description = null)
        {
            if (string.IsNullOrWhiteSpace(institution))
                throw new ArgumentException("Institution is required", nameof(institution));

            if (string.IsNullOrWhiteSpace(degree))
                throw new ArgumentException("Degree is required", nameof(degree));

            return new Education(
                institution.Trim(),
                degree.Trim(),
                fieldOfStudy?.Trim(),
                startDate,
                endDate,
                grade?.Trim(),
                description?.Trim());
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Institution;
            yield return Degree;
            yield return StartDate;
        }
    }
}
