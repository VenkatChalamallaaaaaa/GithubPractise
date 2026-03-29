
angular.module('modalModule',[])
.factory('$modal',function($document, $rootScope, $compile, $q){
    var SNAKE_CASE_REGEXP = /[A-Z]/g;
  
    function snake_case(name) {
        var separator = '-';
        return name.replace(SNAKE_CASE_REGEXP, function(letter, pos) {
            console.log('koko'+letter.toLowerCase())
            return (pos ? separator : '') + letter.toLowerCase();
        });
    }
    function open(options) { 
        this.promise = $q.defer();
        this.modalWindowElScope = $rootScope.$new();
    
        var toTransclude = '';
        if(options.template){
            toTransclude = options.template;
        } else if (options.component) {
      
            this.modalWindowElScope.close = function(val){
                this.close(val)
            }.bind(this)
      
            if (options.resolve) {this.modalWindowElScope.resolve = options.resolve;}
            console.log('uuu',snake_case(options.component))
            toTransclude = `<${snake_case(options.component)} resolve="resolve" close="close(val)"></${snake_case(options.component)}>`; 
        }
        var str = `<div class="modal-window" my-modal-window>${toTransclude}</div>`;
        this.modalWindowEl = $compile(str)(this.modalWindowElScope);
    
        this.backdropElScope = $rootScope.$new();
        this.backdropEl = $compile('<div class="backdrop" my-modal-backdrop></div>')(this.backdropElScope);
    
        angular.element($document[0].body)
        .append(this.modalWindowEl)
        .append(this.backdropEl)
    
        return this.promise.promise;
    }
    function close(val) {
        this.backdropEl.remove();
        this.backdropElScope.$destroy();
        this.modalWindowEl.remove();
        this.modalWindowElScope.$destroy();
        this.promise.resolve(val);
    }
    return {
        open: open,
        close: close
    }
})
.directive('myModalBackdrop',function($modal){
    return {
    }
})
.directive('myModalWindow',function($modal){
    return {
        template:'<div class="modal" ng-transclude></div>',
        transclude: true,
        link:function(scope, element, attrs){
            element.on('click', function(evt) {
                if(evt.target === evt.currentTarget) {
                    $modal.close()
                }
            })
        }
    }
})