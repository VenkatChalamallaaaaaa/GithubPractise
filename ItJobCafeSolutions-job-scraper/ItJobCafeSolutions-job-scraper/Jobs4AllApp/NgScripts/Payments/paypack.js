
var app = angular.module('myAppp', ['angularUtils.directives.dirPagination']);
app.controller('paypackctrl', function ($scope, $http) {

   
    $scope.init = function () {    
        var packages = $http.get("/Packages/GetPackagesList/?Type=Job");
        packages.then(function (pack) {
            //alert (Blogs.data);
            $scope.paclist = pack.data;
        }, function () {
            alert('Data not found');
        });
        
    }
});


app.filter('htmlToPlaintext', function () {
    return function (text) {
        return text ? String(text).replace(/<[^>]+>/gm, '') : '';
    };
});






