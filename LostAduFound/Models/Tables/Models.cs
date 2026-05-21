using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace LostAduFound.Models.Tables
{
    public class Models
    {
    }
    [Table("tbl_user")]
    public class tbl_user_model
    {
        [Key]
        public int userID { get; set; }
        public string student_no { get; set; }
        public string full_name { get; set; }
        public string email { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string role { get; set; }
        public string status { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
    [Table("tbl_category")]
    public class tbl_category_model
    {
        [Key]
        public int categoryID { get; set; }
        public string category_name { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
    [Table("tbl_item")]
    public class tbl_item_model
    {
        [Key]
        public int itemID { get; set; }
        public int userID { get; set; }
        public int categoryID { get; set; }
        public string item_name { get; set; }
        public string item_desc { get; set; }
        public string location { get; set; }
        public string item_status { get; set; }
        public string image_path { get; set; }
        public int isApproved { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
    [Table("tbl_claim")]
    public class tbl_claim_model
    {
        [Key]
        public int claimID { get; set; }
        public int itemID { get; set; }
        public int claimerID { get; set; }
        public string proof_desc { get; set; }
        public string claim_status { get; set; }
        public string admin_remarks { get; set; }
        public DateTime? createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
    }
    public class ItemApprovalRequest
    {
        public int itemID { get; set; }
    }

    public class ClaimApprovalRequest
    {
        public int claimID { get; set; }
        public string admin_remarks { get; set; }
    }
}