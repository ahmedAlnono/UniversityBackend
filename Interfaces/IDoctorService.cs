using University.DTOs;
using University.Models;

namespace University.Interfaces
{
    public interface IDoctorService
    {
        public Task<IEnumerable<Doctor>?> GetAllDoctorsAsync(int adminId);
        public Task<DoctorDto?> GetDoctorsAsync(int doctorId);
        public Task<DoctorDashBoardStatistics?> GetDoctorDashBoardStatisticsAsync(int doctorId);
        public Task<bool?> CreateScheduleAsync(CreateScheduleDto dto, int headId);
        public Task<bool?> UpdateEnrollmentGradeAsync(UpdateEnrollmentGradeDto dto);

        public Task<IEnumerable<StudentsGradesDto>> GetStudentGradesAsync(int doctorId);
        public Task<bool?> FinishEnrollmentsInSemester(FinishSemester dto, int doctorId);

    }
}