using System;
using System.Collections.Generic;
using Entities;
using MJERPDataLayer;


namespace MJERPBusinessLayer.Core
{
    public class RolesService
    {
        public static List<Role>GetAllRules()
        {
            return RolesDAL.GetAllRoles();
        }

        public static Role GetAllRoles(int id) 
            {
            return RolesDAL.GetRoleByID(id);
            }
    }
}
