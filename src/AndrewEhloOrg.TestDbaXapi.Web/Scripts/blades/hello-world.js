angular.module('AndrewEhloOrg.TestDbaXapi')
    .controller('AndrewEhloOrg.TestDbaXapi.helloWorldController', ['$scope', 'AndrewEhloOrg.TestDbaXapi.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestDbaXapi';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestDbaXapi.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
