app.controller("LostAduFoundController", function ($scope, LostAduFoundService) {

    $scope.user = JSON.parse(sessionStorage.getItem("lostUser")) || null;

    $scope.loginData = {
        username: "",
        password: ""
    };

    $scope.registerData = {
        student_no: "",
        full_name: "",
        email: "",
        username: "",
        password: ""
    };

    $scope.categories = [];
    $scope.items = [];

    $scope.filter = {
        search: "",
        status: "All",
        categoryID: "",
        location: ""
    };

    $scope.locations = [
        "ST Building",
        "OZ Building",
        "CS Building",
        "SV Church",
        "Library",
        "Canteen",
        "Gymnasium",
        "Others"
    ];

    $scope.itemForm = {
        userID: $scope.user ? $scope.user.userID : 0,
        categoryID: "",
        item_name: "",
        item_desc: "",
        location: "",
        item_status: "Found",
        image_path: ""
    };

    $scope.selectedItem = JSON.parse(sessionStorage.getItem("selectedItem")) || {};
    $scope.isItemDetailsModalOpen = false;
    $scope.isClaimModalOpen = false;

    $scope.claimForm = {
        itemID: parseInt(sessionStorage.getItem("claimItemID")) || 0,
        claimerID: $scope.user ? $scope.user.userID : 0,
        reportedID: parseInt(sessionStorage.getItem("reportedID")) || 0,
        proof_desc: ""
    };

    $scope.dashboardStats = {};
    $scope.pendingItems = [];
    $scope.approvedItems = [];
    $scope.pendingClaims = [];
    $scope.allClaims = [];
    $scope.users = [];

    $scope.adminItemSearch = "";
    $scope.approvedItemSearch = "";
    $scope.adminClaimSearch = "";
    $scope.adminUserSearch = "";

    $scope.initLoginPageFunc = function () {
        if ($scope.user) {
            if ($scope.user.role === "Admin") {
                window.location.href = "/LostAduFound/AdminDashboard";
            } else {
                window.location.href = "/LostAduFound/HomePage";
            }
        }
    };

    $scope.initHomePageFunc = function () {
        if (!$scope.user) {
            window.location.href = "/LostAduFound/LoginPage";
            return;
        }

        $scope.loadCategoriesFunc();
        $scope.loadItemsFunc();
    };

    $scope.initReportPageFunc = function () {
        if (!$scope.user) {
            window.location.href = "/LostAduFound/LoginPage";
            return;
        }

        $scope.itemForm.userID = $scope.user.userID;
        $scope.loadCategoriesFunc();
    };

    $scope.loginFunc = function () {
        if (!$scope.loginData.username || !$scope.loginData.password) {
            Swal.fire({
                icon: "warning",
                title: "Missing Fields",
                text: "Please enter your username and password."
            });
            return;
        }

        LostAduFoundService.loginService($scope.loginData.username, $scope.loginData.password).then(function (response) {
            if (response.data.success) {
                sessionStorage.setItem("lostUser", JSON.stringify(response.data.user));

                Swal.fire({
                    icon: "success",
                    title: "Login Successful",
                    text: response.data.message,
                    timer: 1200,
                    showConfirmButton: false
                }).then(function () {
                    if (response.data.user.role === "Admin") {
                        window.location.href = "/LostAduFound/AdminDashboard";
                    } else {
                        window.location.href = "/LostAduFound/HomePage";
                    }
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Login Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.registerFunc = function () {
        if (!$scope.registerData.full_name ||
            !$scope.registerData.email ||
            !$scope.registerData.username ||
            !$scope.registerData.password) {
            Swal.fire({
                icon: "warning",
                title: "Missing Fields",
                text: "Please complete all required fields."
            });
            return;
        }

        if (!$scope.registerData.email.endsWith("@adamson.edu.ph")) {
            Swal.fire({
                icon: "warning",
                title: "Invalid Email",
                text: "Please use your Adamson University email."
            });
            return;
        }

        LostAduFoundService.registerService($scope.registerData).then(function (response) {
            if (response.data.success) {
                Swal.fire({
                    icon: "success",
                    title: "Registered",
                    text: response.data.message
                }).then(function () {
                    window.location.href = "/LostAduFound/LoginPage";
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Registration Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.loadCategoriesFunc = function () {
        LostAduFoundService.getCategoriesService().then(function (response) {
            if (response.data.success) {
                $scope.categories = response.data.data;
            }
        });
    };

    $scope.loadItemsFunc = function () {
        LostAduFoundService.getItemsService($scope.filter).then(function (response) {
            if (response.data.success) {
                $scope.items = response.data.data;
            }
        });
    };

    $scope.applyFilterFunc = function () {
        $scope.loadItemsFunc();
    };

    $scope.clearFilterFunc = function () {
        $scope.filter = {
            search: "",
            status: "All",
            categoryID: "",
            location: ""
        };

        $scope.loadItemsFunc();
    };

    $scope.submitItemFunc = function () {
        if (!$scope.user) {
            window.location.href = "/LostAduFound/LoginPage";
            return;
        }

        $scope.itemForm.userID = $scope.user.userID;

        if (!$scope.itemForm.item_name ||
            !$scope.itemForm.categoryID ||
            !$scope.itemForm.location ||
            !$scope.itemForm.item_status ||
            !$scope.itemForm.item_desc) {
            Swal.fire({
                icon: "warning",
                title: "Missing Fields",
                text: "Please complete all item details."
            });
            return;
        }

        var fileInput = document.getElementById("itemImage");
        var file = fileInput && fileInput.files.length > 0 ? fileInput.files[0] : null;

        if (!file) {
            Swal.fire({
                icon: "warning",
                title: "Missing Image",
                text: "Please upload an item image."
            });
            return;
        }

        var allowedTypes = ["image/jpeg", "image/jpg", "image/png"];

        if (!allowedTypes.includes(file.type)) {
            Swal.fire({
                icon: "warning",
                title: "Invalid File",
                text: "Only JPG, JPEG, and PNG images are allowed."
            });
            return;
        }

        if (file.size > 10 * 1024 * 1024) {
            Swal.fire({
                icon: "warning",
                title: "File Too Large",
                text: "Image must not exceed 10MB."
            });
            return;
        }

        LostAduFoundService.addItemService($scope.itemForm, file).then(function (response) {
            if (response.data.success) {
                Swal.fire({
                    icon: "success",
                    title: "Submitted",
                    text: response.data.message
                }).then(function () {
                    window.location.href = "/LostAduFound/HomePage";
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Submission Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.openItemDetailsModalFunc = function (itemID) {
        LostAduFoundService.getItemDetailsService(itemID).then(function (response) {
            if (response.data.success) {
                $scope.selectedItem = response.data.data;

                sessionStorage.setItem("selectedItem", JSON.stringify($scope.selectedItem));
                sessionStorage.setItem("selectedItemID", $scope.selectedItem.itemID);
                sessionStorage.setItem("reportedID", $scope.selectedItem.userID);

                $scope.isItemDetailsModalOpen = true;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Item Not Found",
                    text: response.data.message
                });
            }
        });
    };

    $scope.closeItemDetailsModalFunc = function () {
        $scope.isItemDetailsModalOpen = false;
        $scope.selectedItem = {};

        sessionStorage.removeItem("selectedItem");
        sessionStorage.removeItem("selectedItemID");
    };

    $scope.claimSelectedItemFunc = function () {
        var storedItem = JSON.parse(sessionStorage.getItem("selectedItem")) || $scope.selectedItem;

        if (!storedItem || !storedItem.itemID) {
            Swal.fire({
                icon: "warning",
                title: "No Item Selected",
                text: "Please select an item first."
            });
            return;
        }

        $scope.closeItemDetailsModalFunc();
        $scope.openClaimModalFunc(storedItem.itemID, storedItem.userID);
    };

    $scope.openClaimModalFunc = function (itemID, reportedID) {
        var currentUser = JSON.parse(sessionStorage.getItem("lostUser"));

        if (!currentUser) {
            window.location.href = "/LostAduFound/LoginPage";
            return;
        }

        var storedReportedID = reportedID || parseInt(sessionStorage.getItem("reportedID")) || 0;

        if (currentUser.userID === storedReportedID) {
            Swal.fire({
                icon: "warning",
                title: "Invalid Claim",
                text: "You cannot claim your own reported item."
            });
            return;
        }

        $scope.claimForm = {
            itemID: itemID,
            claimerID: currentUser.userID,
            reportedID: storedReportedID,
            proof_desc: ""
        };

        sessionStorage.setItem("claimItemID", itemID);
        sessionStorage.setItem("claimerID", currentUser.userID);
        sessionStorage.setItem("reportedID", storedReportedID);

        $scope.isClaimModalOpen = true;
    };

    $scope.closeClaimModalFunc = function () {
        $scope.isClaimModalOpen = false;

        sessionStorage.removeItem("claimItemID");
        sessionStorage.removeItem("claimerID");
        sessionStorage.removeItem("reportedID");

        $scope.claimForm = {
            itemID: 0,
            claimerID: $scope.user ? $scope.user.userID : 0,
            reportedID: 0,
            proof_desc: ""
        };
    };

    $scope.submitClaimFunc = function () {
        var currentUser = JSON.parse(sessionStorage.getItem("lostUser"));

        if (!currentUser) {
            window.location.href = "/LostAduFound/LoginPage";
            return;
        }

        var storedItemID = parseInt(sessionStorage.getItem("claimItemID")) || $scope.claimForm.itemID;
        var storedClaimerID = parseInt(sessionStorage.getItem("claimerID")) || currentUser.userID;
        var storedReportedID = parseInt(sessionStorage.getItem("reportedID")) || $scope.claimForm.reportedID;

        if (!storedItemID || !storedClaimerID) {
            Swal.fire({
                icon: "warning",
                title: "Invalid Claim",
                text: "Please select a valid item."
            });
            return;
        }

        if (storedClaimerID === storedReportedID) {
            Swal.fire({
                icon: "warning",
                title: "Invalid Claim",
                text: "You cannot claim your own reported item."
            });
            return;
        }

        if (!$scope.claimForm.proof_desc || $scope.claimForm.proof_desc.trim() === "") {
            Swal.fire({
                icon: "warning",
                title: "Missing Proof",
                text: "Please enter proof details before submitting your claim."
            });
            return;
        }

        var claimData = {
            itemID: storedItemID,
            claimerID: storedClaimerID,
            proof_desc: $scope.claimForm.proof_desc
        };

        LostAduFoundService.submitClaimService(claimData).then(function (response) {
            if (response.data.success) {
                Swal.fire({
                    icon: "success",
                    title: "Claim Submitted",
                    text: response.data.message
                }).then(function () {
                    $scope.closeClaimModalFunc();
                });
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Claim Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.logoutFunc = function () {
        sessionStorage.clear();

        LostAduFoundService.logoutService().then(function () {
            window.location.href = "/LostAduFound/LoginPage";
        });
    };

    $scope.goReportPageFunc = function () {
        window.location.href = "/LostAduFound/ReportPage";
    };

    $scope.goHomePageFunc = function () {
        window.location.href = "/LostAduFound/HomePage";
    };

    $scope.statusClassFunc = function (status) {
        if (status === "Found") {
            return "bg-green-100 text-green-700";
        }

        if (status === "Lost") {
            return "bg-red-100 text-red-700";
        }

        if (status === "Returned") {
            return "bg-blue-100 text-blue-700";
        }

        return "bg-gray-100 text-gray-700";
    };

    $scope.checkAdminAccessFunc = function () {
        if (!$scope.user) {
            window.location.href = "/LostAduFound/LoginPage";
            return false;
        }

        if ($scope.user.role !== "Admin") {
            Swal.fire({
                icon: "error",
                title: "Access Denied",
                text: "Admin access only."
            }).then(function () {
                window.location.href = "/LostAduFound/HomePage";
            });

            return false;
        }

        return true;
    };

    $scope.initAdminDashboardFunc = function () {
        if (!$scope.checkAdminAccessFunc()) {
            return;
        }

        $scope.loadDashboardStatsFunc();
    };

    $scope.initAdminItemsPageFunc = function () {
        if (!$scope.checkAdminAccessFunc()) {
            return;
        }

        $scope.loadPendingItemsFunc();
        $scope.loadApprovedItemsFunc();
    };

    $scope.initAdminClaimsPageFunc = function () {
        if (!$scope.checkAdminAccessFunc()) {
            return;
        }

        $scope.loadPendingClaimsFunc();
        $scope.loadAllClaimsFunc();
    };

    $scope.initAdminUsersPageFunc = function () {
        if (!$scope.checkAdminAccessFunc()) {
            return;
        }

        $scope.loadUsersFunc();
    };

    $scope.loadDashboardStatsFunc = function () {
        LostAduFoundService.getDashboardStatsService().then(function (response) {
            if (response.data.success) {
                $scope.dashboardStats = response.data.data;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.loadPendingItemsFunc = function () {
        LostAduFoundService.getAllPendingItemsService().then(function (response) {
            if (response.data.success) {
                $scope.pendingItems = response.data.data;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.loadApprovedItemsFunc = function () {
        LostAduFoundService.getApprovedItemsService().then(function (response) {
            if (response.data.success) {
                $scope.approvedItems = response.data.data;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.approveItemFunc = function (itemID) {
        Swal.fire({
            title: "Approve Item?",
            text: "This item will appear in the student item feed.",
            icon: "question",
            showCancelButton: true,
            confirmButtonText: "Approve",
            confirmButtonColor: "#16a34a"
        }).then(function (result) {
            if (result.isConfirmed) {
                LostAduFoundService.approveItemService(itemID).then(function (response) {
                    if (response.data.success) {
                        Swal.fire({
                            icon: "success",
                            title: "Approved",
                            text: response.data.message
                        });

                        $scope.loadPendingItemsFunc();
                        $scope.loadApprovedItemsFunc();
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Failed",
                            text: response.data.message
                        });
                    }
                });
            }
        });
    };

    $scope.rejectItemFunc = function (itemID) {
        Swal.fire({
            title: "Reject Item?",
            text: "This item report will be removed.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Reject",
            confirmButtonColor: "#dc2626"
        }).then(function (result) {
            if (result.isConfirmed) {
                LostAduFoundService.rejectItemService(itemID).then(function (response) {
                    if (response.data.success) {
                        Swal.fire({
                            icon: "success",
                            title: "Rejected",
                            text: response.data.message
                        });

                        $scope.loadPendingItemsFunc();
                        $scope.loadApprovedItemsFunc();
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Failed",
                            text: response.data.message
                        });
                    }
                });
            }
        });
    };

    $scope.loadPendingClaimsFunc = function () {
        LostAduFoundService.getPendingClaimsService().then(function (response) {
            if (response.data.success) {
                $scope.pendingClaims = response.data.data;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.loadAllClaimsFunc = function () {
        LostAduFoundService.getAllClaimsService().then(function (response) {
            if (response.data.success) {
                $scope.allClaims = response.data.data;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.loadClaimsFunc = function () {
        $scope.loadPendingClaimsFunc();
        $scope.loadAllClaimsFunc();
    };

    $scope.approveClaimFunc = function (claimID) {
        Swal.fire({
            title: "Approve Claim",
            input: "textarea",
            inputLabel: "Admin Remarks",
            inputPlaceholder: "Example: Ownership proof verified.",
            showCancelButton: true,
            confirmButtonText: "Approve Claim",
            confirmButtonColor: "#16a34a",
            preConfirm: function (value) {
                if (!value) {
                    Swal.showValidationMessage("Admin remarks are required.");
                }

                return value;
            }
        }).then(function (result) {
            if (result.isConfirmed) {
                LostAduFoundService.approveClaimService(claimID, result.value).then(function (response) {
                    if (response.data.success) {
                        Swal.fire({
                            icon: "success",
                            title: "Approved",
                            text: response.data.message
                        });

                        $scope.loadClaimsFunc();
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Failed",
                            text: response.data.message
                        });
                    }
                });
            }
        });
    };

    $scope.rejectClaimFunc = function (claimID) {
        Swal.fire({
            title: "Reject Claim",
            input: "textarea",
            inputLabel: "Admin Remarks",
            inputPlaceholder: "Example: Proof details did not match.",
            showCancelButton: true,
            confirmButtonText: "Reject Claim",
            confirmButtonColor: "#dc2626",
            preConfirm: function (value) {
                if (!value) {
                    Swal.showValidationMessage("Admin remarks are required.");
                }

                return value;
            }
        }).then(function (result) {
            if (result.isConfirmed) {
                LostAduFoundService.rejectClaimService(claimID, result.value).then(function (response) {
                    if (response.data.success) {
                        Swal.fire({
                            icon: "success",
                            title: "Rejected",
                            text: response.data.message
                        });

                        $scope.loadClaimsFunc();
                    } else {
                        Swal.fire({
                            icon: "error",
                            title: "Failed",
                            text: response.data.message
                        });
                    }
                });
            }
        });
    };

    $scope.claimStatusClassFunc = function (status) {
        if (status === "Approved") {
            return "bg-green-100 text-green-700";
        }

        if (status === "Rejected") {
            return "bg-red-100 text-red-700";
        }

        if (status === "Pending") {
            return "bg-amber-100 text-amber-700";
        }

        return "bg-slate-100 text-slate-700";
    };

    $scope.loadUsersFunc = function () {
        LostAduFoundService.getUsersService().then(function (response) {
            if (response.data.success) {
                $scope.users = response.data.data;
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed",
                    text: response.data.message
                });
            }
        });
    };

    $scope.goAdminDashboardFunc = function () {
        window.location.href = "/LostAduFound/AdminDashboard";
    };

    $scope.goAdminItemsPageFunc = function () {
        window.location.href = "/LostAduFound/AdminItemsPage";
    };

    $scope.goAdminClaimsPageFunc = function () {
        window.location.href = "/LostAduFound/AdminClaimsPage";
    };

    $scope.goAdminUsersPageFunc = function () {
        window.location.href = "/LostAduFound/AdminUsersPage";
    };
});