angular.module('plunker').component('modalComponent', {
    templateUrl: 'myModalContent.html',
    bindings: {
        close: '&',
        resolve: '<'
    },
    controller: function () {
        var $ctrl = this;

        $ctrl.$onInit = function () {

        }

        $ctrl.ok = function () {
            $ctrl.close({ val: 'shlomo' });
        };

        $ctrl.cancel = function () {
            // $ctrl.dismiss({$value: 'cancel'});
        };
    }
})