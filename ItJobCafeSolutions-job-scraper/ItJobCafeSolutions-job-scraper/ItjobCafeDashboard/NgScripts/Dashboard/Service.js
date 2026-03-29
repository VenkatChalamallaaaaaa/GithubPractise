app.service("DashboardService", function ($http) {
    this.getEmployee = function () {
        debugger;
        return $http.get("/Home/GetJobBoardDetails");
    };
});
