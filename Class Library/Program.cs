using Models;

Employee emp = new Employee("Amin", false, 2500);
Employee emp1 = new Employee("Ekber", true, 3000);

Assistant assistant = new Assistant();
assistant.GetFeedBack(emp);
assistant.GetFeedBack(emp1);

