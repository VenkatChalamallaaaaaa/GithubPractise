app.controller("DashboardCtl", function ($scope, $http, $timeout) {

    $scope.reload = function () {
       var dashboard= $http.get("/Home/GetJobBoardDetails");
       dashboard.then(function (jobs) {
           $scope.employees = jobs.data;
           GetappcastStats();
                   }, function () {
                       alert('Data not found');
                   });

       

        $timeout(function () {
            $scope.reload();
        }, 300000)
    };
    $scope.reload();

    $scope.GetJobStats = function (value,title) {
       

        $scope.Title = title + "- CPA/CPC Ranges";
       
        var dashboard = $http.get("/Home/GetStatistics?id=" + value);
        dashboard.then(function (jobs) {
            
            $scope.data = jobs.data;
          
        }, function () {
            alert('Data not found');
        });
       
    };

    function GetappcastStats() {

        $scope.Title = "Appcast- CPA/CPC Ranges";

        var dashboard = $http.get("/Home/GetStatistics?id=" + 1);
        dashboard.then(function (jobs) {

            $scope.data = jobs.data;
        }, function () {
            alert('Data not found');
        });
    }
   

});





