var app = angular.module('myApp', ['angularUtils.directives.dirPagination']);
app.controller('categoryCtrl', ['$scope', '$http', '$location', '$window', function ($scope, $http, $location, $window) {
    $scope.data = [];
    //$scope.Searchfilter = "State";
    $scope.loading = false;
   
    $scope.AlertInfo = false;
    $scope.FilterField = "";
    $scope.FilterValue = "";
    // $scope.SortbyField = "-PublishedDate";
    $scope.SortbyField = "State";
    $scope.GetCompany = function (value) {
        $scope.FilterField = "Company";
        $scope.FilterValue = value;
        $scope.StateFilter = "";
       
    };
    $scope.GetState = function (value) {
        $scope.FilterField = "State";
        $scope.FilterValue = value;
      
        $scope.StateFilter = value;
      
    };
    $scope.GetCity = function (value) {
        $scope.FilterField = "City";
        $scope.FilterValue = value;
    };
    $scope.SortOrderModel = "0";
    $scope.SortbyField = "-PublishedDate";
    $scope.SetSortOrder = function () {
        $scope.SortbyField = "-PublishedDate";
        //if ($scope.SortOrderModel == "1") {
        //    $scope.SortbyField = "TitleMatch";
        //}
        //else {
        //    $scope.SortbyField = "-PublishedDate";
        //}
    };
    $scope.KeyWord = "";
    $scope.Location = "";
    $scope.Type = "Jobs4all";
    $scope.init = function (keywords, location, type,searchtype) {

       
        $scope.loading = true;
        $scope.AlertInfo = false;
        if (type == "Category" || searchtype == "Parttime" || searchtype == "EntryLevel" || searchtype == "Remote" ) {
            $scope.KeyWord = keywords;
            $scope.Location = "";
            $scope.stateSelect = "";
            $scope.Type = "Jobs4all";
            var url = "/JobSearch/GetJobsByCategory";
            if (searchtype == "Parttime") {
                url = "/JobSearch/GetParttimeJobs";
            };
            if (searchtype == "EntryLevel") {
                url = "/JobSearch/GetEntryLevelJobs";
            }
           
            if (searchtype == "Remote") {
                url = "/JobSearch/GetRemoteJobs";
            }
            $http({
                url: url,
                method: "POST",
                data: { keywords: $scope.KeyWord, location: $scope.Location }
            }).success(function (response) {

                $scope.data = response;
                if ($scope.data.length > 0) {
                    $scope.AlertInfo = false;
                }
                else {
                    $scope.AlertInfo = true;
                }
                $scope.loading = false;
            });
            $scope.KeyWord = "";
        }
        else {

            $scope.KeyWord = keywords;
            $scope.Location = location;
            $scope.stateSelect = location;
            $scope.Type = type;

            $http({
                url: "/JobSearch/GetLatestJobs",
                method: "POST",
                data: { keywords: $scope.KeyWord, location: $scope.Location }
            }).success(function (response) {

                $scope.data = response;
                if ($scope.data.length > 0) {
                    $scope.AlertInfo = false;
                }
                else {
                    $scope.AlertInfo = true;
                }
                $scope.loading = false;
            });

        };  
       
    };

   
    $scope.GetJobs = function (title, location) {
        $scope.AlertInfo = false;
         $scope.loading = true;
        $http({
            url: "/JobSearch/GetLatestJobs",
            method: "POST",
            data: { keywords: $scope.KeyWord, location: $scope.stateSelect }
        }).success(function (response) {
            $scope.data = response;
            $scope.loading = false;
            if ($scope.data.length > 0) {
                $scope.AlertInfo = false;
            }
            else {
                $scope.AlertInfo = true;
            }
        });
    };
    



    $scope.getParttimeJobs = function (title, location) {
        $scope.AlertInfo = false;
        $scope.loading = true;
        $http({
            url: "/JobSearch/GetParttimeJobs",
            method: "POST",
            data: { keywords: $scope.KeyWord, location: $scope.stateSelect }
        }).success(function (response) {
            $scope.data = response;
            $scope.loading = false;
            if ($scope.data.length > 0) {
                $scope.AlertInfo = false;
            }
            else {
                $scope.AlertInfo = true;
            }
        });
    };

    $scope.getRemoteJobs = function (title, location) {
        $scope.AlertInfo = false;
        $scope.loading = true;
        $http({
            url: "/JobSearch/GetRemoteJobs",
            method: "POST",
            data: { keywords: $scope.KeyWord, location: $scope.stateSelect }
        }).success(function (response) {
            $scope.data = response;
            $scope.loading = false;
            if ($scope.data.length > 0) {
                $scope.AlertInfo = false;
            }
            else {
                $scope.AlertInfo = true;
            }
        });
    };

    $scope.getEntryLevelJobs = function (title, location) {
        $scope.AlertInfo = false;
        $scope.loading = true;
        $http({
            url: "/JobSearch/GetParttimeJobs",
            method: "POST",
            data: { keywords: $scope.KeyWord, location: $scope.stateSelect }
        }).success(function (response) {
            $scope.data = response;
            $scope.loading = false;
            if ($scope.data.length > 0) {
                $scope.AlertInfo = false;
            }
            else {
                $scope.AlertInfo = true;
            }
        });
    };

    $scope.JobTrack = function (jobid, joburl) {
       
        $http({
            url: "/JobSearch/Joblog",
            method: "POST",
            data: { JobId: jobid, Source: $scope.Type }
        }).success(function (data, status, headers, config) {
            $window.open(joburl, '_blank');
        }).error(function (data, status, headers, config) {
            $scope.errors = [];
            $scope.message = 'Unexpected Error while saving data!!';
        });
    };

    $scope.States = [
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

}]);
app.filter('unique', function () {
    return function (arr, targetField) {
        var values = [],
            i,
            unique,
            l = arr.length,
            results = [],
            obj;

        // Iterate over all objects in the array
        // and collect all unique values
        for (i = 0; i < arr.length; i++) {
            obj = arr[i];
            // check for uniqueness
            unique = true;
            for (v = 0; v < values.length; v++) {
                if (obj[targetField] == values[v]) {
                    unique = false;
                }
            }
            if (unique) {
                values.push(obj[targetField]);
                results.push(obj);
            }

        }
        return results;
    };
});



app.filter('htmlToPlaintext', function () {
    return function (text) {
        return text ? String(text).replace(/<[^>]+>/gm, '') : '';
    };
});







app.filter('unique1', function () {
    return function (arr, targetField) {

       // alert(targetField);

        var values = [],
            i,
            unique,
            l = arr.length,
            results = [],
            obj;

        // Iterate over all objects in the array
        // and collect all unique values
        for (i = 0; i < arr.length; i++) {
            obj = arr[i];
            if (obj['State'] == targetField) {
                // check for uniqueness
                unique = true;
                for (v = 0; v < values.length; v++) {

                    if (obj['City'] == values[v]) {
                        unique = false;
                    }
                }
                if (unique) {
                    values.push(obj['City']);
                    results.push(obj);
                }
            }
        }
        return results;
    };
});



app.filter('SearchFilter', function () {

    return function (arr, targetField) {
        if (targetField.FilterField == "") { return arr; }
        var values = [],
            i,
            unique,
            l = arr.length,
            results = [],
            obj;
        for (i = 0; i < arr.length; i++) {
            obj = arr[i];
            if (obj[targetField.FilterField] == targetField.FilterValue) {
                results.push(obj);
            }
        }
        return results;
    };
});
