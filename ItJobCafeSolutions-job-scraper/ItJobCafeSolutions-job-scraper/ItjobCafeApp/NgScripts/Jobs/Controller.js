app.controller('JobCtl', function ($scope, $http) {

    $scope.arrlist = [
        {
            "userid": 1,
            "name": "AppCast"
        },

        {
            "userid": 30,
            "name": "AppCast-CPC"
        },

        {
        "userid": 26,
        "name": "Click Trader"
        },

      
        {
            "userid": 9,
            "name": "Real Match"
        },
       
        {
            "userid": 23,
            "name": "Jovio"

        },

        {
        "userid": 5,
        "name": "Adjuna"
        },
        {
            "userid": 6,
            "name": "Adjuna-NonIT"
        },


        {
         "userid": 3,

        "name": "JobG8"

        },

        {
            "userid": 34,

            "name": "JobsGet"

        }


    ];

    $scope.checkselection = function () {

        if ($scope.userSelect != "" && $scope.userSelect != undefined)

            $scope.msg = 'Selected Value: ' + $scope.userSelect;

        else

            $scope.msg = 'Please Select Job Board';

    };

    $scope.getdetails = function () {

        var jobsLog1 = $http.get("/SoftPro/GetJobs/" + $scope.userSelect);
        jobsLog1.then(function (jobs) {
            $scope.jobs = jobs.data;
        }, function () {
            alert('Data not found');
            });     
        
      

        //$scope.generate = function () {

        //    var person = {};
        //    var sex = Math.round(Math.random() * 1);

        //    switch (sex) {

        //        case 0: // female
        //            person.sex = 'female';
        //            person.name = femaleNames[Math.floor(Math.random() * femaleNames.length)];
        //            person.surname = femaleSurnames[Math.floor(Math.random() * femaleSurnames.length)];
        //            break;

        //        case 1: // male
        //            person.sex = 'male';
        //            person.name = maleNames[Math.floor(Math.random() * maleNames.length)];
        //            person.surname = maleSurnames[Math.floor(Math.random() * maleSurnames.length)];
        //            break;

        //    }

        //    $scope.people.push(person);

      //  };
   

    //$scope.GetDetails = function (job) {

    //    var modalInstance = $modal.open({
    //        templateUrl: 'Popup.html',
    //        controller: ModalInstanceCtrl,
    //        resolve: {
    //            items: function () {
    //                return job
    //            }
    //        }
    //    });

        //modalInstance.result.then(function (selectedItem) {
        //    $scope.selected = selectedItem;
        //}, function () {
        //    //cancel
        //});
    };

    //var ModalInstanceCtrl = function ($scope, $modalInstance, items) {

    //    //$scope.items = items;
    //    //$scope.selected = {
    //    //    item: $scope.items[0]
    //    //};

    //    $scope.ok = function () {
    //        $modalInstance.close($scope.selected.item);
    //    };

    //    $scope.cancel = function () {
    //        $modalInstance.dismiss('cancel');
    //    };
    //};



});






