// Call this to register your module to main application
var moduleName = 'AndrewEhloOrg.TestDbaXapi';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestDbaXapiState', {
                    url: '/test-dba-xapi',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'AndrewEhloOrg.TestDbaXapi.helloWorldController',
                                template: 'Modules/$(AndrewEhloOrg.TestDbaXapi)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-dba-xapi',
                icon: 'fa fa-cube',
                title: 'TestDbaXapi',
                priority: 100,
                action: function () { $state.go('workspace.TestDbaXapiState'); },
                permission: 'test-dba-xapi:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
