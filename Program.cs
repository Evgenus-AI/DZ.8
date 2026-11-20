using System;
using System.Collections.Generic;

// Статусы проекта и задачи
enum ProjectStatus { Draft, Execution, Closed }                // Проект, Исполнение, Закрыт
enum WorkTaskStatus { Assigned, InWork, OnReview, Done }       // Назначена, В работе, На проверке, Выполнена

// Человек (заказчик, тимлид, исполнитель)
class Person
{
    public string Name { get; set; }

    public Person(string name)
    {
        Name = name;
    }
}

// Отчёт по задаче
class Report
{
    public string Text { get; set; }       
    public DateTime Date { get; set; }     
    public Person Executor { get; set; }   // исполнитель

    public Report(string text, Person executor)
    {
        Text = text;
        Date = DateTime.Now;
        Executor = executor;
    }
}

class WorkTask
{
    public string Description { get; set; }   // описание задачи
    public DateTime Deadline { get; set; }    // сроки задачи
    public Person Initiator { get; set; }     // инициатор (тимлид)
    
    public Person Executor { get; private set; }
    public WorkTaskStatus Status { get; private set; }
    public Report Report { get; private set; }   // задача разовая: один отчёт

    // Задача создаётся сразу с исполнителем и приходит ему в статусе «Назначена»
    public WorkTask(string description, DateTime deadline, Person initiator, Person executor)
    {
        Description = description;
        Deadline = deadline;
        Initiator = initiator;
        Executor = executor;
        Status = WorkTaskStatus.Assigned;
        Report = null;
    }

    // Исполнитель берёт задачу в работу: Назначена -> В работе
    public bool TakeToWork()
    {
        if (Status != WorkTaskStatus.Assigned || Executor == null)
            return false;

        Status = WorkTaskStatus.InWork;
        return true;
    }

    // Делегирование: меняется исполнитель, статус остаётся «Назначена»
    public bool DelegateTo(Person newExecutor)
    {
        if (Status != WorkTaskStatus.Assigned || Executor == null || newExecutor == null)
            return false;

        Executor = newExecutor;
        return true;
    }

    // Отклонение: у задачи не остаётся исполнителя
    public bool Reject()
    {
        if (Status != WorkTaskStatus.Assigned || Executor == null)
            return false;

        Executor = null;
        return true;
    }

    // Тимлид назначает отклонённую задачу кому-то другому
    public bool Assign(Person newExecutor)
    {
        if (Executor != null || newExecutor == null)
            return false;

        Executor = newExecutor;
        return true;
    }

    // Исполнитель создаёт отчёт: В работе -> На проверке (отчёт уходит инициатору)
    public bool SubmitReport(string text)
    {
        if (Status != WorkTaskStatus.InWork)
            return false;

        Report = new Report(text, Executor);
        Status = WorkTaskStatus.OnReview;
        return true;
    }

    // Инициатор утверждает отчёт: На проверке -> Выполнена
    public bool Approve()
    {
        if (Status != WorkTaskStatus.OnReview)
            return false;

        Status = WorkTaskStatus.Done;
        return true;
    }

    // Инициатор возвращает отчёт на доработку: На проверке -> В работе
    public bool ReturnForRevision()
    {
        if (Status != WorkTaskStatus.OnReview)
            return false;

        Status = WorkTaskStatus.InWork;
        return true;
    }
}

class Project
{
    public string Description { get; set; }   // описание проекта
    public DateTime Deadline { get; set; }    
    public Person Customer { get; set; }      // инициатор (заказчик)
    public Person TeamLead { get; set; }      // ответственный (тимлид)
    public ProjectStatus Status { get; private set; }
    public List<WorkTask> Tasks { get; private set; }   // задачи по проекту

    public Project(string description, DateTime deadline, Person customer, Person teamLead)
    {
        Description = description;
        Deadline = deadline;
        Customer = customer;
        TeamLead = teamLead;
        Status = ProjectStatus.Draft;
        Tasks = new List<WorkTask>();
    }
    
    public bool AddTask(WorkTask task)
    {
        if (Status != ProjectStatus.Draft)
            return false;

        Tasks.Add(task);
        return true;
    }

    // Тимлид может удалить задачу вообще (например, после отклонения)
    public bool RemoveTask(WorkTask task)
    {
        if (Status == ProjectStatus.Closed)
            return false;

        return Tasks.Remove(task);
    }

    // Когда все задачи назначены, проект переводим в «Исполнение»
    public bool Start()
    {
        if (Status != ProjectStatus.Draft || Tasks.Count == 0)
            return false;

        foreach (WorkTask task in Tasks)
        {
            if (task.Executor == null)
                return false;   // есть задача без исполнителя
        }

        Status = ProjectStatus.Execution;
        return true;
    }

    // Проект закрывается, только если выполнены ВСЕ задачи
    public bool TryClose()
    {
        if (Status != ProjectStatus.Execution)
            return false;

        foreach (WorkTask task in Tasks)
        {
            if (task.Status != WorkTaskStatus.Done)
                return false;
        }

        Status = ProjectStatus.Closed;
        return true;
    }
}

class Program
{
    static string ProjectText(ProjectStatus status)
    {
        switch (status)
        {
            case ProjectStatus.Draft: return "Проект";
            case ProjectStatus.Execution: return "Исполнение";
            default: return "Закрыт";
        }
    }

