Feature: User Login
    As a user of the application
    I want to be able to log in with my credentials and 2FA
    So that I can access my account securely

@login @smoke
Scenario Outline: Successful login with cookie consent handling
    When Privacy Settings shown I accept it
    When I log in as "<userType>" user
	When I handle any modal dialogs
	And I set "<language>" language
    Then I should be successfully logged in
	Then I see "<dashboardMenuName>" in main menu
    #And I should see the dashboard

    Examples:
        | userType  | dashboardMenuName | language |
        | TestUser1 | Dashboard         | English  |
       
#@login @smoke
#Scenario: Login with modal handling
#    When I handle any modal dialogs
#    When Privacy Settings shown I accept it
#    And I log in as "TestUser1" user
##    When I handle any modal dialogs
#    Then I should be successfully logged in
#    And I should see the dashboard
