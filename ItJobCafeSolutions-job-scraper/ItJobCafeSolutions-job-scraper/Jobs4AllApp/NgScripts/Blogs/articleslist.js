var app = angular.module('myApp', ['angularUtils.directives.dirPagination']);
app.controller('BlogCtrl', function ($scope, $http) {

   
    $scope.savedata = function (Emailid) {   
        
        $http({        
            url: "/Blog/BlogSubscriberEmail",
            method: "POST",
            data: { Emailid }             
        }).success(function (data, status, headers, config) {
            alert("Thank you for subscribing")
            alert(data)
            $scope.Emailid = "";           
        }).error(function (data, status, headers, config) {
            $scope.errors = [];
            $scope.message = 'Unexpected Error while saving data!!';
        });
    };


    $scope.savesubemail = function (Emailid) {      
   
        $http({
            url: "/Blog/BlogSubscriberEmail",
            method: "POST",
            data: { Emailid }
        }).success(function (data, status, headers, config) {
            alert("Thank you for subscribing")
            $scope.Emailid = "";            
        }).error(function (data, status, headers, config) {
            $scope.errors = [];
            $scope.message = 'Unexpected Error while saving data!!';
        });
    };


    $scope.saveComments = function (Bid,Name, Email, Comments) {      
        $http({
            url: "/Blog/BlogComments",
            method: "POST",
            data: {Bid, Name, Email, Comments }
        }).success(function (data, status, headers, config) {
            alert("Thank you for your comment")
            $scope.Bid = "";
            $scope.Name = "";
            $scope.Email = "";
            $scope.Comments = "";           
        }).error(function (data, status, headers, config) {
            $scope.errors = [];
            $scope.message = 'Unexpected Error while saving data!!';
        });
    };


    $scope.init = function () {               
        var bloglists = $http.get("/Blog/GetBlogList/?Cnt=1");
        bloglists.then(function (Blogs) {
            //alert (Blogs.data);
            $scope.blogArt = Blogs.data;
        }, function () {
            alert('Data not found');
        });
        
    }
});

//$scope.init = function () {               
//    var bloglists = $http.get("/BlogAdmin/GetBlogList/?Cnt=1");
//    bloglists.then(function (Blogs) {
//        //alert (Blogs.data);
//        $scope.editblogArt = Blogs.data;
//    }, function () {
//        alert('Data not found');
//    });
        
//};




app.filter('htmlToPlaintext', function () {
    return function (text) {
        return text ? String(text).replace(/<[^>]+>/gm, '') : '';
    };
});






var app1 = angular.module('myApp1', []);
app1.controller('BlogCtrl', function ($scope, $http) {


    $scope.savedata = function (Emailid) {

        $http({
            url: "/Blog/BlogSubscriberEmail",
            method: "POST",
            data: { Emailid }
        }).success(function (data, status, headers, config) {
            alert("Thank you for subscribing")
            $scope.Emailid = "";
        }).error(function (data, status, headers, config) {
            $scope.errors = [];
            $scope.message = 'Unexpected Error while saving data!!';
        });
    };


    $scope.savesubemail = function (Emailid) {
        //alert("Test");
        $http({
            url: "/Blog/BlogSubscriberEmail",
            method: "POST",
            data: { Emailid }
        }).success(function (data, status, headers, config) {
            alert("Thank you for subscribing");
            $scope.Emailid = "";
        }).error(function (data, status, headers, config) {
            $scope.errors = [];
            $scope.message = 'Unexpected Error while saving data!!';
        });
    };


    $scope.saveComments = function (Bid, Name, Email, Comments) {
        $http({
            url: "/Blog/BlogComments",
            method: "POST",
            data: { Bid, Name, Email, Comments }
        }).success(function (data, status, headers, config) {
            alert("Thank you for your comment");
            $scope.Bid = "";
            $scope.Name = "";
            $scope.Email = "";
            $scope.Comments = "";
        }).error(function (data, status, headers, config) {
            $scope.errors = [];
            $scope.message = 'Unexpected Error while saving data!!';
        });
    };


    $scope.init = function () {
        var bloglists = $http.get("/Blog/GetBlogList/?Cnt=1");
        bloglists.then(function (Blogs) {
            //alert (Blogs.data);
            $scope.blogArt = Blogs.data;
        }, function () {
            alert('Data not found');
        });

    }
});