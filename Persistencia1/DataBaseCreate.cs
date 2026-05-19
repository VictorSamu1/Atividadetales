using System;
using System.Collections.Generic;
using System.Text;
using PersistenciaBD;

namespace ServicoBD
{
    public class DataBaseCreate
    {
        public static void CreateDataBase()
        {
            using (EFContext context =
            new EFContext())
            {
                context.Database
                .EnsureCreated();
            }
        }


       

    }
}