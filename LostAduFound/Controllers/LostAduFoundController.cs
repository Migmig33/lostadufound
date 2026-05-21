using LostAduFound.Models.Context;
using LostAduFound.Models.Tables;
using System;
using System.Linq;
using System.Web.Mvc;

namespace LostAduFound.Controllers
{

    public class LostAduFoundController : Controller
    {
       
        public ActionResult LoginPage()
        {
            return View();
        }

        public ActionResult RegisterPage()
        {
            return View();
        }

        public ActionResult HomePage()
        {
            return View();
        }

        public ActionResult ReportPage()
        {
            return View();
        }

        public ActionResult AdminDashboard()
        {
            return View();
        }

        public ActionResult AdminItemsPage()
        {
            return View();
        }

        public ActionResult AdminClaimsPage()
        {
            return View();
        }

        public ActionResult AdminUsersPage()
        {
            return View();
        }

        public string ErrorHandling(Exception ex)
        {
            return $@"
            ===== ERROR DETAILS =====
            Message        : {ex.Message}
            Type           : {ex.GetType()}
            Source         : {ex.Source}
            Stack Trace    : {ex.StackTrace}
            Inner Exception: {ex.InnerException}
            ";
        }

        public JsonResult Login(string username, string password)
        {
            try
            {
                using (var connect = new db_context())
                {
                    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    {
                        return Json(new { success = false, message = "Username and password are required." }, JsonRequestBehavior.AllowGet);
                    }

                    var user = connect.tbl_user
                        .Where(x => x.username == username && x.password == password && x.status == "Active")
                        .Select(x => new
                        {
                            x.userID,
                            x.student_no,
                            x.full_name,
                            x.email,
                            x.username,
                            x.role,
                            x.status
                        })
                        .FirstOrDefault();

                    if (user == null)
                    {
                        return Json(new { success = false, message = "Invalid username or password." }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { success = true, message = "Login successful.", user = user }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Register(tbl_user_model data)
        {
            try
            {
                using (var connect = new db_context())
                {
                    if (data == null)
                    {
                        return Json(new { success = false, message = "Invalid registration data." });
                    }

                    if (string.IsNullOrWhiteSpace(data.full_name) ||
                        string.IsNullOrWhiteSpace(data.email) ||
                        string.IsNullOrWhiteSpace(data.username) ||
                        string.IsNullOrWhiteSpace(data.password))
                    {
                        return Json(new { success = false, message = "Please complete all required fields." });
                    }

                    var existingUsername = connect.tbl_user.Any(x => x.username == data.username);

                    if (existingUsername)
                    {
                        return Json(new { success = false, message = "Username already exists." });
                    }

                    var existingEmail = connect.tbl_user.Any(x => x.email == data.email);

                    if (existingEmail)
                    {
                        return Json(new { success = false, message = "Email already exists." });
                    }

                    if (!data.email.EndsWith("@adamson.edu.ph"))
                    {
                        return Json(new { success = false, message = "Only Adamson University email is allowed." });
                    }

                    data.role = "Student";
                    data.status = "Active";
                    data.createdAt = DateTime.Now;
                    data.updatedAt = DateTime.Now;

                    connect.tbl_user.Add(data);
                    connect.SaveChanges();

                    return Json(new { success = true, message = "Registration successful." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) });
            }
        }

        public JsonResult GetCategories()
        {
            try
            {
                using (var connect = new db_context())
                {
                    var categories = connect.tbl_category
                        .OrderBy(x => x.category_name)
                        .Select(x => new
                        {
                            x.categoryID,
                            x.category_name
                        })
                        .ToList();

                    return Json(new { success = true, data = categories }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetItems(string search, string status, int? categoryID, string location)
        {
            try
            {
                using (var connect = new db_context())
                {
                    var query = connect.tbl_item
                        .Join(connect.tbl_category,
                            i => i.categoryID,
                            c => c.categoryID,
                            (i, c) => new
                            {
                                i.itemID,
                                i.userID,
                                i.categoryID,
                                c.category_name,
                                i.item_name,
                                i.item_desc,
                                i.location,
                                i.item_status,
                                i.image_path,
                                i.isApproved,
                                i.createdAt
                            })
                        .Where(x => x.isApproved == 1);

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query = query.Where(x => x.item_name.Contains(search) || x.item_desc.Contains(search));
                    }

                    if (!string.IsNullOrWhiteSpace(status) && status != "All")
                    {
                        query = query.Where(x => x.item_status == status);
                    }

                    if (categoryID.HasValue && categoryID.Value > 0)
                    {
                        query = query.Where(x => x.categoryID == categoryID.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(location))
                    {
                        query = query.Where(x => x.location.Contains(location));
                    }

                    var items = query
                        .OrderByDescending(x => x.itemID)
                        .ToList();

                    return Json(new { success = true, data = items }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetItemDetails(int itemID)
        {
            try
            {
                using (var connect = new db_context())
                {
                    var item = connect.tbl_item
                        .Join(connect.tbl_category,
                            i => i.categoryID,
                            c => c.categoryID,
                            (i, c) => new
                            {
                                i,
                                c
                            })
                        .Join(connect.tbl_user,
                            ic => ic.i.userID,
                            u => u.userID,
                            (ic, u) => new
                            {
                                ic.i.itemID,
                                ic.i.userID,
                                reporter_name = u.full_name,
                                ic.i.categoryID,
                                ic.c.category_name,
                                ic.i.item_name,
                                ic.i.item_desc,
                                ic.i.location,
                                ic.i.item_status,
                                ic.i.image_path,
                                ic.i.isApproved,
                                ic.i.createdAt
                            })
                        .FirstOrDefault(x => x.itemID == itemID);

                    if (item == null)
                    {
                        return Json(new { success = false, message = "Item not found." }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { success = true, data = item }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult AddItem()
        {
            try
            {
                using (var connect = new db_context())
                {
                    int userID = Convert.ToInt32(Request.Form["userID"]);
                    int categoryID = Convert.ToInt32(Request.Form["categoryID"]);
                    string item_name = Request.Form["item_name"];
                    string item_desc = Request.Form["item_desc"];
                    string location = Request.Form["location"];
                    string item_status = Request.Form["item_status"];

                    if (userID <= 0 ||
                        categoryID <= 0 ||
                        string.IsNullOrWhiteSpace(item_name) ||
                        string.IsNullOrWhiteSpace(location) ||
                        string.IsNullOrWhiteSpace(item_status) ||
                        string.IsNullOrWhiteSpace(item_desc))
                    {
                        return Json(new { success = false, message = "Please complete all required fields." });
                    }

                    if (item_status != "Lost" && item_status != "Found")
                    {
                        return Json(new { success = false, message = "Invalid item status." });
                    }

                    string imagePath = "";

                    if (Request.Files.Count > 0)
                    {
                        var imageFile = Request.Files["imageFile"];

                        if (imageFile != null && imageFile.ContentLength > 0)
                        {
                            string extension = System.IO.Path.GetExtension(imageFile.FileName).ToLower();
                            string[] allowedExtensions = { ".jpg", ".jpeg", ".png" };

                            if (!allowedExtensions.Contains(extension))
                            {
                                return Json(new { success = false, message = "Only JPG, JPEG, and PNG images are allowed." });
                            }

                            if (imageFile.ContentLength > 10 * 1024 * 1024)
                            {
                                return Json(new { success = false, message = "Image must not exceed 10MB." });
                            }

                            string folderPath = Server.MapPath("~/Content/uploads/");

                            if (!System.IO.Directory.Exists(folderPath))
                            {
                                System.IO.Directory.CreateDirectory(folderPath);
                            }

                            string fileName = Guid.NewGuid().ToString() + extension;
                            string savePath = System.IO.Path.Combine(folderPath, fileName);

                            imageFile.SaveAs(savePath);

                            imagePath = "/Content/uploads/" + fileName;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(imagePath))
                    {
                        return Json(new { success = false, message = "Please upload an item image." });
                    }

                    var item = new tbl_item_model
                    {
                        userID = userID,
                        categoryID = categoryID,
                        item_name = item_name,
                        item_desc = item_desc,
                        location = location,
                        item_status = item_status,
                        image_path = imagePath,
                        isApproved = 0,
                        createdAt = DateTime.Now,
                        updatedAt = DateTime.Now
                    };

                    connect.tbl_item.Add(item);
                    connect.SaveChanges();

                    return Json(new { success = true, message = "Item report submitted successfully. Waiting for admin approval." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) });
            }
        }

        public JsonResult GetMyItems(int userID)
        {
            try
            {
                using (var connect = new db_context())
                {
                    var items = connect.tbl_item
                        .Join(connect.tbl_category,
                            i => i.categoryID,
                            c => c.categoryID,
                            (i, c) => new
                            {
                                i.itemID,
                                i.userID,
                                i.categoryID,
                                c.category_name,
                                i.item_name,
                                i.item_desc,
                                i.location,
                                i.item_status,
                                i.image_path,
                                i.isApproved,
                                i.createdAt
                            })
                        .Where(x => x.userID == userID)
                        .OrderByDescending(x => x.itemID)
                        .ToList();

                    return Json(new { success = true, data = items }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult SubmitClaim(tbl_claim_model data)
        {
            try
            {
                using (var connect = new db_context())
                {
                    if (data == null)
                    {
                        return Json(new { success = false, message = "Invalid claim data." });
                    }

                    if (data.itemID <= 0 || data.claimerID <= 0 || string.IsNullOrWhiteSpace(data.proof_desc))
                    {
                        return Json(new { success = false, message = "Please provide your proof description." });
                    }

                    var item = connect.tbl_item.FirstOrDefault(x => x.itemID == data.itemID);

                    if (item == null)
                    {
                        return Json(new { success = false, message = "Item not found." });
                    }

                    if (item.item_status == "Returned")
                    {
                        return Json(new { success = false, message = "This item has already been returned." });
                    }

                    var duplicateClaim = connect.tbl_claim.Any(x =>
                        x.itemID == data.itemID &&
                        x.claimerID == data.claimerID &&
                        x.claim_status == "Pending");

                    if (duplicateClaim)
                    {
                        return Json(new { success = false, message = "You already have a pending claim for this item." });
                    }

                    data.claim_status = "Pending";
                    data.admin_remarks = "";
                    data.createdAt = DateTime.Now;
                    data.updatedAt = DateTime.Now;

                    connect.tbl_claim.Add(data);
                    connect.SaveChanges();

                    return Json(new { success = true, message = "Claim submitted successfully. Please wait for admin verification." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) });
            }
        }

        public JsonResult GetMyClaims(int userID)
        {
            try
            {
                using (var connect = new db_context())
                {
                    var claims = connect.tbl_claim
                        .Join(connect.tbl_item,
                            cl => cl.itemID,
                            i => i.itemID,
                            (cl, i) => new
                            {
                                cl.claimID,
                                cl.itemID,
                                cl.claimerID,
                                cl.proof_desc,
                                cl.claim_status,
                                cl.admin_remarks,
                                cl.createdAt,
                                i.item_name,
                                i.item_status,
                                i.location,
                                i.image_path
                            })
                        .Where(x => x.claimerID == userID)
                        .OrderByDescending(x => x.claimID)
                        .ToList();

                    return Json(new { success = true, data = claims }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDashboardStats()
        {
            try
            {
                using (var connect = new db_context())
                {
                    var totalUsers = connect.tbl_user.Count();
                    var totalItems = connect.tbl_item.Count();
                    var pendingItems = connect.tbl_item.Count(x => x.isApproved == 0);
                    var approvedItems = connect.tbl_item.Count(x => x.isApproved == 1);
                    var lostItems = connect.tbl_item.Count(x => x.item_status == "Lost");
                    var foundItems = connect.tbl_item.Count(x => x.item_status == "Found");
                    var returnedItems = connect.tbl_item.Count(x => x.item_status == "Returned");
                    var pendingClaims = connect.tbl_claim.Count(x => x.claim_status == "Pending");

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            totalUsers,
                            totalItems,
                            pendingItems,
                            approvedItems,
                            lostItems,
                            foundItems,
                            returnedItems,
                            pendingClaims
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllPendingItems()
        {
            try
            {
                using (var connect = new db_context())
                {
                    var items = connect.tbl_item
                        .Join(connect.tbl_user,
                            i => i.userID,
                            u => u.userID,
                            (i, u) => new
                            {
                                i,
                                u
                            })
                        .Join(connect.tbl_category,
                            iu => iu.i.categoryID,
                            c => c.categoryID,
                            (iu, c) => new
                            {
                                iu.i.itemID,
                                iu.i.userID,
                                reporter_name = iu.u.full_name,
                                iu.i.categoryID,
                                c.category_name,
                                iu.i.item_name,
                                iu.i.item_desc,
                                iu.i.location,
                                iu.i.item_status,
                                iu.i.image_path,
                                iu.i.isApproved,
                                iu.i.createdAt
                            })
                        .Where(x => x.isApproved == 0)
                        .OrderByDescending(x => x.itemID)
                        .ToList();

                    return Json(new { success = true, data = items }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetApprovedItems()
        {
            try
            {
                using (var connect = new db_context())
                {
                    var items = connect.tbl_item
                        .Join(connect.tbl_user,
                            i => i.userID,
                            u => u.userID,
                            (i, u) => new
                            {
                                i,
                                u
                            })
                        .Join(connect.tbl_category,
                            iu => iu.i.categoryID,
                            c => c.categoryID,
                            (iu, c) => new
                            {
                                iu.i.itemID,
                                iu.i.userID,
                                reporter_name = iu.u.full_name,
                                iu.i.categoryID,
                                c.category_name,
                                iu.i.item_name,
                                iu.i.item_desc,
                                iu.i.location,
                                iu.i.item_status,
                                iu.i.image_path,
                                iu.i.isApproved,
                                iu.i.createdAt
                            })
                        .Where(x => x.isApproved == 1)
                        .OrderByDescending(x => x.itemID)
                        .ToList();

                    return Json(new { success = true, data = items }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ApproveItem(ItemApprovalRequest data)
        {
            try
            {
                using (var connect = new db_context())
                {
                    if (data == null || data.itemID <= 0)
                    {
                        return Json(new { success = false, message = "Invalid item." });
                    }

                    var item = connect.tbl_item.FirstOrDefault(x => x.itemID == data.itemID);

                    if (item == null)
                    {
                        return Json(new { success = false, message = "Item not found." });
                    }

                    item.isApproved = 1;
                    item.updatedAt = DateTime.Now;

                    connect.SaveChanges();

                    return Json(new { success = true, message = "Item approved successfully." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) });
            }
        }

        [HttpPost]
        public JsonResult RejectItem(ItemApprovalRequest data)
        {
            try
            {
                using (var connect = new db_context())
                {
                    if (data == null || data.itemID <= 0)
                    {
                        return Json(new { success = false, message = "Invalid item." });
                    }

                    var item = connect.tbl_item.FirstOrDefault(x => x.itemID == data.itemID);

                    if (item == null)
                    {
                        return Json(new { success = false, message = "Item not found." });
                    }

                    var claims = connect.tbl_claim.Where(x => x.itemID == data.itemID).ToList();

                    foreach (var claim in claims)
                    {
                        connect.tbl_claim.Remove(claim);
                    }

                    connect.tbl_item.Remove(item);
                    connect.SaveChanges();

                    return Json(new { success = true, message = "Item rejected and removed." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) });
            }
        }

        public JsonResult GetPendingClaims()
        {
            try
            {
                using (var connect = new db_context())
                {
                    var claims = connect.tbl_claim
                        .Join(connect.tbl_item,
                            cl => cl.itemID,
                            i => i.itemID,
                            (cl, i) => new
                            {
                                cl,
                                i
                            })
                        .Join(connect.tbl_user,
                            cli => cli.cl.claimerID,
                            u => u.userID,
                            (cli, u) => new
                            {
                                cli.cl.claimID,
                                cli.cl.itemID,
                                cli.cl.claimerID,
                                claimer_name = u.full_name,
                                claimer_email = u.email,
                                cli.cl.proof_desc,
                                cli.cl.claim_status,
                                cli.cl.admin_remarks,
                                cli.cl.createdAt,
                                cli.i.item_name,
                                cli.i.item_desc,
                                cli.i.location,
                                cli.i.item_status,
                                cli.i.image_path
                            })
                        .Where(x => x.claim_status == "Pending")
                        .OrderByDescending(x => x.claimID)
                        .ToList();

                    return Json(new { success = true, data = claims }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetAllClaims()
        {
            try
            {
                using (var connect = new db_context())
                {
                    var claims = connect.tbl_claim
                        .Join(connect.tbl_item,
                            cl => cl.itemID,
                            i => i.itemID,
                            (cl, i) => new
                            {
                                cl,
                                i
                            })
                        .Join(connect.tbl_user,
                            cli => cli.cl.claimerID,
                            u => u.userID,
                            (cli, u) => new
                            {
                                cli.cl.claimID,
                                cli.cl.itemID,
                                cli.cl.claimerID,
                                claimer_name = u.full_name,
                                claimer_email = u.email,
                                cli.cl.proof_desc,
                                cli.cl.claim_status,
                                cli.cl.admin_remarks,
                                cli.cl.createdAt,
                                cli.i.item_name,
                                cli.i.item_desc,
                                cli.i.location,
                                cli.i.item_status,
                                cli.i.image_path
                            })
                        .OrderByDescending(x => x.claimID)
                        .ToList();

                    return Json(new { success = true, data = claims }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ApproveClaim(ClaimApprovalRequest data)
        {
            try
            {
                using (var connect = new db_context())
                {
                    if (data == null || data.claimID <= 0)
                    {
                        return Json(new { success = false, message = "Invalid claim." });
                    }

                    if (string.IsNullOrWhiteSpace(data.admin_remarks))
                    {
                        return Json(new { success = false, message = "Admin remarks are required." });
                    }

                    var claim = connect.tbl_claim.FirstOrDefault(x => x.claimID == data.claimID);

                    if (claim == null)
                    {
                        return Json(new { success = false, message = "Claim not found." });
                    }

                    var item = connect.tbl_item.FirstOrDefault(x => x.itemID == claim.itemID);

                    if (item == null)
                    {
                        return Json(new { success = false, message = "Item not found." });
                    }

                    claim.claim_status = "Approved";
                    claim.admin_remarks = data.admin_remarks;
                    claim.updatedAt = DateTime.Now;

                    item.item_status = "Returned";
                    item.updatedAt = DateTime.Now;

                    var otherClaims = connect.tbl_claim
                        .Where(x => x.itemID == claim.itemID &&
                                    x.claimID != claim.claimID &&
                                    x.claim_status == "Pending")
                        .ToList();

                    foreach (var otherClaim in otherClaims)
                    {
                        otherClaim.claim_status = "Rejected";
                        otherClaim.admin_remarks = "Another claim has been approved for this item.";
                        otherClaim.updatedAt = DateTime.Now;
                    }

                    connect.SaveChanges();

                    return Json(new { success = true, message = "Claim approved. Item marked as returned." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) });
            }
        }

        [HttpPost]
        public JsonResult RejectClaim(ClaimApprovalRequest data)
        {
            try
            {
                using (var connect = new db_context())
                {
                    if (data == null || data.claimID <= 0)
                    {
                        return Json(new { success = false, message = "Invalid claim." });
                    }

                    if (string.IsNullOrWhiteSpace(data.admin_remarks))
                    {
                        return Json(new { success = false, message = "Admin remarks are required." });
                    }

                    var claim = connect.tbl_claim.FirstOrDefault(x => x.claimID == data.claimID);

                    if (claim == null)
                    {
                        return Json(new { success = false, message = "Claim not found." });
                    }

                    claim.claim_status = "Rejected";
                    claim.admin_remarks = data.admin_remarks;
                    claim.updatedAt = DateTime.Now;

                    connect.SaveChanges();

                    return Json(new { success = true, message = "Claim rejected successfully." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) });
            }
        }

        public JsonResult GetUsers()
        {
            try
            {
                using (var connect = new db_context())
                {
                    var users = connect.tbl_user
                        .OrderByDescending(x => x.userID)
                        .Select(x => new
                        {
                            x.userID,
                            x.student_no,
                            x.full_name,
                            x.email,
                            x.username,
                            x.role,
                            x.status,
                            x.createdAt
                        })
                        .ToList();

                    return Json(new { success = true, data = users }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ErrorHandling(ex) }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult Logout()
        {
            return Json(new { success = true, message = "Logout successful." }, JsonRequestBehavior.AllowGet);
        }
    }
}