    static string TaskText(WorkTaskStatus status)
    {
        switch (status)
        {
            case WorkTaskStatus.Assigned: return "Назначена";
            case WorkTaskStatus.InWork: return "В работе";
            case WorkTaskStatus.OnReview: return "На проверке";
            default: return "Выполнена";
        }
    }

    static void Main()
    {
        // 1. Команда из 10 человек и заказчик
        List<Person> team = new List<Person>();
        for (int i = 1; i <= 10; i++)
        {
            team.Add(new Person("Сотрудник " + i));
        }
        Person customer = new Person("Заказчик");
        Person teamLead = team[0];   // тимлид - один из команды

        // Сроки: конкретные даты через конструктор DateTime(год, месяц, день)
        DateTime projectDeadline = new DateTime(2027, 3, 1);
        DateTime taskDeadline = new DateTime(2027, 1, 15);

        // 2. Создаём проект (статус «Проект»)
        Project project = new Project("Разработка сайта", projectDeadline, customer, teamLead);
        Console.WriteLine("Проект «{0}», статус: {1}", project.Description, ProjectText(project.Status));

        // 3. Тимлид создаёт задачи: по одной на каждого (10 штук)
        for (int i = 0; i < team.Count; i++)
        {
            project.AddTask(new WorkTask("Задача " + (i + 1), taskDeadline, teamLead, team[i]));
        }
        // + 4 дополнительные задачи: для показа делегирования, отклонения и удаления
        project.AddTask(new WorkTask("Задача 11", taskDeadline, teamLead, team[0]));
        project.AddTask(new WorkTask("Задача 12", taskDeadline, teamLead, team[1]));
        project.AddTask(new WorkTask("Задача 13", taskDeadline, teamLead, team[2]));
        project.AddTask(new WorkTask("Задача 14", taskDeadline, teamLead, team[5]));
        Console.WriteLine("Создано задач: " + project.Tasks.Count);

        // 4. Все задачи назначены - переводим проект в «Исполнение»
        Console.WriteLine("Проект переведён в исполнение: " + project.Start());
        Console.WriteLine("Статус проекта: " + ProjectText(project.Status));

        // Теперь новую задачу создать нельзя
        bool added = project.AddTask(new WorkTask("Лишняя", taskDeadline, teamLead, team[0]));
        Console.WriteLine("Добавить задачу в статусе «Исполнение»: " + added);

        // 5. Особые сценарии
        // Задача 11: исполнитель делегировал задачу Сотруднику 4
        WorkTask t11 = project.Tasks[10];
        t11.DelegateTo(team[3]);
        Console.WriteLine("\n{0}: делегирована, новый исполнитель {1}, статус {2}",
            t11.Description, t11.Executor.Name, TaskText(t11.Status));

        // Задача 12: исполнитель отклонил, тимлид назначил другому
        WorkTask t12 = project.Tasks[11];
        t12.Reject();
        Console.WriteLine("{0}: отклонена, исполнитель есть? {1}", t12.Description, t12.Executor != null);
        t12.Assign(team[4]);
        Console.WriteLine("{0}: переназначена на {1}", t12.Description, t12.Executor.Name);

        // Задача 14: исполнитель отклонил, тимлид удалил задачу вообще
        WorkTask t14 = project.Tasks[13];
        t14.Reject();
        project.RemoveTask(t14);
        Console.WriteLine("Задача 14 удалена, задач осталось: " + project.Tasks.Count);

        // Задача 6: отчёт вернули на доработку, потом утвердили
        WorkTask t6 = project.Tasks[5];
        t6.TakeToWork();
        t6.SubmitReport("Черновик отчёта");
        t6.ReturnForRevision();
        Console.WriteLine("{0}: отчёт возвращён на доработку, статус {1}", t6.Description, TaskText(t6.Status));
        t6.SubmitReport("Исправленный отчёт");
        t6.Approve();
        Console.WriteLine("{0}: отчёт утверждён, статус {1}", t6.Description, TaskText(t6.Status));

        // 6. Пока не все задачи выполнены, проект закрыть нельзя
        Console.WriteLine("\nЗакрыть проект сейчас: " + project.TryClose());

        // 7. Остальные задачи проходят весь путь: Назначена -> В работе -> На проверке -> Выполнена
        foreach (WorkTask task in project.Tasks)
        {
            if (task.Status == WorkTaskStatus.Assigned)
                task.TakeToWork();

            if (task.Status == WorkTaskStatus.InWork)
            {
                task.SubmitReport("Отчёт по задаче: " + task.Description);
                task.Approve();
            }
        }

        // 8. Теперь все задачи выполнены - закрываем проект
        Console.WriteLine("Закрыть проект теперь: " + project.TryClose());
        Console.WriteLine("Статус проекта: " + ProjectText(project.Status));

        // Итоги по задачам
        Console.WriteLine("\nИтоги по задачам:");
        foreach (WorkTask task in project.Tasks)
        {
            Console.WriteLine("{0} | {1} | {2} | отчёт: {3} ({4})",
                task.Description, task.Executor.Name, TaskText(task.Status),
                task.Report.Text, task.Report.Date);
        }

        // Проверка условия: у каждого из 10 человек минимум одна задача
        Console.WriteLine("\nКоличество задач у каждого:");
        foreach (Person person in team)
        {
            int count = 0;
            foreach (WorkTask task in project.Tasks)
            {
                if (task.Executor == person)
                    count++;
            }
            Console.WriteLine("{0}: {1}", person.Name, count);
        }
    }
}