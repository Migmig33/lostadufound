app.service("LostAduFoundService", function ($http) {

    this.loginService = function (username, password) {
        return $http.get("/LostAduFound/Login", {
            params: {
                username: username,
                password: password
            }
        });
    };

    this.registerService = function (data) {
        return $http({
            url: "/LostAduFound/Register",
            method: "POST",
            data: data,
            headers: { "Content-Type": "application/json" }
        });
    };

    this.getCategoriesService = function () {
        return $http.get("/LostAduFound/GetCategories");
    };

    this.getItemsService = function (filter) {
        return $http.get("/LostAduFound/GetItems", {
            params: filter
        });
    };

    this.getItemDetailsService = function (itemID) {
        return $http.get("/LostAduFound/GetItemDetails", {
            params: {
                itemID: itemID
            }
        });
    };

    this.addItemService = function (data, file) {
        var formData = new FormData();

        formData.append("userID", data.userID);
        formData.append("categoryID", data.categoryID);
        formData.append("item_name", data.item_name);
        formData.append("item_desc", data.item_desc);
        formData.append("location", data.location);
        formData.append("item_status", data.item_status);

        if (file) {
            formData.append("imageFile", file);
        }

        return $http({
            url: "/LostAduFound/AddItem",
            method: "POST",
            data: formData,
            transformRequest: angular.identity,
            headers: { "Content-Type": undefined }
        });
    };

    this.submitClaimService = function (data) {
        return $http({
            url: "/LostAduFound/SubmitClaim",
            method: "POST",
            data: data,
            headers: { "Content-Type": "application/json" }
        });
    };

    this.getMyItemsService = function (userID) {
        return $http.get("/LostAduFound/GetMyItems", {
            params: {
                userID: userID
            }
        });
    };

    this.getMyClaimsService = function (userID) {
        return $http.get("/LostAduFound/GetMyClaims", {
            params: {
                userID: userID
            }
        });
    };

    this.logoutService = function () {
        return $http.get("/LostAduFound/Logout");
    };

    //ADMIN
    this.getDashboardStatsService = function () {
        return $http.get("/LostAduFound/GetDashboardStats");
    };

    this.getAllPendingItemsService = function () {
        return $http.get("/LostAduFound/GetAllPendingItems");
    };

    this.getApprovedItemsService = function () {
        return $http.get("/LostAduFound/GetApprovedItems");
    };

    this.approveItemService = function (itemID) {
        return $http({
            url: "/LostAduFound/ApproveItem",
            method: "POST",
            data: { itemID: itemID },
            headers: { "Content-Type": "application/json" }
        });
    };

    this.rejectItemService = function (itemID) {
        return $http({
            url: "/LostAduFound/RejectItem",
            method: "POST",
            data: { itemID: itemID },
            headers: { "Content-Type": "application/json" }
        });
    };

    this.getPendingClaimsService = function () {
        return $http.get("/LostAduFound/GetPendingClaims");
    };

    this.getAllClaimsService = function () {
        return $http.get("/LostAduFound/GetAllClaims");
    };

    this.approveClaimService = function (claimID, admin_remarks) {
        return $http({
            url: "/LostAduFound/ApproveClaim",
            method: "POST",
            data: {
                claimID: claimID,
                admin_remarks: admin_remarks
            },
            headers: { "Content-Type": "application/json" }
        });
    };

    this.rejectClaimService = function (claimID, admin_remarks) {
        return $http({
            url: "/LostAduFound/RejectClaim",
            method: "POST",
            data: {
                claimID: claimID,
                admin_remarks: admin_remarks
            },
            headers: { "Content-Type": "application/json" }
        });
    };

    this.getUsersService = function () {
        return $http.get("/LostAduFound/GetUsers");
    };
});