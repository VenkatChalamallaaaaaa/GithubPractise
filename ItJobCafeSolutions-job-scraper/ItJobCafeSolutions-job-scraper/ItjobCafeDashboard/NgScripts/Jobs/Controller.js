app.controller('JobCtl', function ($scope, $http) {

    $scope.arrlist = [
        //{
        //    "userid": 1,
        //    "name": "AppCast"
        //},
       

        //{
        //    "userid": 30,
        //    "name": "AppCast-CPC"
        //},

        //{
        //    "userid": 101,
        //    "name": "AppCast-ALL"
        //},

        //{
        //    "userid": 3,
        //    "name": "Job-G8"
        //},
        {
            "userid": 4,
            "name": "Job-G8_NONIT"
        },

        //{
        //"userid": 51,
        //"name": "Radancy"
        //},

      
        {
            "userid": 9,
            "name": "Pandalogic_CPC"
        },


        {
            "userid": 10,
            "name": "Pandalogic"
        },
       
        //{
        //    "userid": 23,
        //    "name": "Jovio"

        //},

        //{
        //"userid": 5,
        //"name": "Adjuna"
        //},
        //{
        //    "userid": 6,
        //    "name": "Adjuna-NonIT"
        //},

        
        {
            "userid": 8,
            "name": "Job-Target"
        },

        //{
        // "userid": 55,

        //"name": "Zippia"

        //},

        {
            "userid": 34,

            "name": "JobsGet-V1"

        },

        {
            "userid": 35,

            "name": "JobsGet-V2"

        },

        //{
        //    "userid": 31,

        //    "name": "Linkup Jobs"

        //},

        //{
        //    "userid": 23,

        //    "name": "Jovio"

        //},
        //{
        //    "userid": 2,

        //    "name": "Zip"

        //},
        {
            "userid": 50,

            "name": "Indeed "

        },

        //{
        //    "userid": 24,

        //    "name": "Jovio-CPA "

        //},

        {
            "userid": 60,

            "name": "JobWallet-F"

        },
        {
            "userid": 61,

            "name": "JobWallet-A"

        }
    ];

    $scope.sortlist = [
        {
            "userid": 1,
            "name": "Posted-Date"
        },

        {
            "userid": 2,
            "name": "CPA"
        },

        {
            "userid": 3,
            "name": "State"
        },

        {
            "userid": 4,
            "name": "Company"
        },

       

    ];


    $scope.Statelist = [
        {
            "name": "Alabama",
            "abbreviation": "AL"
        },
        {
            "name": "Alaska",
            "abbreviation": "AK"
        },
        {
            "name": "American Samoa",
            "abbreviation": "AS"
        },
        {
            "name": "Arizona",
            "abbreviation": "AZ"
        },
        {
            "name": "Arkansas",
            "abbreviation": "AR"
        },
        {
            "name": "California",
            "abbreviation": "CA"
        },
        {
            "name": "Colorado",
            "abbreviation": "CO"
        },
        {
            "name": "Connecticut",
            "abbreviation": "CT"
        },
        {
            "name": "Delaware",
            "abbreviation": "DE"
        },
        {
            "name": "District Of Columbia",
            "abbreviation": "DC"
        },

        {
            "name": "Florida",
            "abbreviation": "FL"
        },
        {
            "name": "Georgia",
            "abbreviation": "GA"
        },
        {
            "name": "Guam",
            "abbreviation": "GU"
        },
        {
            "name": "Hawaii",
            "abbreviation": "HI"
        },
        {
            "name": "Idaho",
            "abbreviation": "ID"
        },
        {
            "name": "Illinois",
            "abbreviation": "IL"
        },
        {
            "name": "Indiana",
            "abbreviation": "IN"
        },
        {
            "name": "Iowa",
            "abbreviation": "IA"
        },
        {
            "name": "Kansas",
            "abbreviation": "KS"
        },
        {
            "name": "Kentucky",
            "abbreviation": "KY"
        },
        {
            "name": "Louisiana",
            "abbreviation": "LA"
        },
        {
            "name": "Maine",
            "abbreviation": "ME"
        },

        {
            "name": "Maryland",
            "abbreviation": "MD"
        },
        {
            "name": "Massachusetts",
            "abbreviation": "MA"
        },
        {
            "name": "Michigan",
            "abbreviation": "MI"
        },
        {
            "name": "Minnesota",
            "abbreviation": "MN"
        },
        {
            "name": "Mississippi",
            "abbreviation": "MS"
        },
        {
            "name": "Missouri",
            "abbreviation": "MO"
        },
        {
            "name": "Montana",
            "abbreviation": "MT"
        },
        {
            "name": "Nebraska",
            "abbreviation": "NE"
        },
        {
            "name": "Nevada",
            "abbreviation": "NV"
        },
        {
            "name": "New Hampshire",
            "abbreviation": "NH"
        },
        {
            "name": "New Jersey",
            "abbreviation": "NJ"
        },
        {
            "name": "New Mexico",
            "abbreviation": "NM"
        },
        {
            "name": "New York",
            "abbreviation": "NY"
        },
        {
            "name": "North Carolina",
            "abbreviation": "NC"
        },
        {
            "name": "North Dakota",
            "abbreviation": "ND"
        },

        {
            "name": "Ohio",
            "abbreviation": "OH"
        },
        {
            "name": "Oklahoma",
            "abbreviation": "OK"
        },
        {
            "name": "Oregon",
            "abbreviation": "OR"
        },

        {
            "name": "Pennsylvania",
            "abbreviation": "PA"
        },
        {
            "name": "Puerto Rico",
            "abbreviation": "PR"
        },
        {
            "name": "Rhode Island",
            "abbreviation": "RI"
        },
        {
            "name": "South Carolina",
            "abbreviation": "SC"
        },
        {
            "name": "South Dakota",
            "abbreviation": "SD"
        },
        {
            "name": "Tennessee",
            "abbreviation": "TN"
        },
        {
            "name": "Texas",
            "abbreviation": "TX"
        },
        {
            "name": "Utah",
            "abbreviation": "UT"
        },
        {
            "name": "Vermont",
            "abbreviation": "VT"
        },
        {
            "name": "Virgin Islands",
            "abbreviation": "VI"
        },
        {
            "name": "Virginia",
            "abbreviation": "VA"
        },
        {
            "name": "Washington",
            "abbreviation": "WA"
        },
        {
            "name": "West Virginia",
            "abbreviation": "WV"
        },
        {
            "name": "Wisconsin",
            "abbreviation": "WI"
        },
        {
            "name": "Wyoming",
            "abbreviation": "WY"
        }
    ];







    $scope.checkselection = function () {

        if ($scope.userSelect != "" && $scope.userSelect != undefined)

            $scope.msg = 'Selected Value: ' + $scope.userSelect;

        else

            $scope.msg = 'Please Select Job Board';

    };

    $scope.getdetails = function () {

        var jobsLog1 = $http.get("/Home/GetJobs?source=" + $scope.userSelect + "&sort=" + $scope.sortSelect + "&state=" + $scope.stateSelect + "&key=" + $scope.Searchbox+"");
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






