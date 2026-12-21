using System;
using System.Collections.Generic;
using System.Linq;

namespace School11.Schedule;

/// <summary>Учебная модель записи расписания; не содержит персональных данных учащихся.</summary>
public sealed record Lesson(
    int ClassId,
    DateOnly Date,
    int Period,
    string Subject,
    string Room,
    string Teacher);

/// <summary>Проверка конфликтов перед добавлением занятия в расписание.</summary>
public sealed class ScheduleService
{
    private readonly List<Lesson> _lessons = new();

    public IReadOnlyList<Lesson> Find(int classId, DateOnly date) =>
        _lessons
            .Where(x => x.ClassId == classId && x.Date == date)
            .OrderBy(x => x.Period)
            .ToList();

    public bool TryAdd(Lesson lesson, out string message)
    {
        if (lesson.ClassId <= 0 || lesson.Period <= 0 ||
            string.IsNullOrWhiteSpace(lesson.Subject) ||
            string.IsNullOrWhiteSpace(lesson.Room) ||
            string.IsNullOrWhiteSpace(lesson.Teacher))
        {
            message = "Заполните класс, урок, кабинет и преподавателя.";
            return false;
        }

        bool roomBusy = _lessons.Any(x => x.Date == lesson.Date &&
            x.Period == lesson.Period &&
            string.Equals(x.Room, lesson.Room, StringComparison.OrdinalIgnoreCase));

        bool teacherBusy = _lessons.Any(x => x.Date == lesson.Date &&
            x.Period == lesson.Period &&
            string.Equals(x.Teacher, lesson.Teacher, StringComparison.OrdinalIgnoreCase));

        if (roomBusy || teacherBusy)
        {
            message = roomBusy
                ? "Кабинет уже занят в выбранное время."
                : "У преподавателя уже есть занятие в выбранное время.";
            return false;
        }

        _lessons.Add(lesson);
        message = "Занятие добавлено в расписание.";
        return true;
    }
}
