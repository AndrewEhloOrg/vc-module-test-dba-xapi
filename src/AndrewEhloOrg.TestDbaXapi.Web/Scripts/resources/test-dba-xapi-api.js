angular.module('AndrewEhloOrg.TestDbaXapi')
    .factory('AndrewEhloOrg.TestDbaXapi.webApi', ['$resource', function ($resource) {
        return $resource('api/test-dba-xapi');
    }]);
