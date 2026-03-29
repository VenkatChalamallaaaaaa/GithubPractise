//var app = angular.module('myHDApp', []);

//app.filter('removeHTMLTags', function () {
//    return function (text) {
//        return text ? String(text).replace(/<[^>]+>/gm, '') : '';
//    };
//});



var app = angular.module('myapp', []);

app.filter('htmlToPlaintext', function () {
    return function (text) {
        return text ? String(text).replace(/<[^>]+>/gm, '') : '';
    };
});