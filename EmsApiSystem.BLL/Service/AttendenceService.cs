using System;
using System.Collections.Generic;
using System.Text;

using EmsApiSystem.BLL.Dto.Attendance;
using EmsApiSystem.DAL.Entities;
using EMSBLL.Interfaces;
using EMSDAL.Interfaces;

namespace EMSBLL.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _repository;

        public AttendanceService(IAttendanceRepository repository)
        {
            _repository = repository;
        }

        // Check In
        public async Task<string> CheckInAsync(CheckInDto dto)
        {
            var todayAttendance = await _repository.GetTodayAttendanceAsync(dto.EmployeeId);

            if (todayAttendance != null)
            {
                return "Employee Already Checked In Today";
            }

            Attendance attendance = new Attendance
            {
                EmployeeId = dto.EmployeeId,
                Date = DateTime.Today,
                CheckIn = DateTime.Now,
                Status = "Present"
            };

            await _repository.CheckInAsync(attendance);
            await _repository.SaveChangesAsync();

            return "Check In Successful";
        }

        // Check Out
        public async Task<string> CheckOutAsync(int employeeId)
        {
            var attendance = await _repository.GetTodayAttendanceAsync(employeeId);

            if (attendance == null)
            {
                return "Check In Not Found";
            }

            if (attendance.CheckOut != null)
            {
                return "Already Checked Out";
            }

            attendance.CheckOut = DateTime.Now;

            attendance.TotalHours =
                (attendance.CheckOut.Value - attendance.CheckIn.Value).TotalHours;

            await _repository.UpdateAttendanceAsync(attendance);
            await _repository.SaveChangesAsync();

            return "Check Out Successful";
        }

        // Get All Attendance
        public async Task<List<AttendanceDto>> GetAllAttendanceAsync()
        {
            var list = await _repository.GetAllAttendanceAsync();

            return list.Select(x => new AttendanceDto
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId,
                Date = x.Date,
                CheckIn = x.CheckIn,
                CheckOut = x.CheckOut,
                TotalHours = x.TotalHours,
                Status = x.Status
            }).ToList();
        }

        // Employee Attendance
        public async Task<List<AttendanceDto>> GetEmployeeAttendanceAsync(int employeeId)
        {
            var list = await _repository.GetEmployeeAttendanceAsync(employeeId);

            return list.Select(x => new AttendanceDto
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId,
                Date = x.Date,
                CheckIn = x.CheckIn,
                CheckOut = x.CheckOut,
                TotalHours = x.TotalHours,
                Status = x.Status
            }).ToList();
        }

        // Today's Attendance
        public async Task<List<AttendanceDto>> GetTodayAttendanceAsync()
        {
            var list = await _repository.GetAllAttendanceAsync();

            return list
                .Where(x => x.Date.Date == DateTime.Today)
                .Select(x => new AttendanceDto
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    Date = x.Date,
                    CheckIn = x.CheckIn,
                    CheckOut = x.CheckOut,
                    TotalHours = x.TotalHours,
                    Status = x.Status
                }).ToList();
        }
    }
}