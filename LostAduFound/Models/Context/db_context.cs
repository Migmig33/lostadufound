using LostAduFound.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
namespace LostAduFound.Models.Context
{
    public class db_context : DbContext
    {
        public db_context() : base("lostadufound_db")
        {
        }

        public DbSet<tbl_user_model> tbl_user { get; set; }
        public DbSet<tbl_category_model> tbl_category { get; set; }
        public DbSet<tbl_item_model> tbl_item { get; set; }
        public DbSet<tbl_claim_model> tbl_claim { get; set; }
    }
}