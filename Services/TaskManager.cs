using System;
using System.Collections.Generic;
using HighwaytoDone_projektgrupp1.Models;
using Task=HighwaytoDone_projektgrupp1.Models.Task;

namespace HighwaytoDone_projektgrupp1.Services
{
    public class TaskManager
    {
       private List<Task> tasks= new List<Task>();
       private int nextId=1;

       public void AddTask(Task task)
        {
            task.Id=nextId;
            nextId++;
            tasks.Add(task);
        }
    
        public List<Task> GetTasks()
        {
            return tasks;
        }
    }
}
