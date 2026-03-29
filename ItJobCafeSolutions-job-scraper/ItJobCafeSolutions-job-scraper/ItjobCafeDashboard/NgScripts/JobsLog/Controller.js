app.controller("JobsLogCtl", function ($scope, $http, $timeout) {

    $scope.day = "Current";

    $scope.GetPreviousDay = function () {

        var jobsLog1 = $http.get("/Home/GetJobsLog?day=Previous");
        jobsLog1.toPromise().then(function (jobs) {
            $scope.jobslog = jobs.data;
            $scope.totals = 100;
        }, function () {
            alert('Data not found');
        });
        $scope.day = "Previous";
    };
    $scope.init = function () {
        var jobsLog1 = $http.get("/Home/GetJobsLog?day=Current");
        jobsLog1.then(function (jobs) {
            $scope.jobslog = jobs.data;
            $scope.totals = 100;
        }, function () {
            alert('Data not found');
        });

    }
    $scope.GetCurrentDay = function () {

        var jobsLog1 = $http.get("/Home/GetJobsLog?day=Current");
        jobsLog1.then(function (jobs) {
            $scope.jobslog = jobs.data;
            $scope.totals = 100;
        }, function () {
            alert('Data not found');
            });

        $scope.day = "Current";

    };

    //var jobsLog1 = $http.get("/Home/GetJobsLog");
    //jobsLog1.then(function (jobs) {
    //    $scope.jobslog = jobs.data;
    //    $scope.totals = 100;
    //}, function () {
    //    alert('Data not found');
    //    });   
  
});


//app.controller('JobsLogDtl', function ($scope,$http) {
//    $scope.controllerName = "employeeController";
//    var jobsLog1 = $http.get("/Home/GetJobsLog");
//    jobsLog1.then(function (jobs) {
//        $scope.jobslog = jobs.data;
//    }, function () {
//        alert('Data not found');
//    });
//});




