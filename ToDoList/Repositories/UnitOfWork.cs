//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

//namespace ToDoList.Repositories
//{
//    public class UnitOfWork : IDisposable
//    {
//        protected readonly ToDoListDB _context;

//        public UnitOfWork(ToDoListDB context)
//        {
//            _context = context;
//        }

//        public int Complete()
//        {
//            return _context.SaveChanges();
//        }

//        public void Dispose()
//        {
//            _context.Dispose();
//        }
//    }
//}